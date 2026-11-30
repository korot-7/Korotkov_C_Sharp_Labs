using ConsoleLab1.Contracts;

namespace ConsoleLab1.Core;

public static class Subjects
{

    public static IReadOnlyList<Subject> All { get; } = Enum.GetValues<Subject>();

    public static int Count => All.Count;

    public static string RussianName(this Subject subject) => subject switch
    {
        Subject.Calculus => "Матанализ",
        Subject.LinearAlgebra => "Линейная алгебра",
        Subject.DiscreteMath => "Дискретная математика",
        Subject.Programming => "Программирование",
        Subject.Physics => "Физика",
        Subject.English => "Английский язык",
        _ => throw new ArgumentOutOfRangeException(nameof(subject), subject, null),
    };

    public static string ShortName(this Subject subject) => subject switch
    {
        Subject.Calculus => "МА",
        Subject.LinearAlgebra => "ЛА",
        Subject.DiscreteMath => "ДМ",
        Subject.Programming => "ПР",
        Subject.Physics => "ФЗ",
        Subject.English => "АН",
        _ => throw new ArgumentOutOfRangeException(nameof(subject), subject, null),
    };
}
