using UnityEngine;
namespace NexusAdventure.Runtime
{
    [CreateAssetMenu(menuName="Nexus Adventure/Level Config")]
    public sealed class LevelConfig:ScriptableObject
    {
        [Min(1)]public float moveSpeed=5.5f;
        [Min(1)]public float jumpSpeed=7.5f;
        [Min(1)]public float gravity=20f;
        [Min(0.2f)]public float interactDistance=1.4f;
        [Min(0.1f)]public float hazardSpeed=2f;
        private static bool Positive(float value)=>value>0&&!float.IsInfinity(value);
        public bool Valid=>Positive(moveSpeed)&&Positive(jumpSpeed)&&Positive(gravity)&&Positive(interactDistance)&&Positive(hazardSpeed);
    }
}
