// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LayoutTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the layouts and the quad tree they place their words with.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace WordCloudGenerator.Tests;

/// <summary>
/// A class to test the layouts and the quad tree they place their words with.
/// </summary>
[TestClass]
public class LayoutTests
{
    /// <summary>
    /// The surface the words are arranged on.
    /// </summary>
    private static readonly SizeF Surface = new(600, 600);

    /// <summary>
    /// The layout factory under test.
    /// </summary>
    private readonly ILayoutFactory layoutFactory = new LayoutFactory();

    /// <summary>
    /// Checks whether an empty word list is answered with zero arranged words. The layout used to call
    /// <see cref="Enumerable.First{TSource}(IEnumerable{TSource})"/> on the empty sequence, which throws.
    /// </summary>
    [TestMethod]
    public void ArrangeOfAnEmptyWordListReturnsZero()
    {
        var layout = this.layoutFactory.CreateLayout(Surface, LayoutType.Spiral);
        var graphicEngine = new FakeGraphicEngine(new SizeF(20, 10));

        var arranged = layout.Arrange([], graphicEngine);

        Assert.AreEqual(0, arranged);
        Assert.AreEqual(0, graphicEngine.DrawnItems.Count);
    }

    /// <summary>
    /// Checks whether every word of a short list finds a free spot in the spiral layout.
    /// </summary>
    [TestMethod]
    public void ArrangePlacesEveryWordOfAShortListInTheSpiralLayout()
    {
        var layout = this.layoutFactory.CreateLayout(Surface, LayoutType.Spiral);
        var graphicEngine = new FakeGraphicEngine(new SizeF(20, 10));

        var arranged = layout.Arrange(TestDataProvider.GetWords(), graphicEngine);

        Assert.AreEqual(4, arranged);
        Assert.AreEqual(4, graphicEngine.DrawnItems.Count);
        Assert.AreEqual(4, layout.QuadTree.Count);
    }

    /// <summary>
    /// Checks whether the words of the spiral layout do not overlap each other.
    /// </summary>
    [TestMethod]
    public void ArrangeKeepsTheWordsOfTheSpiralLayoutApart()
    {
        var layout = this.layoutFactory.CreateLayout(Surface, LayoutType.Spiral);
        var graphicEngine = new FakeGraphicEngine(new SizeF(20, 10));

        layout.Arrange(TestDataProvider.GetWords(), graphicEngine);

        var rectangles = graphicEngine.DrawnItems.Select(item => item.Rectangle).ToList();

        for (var first = 0; first < rectangles.Count; first++)
        {
            for (var second = first + 1; second < rectangles.Count; second++)
            {
                Assert.IsFalse(
                    rectangles[first].IntersectsWith(rectangles[second]),
                    $"The words {first} and {second} overlap each other.");
            }
        }
    }

    /// <summary>
    /// Checks whether a word that is larger than the surface is not placed at all.
    /// </summary>
    [TestMethod]
    public void ArrangeStopsWhenTheWordIsLargerThanTheSurface()
    {
        var layout = this.layoutFactory.CreateLayout(Surface, LayoutType.Spiral);
        var graphicEngine = new FakeGraphicEngine(new SizeF(800, 800));

        var arranged = layout.Arrange(TestDataProvider.GetWords(), graphicEngine);

        Assert.AreEqual(0, arranged);
        Assert.AreEqual(0, graphicEngine.DrawnItems.Count);
    }

    /// <summary>
    /// Checks whether the typewriter layout puts the words of one line next to each other, starting at the left
    /// edge of the surface.
    /// </summary>
    [TestMethod]
    public void ArrangePlacesTheWordsSideBySideInTheTypewriterLayout()
    {
        var layout = this.layoutFactory.CreateLayout(Surface, LayoutType.Typewriter);
        var graphicEngine = new FakeGraphicEngine(new SizeF(20, 10));

        layout.Arrange(TestDataProvider.GetWords(), graphicEngine);

        var rectangles = graphicEngine.DrawnItems.Select(item => item.Rectangle).ToList();

        Assert.AreEqual(4, rectangles.Count);
        Assert.AreEqual(0f, rectangles[0].X);
        Assert.AreEqual(20f, rectangles[1].X);
        Assert.AreEqual(40f, rectangles[2].X);
        Assert.AreEqual(60f, rectangles[3].X);
        Assert.IsTrue(rectangles.TrueForAll(rectangle => rectangle.Y == 0f));
    }

    /// <summary>
    /// Checks whether an arranged word is found again by a query over the whole surface.
    /// </summary>
    [TestMethod]
    public void GetWordsInAreaFindsTheArrangedWords()
    {
        var layout = this.layoutFactory.CreateLayout(Surface, LayoutType.Spiral);
        var graphicEngine = new FakeGraphicEngine(new SizeF(20, 10));
        layout.Arrange(TestDataProvider.GetWords(), graphicEngine);

        var found = layout.GetWordsInArea(new RectangleF(0, 0, Surface.Width, Surface.Height)).ToList();

        Assert.AreEqual(4, found.Count);
        Assert.IsTrue(found.Exists(item => item.Word.Text == "house"));
    }

    /// <summary>
    /// Checks whether the quad tree reports content for an area that overlaps an inserted item and reports no
    /// content for an area beside it.
    /// </summary>
    [TestMethod]
    public void HasContentAnswersForTheInsertedItemOnly()
    {
        var quadTree = new QuadTree<LayoutItem>(new RectangleF(0, 0, Surface.Width, Surface.Height));
        quadTree.Insert(new LayoutItem(new RectangleF(100, 100, 60, 40), new Word("house", 3)));

        Assert.IsTrue(quadTree.HasContent(new RectangleF(120, 120, 60, 40)));
        Assert.IsFalse(quadTree.HasContent(new RectangleF(300, 300, 60, 40)));
        Assert.AreEqual(1, quadTree.Count);
    }
}
