namespace PaxBdd.Sample;

public class Game
{
    private const int numberOfFrames = 10;
    private const int numberOfPins = 10;

    private readonly List<int> rolls = [];

    public void Roll(int pins) => rolls.Add(pins);

    public int Score()
    {
        var score = 0;
        var firstInFrame = 0;
        for (var frame = 0; frame < numberOfFrames; frame++)
        {
            if (IsStrike(firstInFrame))
            {
                score += numberOfPins + StrikeBonus(firstInFrame);
                firstInFrame++;
            }
            else if (IsSpare(firstInFrame))
            {
                score += numberOfPins + SpareBonus(firstInFrame);
                firstInFrame += 2;
            }
            else
            {
                score += PinsInFrame(firstInFrame);
                firstInFrame += 2;
            }
        }

        return score;
    }

    private bool IsStrike(int firstInFrame) => rolls[firstInFrame] == numberOfPins;

    private int StrikeBonus(int firstInFrame) => rolls[firstInFrame + 1] + rolls[firstInFrame + 2];

    private bool IsSpare(int firstInFrame) => PinsInFrame(firstInFrame) == numberOfPins;

    private int SpareBonus(int firstInFrame) => rolls[firstInFrame + 2];

    private int PinsInFrame(int firstInFrame) => rolls[firstInFrame] + rolls[firstInFrame + 1];
}
