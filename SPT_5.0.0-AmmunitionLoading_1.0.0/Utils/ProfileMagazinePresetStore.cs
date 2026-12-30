using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using EFT;
using EFT.Builds;
using SPTushonka.Reflection.Utils;

namespace AmmunitionLoading.Utils;

public static class ProfileMagazinePresetStore
{
    private const string StoreFilename = "lastMagPresets.json";

    private static readonly string _modFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
    private static readonly string _pathToStoreFile = Path.Combine(_modFolder, StoreFilename);
    private static readonly JsonSerializerOptions _serializerOptions = new()
    {
        Converters = { new MongoIdJsonConverter() },
    };

    private static ProfileLastMagPresets _profileLastMagPresets = [];

    private static string ProfileId => field ??= ClientAppUtils.GetMainApp().Session.Profile.ProfileId;

    public static MagPreset GetMagPreset(string caliber)
    {
        if (!_profileLastMagPresets.TryGetValue(ProfileId, out var caliberLastPreset)) return null;
        if (!caliberLastPreset.TryGetValue(caliber, out var presetId)) return null;

        var magBuildsStorage = ClientAppUtils.GetClientApp().Session.MagBuildsStorage;
        return magBuildsStorage?.TryFindPresetById(presetId, out var preset) == true ? preset : null;
    }

    public static void UpdateMagPreset(MagPreset preset)
    {
        if (!_profileLastMagPresets.TryGetValue(ProfileId, out var caliberLastPreset))
        {
            caliberLastPreset = [];
            _profileLastMagPresets[ProfileId] = caliberLastPreset;
        }

        var caliber = preset.GetCaliberReally();
        if (caliberLastPreset.TryGetValue(caliber, out var prevPresetId) && prevPresetId == preset.Id)
        {
            return;
        }

        caliberLastPreset[caliber] = preset.Id;
        SaveProfileLastPresets();
    }

    public static void LoadProfileLastPresets()
    {
        if (!File.Exists(_pathToStoreFile))
        {
            return;
        }

        try
        {
            var json = File.ReadAllText(_pathToStoreFile);

            _profileLastMagPresets =
                JsonSerializer.Deserialize<ProfileLastMagPresets>(json, _serializerOptions) ?? new ProfileLastMagPresets();
        }
        catch (Exception ex)
        {
            L.Warning($"Caught an exception while trying to load user last used magazine presets\n{ex}");
        }
    }

    private static void SaveProfileLastPresets()
    {
        try
        {
            var json = JsonSerializer.Serialize(_profileLastMagPresets, _serializerOptions);
            File.WriteAllText(_pathToStoreFile, json);
        }
        catch (Exception ex)
        {
            L.Warning($"Caught an exception while trying to save user last used magazine presets\n{ex}");
        }
    }

    private sealed class MongoIdJsonConverter : JsonConverter<MongoID>
    {
        public override MongoID Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            string id;
            if (reader.TokenType == JsonTokenType.String)
            {
                id = reader.GetString();
            }
            else if (reader.TokenType == JsonTokenType.StartObject)
            {
                id = null;
                while (reader.Read() && reader.TokenType != JsonTokenType.EndObject)
                {
                    if (reader.TokenType != JsonTokenType.PropertyName) continue;

                    var propertyName = reader.GetString();
                    if (!reader.Read()) break;

                    if (propertyName == "_stringID" && reader.TokenType == JsonTokenType.String)
                    {
                        id = reader.GetString();
                    }
                    else
                    {
                        reader.Skip();
                    }
                }
            }
            else
            {
                throw new JsonException("Expected a magazine preset ID string or object.");
            }

            if (id is null || !MongoID.TryParse(id, out var mongoId))
            {
                throw new JsonException("Magazine preset ID is invalid.");
            }

            return mongoId;
        }

        public override void Write(Utf8JsonWriter writer, MongoID value, JsonSerializerOptions options)
        {
            writer.WriteStringValue(value?.ToString());
        }
    }
}

/// <summary>
/// Key: ProfileId, Value: Key: Caliber, Value: Mag Preset ID
/// </summary>
public class ProfileLastMagPresets : Dictionary<string, CaliberLastPreset>;

/// <summary>
/// Key: Caliber, Value: Mag Preset ID
/// </summary>
public class CaliberLastPreset : Dictionary<string, MongoID>;
