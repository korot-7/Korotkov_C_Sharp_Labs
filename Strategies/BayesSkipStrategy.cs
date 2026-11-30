using ConsoleLab1.Contracts;

namespace ConsoleLab1.Strategies;

public sealed class BayesSkipStrategy : ISkipStrategy
{
    private const int SubjectCount = 6;
    private const int SemesterLength = 100;

    private static readonly (int A, int? B, double Prior)[] Hypotheses = BuildHypotheses();

    public string Name => "Bayes";

    public double[] PredictQuestions(int day, IReadOnlyStudentHistory history) =>
        Analyze(day, history).Probabilities;

    public bool[] DecideDay(int day, IReadOnlyStudentHistory history)
    {
        var analysis = Analyze(day, history);
        var attend = Enumerable.Repeat(true, SubjectCount).ToArray();

        var daysLeft = Math.Max(1, SemesterLength - day + 1);
        var stake = analysis.Pleasure + daysLeft * (1 + analysis.ExpectedSkips);
        var skips = 0;

        foreach (var subject in Enumerable.Range(0, SubjectCount)
                     .OrderBy(i => analysis.Probabilities[i]))
        {
            var p = analysis.Probabilities[subject];
            var atRisk = stake + skips;

            var maximumRisk = 1 / (atRisk + 1);
            if (p >= maximumRisk)
                break;
            attend[subject] = false;
            skips++;
        }

        return attend;
    }

    private static (double[] Probabilities, double ExpectedSkips, int Pleasure) Analyze(
        int day, IReadOnlyStudentHistory history)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(day);
        ArgumentNullException.ThrowIfNull(history);
        var weights = new double[SubjectCount][];
        for (var teacher = 0; teacher < SubjectCount; teacher++)
        {
            weights[teacher] = new double[1 + Hypotheses.Length];
            weights[teacher][0] = 1.0 / 3;
            for (var h = 0; h < Hypotheses.Length; h++)
                weights[teacher][h + 1] = Hypotheses[h].Prior;
        }

        var yesterday = new bool[SubjectCount];
        var yesterdayKnown = Enumerable.Repeat(true, SubjectCount).ToArray();
        var pleasure = 0;
        for (var pastDay = 1; pastDay < day; pastDay++)
        {
            var today = new bool[SubjectCount];
            var todayKnown = new bool[SubjectCount];
            for (var teacher = 0; teacher < SubjectCount; teacher++)
            {
                var subject = (Subject)teacher;
                if (history.Attended(pastDay, subject))
                {
                    var answer = history.WasAsked(pastDay, subject);
                    todayKnown[teacher] = answer.HasValue;
                    today[teacher] = answer == true;
                }
                else
                {

                    todayKnown[teacher] = true;
                    pleasure++;
                }
            }
            pleasure++;

            for (var teacher = 0; teacher < SubjectCount; teacher++)
            {
                if (!todayKnown[teacher]) continue;
                var w = weights[teacher];

                w[0] = Math.Max(double.Epsilon, w[0] * 0.5);
                for (var h = 0; h < Hypotheses.Length; h++)
                {
                    var hypothesis = Hypotheses[h];
                    if (IsKnown(hypothesis, yesterdayKnown) &&
                        Predict(hypothesis, yesterday) != today[teacher])
                        w[h + 1] = 0;
                }
                var sum = w.Sum();
                for (var h = 0; h < w.Length; h++)
                    w[h] /= sum;
            }
            yesterday = today;
            yesterdayKnown = todayKnown;
        }

        var probabilities = new double[SubjectCount];
        double expectedSkips = 0;
        for (var teacher = 0; teacher < SubjectCount; teacher++)
        {
            var w = weights[teacher];
            probabilities[teacher] = w[0] * 0.5;
            for (var h = 0; h < Hypotheses.Length; h++)
            {

                if (!IsKnown(Hypotheses[h], yesterdayKnown) || Predict(Hypotheses[h], yesterday))
                    probabilities[teacher] += w[h + 1];
            }
            expectedSkips += (1 - w[0]) * 0.6;
        }
        return (probabilities, expectedSkips, pleasure);
    }

    private static bool IsKnown((int A, int? B, double Prior) h, bool[] known) =>
        known[h.A] && (!h.B.HasValue || known[h.B.Value]);

    private static bool Predict((int A, int? B, double Prior) h, bool[] yesterday) =>
        h.B.HasValue ? yesterday[h.A] ^ yesterday[h.B.Value] : yesterday[h.A];

    private static (int A, int? B, double Prior)[] BuildHypotheses()
    {
        var result = new List<(int A, int? B, double Prior)>();
        for (var a = 0; a < SubjectCount; a++)
            result.Add((a, null, 1.0 / 18));
        for (var a = 0; a < SubjectCount; a++)
            for (var b = a + 1; b < SubjectCount; b++)
                result.Add((a, b, 1.0 / 45));
        return result.ToArray();
    }
}
