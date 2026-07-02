using System.Collections.Generic;

namespace StuntPig.Audio
{
    public sealed class AudioCueLog
    {
        private readonly Queue<string> entries = new();
        private readonly int capacity;

        public AudioCueLog(int capacity = 24)
        {
            this.capacity = capacity;
        }

        public string LastCue { get; private set; }

        public IReadOnlyCollection<string> Entries => entries;

        public void Add(string cue)
        {
            LastCue = cue;
            entries.Enqueue(cue);
            while (entries.Count > capacity)
            {
                entries.Dequeue();
            }
        }
    }
}