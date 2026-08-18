// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TextFilterTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="TextFilter" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace WordCloudGenerator.Tests;

/// <summary>
/// A class to test the <see cref="TextFilter"/> class.
/// </summary>
[TestClass]
public class TextFilterTests
{
    /// <summary>
    /// The text filter under test.
    /// </summary>
    private readonly ITextFilter textFilter = new TextFilter();

    /// <summary>
    /// Checks whether the blacklisted word is removed and the others are kept.
    /// </summary>
    [TestMethod]
    public void FilterRemovesTheBlacklistedWord()
    {
        var filtered = this.textFilter.Filter(TestDataProvider.GetWords(), ["house"]).ToList();

        Assert.AreEqual(3, filtered.Count);
        Assert.IsFalse(filtered.Any(word => word.Text == "house"));
    }

    /// <summary>
    /// Checks whether two blacklisted words that follow each other are both removed. The filter used to remove
    /// items while iterating over the list with an index, which skipped the word after a removed one.
    /// </summary>
    [TestMethod]
    public void FilterRemovesTwoBlacklistedWordsThatFollowEachOther()
    {
        var words = TestDataProvider.GetWords();

        var filtered = this.textFilter.Filter(words, ["house", "Test"]).ToList();

        Assert.AreEqual(2, filtered.Count);
        Assert.AreEqual("tree", filtered[0].Text);
        Assert.AreEqual("test", filtered[1].Text);
    }

    /// <summary>
    /// Checks whether every blacklisted word is removed if the whole list is blacklisted.
    /// </summary>
    [TestMethod]
    public void FilterRemovesEveryWordIfEveryWordIsBlacklisted()
    {
        var filtered = this.textFilter.Filter(TestDataProvider.GetWords(), ["house", "Test", "tree", "test"]);

        Assert.AreEqual(0, filtered.Count());
    }

    /// <summary>
    /// Checks whether the filter compares the case, so that only the word written like the blacklist entry is
    /// removed.
    /// </summary>
    [TestMethod]
    public void FilterComparesTheCase()
    {
        var filtered = this.textFilter.Filter(TestDataProvider.GetWords(), ["Test"]).ToList();

        Assert.AreEqual(3, filtered.Count);
        Assert.IsTrue(filtered.Any(word => word.Text == "test"));
        Assert.IsFalse(filtered.Any(word => word.Text == "Test"));
    }

    /// <summary>
    /// Checks whether an empty blacklist keeps every word.
    /// </summary>
    [TestMethod]
    public void FilterWithAnEmptyBlacklistKeepsEveryWord()
    {
        var filtered = this.textFilter.Filter(TestDataProvider.GetWords(), []);

        Assert.AreEqual(4, filtered.Count());
    }

    /// <summary>
    /// Checks whether the words that only differ in their case are both removed by one blacklist entry, and
    /// whether the remaining words are returned in upper case.
    /// </summary>
    [TestMethod]
    public void FilterIgnoreCaseRemovesTheBlacklistedWordInEveryCase()
    {
        var filtered = this.textFilter.FilterIgnoreCase(TestDataProvider.GetWords(), ["test"]).ToList();

        Assert.AreEqual(2, filtered.Count);
        Assert.AreEqual("HOUSE", filtered[0].Text);
        Assert.AreEqual("TREE", filtered[1].Text);
    }

    /// <summary>
    /// Checks whether the occurrences of the words survive the filtering with case ignore. They are not summed
    /// up for words that only differ in their case, the grouping of the file reader does that.
    /// </summary>
    [TestMethod]
    public void FilterIgnoreCaseKeepsTheOccurrences()
    {
        var filtered = this.textFilter.FilterIgnoreCase(TestDataProvider.GetWords(), ["house"]).ToList();

        Assert.AreEqual(3, filtered.Count);
        Assert.AreEqual(2, filtered[0].Occurrences);
        Assert.AreEqual(2, filtered[1].Occurrences);
        Assert.AreEqual(1, filtered[2].Occurrences);
    }
}
