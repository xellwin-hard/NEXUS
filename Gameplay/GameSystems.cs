using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NexusForms.Gameplay;

/// <summary>
/// Datos persistentes de un perfil de NEXUS. Esta capa es independiente de la interfaz
/// para poder reutilizarla si el juego migra de Windows Forms a un motor gráfico.
/// </summary>
public sealed class GameProfile
{
    public int SchemaVersion { get; set; } = 1;
    public string PlayerName { get; set; } = "Explorador";
    public string OperativeClass { get; set; } = "VANGUARD";
    public int PlayerLevel { get; set; } = 1;
    public int Experience { get; set; }
    public int UpgradeExperience { get; set; }
    public int Credits { get; set; } = 180;
    public int BonusMaxEnergy { get; set; }
    public int BonusShield { get; set; }
    public int BonusBotiquines { get; set; }
    public int CurrentChapter { get; set; } = 1;
    public string CurrentMissionId { get; set; } = "M01";
    public string SelectedSectorId { get; set; } = "SECTOR-01";
    public int Health { get; set; } = 100;
    public int Energy { get; set; } = 100;
    public string EquippedWeaponId { get; set; } = "W01";
    public List<string> UnlockedOperatives { get; set; } = new() { "VANGUARD" };
    public List<string> UnlockedWeaponIds { get; set; } = new() { "W01" };
    public List<InventoryEntry> Inventory { get; set; } = new();
    public List<string> CompletedMissionIds { get; set; } = new();
    public List<string> UnlockedAchievementIds { get; set; } = new();
    public GameStatistics Statistics { get; set; } = new();
    public GameSettings Settings { get; set; } = new();
    public DateTimeOffset LastSavedUtc { get; set; } = DateTimeOffset.UtcNow;

    public void Normalize()
    {
        PlayerName = string.IsNullOrWhiteSpace(PlayerName) ? "Explorador" : PlayerName.Trim();
        PlayerLevel = Math.Max(1, PlayerLevel);
        Experience = Math.Max(0, Experience);
        UpgradeExperience = Math.Max(0, UpgradeExperience);
        Credits = Math.Max(0, Credits);
        BonusMaxEnergy = Math.Max(0, BonusMaxEnergy);
        BonusShield = Math.Max(0, BonusShield);
        BonusBotiquines = Math.Clamp(BonusBotiquines, 0, 20);
        Health = Math.Clamp(Health, 0, 100);
        Energy = Math.Clamp(Energy, 0, 100);
        Inventory ??= new();
        UnlockedOperatives ??= new() { "VANGUARD" };
        UnlockedWeaponIds ??= new() { "W01" };
        CompletedMissionIds ??= new();
        UnlockedAchievementIds ??= new();
        Statistics ??= new();
        Settings ??= new();
    }
}

public sealed class InventoryEntry
{
    public string ItemId { get; set; } = "";
    public string DisplayName { get; set; } = "";
    public string Category { get; set; } = "Recurso";
    public int Quantity { get; set; } = 1;
    public int Value { get; set; }
}

public sealed class GameStatistics
{
    public int MissionsStarted { get; set; }
    public int MissionsCompleted { get; set; }
    public int EnemiesDefeated { get; set; }
    public int BossesDefeated { get; set; }
    public int ItemsCollected { get; set; }
    public int UpgradesPurchased { get; set; }
    public long PlayTimeSeconds { get; set; }
    public DateTimeOffset? FirstPlayedUtc { get; set; }
    public DateTimeOffset? LastPlayedUtc { get; set; }
}

public sealed class GameSettings
{
    public float MasterVolume { get; set; } = 0.8f;
    public float MusicVolume { get; set; } = 0.65f;
    public float EffectsVolume { get; set; } = 0.85f;
    public bool FullScreen { get; set; } = true;
    public bool SoundEnabled { get; set; } = true;
    public bool ShowDamageNumbers { get; set; } = true;
    public string Difficulty { get; set; } = "INTERMEDIO";
    public string Language { get; set; } = "es";
    public string ControlsPreset { get; set; } = "Default";

    public void Normalize()
    {
        MasterVolume = Math.Clamp(MasterVolume, 0f, 1f);
        MusicVolume = Math.Clamp(MusicVolume, 0f, 1f);
        EffectsVolume = Math.Clamp(EffectsVolume, 0f, 1f);
        if (Difficulty is not ("FÁCIL" or "INTERMEDIO" or "DIFÍCIL" or "EXTREMO"))
            Difficulty = "INTERMEDIO";
    }
}

