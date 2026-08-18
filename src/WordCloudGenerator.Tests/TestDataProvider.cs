// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TestDataProvider.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to provide the test data used in the tests.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace WordCloudGenerator.Tests;

/// <summary>
/// A class to provide the test data used in the tests.
/// </summary>
public static class TestDataProvider
{
    /// <summary>
    /// The sample text of the file reader tests, written with the Windows line ending. It contains the words
    /// house three times, Test and tree twice each and test once.
    /// </summary>
    public const string SampleText = "Test test, house. house! house: tree\r\ntree Test";

    /// <summary>
    /// A sample text that separates its lines with a single line feed, like a text file written on another
    /// system. It contains the word alpha twice and the word beta once.
    /// </summary>
    public const string LineFeedOnlyText = "alpha\nbeta\nalpha";

    /// <summary>
    /// Gets the words of the <see cref="SampleText"/> in the order the <see cref="Orderer"/> returns them.
    /// </summary>
    /// <returns>A <see cref="List{T}"/> of <see cref="IWord"/>s.</returns>
    public static List<IWord> GetWords()
    {
        return new List<IWord>
        {
            new Word("house", 3),
            new Word("Test", 2),
            new Word("tree", 2),
            new Word("test", 1)
        };
    }

    /// <summary>
    /// Gets the blacklist model used by the import and export tests.
    /// </summary>
    /// <returns>A new <see cref="BlacklistModel"/>.</returns>
    public static BlacklistModel GetBlacklistModel()
    {
        return new BlacklistModel
        {
            Blacklists =
            [
                new Blacklist
                {
                    Name = "Software",
                    FilterList =
                    [
                        new BlacklistItem { Item = "a" },
                        new BlacklistItem { Item = "b" },
                        new BlacklistItem { Item = "c" }
                    ]
                },
                new Blacklist
                {
                    Name = "Empty",
                    FilterList = []
                }
            ]
        };
    }
}
