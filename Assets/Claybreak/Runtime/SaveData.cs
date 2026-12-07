using System;
using UnityEngine;

namespace Claybreak
{
    /// <summary>One world's progress: next level, replay loop and best stars per level.</summary>
    [Serializable]
    public sealed class WorldSave
    {
        public string id = string.Empty;
        [Tooltip("Index of the level the next PLAY starts (0-based, within the world).")]
        public int nextLevel;
        [Tooltip("Times the world was cleared (the boss beaten); each loop makes towers tougher.")]
        public int loop;
        [Tooltip("Best stars per level (0-3), indexed like the world's levels.")]
        public int[] stars = new int[0];

        public WorldSave Clone()
        {
            var copy = (WorldSave)MemberwiseClone();
            copy.stars = stars == null ? new int[0] : (int[])stars.Clone();
            return copy;
        }
    }

    /// <summary>An upgrade track's bought step count, by track id (JsonUtility has no dictionaries).</summary>
    [Serializable]
    public struct UpgradeSave
    {
        public string id;
        public int level;
    }

    /// <summary>
    /// The player's progress, versioned JSON (RT-5; version 4 since RT-6t.6b, 5 since RT-6t.20, 6 since Bibopzi became the
    /// default crowd shape on 2026-11-25, 7 since the shop sells only the Bibopzi's paints and accessories, D39 = B, 8 since the in-app review request of the growth plan
    /// F5 and the interstitial limits of F9 = B, 2026-12-07). Content is referenced by stable ids from
    /// <see cref="ClaybreakCatalog"/>, so adding worlds, upgrades, units or skins never breaks a save, and a
    /// removed id is dropped when the save is normalized. Preferences (sound, music, vibration) are not here:
    /// they stay in the kit's own PlayerPrefs keys, so a broken save never resets them and vice versa.
    /// Older versions are read by <see cref="SaveMigration"/>.
    /// </summary>
    [Serializable]
    public sealed class SaveData
    {
        public const int CurrentVersion = 8;

        public int version = CurrentVersion;
        public int coins;
        [Tooltip("Id of the world PLAY starts in (the one picked on the world screen).")]
        public string world = string.Empty;
        public WorldSave[] worlds = new WorldSave[0];
        public UpgradeSave[] upgrades = new UpgradeSave[0];
        [Tooltip("Ids of the special unit types owned.")]
        public string[] units = new string[0];
        [Tooltip("Ids of the special unit types equipped (at most the catalog's loadout slots).")]
        public string[] loadout = new string[0];
        [Tooltip("Ids of the crowd skins owned.")]
        public string[] skins = new string[0];
        [Tooltip("Id of the crowd skin worn.")]
        public string skin = string.Empty;
        [Tooltip("Id of the crowd shape worn (version 4; bought in the shop since version 5, RT-6t.20).")]
        public string shape = string.Empty;
        [Tooltip("Ids of the crowd shapes owned (version 5, RT-6t.20: the free one plus those bought).")]
        public string[] ownedShapes = new string[0];
        public int levelsWon;
        public int levelsLost;
        // RT-7 (additive, so it stayed version 3: a save without them reads 0 = "never", which is right).
        [Tooltip("Local day number (since 1970-01-01) of the first launch; 0 = not yet recorded. Used for D1/D7 only.")]
        public int firstDay;
        [Tooltip("Local day number of the last daily reward claim; 0 = never.")]
        public int dailyLastDay;
        [Tooltip("Daily rewards claimed so far (picks the next amount of the cycle; never reset).")]
        public int dailyClaims;
        // D41.5a (additive, so it stays version 7: a save without them reads 0, which opens the first chest at the next win).
        [Tooltip("Wins counted toward the next chest since the last one opened (0..2).")]
        public int chestWins;
        [Tooltip("Chests opened so far (the first opens at the first win; every third gives a paint or hat).")]
        public int chestsOpened;
        // D42.5 (additive, so it stays version 7: a save without it reads 0, the count starts at the next win).
        [Tooltip("Bibopzis set free so far (D44 = A, the rescue): every machine beaten frees the ones trapped in it.")]
        public int rescued;
        // 2026-12-03 (additive, so it stays version 7: a save without it reads 0, every notice is still to be shown once).
        [Tooltip("The mechanics whose notice was shown, one bit per Mechanic.")]
        public int seenMechanics;
        // 2026-12-04 (additive, so it stays version 7: a save without it reads 0, the hand shows each gesture once more).
        [Tooltip("The gestures the player has done under the tutorial's hand, one bit per Gesture.")]
        public int gesturesLearned;
        // Version 8 (growth plan F5, 2026-12-07): the in-app review request (ClaybreakReview). An older save reads 0 for both
        // (never asked), which is right: the first request comes at the next NEXT after a win once it is earned.
        [Tooltip("In-app review requests made so far (at most ClaybreakReview.Policy.MaximumAsks).")]
        public int reviewAsks;
        [Tooltip("Local day number of the last in-app review request; 0 = never.")]
        public int reviewLastDay;
        // Version 8 too (growth plan F9 = B, 2026-12-07, same AAB as F5): the interstitial limits that outlive a session
        // (ClaybreakInterstitial). An older save reads 0 for both: no level counted yet, never shown.
        [Tooltip("Levels finished (won or lost) since the last interstitial.")]
        public int interstitialLevels;
        [Tooltip("UTC Unix seconds of the last interstitial shown; 0 = never.")]
        public long interstitialLastShown;

