namespace ConsoleLab1.Core;

public interface IRandomSource
{

    int Next(int maxExclusive);

    bool NextBool();
}
