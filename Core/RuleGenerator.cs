using ConsoleLab1.Contracts;

namespace ConsoleLab1.Core;

public static class RuleGenerator
{

    public static IReadOnlyList<TeacherRule> Generate(IRandomSource random)
    {
        var rules = new List<TeacherRule>(Subjects.Count);
        foreach (var subject in Subjects.All)
        {

            var kind = (RuleKind)random.Next(3);
            var a = (Subject)random.Next(Subjects.Count);
            var b = (Subject)random.Next(Subjects.Count - 1);
            if (b >= a) b++;

            rules.Add(kind switch
            {
                RuleKind.Random => TeacherRule.Random(subject),
                RuleKind.Echo => TeacherRule.Echo(subject, a),
                _ => TeacherRule.Xor(subject, a, b),
            });
        }

        return rules;
    }
}