public sealed record MissionDefinition(
    string Id,
    int Chapter,
    string Title,
    string Briefing,
    string SectorId,
    string Objective,
    int RecommendedLevel,
    int CreditReward,
    int ExperienceReward,
    bool IsBossMission = false);

public sealed record AchievementDefinition(
    string Id,
    string Title,
    string Description,
    string StatisticKey,
    int RequiredValue,
    int CreditReward);

public sealed record ShopItem(
    string Id,
    string Name,
    string Category,
    int Price,
    string Description);

/// <summary>Catálogo inicial de campaña. Los objetivos son datos; la lógica de misión
/// debe marcarlos como completados desde el flujo real de juego.</summary>
public static class GameCatalog
{
    public static IReadOnlyList<MissionDefinition> Missions { get; } = new[]
    {
        new MissionDefinition("M01", 1, "Señal perdida",
            "Investiga la pérdida de comunicación de la estación exterior.",
            "ESTATICA", "Restablecer el enlace de comunicaciones", 1, 150, 100),
        new MissionDefinition("M02", 1, "Energía de emergencia",
            "Recupera las celdas necesarias para reactivar el generador.",
            "BOSQUE", "Recuperar 3 celdas de energía", 2, 200, 150),
        new MissionDefinition("M03", 1, "Ecos del laboratorio",
            "Busca registros que expliquen el origen de la anomalía.",
            "RADIACION", "Encontrar los registros de investigación", 3, 250, 200),
        new MissionDefinition("M04", 2, "Defensa del hangar",
            "Asegura el hangar y permite la evacuación del personal.",
            "GRAVEDAD", "Proteger el punto de extracción", 4, 300, 250),
        new MissionDefinition("M05", 2, "El guardián del núcleo",
            "Accede al núcleo y supera la defensa automatizada.",
            "RADIACION", "Desactivar al guardián del núcleo", 5, 500, 400, true),
        new MissionDefinition("M06", 3, "La última señal",
            "Sigue la transmisión hasta el origen de la anomalía.",
            "GRAVEDAD", "Localizar el origen de la señal", 6, 400, 350),
        new MissionDefinition("M07", 3, "Protocolo NEXUS",
            "Detén el sistema central y completa la operación.",
            "GRAVEDAD", "Superar el encuentro final", 7, 750, 700, true)
    };

    public static IReadOnlyList<ShopItem> Shop { get; } = new[]
    {
        new ShopItem("MED-01", "Botiquín nanomédico", "Consumible", 40, "Añade un botiquín al operativo."),
        new ShopItem("EN-01", "Capacitor de energía", "Mejora", 110, "Aumenta permanentemente la energía máxima del operativo."),
        new ShopItem("SH-01", "Módulo de escudo", "Mejora", 120, "Añade una carga de escudo táctico."),
        
    };

    public static IReadOnlyList<AchievementDefinition> Achievements { get; } = new[]
    {
        new AchievementDefinition("ACH-FIRST", "Primer paso", "Completa tu primera misión.", "MissionsCompleted", 1, 100),
        new AchievementDefinition("ACH-5", "Explorador", "Completa cinco misiones.", "MissionsCompleted", 5, 250),
        new AchievementDefinition("ACH-10", "Defensor", "Supera diez amenazas.", "EnemiesDefeated", 10, 200),
        new AchievementDefinition("ACH-BOSS", "Caída del guardián", "Supera tu primer jefe.", "BossesDefeated", 1, 300),
        new AchievementDefinition("ACH-COLLECT", "Recolector", "Consigue veinte objetos.", "ItemsCollected", 20, 150)
    };
}

public sealed record SaveResult(bool Success, string Message, string? FilePath = null);

