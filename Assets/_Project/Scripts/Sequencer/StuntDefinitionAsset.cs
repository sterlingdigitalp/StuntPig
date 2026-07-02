using UnityEngine;

namespace StuntPig.Core.Sequencer
{
    [CreateAssetMenu(fileName = "StuntDefinition", menuName = "StuntPig/Stunt Definition")]
    public sealed class StuntDefinitionAsset : ScriptableObject
    {
        [SerializeField] private StuntDefinition definition = new();

        public StuntDefinition Definition => definition;

        public void SetDefinition(StuntDefinition value)
        {
            definition = value;
        }
    }
}