        public SaveData Clone()
        {
            var copy = (SaveData)MemberwiseClone();
            copy.worlds = new WorldSave[worlds == null ? 0 : worlds.Length];
            for (int i = 0; i < copy.worlds.Length; i++)
            {
                copy.worlds[i] = worlds[i]?.Clone();
            }

            copy.upgrades = upgrades == null ? new UpgradeSave[0] : (UpgradeSave[])upgrades.Clone();
            copy.units = units == null ? new string[0] : (string[])units.Clone();
            copy.loadout = loadout == null ? new string[0] : (string[])loadout.Clone();
            copy.skins = skins == null ? new string[0] : (string[])skins.Clone();
            copy.ownedShapes = ownedShapes == null ? new string[0] : (string[])ownedShapes.Clone();
            return copy;
        }
    }

    /// <summary>
    /// Version 1 (RT-4 vertical slice), kept only to be read and migrated. Field names are the JSON keys
    /// the slice wrote; never change them.
    /// </summary>
    [Serializable]
    public sealed class SaveDataV1
    {
        public int version = 1;
        public int nextLevel;
        public int loop;
        public int coins;
        public int startingArmyStep;
        public bool bruteUnlocked;
        public int[] stars = new int[0];
        public int levelsWon;
        public int levelsLost;
    }

    /// <summary>
    /// Turns older saves into the current one. Each step is a pure function with fixture tests
    /// (Editor/SaveFixtures), so a slice player keeps coins, stars, the upgrade and the Brute.
    /// </summary>
    public static class SaveMigration
    {
        /// <summary>The ids the slice's content got in the catalog. They are part of the save format.</summary>
        public const string V1WorldId = "world1";
        public const string V1StartingArmyId = "army";
        public const string V1BruteId = "brute";

        /// <summary>World 1 had 7 levels (6 + boss) up to save version 2; RT-6 made it 10 (9 + boss).</summary>
        public const int World1LevelsBeforeV3 = 7;
        public const int World1LevelsFromV3 = 10;

        /// <summary>
        /// The shape every save before version 4 was drawn with (the Bolinha with eyes, RT-6t.4). Part of the save format:
        /// it must stay a catalog shape id.
        /// </summary>
        public const string ShapeBeforeV4 = "ball";

        /// <summary>
        /// Versions 1 to 3 to 4 (RT-6t.6b): the crowd shape became the player's pick. An older save keeps the shape it was
        /// already drawn with; everything else stays.
        /// </summary>
        public static void AddShape(SaveData save)
        {
            // RT-6t.20 (save review): versions 1 to 3 never had a shape, so whatever a hand edit put there is replaced (a
            // crafted "shape":"chick" would otherwise be owned for free by the version-5 step).
            if (save != null)
            {
                save.shape = ShapeBeforeV4;
            }
        }

