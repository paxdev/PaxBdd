using PaxBdd;
using Shouldly;

namespace PaxBdd.Sample;

public class RunningASpecification : Specification
{
    private int number;

    [Given]
    public void AStartingNumber() => number = 1;

    [When]
    public void TheNumberIsIncremented() => number++;

    [Then]
    public void TheResultIsTwo() => number.ShouldBe(2);
}
