using Shouldly;

namespace PaxBdd.Sample;

public abstract class BowlingSpecification : Specification
{
    private readonly Game game = new();

    private void RollMany(int times, int pins)
    {
        for (var i = 0; i < times; i++)
        {
            game.Roll(pins);
        }
    }

    private void RollSpare() => RollMany(2, 5);

    private void RollStrike() => game.Roll(10);

    public class GutterGame : BowlingSpecification
    {
        [When]
        public void TwentyZerosAreRolled() => RollMany(20, 0);

        [Then]
        public void TheScoreShouldBeZero() => game.Score().ShouldBe(0);
    }

    public class AllOnes : BowlingSpecification
    {
        [When]
        public void TwentyOnesAreRolled() => RollMany(20, 1);

        [Then]
        public void TheScoreShouldBeTwenty() => game.Score().ShouldBe(20);
    }

    public class OneSpare : BowlingSpecification
    {
        [When]
        public void ASpareIsFollowedByAThree()
        {
            RollSpare();
            game.Roll(3);
            RollMany(17, 0);
        }

        [Then]
        public void TheScoreShouldBeSixteen() => game.Score().ShouldBe(16);
    }

    public class OneStrike : BowlingSpecification
    {
        [When]
        public void AStrikeIsFollowedByAThreeAndAFour()
        {
            RollStrike();
            game.Roll(3);
            game.Roll(4);
            RollMany(16, 0);
        }

        [Then]
        public void TheScoreShouldBeTwentyFour() => game.Score().ShouldBe(24);
    }

    public class PerfectGame : BowlingSpecification
    {
        [When]
        public void TwelveStrikesAreRolled() => RollMany(12, 10);

        [Then]
        public void TheScoreShouldBeThreeHundred() => game.Score().ShouldBe(300);
    }
}