        /// <summary>
        /// The crowd shapes a version-4 save could hold (both free then, D26 A). Part of the save format: a version-4 save
        /// keeps the one it wore only if it is one of these, so a hand-edited version-4 save can never get a shape sold
        /// since version 5 for free.
        /// </summary>
        public static readonly string[] ShapesBeforeV5 = { ShapeBeforeV4, "chick" };

        /// <summary>
        /// The default crowd shape since save version 6 (Bibopzi, the user's decision of 2026-11-25): what a new player wears,
        /// and what a save that still wore the old default (the Bolinha) wears after migrating. Part of the save format.
        /// </summary>
        public const string DefaultShape = "bibopzi";

        /// <summary>
        /// Versions 1 to 5 to 6 (2026-11-25, Bibopzi replaces the Bolinha as the default): a save that wore the Bolinha (the
        /// default it never had to pick) or no shape now wears Bibopzi and owns it; it keeps owning the Bolinha, so going
        /// back is free. A shape the player bought or kept (chick, bunny...) stays worn. Nothing else changes.
        /// </summary>
        public static void DefaultToBibopzi(SaveData save)
        {
            if (save == null)
            {
                return;
            }

            if (string.IsNullOrEmpty(save.shape) || save.shape == ShapeBeforeV4)
            {
                save.shape = DefaultShape;
            }

            string[] owned = save.ownedShapes ?? new string[0];
            if (Array.IndexOf(owned, DefaultShape) < 0)
            {
                var withDefault = new string[owned.Length + 1];
                withDefault[0] = DefaultShape;
                Array.Copy(owned, 0, withDefault, 1, owned.Length);
                save.ownedShapes = withDefault;
            }
        }

        /// <summary>A look the shop sold up to save version 6 and the coins it cost. Part of the save format.</summary>
        public readonly struct RetiredLook
        {
            public RetiredLook(string id, int price)
            {
                Id = id;
                Price = price;
            }

            public string Id { get; }
            public int Price { get; }
        }

        /// <summary>
        /// The one-color skins sold up to save version 6 (D26 A, retired by D39 = B on 2026-11-29), with their prices. Part of
        /// the save format: never change an entry.
        /// </summary>
        public static readonly RetiredLook[] SkinsBeforeV7 =
        {
            new RetiredLook("ember", 150), new RetiredLook("moss", 300), new RetiredLook("slate", 500), new RetiredLook("bone", 800),
            new RetiredLook("ink", 1200), new RetiredLook("mire", 1500), new RetiredLook("cinder", 2000), new RetiredLook("frost", 2500),
        };

        /// <summary>
        /// The animal shapes sold up to save version 6 (D31 A / D32 A, retired by D39 = B on 2026-11-29), with their prices (the
        /// Bolinha was free). Part of the save format: never change an entry.
        /// </summary>
        public static readonly RetiredLook[] ShapesBeforeV7 =
        {
            new RetiredLook(ShapeBeforeV4, 0), new RetiredLook("chick", 300), new RetiredLook("bunny", 1000),
            new RetiredLook("froggy", 1600), new RetiredLook("penguin", 2400),
        };

        /// <summary>
        /// Versions 1 to 6 to 7 (D39 = B, 2026-11-29: the shop sells only the Bibopzi's paints and accessories): every retired
        /// skin and shape the save owns is given back at its price (once each, whatever the list holds) and dropped; one that
        /// was worn is replaced by the free default (the world color, Bibopzi). Returns the coins given back. A Pintinho that a
        /// version-4 save kept for free (D31 A) is paid back too: the game was only in testing, and the rule stays simple.
        /// </summary>
        public static int RetireOldLooks(SaveData save)
        {
            if (save == null)
            {
                return 0;
            }

            long refund = 0;
            save.skins = Retire(save.skins, SkinsBeforeV7, ref refund);
            save.ownedShapes = Retire(save.ownedShapes, ShapesBeforeV7, ref refund);
            if (IsRetired(save.skin, SkinsBeforeV7))
            {
                save.skin = string.Empty; // the free default, set by the catalog when the save is normalized
            }

            if (IsRetired(save.shape, ShapesBeforeV7))
            {
                save.shape = DefaultShape;
            }

            int given = (int)Math.Min(refund, int.MaxValue);
            save.coins = (int)Math.Min((long)Math.Max(0, save.coins) + given, int.MaxValue);
            return given;
        }

