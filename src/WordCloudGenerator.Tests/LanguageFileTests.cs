// --------------------------------------------------------------------------------------------------------------------
// <copyright file="LanguageFileTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the two language files that are copied next to the executable.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace WordCloudGenerator.Tests;

/// <summary>
/// A class to test the two language files that are copied next to the executable. A key that is missing in one
/// of them returns null without a fallback to the other language, which is why the key sets have to match.
/// </summary>
[TestClass]
public class LanguageFileTests
{
    /// <summary>
    /// The directory the language files are copied to.
    /// </summary>
    private static readonly string LanguageDirectory = Path.Combine(AppContext.BaseDirectory, "languages");

    /// <summary>
    /// The keys the two forms ask the language manager for.
    /// </summary>
    private static readonly string[] UsedKeys =
    [
        "ChooseFile",
        "GenerateWordCloud",
        "SaveFileUnder",
        "Blacklist",
        "DefineBlacklists",
        "SaveBlacklists",
        "BlacklistTitle",
        "BlacklistSavedCaption",
        "BlacklistSavedTest",
        "ErrorTitle",
        "FilterAllFiles",
        "FilterImageFiles",
        "NoFileSelectedCaption",
        "NoFileSelectedText",
        "NoImageSelectedCaption",
        "NoImageSelectedText",
        "WordCloudGeneratedCaption",
        "WordCloudGeneratedText"
    ];

    /// <summary>
    /// Checks whether both language files hold the same keys.
    /// </summary>
    [TestMethod]
    public void BothLanguageFilesHoldTheSameKeys()
    {
        var germanKeys = GetKeys("de-DE.xml");
        var englishKeys = GetKeys("en-US.xml");

        CollectionAssert.AreEquivalent(germanKeys, englishKeys);
    }

    /// <summary>
    /// Checks whether every key the forms use is present in both language files and answered with a text.
    /// </summary>
    [TestMethod]
    public void BothLanguageFilesHoldEveryKeyTheFormsUse()
    {
        foreach (var fileName in new[] { "de-DE.xml", "en-US.xml" })
        {
            var words = GetWords(fileName);

            foreach (var key in UsedKeys)
            {
                Assert.IsTrue(words.ContainsKey(key), $"The key {key} is missing in {fileName}.");
                Assert.IsFalse(
                    string.IsNullOrWhiteSpace(words[key]),
                    $"The key {key} has no value in {fileName}.");
            }
        }
    }

    /// <summary>
    /// Gets the keys of the given language file.
    /// </summary>
    /// <param name="fileName">The file name of the language file.</param>
    /// <returns>A new <see cref="List{T}"/> of the keys.</returns>
    private static List<string> GetKeys(string fileName)
    {
        return [.. GetWords(fileName).Keys];
    }

    /// <summary>
    /// Gets the keys and the values of the given language file.
    /// </summary>
    /// <param name="fileName">The file name of the language file.</param>
    /// <returns>A new <see cref="Dictionary{TKey,TValue}"/> of the keys and their values.</returns>
    private static Dictionary<string, string> GetWords(string fileName)
    {
        var document = XDocument.Load(Path.Combine(LanguageDirectory, fileName));
        return document.Descendants("Word")
            .ToDictionary(
                word => word.Element("Key")?.Value ?? string.Empty,
                word => word.Element("Value")?.Value ?? string.Empty);
    }
}
