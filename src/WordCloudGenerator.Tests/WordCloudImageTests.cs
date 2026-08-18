// --------------------------------------------------------------------------------------------------------------------
// <copyright file="WordCloudImageTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the way from a text file to the written image with the real GDI graphics engine.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace WordCloudGenerator.Tests;

/// <summary>
/// A class to test the way from a text file to the written image with the real GDI graphics engine. It walks the
/// same steps as the generator, which cannot be tested itself because it reports its result in a message box.
/// </summary>
[TestClass]
public class WordCloudImageTests
{
    /// <summary>
    /// The size of the images written by the tests.
    /// </summary>
    private static readonly Size ImageSize = new(600, 600);

    /// <summary>
    /// The directory the files of a single test are written to.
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
    /// Checks whether the words of a text file end up in a written PNG image.
    /// </summary>
    [TestMethod]
    public void TheWordsOfATextFileEndUpInAWrittenImage()
    {
        var textFile = Path.Combine(this.testDirectory, "Words.txt");
        File.WriteAllText(textFile, TestDataProvider.SampleText);
        var imageFile = Path.Combine(this.testDirectory, "Cloud.png");

        var words = new FileReader().GetWordsFromFile(textFile);
        var filteredWords = new TextFilter().Filter(words, ["test"]);
        var orderedWords = new Orderer().Order(filteredWords).ToList();

        var arranged = DrawAndSave(orderedWords, imageFile);

        Assert.AreEqual(3, orderedWords.Count);
        Assert.AreEqual(3, arranged);
        Assert.IsTrue(File.Exists(imageFile));

        using var writtenImage = Image.FromFile(imageFile);
        Assert.AreEqual(ImageSize.Width, writtenImage.Width);
        Assert.AreEqual(ImageSize.Height, writtenImage.Height);
    }

    /// <summary>
    /// Checks whether a word list in which every word occurs equally often is drawn as well. The font size of
    /// the graphics engine is a division by the difference of the highest and the lowest weight, which is zero
    /// in that case.
    /// </summary>
    [TestMethod]
    public void WordsWithTheSameWeightAreDrawnAsWell()
    {
        var imageFile = Path.Combine(this.testDirectory, "SameWeight.png");
        var words = new List<IWord>
        {
            new Word("house", 1),
            new Word("tree", 1),
            new Word("test", 1)
        };

        var arranged = DrawAndSave(words, imageFile);

        Assert.AreEqual(3, arranged);
        Assert.IsTrue(File.Exists(imageFile));
    }

    /// <summary>
    /// Draws the given words into an image of <see cref="ImageSize"/> and saves it as a PNG file.
    /// </summary>
    /// <param name="words">The words, ordered by their occurrences descending.</param>
    /// <param name="imageFile">The file the image is written to.</param>
    /// <returns>The number of arranged words.</returns>
    private static int DrawAndSave(List<IWord> words, string imageFile)
    {
        using var bitmap = new Bitmap(ImageSize.Width, ImageSize.Height);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.Clear(Color.White);
        var graphicEngine = new GdiGraphicEngine(
            graphics,
            FontFamily.GenericSansSerif,
            FontStyle.Regular,
            [Color.DarkRed, Color.DarkBlue],
            8,
            15,
            words[^1].Occurrences,
            words[0].Occurrences);
        var layout = new LayoutFactory().CreateLayout(ImageSize, LayoutType.Spiral);
        var arranged = layout.Arrange(words, graphicEngine);
        bitmap.Save(imageFile, ImageFormat.Png);
        return arranged;
    }
}