        private static string[] Retire(string[] owned, RetiredLook[] retired, ref long refund)
        {
            if (owned == null)
            {
                return new string[0];
            }

            var kept = new System.Collections.Generic.List<string>(owned.Length);
            foreach (RetiredLook look in retired)
            {
                if (Array.IndexOf(owned, look.Id) >= 0)
                {
                    refund += look.Price;
                }
            }

            foreach (string id in owned)
            {
                if (!IsRetired(id, retired))
                {
                    kept.Add(id);
                }
            }

            return kept.ToArray();
        }

        private static bool IsRetired(string id, RetiredLook[] retired)
        {
            return !string.IsNullOrEmpty(id) && Array.Exists(retired, look => look.Id == id);
        }

        /// <summary>
        /// Versions 1 to 7 to 8 (growth plan F5, 2026-12-07): the in-app review request is counted in the save. No older save
        /// ever asked, so the count starts at zero (a hand-edited count is never trusted); everything else stays.
        /// </summary>
        public static void AddReviewCount(SaveData save)
        {
            if (save != null)
            {
                save.reviewAsks = 0;
                save.reviewLastDay = 0;
            }
        }

        /// <summary>
        /// Versions 1 to 7 to 8 (growth plan F9 = B, 2026-12-07): the interstitial limits are counted in the save. No older
        /// save ever showed one, and its levels count from zero (so a player who updates meets the first one 3 levels
        /// later, never on the first NEXT); a hand-edited count is never trusted.
        /// </summary>
        public static void AddInterstitialCount(SaveData save)
        {
            if (save != null)
            {
                save.interstitialLevels = 0;
                save.interstitialLastShown = 0;
            }
        }

        /// <summary>
        /// Versions 1 to 4 to 5 (RT-6t.20, D31 A): shapes are bought in the shop. An older save owns the free Bolinha and the
        /// shape it wore (a player who picked the Pintinho keeps it without paying); a worn shape that was not on offer then
        /// is not owned (the save falls back to the default when it is normalized).
        /// </summary>
        public static void AddOwnedShapes(SaveData save)
        {
            if (save == null)
            {
                return;
            }

            bool keepsWorn = !string.IsNullOrEmpty(save.shape) && save.shape != ShapeBeforeV4
                && Array.IndexOf(ShapesBeforeV5, save.shape) >= 0;
            save.ownedShapes = keepsWorn ? new[] { ShapeBeforeV4, save.shape } : new[] { ShapeBeforeV4 };
        }

        /// <summary>
        /// Versions 1 and 2 to 3: world 1 grew from 7 to 10 levels, the three new ones before the boss. Levels
        /// 1-6 keep their stars, the boss's stars move from slot 7 to slot 10, and a player who was at the
        /// boss now meets the first new level. Loops, coins and everything else stay.
        /// </summary>
        public static void World1To10Levels(SaveData save)
        {
            if (save?.worlds == null)
            {
                return;
            }

            foreach (WorldSave world in save.worlds)
            {
                if (world == null || world.id != V1WorldId || world.stars == null || world.stars.Length != World1LevelsBeforeV3)
                {
                    continue;
                }

                var stars = new int[World1LevelsFromV3];
                Array.Copy(world.stars, stars, World1LevelsBeforeV3 - 1);
                stars[World1LevelsFromV3 - 1] = world.stars[World1LevelsBeforeV3 - 1];
                world.stars = stars;
            }
        }

