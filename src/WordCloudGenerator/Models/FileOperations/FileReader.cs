// --------------------------------------------------------------------------------------------------------------------
// <copyright file="FileReader.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   The file reader class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace WordCloudGenerator.Models.FileOperations;

/// <inheritdoc cref="IFileReader"/>
/// <summary>
/// The file reader class.
/// </summary>
/// <seealso cref="IFileReader"/>
public class FileReader : IFileReader
{
    /// <summary>
    /// The characters that separate two words. The line break characters are part of the list, so that a file
    /// with line endings of another system is split into words as well.
    /// </summary>
    private static readonly char[] WordSeparators = [' ', ',', '.', '!', ':', '\t', '\r', '\n'];

    /// <inheritdoc cref="IFileReader"/>
    /// <summary>
    /// Gets the words from a file.
    /// </summary>
    /// <param name="file">The file.</param>
    /// <returns>A new <see cref="IEnumerable{T}"/> of <see cref="IWord"/>s.</returns>
    /// <seealso cref="IFileReader"/>
    public IEnumerable<IWord> GetWordsFromFile(string file)
    {
        return GroupWords(SplitIntoWords(File.ReadAllText(file)));
    }

    /// <inheritdoc cref="IFileReader"/>
    /// <summary>
    /// Gets the words from a file.
    /// </summary>
    /// <param name="files">The files.</param>
    /// <returns>A new <see cref="IEnumerable{T}"/> of <see cref="IWord"/>s.</returns>
    /// <seealso cref="IFileReader"/>
    public IEnumerable<IWord> GetWordsFromFiles(IEnumerable<string> files)
    {
        var completeWordList = new List<string>();

        foreach (var file in files)
        {
            completeWordList.AddRange(SplitIntoWords(File.ReadAllText(file)));
        }

        return GroupWords(completeWordList);
    }

    /// <inheritdoc cref="IFileReader"/>
    /// <summary>
    /// Gets the words from a file with case ignore.
    /// </summary>
    /// <param name="file">The file.</param>
    /// <returns>A new <see cref="IEnumerable{T}"/> of <see cref="IWord"/>s.</returns>
    /// <seealso cref="IFileReader"/>
    public IEnumerable<IWord> GetWordsFromFileIgnoreCase(string file)
    {
        return GroupWords(SplitIntoWords(File.ReadAllText(file).ToUpper()));
    }

    /// <inheritdoc cref="IFileReader"/>
    /// <summary>
    /// Gets the words from a file with case ignore.
    /// </summary>
    /// <param name="files">The files.</param>
    /// <returns>A new <see cref="IEnumerable{T}"/> of <see cref="IWord"/>s.</returns>
    /// <seealso cref="IFileReader"/>
    public IEnumerable<IWord> GetWordsFromFilesIgnoreCase(IEnumerable<string> files)
    {
        var completeWordList = new List<string>();

        foreach (var file in files)
        {
            completeWordList.AddRange(SplitIntoWords(File.ReadAllText(file).ToUpper()));
        }

        return GroupWords(completeWordList);
    }

    /// <summary>
    /// Splits the text into its words.
    /// </summary>
    /// <param name="text">The text.</param>
    /// <returns>A new <see cref="IEnumerable{T}"/> of <see cref="string"/>s.</returns>
    private static IEnumerable<string> SplitIntoWords(string text)
    {
        return text.Split(WordSeparators);
    }

    /// <summary>
    /// Groups the words and counts how often each of them occurs.
    /// </summary>
    /// <param name="words">The words.</param>
    /// <returns>A new <see cref="IEnumerable{T}"/> of <see cref="IWord"/>s.</returns>
    private static IEnumerable<IWord> GroupWords(IEnumerable<string> words)
    {
        return words.Where(word => !string.IsNullOrWhiteSpace(word)).GroupBy(word => word)
            .Select(group => new Word { Text = group.Key, Occurrences = group.Count() });
    }
}
