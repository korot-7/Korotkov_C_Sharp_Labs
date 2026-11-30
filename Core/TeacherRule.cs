using ConsoleLab1.Contracts;

namespace ConsoleLab1.Core;

public sealed record TeacherRule
{

    public Subject Subject { get; }
    public RuleKind Kind { get; }

    public Subject? A { get; }

    public Subject? B { get; }

    private TeacherRule(Subject subject, RuleKind kind, Subject? a, Subject? b)
    {
        Subject = subject;
        Kind = kind;
        A = a;
        B = b;
    }

    public static TeacherRule Random(Subject subject) => new(subject, RuleKind.Random, null, null);

    public static TeacherRule Echo(Subject subject, Subject a) => new(subject, RuleKind.Echo, a, null);

    public static TeacherRule Xor(Subject subject, Subject a, Subject b) =>
        a != b
            ? new TeacherRule(subject, RuleKind.Xor, a, b)
            : throw new ArgumentException("Предметы A и Б не могут совпадать", nameof(b));

    public bool Asks(IReadOnlyList<bool> askedYesterday, IRandomSource random) => this switch
    {

        { Kind: RuleKind.Random } => random.NextBool(),
        { Kind: RuleKind.Echo, A: { } a } => askedYesterday[(int)a],
        { Kind: RuleKind.Xor, A: { } a, B: { } b } => askedYesterday[(int)a] ^ askedYesterday[(int)b],
        _ => throw new InvalidOperationException($"Некорректное правило: {this}"),
    };

    public string Describe() => this switch
    {
        { Kind: RuleKind.Random } => "спрашивает случайно (50%)",
        { Kind: RuleKind.Echo, A: { } a } => $"спрашивает, если вчера спросили по «{a.RussianName()}»",
        { Kind: RuleKind.Xor, A: { } a, B: { } b } =>
            $"спрашивает, если вчера спросили ровно по одному из «{a.RussianName()}» и «{b.RussianName()}»",
        _ => ToString(),
    };
}
