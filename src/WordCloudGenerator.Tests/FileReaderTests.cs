// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FileReaderTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the <see cref="FileReader" /> class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace WordCloudGenerator.Tests;

/// <summary>
/// A class to test the <see cref="FileReader"/> class.
/// </summary>
[TestClass]
public class FileReaderTests
{
    /// <summary>
    /// The file reader under test.
    /// </summary>
    private readonly IFileReader fileReader = new FileReader();

    /// <summary>
    /// The directory the text files of a single test are written to.
    /// </summary>
    private string testDirectory = string.Empty;

    /// <summary>
    /// Creates an empty directory outside of the repository for the files of the running test.
    /// </summary>
    [TestInitialize]
    public void CreateTestDirectory()
    {
        this.testDirectory = Path.Combine(Path.GetTempPath(), $"WordCloudGenerator_{Guid.NewGuid():N}");
        Directory.CreateDirectory(this.testDirectory);
    }

    /// <summary>
    /// Removes the directory of the finished test.
    /// </summary>
    [TestCleanup]
    public void DeleteTestDirectory()
    {
        if (Directory.Exists(this.testDirectory))
        {
            Directory.Delete(this.testDirectory, true);
        }
    }

    /// <summary>
    /// Checks whether the words of a single file are grouped and counted case sensitive.
    /// </summary>
    [TestMethod]
    public void GetWordsFromFileCountsTheOccurrencesCaseSensitive()
    {
        var file = this.WriteTextFile("Sample.txt", TestDataProvider.SampleText);

        var words = this.fileReader.GetWordsFromFile(file).ToList();

        Assert.AreEqual(4, words.Count);
        Assert.AreEqual(3, GetOccurrences(words, "house"));
        Assert.AreEqual(2, GetOccurrences(words, "Test"));
        Assert.AreEqual(2, GetOccurrences(words, "tree"));
        Assert.AreEqual(1, GetOccurrences(words, "test"));
    }

    /// <summary>
    /// Checks whether the words of a single file are put into upper case and counted with case ignore.
    /// </summary>
    [TestMethod]
    public void GetWordsFromFileIgnoreCaseGroupsTheWordsInUpperCase()
    {
        var file = this.WriteTextFile("Sample.txt", TestDataProvider.SampleText);

        var words = this.fileReader.GetWordsFromFileIgnoreCase(file).ToList();

        Assert.AreEqual(3, words.Count);
        Assert.AreEqual(3, GetOccurrences(words, "TEST"));
        Assert.AreEqual(3, GetOccurrences(words, "HOUSE"));
        Assert.AreEqual(2, GetOccurrences(words, "TREE"));
    }

    /// <summary>
    /// Checks whether a file that separates its lines with a single line feed is split into words as well.
    /// Replacing <see cref="Environment.NewLine"/> alone glued the last word of a line to the first word of
    /// the next one.
    /// </summary>
    [TestMethod]
    public void GetWordsFromFileSplitsTheWordsOfAFileWithLineFeedsOnly()
    {
        var file = this.WriteTextFile("LineFeeds.txt", TestDataProvider.LineFeedOnlyText);

        var words = this.fileReader.GetWordsFromFile(file).ToList();

        Assert.AreEqual(2, words.Count);
        Assert.AreEqual(2, GetOccurrences(words, "alpha"));
        Assert.AreEqual(1, GetOccurrences(words, "beta"));
    }

    /// <summary>
    /// Checks whether the words of several files are counted over all of them.
    /// </summary>
    [TestMethod]
    public void GetWordsFromFilesCountsTheOccurrencesOfAllFiles()
    {
        var files = new List<string>
        {
            this.WriteTextFile("First.txt", "house tree"),
            this.WriteTextFile("Second.txt", "house house")
        };

        var words = this.fileReader.GetWordsFromFiles(files).ToList();

        Assert.AreEqual(2, words.Count);
        Assert.AreEqual(3, GetOccurrences(words, "house"));
        Assert.AreEqual(1, GetOccurrences(words, "tree"));
    }

    /// <summary>
    /// Checks whether the words of several files are counted over all of them with case ignore.
    /// </summary>
    [TestMethod]
    public void GetWordsFromFilesIgnoreCaseCountsTheOccurrencesOfAllFiles()
    {
        var files = new List<string>
        {
            this.WriteTextFile("First.txt", "House tree"),
            this.WriteTextFile("Second.txt", "house HOUSE")
        };

        var words = this.fileReader.GetWordsFromFilesIgnoreCase(files).ToList();

        Assert.AreEqual(2, words.Count);
        Assert.AreEqual(3, GetOccurrences(words, "HOUSE"));
        Assert.AreEqual(1, GetOccurrences(words, "TREE"));
    }

    /// <summary>
    /// Gets the occurrences of the word with the given text.
    /// </summary>
    /// <param name="words">The words.</param>
    /// <param name="text">The text of the word.</param>
    /// <returns>The occurrences of the word, or 0 if the word is not in the list.</returns>
    private static int GetOccurrences(IEnumerable<IWord> words, string text)
    {
        return words.FirstOrDefault(word => word.Text == text)?.Occurrences ?? 0;
    }

    /// <summary>
    /// Writes a text file into the directory of the running test.
    /// </summary>
    /// <param name="fileName">The file name.</param>
    /// <param name="text">The text of the file.</param>
    /// <returns>The full path of the written file.</returns>
    private string WriteTextFile(string fileName, string text)
    {
        var file = Path.Combine(this.testDirectory, fileName);
        File.WriteAllText(file, text);
        return file;
    }
}
