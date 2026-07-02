namespace StuntPig.Integrations.Performance
{
    public sealed class ActDefinition
    {
        public int Index { get; }
        public string Name { get; }
        public string ShortName { get; }
        public float DurationSeconds { get; }
        public string MotionFamily { get; }
        public string ShotId { get; }

        public ActDefinition(int index, string name, string shortName, float durationSeconds, string motionFamily, string shotId)
        {
            Index = index;
            Name = name;
            ShortName = shortName;
            DurationSeconds = durationSeconds;
            MotionFamily = motionFamily;
            ShotId = shotId;
        }
    }
}
