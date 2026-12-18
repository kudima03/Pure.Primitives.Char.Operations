using Pure.Primitives.Abstractions.Bool;

namespace Pure.Primitives.Char.Operations.Tests;

public sealed record IsLetterConditionTests
{
    private readonly IEnumerable<char> _letterChars =
    [
        'a',
        'B',
        'c',
        'D',
        'e',
        'F',
        'g',
        'H',
        'i',
    ];

    [Fact]
    public void TakesPositiveResultOnLetters()
    {
        IBool equality = new IsLetterCondition(_letterChars.Select(x => new Char(x)));

        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void TakesFalseResultOnAllLettersOneNot()
    {
        IBool equality = new IsLetterCondition(
            _letterChars.Select(x => new Char(x)).Append(new Char('.'))
        );

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void TakesFalseResultOnNonLetter()
    {
        IBool equality = new IsLetterCondition(new Char('?'));

        Assert.False(equality.BoolValue);
    }

    [Fact]
    public void ProduceTrueOnSingleElementInCollection()
    {
        IBool equality = new IsLetterCondition(
            _letterChars.Select(x => new Char(x)).First()
        );
        Assert.True(equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEmptyArguments()
    {
        IBool equality = new IsLetterCondition();
        _ = Assert.Throws<ArgumentException>(() => equality.BoolValue);
    }

    [Fact]
    public void ThrowsExceptionOnEquals()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new IsLetterCondition(new Char('A')).Equals(
                new IsLetterCondition(new Char('A'))
            )
        );
    }

    [Fact]
    public void ThrowsExceptionOnEqualsWithAnotherType()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new IsLetterCondition(new Char('A')).Equals(new object())
        );
    }

    [Fact]
    public void ThrowsExceptionOnGetHashCode()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new IsLetterCondition(new Char('A')).GetHashCode()
        );
    }

    [Fact]
    public void ThrowsExceptionOnToString()
    {
        _ = Assert.Throws<NotSupportedException>(() =>
            new IsLetterCondition(new Char('A')).ToString()
        );
    }
}