        public static SaveData FromV1(SaveDataV1 old)
        {
            var save = new SaveData
            {
                coins = old.coins,
                world = V1WorldId,
                worlds = new[]
                {
                    new WorldSave
                    {
                        id = V1WorldId,
                        nextLevel = old.nextLevel,
                        loop = old.loop,
                        stars = old.stars == null ? new int[0] : (int[])old.stars.Clone()
                    }
                },
                upgrades = old.startingArmyStep > 0
                    ? new[] { new UpgradeSave { id = V1StartingArmyId, level = old.startingArmyStep } }
                    : new UpgradeSave[0],
                // A slice player who had the Brute keeps it equipped: it was always on in the slice.
                units = old.bruteUnlocked ? new[] { V1BruteId } : new string[0],
                loadout = old.bruteUnlocked ? new[] { V1BruteId } : new string[0],
                levelsWon = old.levelsWon,
                levelsLost = old.levelsLost
            };
            return save;
        }
    }

    /// <summary>Where the save lives and how it is read back (tolerant: a damaged save starts fresh, never crashes).</summary>
    public static class SaveStore
    {
        public const string Key = "Claybreak.Save";
        /// <summary>The untouched JSON of a migrated save, kept once, so a bad migration can be undone by hand.</summary>
        public const string BackupKeyPrefix = "Claybreak.Save.backup.v";
        /// <summary>
        /// The untouched JSON of a save that could not be read (damaged, or from a newer version after a downgrade), kept
        /// once before the fresh save overwrites it (RT-6t.20 save review), so the progress can be recovered by hand.
        /// </summary>
        public const string UnreadableBackupKey = "Claybreak.Save.backup.unreadable";
        /// <summary>A save larger than this is not the game's (the biggest real one is a few KB).</summary>
        public const int MaximumJsonLength = 64 * 1024;
        /// <summary>No list in a real save comes close; longer ones are cut, never trusted.</summary>
        public const int MaximumListLength = 256;

        [Serializable]
        private sealed class VersionProbe
        {
            public int version;
        }

        public static string Serialize(SaveData data)
        {
            return JsonUtility.ToJson(data);
        }

