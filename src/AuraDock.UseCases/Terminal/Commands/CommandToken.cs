namespace AuraDock.UseCases.Terminal.Commands;

public readonly record struct CommandToken(int Start, int Length, TokenKind Kind)
{
    public int End => Start + Length;
}
