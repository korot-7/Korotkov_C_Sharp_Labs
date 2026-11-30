using ConsoleLab1.Contracts;
using ConsoleLab1.Core;
using Xunit;

namespace ConsoleLab1.Tests;

public sealed class TeacherRuleTests
{
    [Fact]
    public void RandomRuleUsesExactlyTheScriptedCoinSequence()
    {
        var random = new ScriptedRandom(coins: [true, false, false, true]);
        var rule = TeacherRule.Random(Subject.Physics);
        var actual = Enumerable.Range(0, 4).Select(_ => rule.Asks(TestData.All(false), random)).ToArray();
        Assert.Equal(new[] { true, false, false, true }, actual);
        Assert.Equal(4, random.Calls);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void EchoUsesYesterdayOfAOnly(bool value)
    {
        var yesterday = TestData.All(!value);
        yesterday[(int)Subject.Programming] = value;
        var random = new ScriptedRandom();
        Assert.Equal(value, TeacherRule.Echo(Subject.English, Subject.Programming).Asks(yesterday, random));
        Assert.Equal(0, random.Calls);
    }

    [Theory]
    [InlineData(false, false, false)]
    [InlineData(false, true, true)]
    [InlineData(true, false, true)]
    [InlineData(true, true, false)]
    public void XorHasTheRequiredTruthTable(bool a, bool b, bool expected)
    {
        var yesterday = TestData.All(true);
        yesterday[0] = a;
        yesterday[1] = b;
        var random = new ScriptedRandom();
        var rule = TeacherRule.Xor(Subject.English, Subject.Calculus, Subject.LinearAlgebra);
        Assert.Equal(expected, rule.Asks(yesterday, random));
        Assert.Equal(0, random.Calls);
    }

    [Fact]
    public void XorRejectsEqualSubjects() => Assert.Throws<ArgumentException>(() =>
        TeacherRule.Xor(Subject.Calculus, Subject.Physics, Subject.Physics));

    [Fact]
    public void GeneratorCreatesAllKindsAndDistinctInputsIncludingOwnSubject()
    {

        var random = new ScriptedRandom(numbers: [0, 0, 0, 1, 1, 0, 2, 2, 2, 0, 5, 4, 1, 4, 0, 2, 5, 4]);
        var rules = RuleGenerator.Generate(random);
        Assert.Equal(6, rules.Count);
        Assert.Equal(18, random.Calls);
        for (var i = 0; i < 6; i++) Assert.Equal((Subject)i, rules[i].Subject);
        Assert.Equal(RuleKind.Random, rules[0].Kind);
        Assert.Null(rules[0].A);
        Assert.Null(rules[0].B);
        Assert.Equal(TeacherRule.Echo(Subject.LinearAlgebra, Subject.LinearAlgebra), rules[1]);
        Assert.Equal(TeacherRule.Xor(Subject.DiscreteMath, Subject.DiscreteMath, Subject.Programming), rules[2]);
        Assert.Equal(TeacherRule.Xor(Subject.English, Subject.English, Subject.Physics), rules[5]);
        Assert.All(rules.Where(r => r.Kind == RuleKind.Xor), r => Assert.NotEqual(r.A, r.B));
    }
}
