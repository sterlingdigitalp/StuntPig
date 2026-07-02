using StuntPig.Core.Stunt;

namespace StuntPig.Core.Scoring
{
    public interface IScoreProvider
    {
        int Calculate(StuntOutcome outcome, float accuracy = 0f);
    }
}