// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FakeGraphicEngine.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A graphics engine for the layout tests that measures every word with the same size and only records what
//   it was asked to draw.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace WordCloudGenerator.Tests;

/// <inheritdoc cref="IGraphicEngine"/>
/// <summary>
/// A graphics engine for the layout tests that measures every word with the same size and only records what it
/// was asked to draw.
/// </summary>
/// <seealso cref="IGraphicEngine"/>
internal sealed class FakeGraphicEngine : IGraphicEngine
{
    /// <summary>
    /// The size that is returned for every word.
    /// </summary>
    private readonly SizeF wordSize;

    /// <summary>
    /// Initializes a new instance of the <see cref="FakeGraphicEngine"/> class.
    /// </summary>
    /// <param name="wordSize">The size that is returned for every word.</param>
    public FakeGraphicEngine(SizeF wordSize)
    {
        this.wordSize = wordSize;
    }

    /// <summary>
    /// Gets the items that were drawn, in the order they were drawn.
    /// </summary>
    public List<ILayoutItem> DrawnItems { get; } = [];

    /// <inheritdoc cref="IGraphicEngine"/>
    /// <summary>
    /// Measures the text size.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <param name="weight">The weight.</param>
    /// <returns>A new <see cref="SizeF"/>.</returns>
    /// <seealso cref="IGraphicEngine"/>
    public SizeF Measure(string text, int weight)
    {
        return this.wordSize;
    }

    /// <inheritdoc cref="IGraphicEngine"/>
    /// <summary>
    /// Draws the item.
    /// </summary>
    /// <param name="layoutItem">The layout item.</param>
    /// <seealso cref="IGraphicEngine"/>
    public void Draw(ILayoutItem layoutItem)
    {
        this.DrawnItems.Add(layoutItem);
    }

    /// <inheritdoc cref="IGraphicEngine"/>
    /// <summary>
    /// Draws the item emphasized.
    /// </summary>
    /// <param name="layoutItem">The layout item.</param>
    /// <seealso cref="IGraphicEngine"/>
    public void DrawEmphasized(ILayoutItem layoutItem)
    {
        this.DrawnItems.Add(layoutItem);
    }
}