/// <summary>Guardado local versionado y atómico. SQL Server puede seguir usándose
/// para el perfil y las partidas sincronizadas; este archivo permite jugar sin conexión.</summary>
public sealed class GameSaveService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public string SaveDirectory { get; }

    public GameSaveService(string? saveDirectory = null)
    {
        SaveDirectory = saveDirectory ??
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "NEXUS", "Saves");
    }

    public string GetSavePath(string profileId = "default")
    {
        string safeId = string.Concat(profileId.Where(c => char.IsLetterOrDigit(c) || c is '-' or '_'));
        if (string.IsNullOrWhiteSpace(safeId)) safeId = "default";
        return Path.Combine(SaveDirectory, safeId + ".json");
    }

    public SaveResult Save(GameProfile profile, string profileId = "default")
    {
        try
        {
            ArgumentNullException.ThrowIfNull(profile);
            profile.Normalize();
            profile.Settings.Normalize();
            profile.LastSavedUtc = DateTimeOffset.UtcNow;

            Directory.CreateDirectory(SaveDirectory);
            string path = GetSavePath(profileId);
            string temporaryPath = path + ".tmp";
            string json = JsonSerializer.Serialize(profile, JsonOptions);
            File.WriteAllText(temporaryPath, json);

            if (File.Exists(path))
            {
                string backupPath = path + ".bak";
                try
                {
                    File.Replace(temporaryPath, path, backupPath, ignoreMetadataErrors: true);
                    if (File.Exists(backupPath)) File.Delete(backupPath);
                }
                catch (PlatformNotSupportedException)
                {
                    File.Copy(path, backupPath, overwrite: true);
                    File.Delete(path);
                    try { File.Move(temporaryPath, path); }
                    catch
                    {
                        if (File.Exists(backupPath)) File.Move(backupPath, path, overwrite: true);
                        throw;
                    }
                    if (File.Exists(backupPath)) File.Delete(backupPath);
                }
            }
            else
            {
                File.Move(temporaryPath, path);
            }

            return new SaveResult(true, "Partida guardada correctamente.", path);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return new SaveResult(false, "No se pudo guardar la partida: " + ex.Message);
        }
    }

    public (GameProfile? Profile, SaveResult Result) Load(string profileId = "default")
    {
        string path = GetSavePath(profileId);
        try
        {
            if (!File.Exists(path))
                return (null, new SaveResult(false, "Todavía no existe una partida guardada.", path));

            string json = File.ReadAllText(path);
            GameProfile? profile = JsonSerializer.Deserialize<GameProfile>(json, JsonOptions);
            if (profile is null || profile.SchemaVersion != 1)
                return (null, new SaveResult(false, "El archivo de partida no es válido o no es compatible.", path));

            profile.Normalize();
            profile.Settings.Normalize();
            return (profile, new SaveResult(true, "Partida cargada correctamente.", path));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        {
            return (null, new SaveResult(false, "No se pudo cargar la partida: " + ex.Message, path));
        }
    }

    public bool HasSave(string profileId = "default") => File.Exists(GetSavePath(profileId));
}

public static class ProgressionService
{
    public static int ExperienceRequiredForNextLevel(int level) =>
        100 + Math.Max(0, level - 1) * 75;

    public static int AddExperience(GameProfile profile, int amount)
    {
        ArgumentNullException.ThrowIfNull(profile);
        if (amount <= 0) return 0;

        profile.Experience += amount;
        int levelsGained = 0;
        while (profile.Experience >= ExperienceRequiredForNextLevel(profile.PlayerLevel))
        {
            profile.Experience -= ExperienceRequiredForNextLevel(profile.PlayerLevel);
            profile.PlayerLevel++;
            levelsGained++;
        }
        return levelsGained;
    }

    public static bool IsMissionUnlocked(GameProfile profile, string missionId)
    {
        ArgumentNullException.ThrowIfNull(profile);
        int index = -1;
        for (int i = 0; i < GameCatalog.Missions.Count; i++)
            if (GameCatalog.Missions[i].Id == missionId) { index = i; break; }

        if (index < 0) return false;
        if (index == 0) return true;
        return profile.CompletedMissionIds.Contains(GameCatalog.Missions[index - 1].Id);
    }

    public static IReadOnlyList<MissionDefinition> GetAvailableMissions(GameProfile profile) =>
        GameCatalog.Missions
            .Where(m => !profile.CompletedMissionIds.Contains(m.Id) && IsMissionUnlocked(profile, m.Id))
            .ToArray();

