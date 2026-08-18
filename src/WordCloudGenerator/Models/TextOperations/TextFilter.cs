// --------------------------------------------------------------------------------------------------------------------
// <copyright file="TextFilter.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   The text filter class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace WordCloudGenerator.Models.TextOperations;

/// <inheritdoc cref="ITextFilter"/>
/// <summary>
/// The text filter class.
/// </summary>
/// <seealso cref="ITextFilter"/>
public class TextFilter : ITextFilter
{
    /// <inheritdoc cref="ITextFilter"/>
    /// <summary>
    /// Filters the word list with case ignore.
    /// </summary>
    /// <param name="wordList">The word list.</param>
    /// <param name="filterList">The filter list.</param>
    /// <returns>A new <see cref="IEnumerable{T}"/> of <see cref="IWord"/>s.</returns>
    /// <seealso cref="ITextFilter"/>
    public IEnumerable<IWord> FilterIgnoreCase(IEnumerable<IWord> wordList, IEnumerable<string> filterList)
    {
        var upperFilterList = filterList.ToList().ConvertAll(d => d.ToUpper());
        return AllToUpper(wordList).Where(word => !upperFilterList.Contains(word.Text)).ToList();
    }

    /// <inheritdoc cref="ITextFilter"/>
    /// <summary>
    /// Filters the word list.
    /// </summary>
    /// <param name="wordList">The word list.</param>
    /// <param name="filterList">The filter list.</param>
    /// <returns>A new <see cref="IEnumerable{T}"/> of <see cref="IWord"/>s.</returns>
    /// <seealso cref="ITextFilter"/>
    public IEnumerable<IWord> Filter(IEnumerable<IWord> wordList, IEnumerable<string> filterList)
    {
        var filterListToUse = filterList.ToList();
        return wordList.Where(word => !filterListToUse.Contains(word.Text)).ToList();
    }

    /// <summary>
    /// Converts all <seealso cref="IWord"/>s to upper case.
    /// </summary>
    /// <param name="wordList">The word list.</param>
    /// <returns>A new <see cref="IEnumerable{T}"/> of <see cref="IWord"/>s.</returns>
    private static IEnumerable<IWord> AllToUpper(IEnumerable<IWord> wordList)
    {
        var wordList2 = wordList.ToList();

        for (var i = 0; i < wordList2.Count; i++)
        {
            wordList2[i] = new Word(wordList2[i].Text.ToUpper(), wordList2[i].Occurrences);
        }

        return wordList2;
    }
}
