using AuraDock.Domain.Files.Tags;
using AuraDock.UseCases.Files.Tags;
using AuraDock.UseCases.Files.Transfer;

namespace AuraDock.Tests.Files.Tags;

public sealed class FileTagsTests
{
    private readonly TagRepositoryStub repository = new();
    private readonly FileTags tags;

    public FileTagsTests() => tags = new FileTags(repository);

    [Fact]
    public void ATagIsSavedAndStaysInTheOrderOfTheMenu()
    {
        tags.Toggle([@"C:\a\one.txt"], TagColor.Blue);
        tags.Toggle([@"C:\A\ONE.TXT"], TagColor.Red);

        Assert.Equal([TagColor.Red, TagColor.Blue], tags.Get(@"C:\a\one.txt"));
        Assert.Equal([TagColor.Red, TagColor.Blue], new FileTags(repository).Get(@"C:\a\one.txt"));
    }

    [Fact]
    public void WithSeveralItemsTheTagOnlyLeavesWhenAllHaveIt()
    {
        tags.Toggle([@"C:\a"], TagColor.Red);

        tags.Toggle([@"C:\a", @"C:\b"], TagColor.Red);
        Assert.Equal(2, tags.FindPaths(TagColor.Red).Count);

        tags.Toggle([@"C:\a", @"C:\b"], TagColor.Red);
        Assert.Empty(tags.FindPaths(TagColor.Red));
        Assert.Empty(repository.Saved);
    }

    [Fact]
    public void WhatIsInsideAFolderGoesAlongWithIt()
    {
        tags.Toggle([@"C:\album", @"C:\album\one.txt", @"C:\album 2"], TagColor.Green);

        tags.Move([new TransferredItem(@"C:\album", @"D:\photos")]);

        Assert.Equal([@"C:\album 2", @"D:\photos", @"D:\photos\one.txt"], tags.FindPaths(TagColor.Green).Order().ToList());
    }

    [Fact]
    public void ACopyHasTheTagsOfTheOriginal()
    {
        tags.Toggle([@"C:\one.txt"], TagColor.Green);

        tags.Copy([new TransferredItem(@"C:\one.txt", @"C:\one - Copy.txt")]);

        Assert.Equal(2, tags.FindPaths(TagColor.Green).Count);
    }

    [Fact]
    public void ChangingOnlyTheCaseOfANameKeepsTheTag()
    {
        tags.Toggle([@"C:\one.txt"], TagColor.Green);

        tags.Move([new TransferredItem(@"C:\one.txt", @"C:\One.txt")]);

        Assert.Equal(@"C:\One.txt", Assert.Single(tags.FindPaths(TagColor.Green)));
    }

    [Fact]
    public void WarnsOnlyWhenSomethingChanged()
    {
        var warnings = 0;
        tags.Changed += () => warnings++;

        tags.Move([new TransferredItem(@"C:\one.txt", @"C:\two.txt")]);
        Assert.Equal(0, warnings);

        tags.Toggle([@"C:\one.txt"], TagColor.Gray);
        Assert.Equal(1, warnings);
    }
}