        /// <summary>
        /// Parses a save of any known version; false (and a fresh save) when it is empty, damaged, too large
        /// or from a newer version. <paramref name="fromVersion"/> is the version found (0 when unreadable),
        /// so the caller knows a migration happened. Values are only made safe here (no nulls, no negative
        /// numbers, no oversized lists); the catalog rules are applied by <see cref="Progression"/>.
        /// </summary>
        public static bool TryDeserialize(string json, out SaveData data, out int fromVersion)
        {
            data = new SaveData();
            fromVersion = 0;
            if (string.IsNullOrEmpty(json) || json.Length > MaximumJsonLength)
            {
                return false;
            }

            try
            {
                VersionProbe probe = JsonUtility.FromJson<VersionProbe>(json);
                if (probe == null)
                {
                    return false;
                }

                SaveData parsed;
                switch (probe.version)
                {
                    case 1:
                        SaveDataV1 old = JsonUtility.FromJson<SaveDataV1>(json);
                        parsed = old == null ? null : SaveMigration.FromV1(old);
                        SaveMigration.World1To10Levels(parsed);
                        SaveMigration.AddShape(parsed);
                        SaveMigration.AddOwnedShapes(parsed);
                        break;
                    case 2:
                        parsed = JsonUtility.FromJson<SaveData>(json);
                        SaveMigration.World1To10Levels(parsed);
                        SaveMigration.AddShape(parsed);
                        SaveMigration.AddOwnedShapes(parsed);
                        break;
                    case 3:
                        parsed = JsonUtility.FromJson<SaveData>(json);
                        SaveMigration.AddShape(parsed);
                        SaveMigration.AddOwnedShapes(parsed);
                        break;
                    case 4:
                        // Version 4 had no ownedShapes: whatever a hand edit put there is replaced, never trusted.
                        parsed = JsonUtility.FromJson<SaveData>(json);
                        SaveMigration.AddOwnedShapes(parsed);
                        break;
                    case 5:
                    case 6:
                    case 7:
                    case SaveData.CurrentVersion:
                        parsed = JsonUtility.FromJson<SaveData>(json);
                        break;
                    default:
                        return false;
                }

                if (parsed == null)
                {
                    return false;
                }

                // Every version before 6 wore the Bolinha as its default: it now wears Bibopzi (2026-11-25).
                if (probe.version < 6)
                {
                    SaveMigration.DefaultToBibopzi(parsed);
                }

                // Every version before 7 could own the retired skins and shapes: their coins come back (D39 = B, 2026-11-29).
                if (probe.version < 7)
                {
                    SaveMigration.RetireOldLooks(parsed);
                }

                // Every version before 8 never asked for a review (growth plan F5): whatever a hand edit put there is replaced.
                if (probe.version < 8)
                {
                    SaveMigration.AddReviewCount(parsed);
                    SaveMigration.AddInterstitialCount(parsed);
                }

                fromVersion = probe.version;
                parsed.version = SaveData.CurrentVersion;
                MakeSafe(parsed);
                data = parsed;
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }

        public static bool TryDeserialize(string json, out SaveData data)
        {
            return TryDeserialize(json, out data, out _);
        }

        public static SaveData Load()
        {
            string json = PlayerPrefs.GetString(Key, string.Empty);
            if (!TryDeserialize(json, out SaveData data, out int fromVersion))
            {
                if (!string.IsNullOrEmpty(json))
                {
                    if (!PlayerPrefs.HasKey(UnreadableBackupKey))
                    {
                        PlayerPrefs.SetString(UnreadableBackupKey, json);
                    }

                    Debug.LogWarning($"[Claybreak] The save could not be read; starting fresh (original kept in {UnreadableBackupKey}).");
                }

                return data;
            }

            if (fromVersion != SaveData.CurrentVersion)
            {
                string backupKey = BackupKeyPrefix + fromVersion;
                if (!PlayerPrefs.HasKey(backupKey))
                {
                    PlayerPrefs.SetString(backupKey, json);
                }

                Debug.Log($"[Claybreak] Save migrated from version {fromVersion} to {SaveData.CurrentVersion} (original kept in {backupKey}).");
            }

            return data;
        }

        public static void Save(SaveData data)
        {
            PlayerPrefs.SetString(Key, Serialize(data));
            PlayerPrefs.Save();
        }

        private static void MakeSafe(SaveData save)
        {
            save.coins = Mathf.Max(0, save.coins);
            save.levelsWon = Mathf.Max(0, save.levelsWon);
            save.rescued = Mathf.Max(0, save.rescued);
            save.levelsLost = Mathf.Max(0, save.levelsLost);
            save.firstDay = Mathf.Max(0, save.firstDay);
            save.dailyLastDay = Mathf.Max(0, save.dailyLastDay);
            save.dailyClaims = Mathf.Max(0, save.dailyClaims);
            save.reviewAsks = Mathf.Max(0, save.reviewAsks);
            save.reviewLastDay = Mathf.Max(0, save.reviewLastDay);
            save.interstitialLevels = Mathf.Max(0, save.interstitialLevels);
            save.interstitialLastShown = Math.Max(0L, save.interstitialLastShown);
            save.world ??= string.Empty;
            save.skin ??= string.Empty;
            save.shape ??= string.Empty;
            save.worlds = Cut(save.worlds ?? new WorldSave[0]);
            for (int i = 0; i < save.worlds.Length; i++)
            {
                WorldSave world = save.worlds[i] ?? new WorldSave();
                world.id ??= string.Empty;
                world.nextLevel = Mathf.Max(0, world.nextLevel);
                world.loop = Mathf.Max(0, world.loop);
                world.stars = Cut(world.stars ?? new int[0]);
                save.worlds[i] = world;
            }

            save.upgrades = Cut(save.upgrades ?? new UpgradeSave[0]);
            save.units = Cut(save.units ?? new string[0]);
            save.loadout = Cut(save.loadout ?? new string[0]);
            save.skins = Cut(save.skins ?? new string[0]);
            save.ownedShapes = Cut(save.ownedShapes ?? new string[0]);
        }

        private static T[] Cut<T>(T[] items)
        {
            if (items.Length <= MaximumListLength)
            {
                return items;
            }

            var cut = new T[MaximumListLength];
            Array.Copy(items, cut, MaximumListLength);
            return cut;
        }
    }
}
