using ConsoleLab1.Contracts;
using ConsoleLab1.Core;
using ConsoleLab1.Strategies;
using Xunit;

namespace ConsoleLab1.Tests;

public sealed class BayesStrategyTests
{
    [Fact]
    public void EmptyHistoryHasOneSixthRiskAndAttendsEverything()
    {
        var strategy = new BayesSkipStrategy();
        var history = new StudentHistory();
        Assert.All(strategy.PredictQuestions(1, history), p => Assert.Equal(1.0 / 6, p, 12));
        Assert.Equal(TestData.All(true), strategy.DecideDay(1, history));
    }

    [Fact]
    public void OneSilentDayUpdatesRiskToOneTenth()
    {
        var history = TestData.History(1, _ => TestData.All(false));
        Assert.All(new BayesSkipStrategy().PredictQuestions(2, history), p => Assert.Equal(0.1, p, 12));
    }

    [Fact]
    public void TenSilentDaysHaveExpectedPosteriorAndLeadToSkipping()
    {
        var strategy = new BayesSkipStrategy();
        var history = TestData.History(10, _ => TestData.All(false));
        Assert.All(strategy.PredictQuestions(11, history), p => Assert.Equal(1.0 / 4098, p, 12));
        Assert.Equal(TestData.All(false), strategy.DecideDay(11, history));
    }

    [Theory]
    [InlineData(7, true)]
    [InlineData(8, false)]
    public void SilenceChangesTheDecisionWhenRiskCrossesTheThreshold(int day, bool attend)
    {
        var history = TestData.History(day - 1, _ => TestData.All(false));
        Assert.Equal(TestData.All(attend), new BayesSkipStrategy().DecideDay(day, history));
    }

    [Fact]
    public void QuestionsOnFirstDayEliminateEveryDeterministicRule()
    {
        var strategy = new BayesSkipStrategy();
        var history = TestData.History(10, _ => TestData.All(true));
        Assert.All(strategy.PredictQuestions(11, history), p => Assert.Equal(0.5, p, 12));
        Assert.Equal(TestData.All(true), strategy.DecideDay(11, history));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void EachSubjectHasItsOwnDecision(int riskySubject)
    {
        var history = TestData.History(10, _ =>
        {
            var asked = TestData.All(false);
            asked[riskySubject] = true;
            return asked;
        });
        var expected = TestData.All(false);
        expected[riskySubject] = true;
        Assert.Equal(expected, new BayesSkipStrategy().DecideDay(11, history));
    }

    [Fact]
    public void MixedHistoryGivesRepeatableDecisionsForAllSixSubjects()
    {
        var history = TestData.History(10, _ => [true, false, true, false, true, false]);
        var strategy = new BayesSkipStrategy();
        bool[] expected = [true, false, true, false, true, false];
        Assert.Equal(expected, strategy.DecideDay(11, history));
        Assert.Equal(expected, strategy.DecideDay(11, history));
    }

    [Theory]
    [InlineData(false, 63)]
    [InlineData(false, 64)]
    [InlineData(true, 62)]
    [InlineData(true, 64)]
    public void LearnsEchoOrXorFromChangingInputs(bool xor, int lastDay)
    {
        var history = new StudentHistory();
        var yesterday = TestData.All(false);
        for (var day = 1; day <= lastDay; day++)
        {

            var today = new bool[6];
            for (var s = 0; s < 5; s++) today[s] = ((day >> s) & 1) == 1;
            today[5] = xor ? yesterday[0] ^ yesterday[1] : yesterday[0];
            history.Record(day, TestData.All(true), today);
            yesterday = today;
        }
        var strategy = new BayesSkipStrategy();
        var predicted = strategy.PredictQuestions(lastDay + 1, history)[(int)Subject.English];
        var expected = xor ? yesterday[0] ^ yesterday[1] : yesterday[0];
        Assert.Equal(expected ? 1.0 : 0.0, predicted, 10);
        Assert.Equal(expected, strategy.DecideDay(lastDay + 1, history)[(int)Subject.English]);
    }

    [Fact]
    public void SurvivedSkipsAreInferredWithoutChangingHistory()
    {
        var skipped = new StudentHistory();
        for (var day = 1; day <= 10; day++) skipped.Record(day, TestData.All(false), TestData.All(false));
        var attended = TestData.History(10, _ => TestData.All(false));
        var strategy = new BayesSkipStrategy();
        Assert.Equal(strategy.PredictQuestions(11, attended), strategy.PredictQuestions(11, skipped));
        Assert.Null(skipped.WasAsked(10, Subject.Calculus));
        Assert.Equal(TestData.All(false), strategy.DecideDay(11, skipped));
    }

    [Fact]
    public void ReusingStrategyDoesNotLeakPreviousSemester()
    {
        var strategy = new BayesSkipStrategy();
        strategy.DecideDay(11, TestData.History(10, _ => TestData.All(false)));
        Assert.Equal(TestData.All(true), strategy.DecideDay(1, new StudentHistory()));
    }

    [Fact]
    public void DecisionDoesNotReadTodaysOrFutureOutcomes()
    {
        var history = new PastOnlyHistory();
        new BayesSkipStrategy().DecideDay(3, history);
        Assert.Equal(2, history.LatestDayRead);
    }

    [Fact]
    public void BayesEarnsMoreThanPiesInAnEntireSilentSemester()
    {
        var semester = new Semester(TestData.SilentRules(), new BayesSkipStrategy(), new ScriptedRandom());
        var result = semester.PlayToEnd();
        Assert.False(result.Expelled);
        Assert.Equal(100, result.DaysPlayed);
        Assert.InRange(result.TotalPleasure, 101, 700);
    }

    [Fact]
    public void BayesKeepsAttendingTeachersWhoAskEveryDay()
    {
        var random = new ScriptedRandom(coins: Enumerable.Repeat(true, 600).ToArray());
        var semester = new Semester(TestData.RandomRules(), new BayesSkipStrategy(), random);
        var result = semester.PlayToEnd();
        Assert.False(result.Expelled);
        Assert.Equal(100, result.TotalPleasure);
        Assert.Equal(600, random.Calls);
    }

    private sealed class PastOnlyHistory : IReadOnlyStudentHistory
    {
        public int LatestDayRead { get; private set; }
        public bool Attended(int day, Subject subject)
        {
            Assert.InRange(day, 1, 2);
            LatestDayRead = Math.Max(LatestDayRead, day);
            return true;
        }
        public bool? WasAsked(int day, Subject subject)
        {
            Assert.InRange(day, 1, 2);
            return false;
        }
    }
}
