using ConsoleLab1.Contracts;
using ConsoleLab1.Core;
using Xunit;

namespace ConsoleLab1.Tests;

public sealed class StudentHistoryTests
{
    [Fact]
    public void HistoryHidesSkippedOutcomesAndKeepsAttendedOutcomes()
    {
        var history = new StudentHistory();
        history.Record(1, [true, true, false, false, true, true], [true, false, true, false, false, false]);
        Assert.True(history.WasAsked(1, Subject.Calculus));
        Assert.False(history.WasAsked(1, Subject.LinearAlgebra));
        Assert.Null(history.WasAsked(1, Subject.DiscreteMath));
        Assert.Null(history.WasAsked(1, Subject.Programming));
        Assert.False(history.Attended(1, Subject.DiscreteMath));
        Assert.False(history.Attended(2, Subject.Calculus));
        Assert.Null(history.WasAsked(2, Subject.Calculus));
        Assert.Equal(1, history.DaysRecorded);
    }

    [Fact]
    public void HistoryCopiesInputsAndRejectsDuplicateDay()
    {
        var history = new StudentHistory();
        var attended = TestData.All(true);
        var asked = TestData.All(false);
        history.Record(1, attended, asked);
        attended[0] = false;
        asked[0] = true;
        Assert.True(history.Attended(1, Subject.Calculus));
        Assert.False(history.WasAsked(1, Subject.Calculus));
        Assert.Throws<ArgumentException>(() => history.Record(1, attended, asked));
    }

    [Fact]
    public void AverageIsZeroBeforeAnyDays() => Assert.Equal(0, new SemesterResult(0, 0, false).AveragePerDay);

    [Fact]
    public void AverageUsesFloatingPointDivision() => Assert.Equal(1.5, new SemesterResult(2, 3, false).AveragePerDay);
}
