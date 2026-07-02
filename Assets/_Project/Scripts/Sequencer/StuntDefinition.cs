using System;
using System.Collections.Generic;

namespace StuntPig.Core.Sequencer
{
    [Serializable]
    public sealed class StuntDefinition
    {
        public string StuntId = string.Empty;
        public string DisplayName = string.Empty;
        public string Discipline = string.Empty;
        public float TotalTimeoutSeconds = 90f;
        public List<StuntActDefinition> Acts = new();

        public StuntActDefinition GetAct(int actIndex)
        {
            if (Acts == null || actIndex < 0 || actIndex >= Acts.Count)
            {
                return null;
            }

            return Acts[actIndex];
        }

        public int ActCount => Acts?.Count ?? 0;
    }
}