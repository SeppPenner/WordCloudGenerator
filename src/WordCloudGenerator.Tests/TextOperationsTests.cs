// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TextOperationsTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="Orderer" />, the <see cref="UpperFirst" /> and the
//   <see cref="FileListFactory" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace WordCloudGenerator.Tests;

/// <summary>
/// A class to test the <see cref="Orderer"/>, the <see cref="UpperFirst"/> and the
/// <see cref="FileListFactory"/> class.
/// </summary>
[TestClass]
public class TextOperationsTests
{
    /// <summary>
    /// The orderer under test.
    /// </summary>
    private readonly IOrderer orderer = new Orderer();

    /// <summary>
    /// The upper first converter under test.
    /// </summary>
    private readonly IUpperFirst upperFirst = new UpperFirst();

    /// <summary>
    /// The file list factory under test.
    /// </summary>
    private readonly IFileListFactory fileListFactory = new FileListFactory();

    /// <summary>
    /// Checks whether the words are ordered by their occurrences, the most frequent one first.
    /// </summary>
    [TestMethod]
    public void OrderSortsTheWordsByTheirOccurrencesDescending()
    {
        var words = new List<IWord>
        {
            new Word("tree", 2),
            new Word("house", 7),
            new Word("test", 1)
        };

        var ordered = this.orderer.Order(words).ToList();

        Assert.AreEqual("house", ordered[0].Text);
        Assert.AreEqual("tree", ordered[1].Text);
        Assert.AreEqual("test", ordered[2].Text);
    }

    /// <summary>
    /// Checks whether an empty word list stays empty instead of throwing.
    /// </summary>
    [TestMethod]
    public void OrderOfAnEmptyWordListStaysEmpty()
    {
        var ordered = this.orderer.Order([]);

        Assert.AreEqual(0, ordered.Count());
    }

    /// <summary>
    /// Checks whether the first character is put into upper case and every other character into lower case.
    /// </summary>
    [TestMethod]
    public void UpperCaseFirstUppercasesTheFirstCharacterOnly()
    {
        Assert.AreEqual("Hello", this.upperFirst.UpperCaseFirst("hELLO"));
        Assert.AreEqual("A", this.upperFirst.UpperCaseFirst("a"));
    }

    /// <summary>
    /// Checks whether an empty <see cref="string"/> is refused instead of being indexed.
    /// </summary>
    [TestMethod]
    public void UpperCaseFirstOfAnEmptyStringThrowsAnArgumentException()
    {
        Assert.ThrowsExactly<ArgumentException>(() => this.upperFirst.UpperCaseFirst(string.Empty));
    }

    /// <summary>
    /// Checks whether the file list factory returns every given file in the given order.
    /// </summary>
    [TestMethod]
    public void GetFileListReturnsEveryGivenFile()
    {
        var files = this.fileListFactory.GetFileList(["C:\\Test\\First.txt", "C:\\Test\\Second.txt"]).ToList();

        Assert.AreEqual(2, files.Count);
        Assert.AreEqual("C:\\Test\\First.txt", files[0]);
        Assert.AreEqual("C:\\Test\\Second.txt", files[1]);
    }
}