    public static bool CompleteMission(GameProfile profile, string missionId)
    {
        ArgumentNullException.ThrowIfNull(profile);
        MissionDefinition? mission = GameCatalog.Missions.FirstOrDefault(m => m.Id == missionId);
        if (mission is null || profile.CompletedMissionIds.Contains(missionId) ||
            !IsMissionUnlocked(profile, missionId))
            return false;

        profile.CompletedMissionIds.Add(missionId);
        profile.Statistics.MissionsCompleted++;
        profile.Credits += mission.CreditReward;
        AddExperience(profile, mission.ExperienceReward);
        profile.CurrentChapter = Math.Max(profile.CurrentChapter, mission.Chapter);
        int nextIndex = GameCatalog.Missions.ToList().FindIndex(m => m.Id == missionId) + 1;
        profile.CurrentMissionId = nextIndex < GameCatalog.Missions.Count
            ? GameCatalog.Missions[nextIndex].Id
            : missionId;
        return true;
    }

    public static IReadOnlyList<AchievementDefinition> EvaluateAchievements(GameProfile profile)
    {
        var unlocked = new List<AchievementDefinition>();
        foreach (AchievementDefinition achievement in GameCatalog.Achievements)
        {
            if (profile.UnlockedAchievementIds.Contains(achievement.Id)) continue;
            int value = achievement.StatisticKey switch
            {
                "MissionsCompleted" => profile.Statistics.MissionsCompleted,
                "EnemiesDefeated" => profile.Statistics.EnemiesDefeated,
                "BossesDefeated" => profile.Statistics.BossesDefeated,
                "ItemsCollected" => profile.Statistics.ItemsCollected,
                _ => 0
            };

            if (value >= achievement.RequiredValue)
            {
                profile.UnlockedAchievementIds.Add(achievement.Id);
                profile.Credits += achievement.CreditReward;
                unlocked.Add(achievement);
            }
        }
        return unlocked;
    }
}

public static class InventoryService
{
    public static bool Add(GameProfile profile, string itemId, string name, string category,
        int quantity = 1, int value = 0, bool countAsCollected = true)
    {
        if (quantity <= 0) return false;
        InventoryEntry? existing = profile.Inventory.FirstOrDefault(i => i.ItemId == itemId);
        if (existing is null)
            profile.Inventory.Add(new InventoryEntry { ItemId = itemId, DisplayName = name, Category = category, Quantity = quantity, Value = value });
        else
            existing.Quantity += quantity;

        if (countAsCollected) profile.Statistics.ItemsCollected += quantity;
        return true;
    }

    public static bool Remove(GameProfile profile, string itemId, int quantity = 1)
    {
        InventoryEntry? existing = profile.Inventory.FirstOrDefault(i => i.ItemId == itemId);
        if (existing is null || quantity <= 0 || existing.Quantity < quantity) return false;
        existing.Quantity -= quantity;
        if (existing.Quantity == 0) profile.Inventory.Remove(existing);
        return true;
    }
}

public static class ShopService
{
    public static bool Purchase(GameProfile profile, string itemId)
    {
        ShopItem? item = GameCatalog.Shop.FirstOrDefault(i => i.Id == itemId);
        if (item is null || profile.Credits < item.Price) return false;

        if (item.Category == "Arma" && profile.UnlockedWeaponIds.Contains(item.Id))
            return false;

        profile.Credits -= item.Price;
        if (item.Category == "Arma")
            profile.UnlockedWeaponIds.Add(item.Id);
        else
            InventoryService.Add(profile, item.Id, item.Name, item.Category, countAsCollected: false);

        profile.Statistics.UpgradesPurchased++;
        return true;
    }
}


/// <summary>Reglas de campaña independientes de la interfaz gráfica.</summary>
public static class CampaignService
{
    public static MissionDefinition? GetMission(string missionId) =>
        GameCatalog.Missions.FirstOrDefault(m => m.Id == missionId);

    public static bool TryCompleteCurrentMission(GameProfile profile, out MissionDefinition? mission,
        out IReadOnlyList<AchievementDefinition> unlockedAchievements)
    {
        mission = GetMission(profile.CurrentMissionId);
        unlockedAchievements = Array.Empty<AchievementDefinition>();
        if (mission is null || !ProgressionService.CompleteMission(profile, mission.Id))
            return false;

        unlockedAchievements = ProgressionService.EvaluateAchievements(profile);
        return true;
    }

    public static string GetCampaignSummary(GameProfile profile) =>
        $"{profile.CompletedMissionIds.Count}/{GameCatalog.Missions.Count} misiones completadas · " +
        $"Nivel {profile.PlayerLevel} · {profile.Credits:N0} créditos";
}
