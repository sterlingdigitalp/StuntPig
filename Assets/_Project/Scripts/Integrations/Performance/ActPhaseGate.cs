using System.Collections.Generic;

namespace StuntPig.Integrations.Performance
{
    public static class ActPhaseGate
    {
        public static bool IsPlaceholderAct(int actIndex)
        {
            return actIndex is 2 or 3 or 4 or 7 or 8;
        }
        public static readonly Dictionary<int, HashSet<string>> ActMotionFamilies = new()
        {
            [0] = new() { "Hold", "Aim" },
            [1] = new() { "Lean", "Hold" },
            [2] = new() { "Lean" },
            [3] = new() { "Pump" },
            [4] = new() { "Crouch", "Hold" },
            [5] = new() { "Pop" },
            [6] = new() { "Flip", "Level" },
            [7] = new() { "Counter", "Level" },
            [8] = new() { "Level", "Aim" },
            [9] = new() { "Absorb", "Hold" },
            [10] = new() { "Celebrate", "Hold" },
        };

        public static string GetMotionFamily(int actIndex)
        {
            if (!ActMotionFamilies.TryGetValue(actIndex, out var families))
            {
                return "None";
            }

            foreach (var f in families)
            {
                if (f != "Hold")
                {
                    return f;
                }
            }

            return "Hold";
        }
    }
}
