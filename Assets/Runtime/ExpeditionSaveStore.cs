using System;
using NexusAdventure.Core;
using UnityEngine;

namespace NexusAdventure.Runtime
{
    [Serializable]
    public sealed class ExpeditionSaveData
    {
        public int schemaVersion = 1;
        public int[] collectedCrystalIds = Array.Empty<int>();
        public int checkpoint;
        public int falls;
        public float elapsedSeconds;
        public bool complete;
    }

    public static class ExpeditionSaveStore
    {
        const string Key = "nexus-adventure.progress.v1";

        public static bool TryLoad(ExpeditionState state, out float elapsedSeconds)
        {
            elapsedSeconds = 0;
            if (!PlayerPrefs.HasKey(Key)) return false;

            var json = PlayerPrefs.GetString(Key);
            ExpeditionSaveData data;
            try
            {
                data = JsonUtility.FromJson<ExpeditionSaveData>(json);
            }
            catch (ArgumentException exception)
            {
                Debug.LogWarning("Saved expedition could not be parsed: " + exception.Message);
                Delete();
                return false;
            }

            if (data == null ||
                data.schemaVersion != 1 ||
                data.collectedCrystalIds == null ||
                data.falls < 0 ||
                float.IsNaN(data.elapsedSeconds) ||
                float.IsInfinity(data.elapsedSeconds) ||
                data.elapsedSeconds < 0 ||
                !state.Restore(data.collectedCrystalIds, data.checkpoint, data.falls, data.complete))
            {
                Debug.LogWarning("Saved expedition is invalid for this level; starting a new run.");
                Delete();
                return false;
            }

            elapsedSeconds = data.elapsedSeconds;
            return true;
        }

        public static void Save(ExpeditionState state, float elapsedSeconds)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));
            if (float.IsNaN(elapsedSeconds) || float.IsInfinity(elapsedSeconds) || elapsedSeconds < 0)
                throw new ArgumentOutOfRangeException(nameof(elapsedSeconds));

            var data = new ExpeditionSaveData
            {
                collectedCrystalIds = state.GetCollectedIds(),
                checkpoint = state.Checkpoint,
                falls = state.Falls,
                elapsedSeconds = elapsedSeconds,
                complete = state.Complete
            };
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }

        public static void Delete()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }

    }
}
