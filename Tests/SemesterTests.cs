using ConsoleLab1.Contracts;
using ConsoleLab1.Core;
using Xunit;

namespace ConsoleLab1.Tests;

public sealed class SemesterTests
{
    [Theory]
    [InlineData(true, false, false, 1)]
    [InlineData(true, true, false, 1)]
    [InlineData(false, false, false, 2)]
    [InlineData(false, true, true, 0)]
    public void AllFourAttendanceQuestionCombinations(
        bool attended, bool asked, bool expelled, int pleasure)
    {
        var decisions = TestData.All(true);
        decisions[0] = attended;
        var random = new ScriptedRandom(coins: [asked, false, false, false, false, false]);
        var semester = new Semester(TestData.RandomRules(), new ScriptedStrategy((_, _) => decisions), random);
        var outcome = semester.PlayDay();
        Assert.Equal(expelled, semester.Expelled);
        Assert.Equal(pleasure, semester.TotalPleasure);
        Assert.Equal(attended, outcome.Attended[0]);
        Assert.Equal(asked, outcome.Asked[0]);
        Assert.Equal(!attended && asked, outcome.CaughtSkipping(Subject.Calculus));
        Assert.Equal(1, semester.DaysPlayed);
    }

    [Fact]
    public void YesterdayStartsFalseAndAllTeachersUseTheSamePreviousDay()
    {
        var rules = TestData.SilentRules();
        rules[0] = TeacherRule.Random(Subject.Calculus);
        rules[1] = TeacherRule.Echo(Subject.LinearAlgebra, Subject.Calculus);
        rules[2] = TeacherRule.Xor(Subject.DiscreteMath, Subject.Calculus, Subject.LinearAlgebra);
        var semester = new Semester(rules, new AttendAllStrategy(), new ScriptedRandom(coins: [true, false, false]));
        Assert.Equal(new[] { true, false, false, false, false, false }, semester.PlayDay().Asked);
        Assert.Equal(new[] { false, true, true, false, false, false }, semester.PlayDay().Asked);
        Assert.Equal(new[] { false, false, true, false, false, false }, semester.PlayDay().Asked);
        Assert.True(semester.History.WasAsked(2, Subject.LinearAlgebra));
    }

    [Fact]
    public void ExpulsionErasesAccumulatedPleasureAndPreventsAnyFurtherWork()
    {
        var strategy = new ScriptedStrategy((day, _) => TestData.All(day == 1));
        var random = new ScriptedRandom(coins: [false, false, false, false, false, false,
                                              true, false, false, false, false, false]);
        var semester = new Semester(TestData.RandomRules(), strategy, random);
        semester.PlayDay();
        Assert.Equal(1, semester.TotalPleasure);
        var result = semester.PlayToEnd();
        Assert.True(result.Expelled);
        Assert.True(semester.IsFinished);
        Assert.Equal(2, result.DaysPlayed);
        Assert.Equal(0, result.TotalPleasure);
        Assert.Equal(0, result.AveragePerDay);
        Assert.Throws<InvalidOperationException>(() => semester.PlayDay());
        Assert.Equal(result, semester.PlayToEnd());
        Assert.Equal(2, strategy.Calls);
        Assert.Equal(12, random.Calls);
        Assert.Null(semester.History.WasAsked(3, Subject.Calculus));
    }

    [Fact]
    public void HundredDaysOfAttendanceGiveHundredPiesAndStop()
    {
        var random = new ScriptedRandom();
        var semester = new Semester(TestData.SilentRules(), new AttendAllStrategy(), random);
        var result = semester.PlayToEnd();
        Assert.Equal(100, result.DaysPlayed);
        Assert.Equal(100, result.TotalPleasure);
        Assert.Equal(1, result.AveragePerDay);
        Assert.False(result.Expelled);
        Assert.True(semester.IsFinished);
        Assert.Throws<InvalidOperationException>(() => semester.PlayDay());
        Assert.Equal(0, random.Calls);
    }

    [Fact]
    public void EverySafeSkipAndThePieAreCounted()
    {
        var strategy = new ScriptedStrategy((_, _) => TestData.All(false));
        var semester = new Semester(TestData.SilentRules(), strategy, new ScriptedRandom(), length: 2);
        Assert.Equal(7, semester.PlayDay().TotalPleasure);
        Assert.Equal(14, semester.PlayDay().TotalPleasure);
        Assert.Equal(7, semester.Result.AveragePerDay);
    }

    [Fact]
    public void UnlimitedModeProcessesDay101()
    {
        var semester = new Semester(TestData.SilentRules(), new AttendAllStrategy(), new ScriptedRandom(), length: null);
        for (var i = 0; i < 101; i++) semester.PlayDay();
        Assert.Equal(101, semester.DaysPlayed);
        Assert.False(semester.IsFinished);
    }

    [Fact]
    public void StrategyRunsOnceBeforeTeachersAndReceivesOnlyPastObservations()
    {
        var random = new ScriptedRandom(coins: [false, false, false, false, false, false,
                                              false, false, false, false, false, false]);
        var strategy = new ScriptedStrategy((day, history) =>
        {
            Assert.Equal((day - 1) * 6, random.Calls);
            Assert.Null(history.WasAsked(day, Subject.Calculus));
            if (day == 2) Assert.False(history.WasAsked(1, Subject.Calculus));
            return TestData.All(true);
        });
        var semester = new Semester(TestData.RandomRules(), strategy, random, length: 2);
        semester.PlayToEnd();
        Assert.Equal(2, strategy.Calls);
    }

    [Fact]
    public void InvalidStrategyDecisionDoesNotAdvanceTheDayOrUseRandom()
    {
        var random = new ScriptedRandom();
        var semester = new Semester(TestData.RandomRules(), new ScriptedStrategy((_, _) => new bool[5]), random);
        Assert.Throws<InvalidOperationException>(() => semester.PlayDay());
        Assert.Equal(0, semester.DaysPlayed);
        Assert.Equal(0, semester.TotalPleasure);
        Assert.Equal(0, random.Calls);
    }

    [Fact]
    public void ExternalChangesCannotRewriteRulesHistoryOrYesterday()
    {
        var rules = TestData.SilentRules();
        var decisions = TestData.All(true);
        var semester = new Semester(rules, new ScriptedStrategy((_, _) => decisions), new ScriptedRandom());
        rules[0] = TeacherRule.Random(Subject.Calculus);
        var first = semester.PlayDay();
        ((bool[])first.Asked)[0] = true;
        decisions[0] = false;
        Assert.True(semester.History.Attended(1, Subject.Calculus));
        Assert.False(semester.PlayDay().Asked[0]);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void RejectsNonPositiveSemesterLength(int length) => Assert.Throws<ArgumentOutOfRangeException>(() =>
        new Semester(TestData.SilentRules(), new AttendAllStrategy(), new ScriptedRandom(), length));

    [Fact]
    public void RejectsMissingOrMisorderedRules()
    {
        Assert.Throws<ArgumentException>(() => new Semester([], new AttendAllStrategy(), new ScriptedRandom()));
        var rules = TestData.SilentRules();
        (rules[0], rules[1]) = (rules[1], rules[0]);
        Assert.Throws<ArgumentException>(() => new Semester(rules, new AttendAllStrategy(), new ScriptedRandom()));
    }
}
