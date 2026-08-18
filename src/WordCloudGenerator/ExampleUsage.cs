// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ExampleUsage.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   The example usage class.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace WordCloudGenerator;

/// <summary>
/// The example usage class. It is the sample of the readme file, so keep both in sync.
/// </summary>
public class ExampleUsage
{
    /// <summary>
    /// A test method.
    /// </summary>
    public void Test()
    {
        IFileBlackListLocation fileAndBlackList = new FileBlackListLocation
        {
            Blacklist = new List<string> { "Test", "Test2" }, // Specify which words should be excluded
            Files = new List<string> { "C:\\Test\\Test.txt" }, // All text file types are allowed here
            SaveImageLocation = "C:\\Test\\Test.png" // Only .png, .bmp, .jpg and .jpeg are allowed here
        };

        var wordCloudGenerator = new TheWordCloudGenerator(new LanguageManager())
        {
            FileBlackListLocation = fileAndBlackList
        };

        wordCloudGenerator.Generate(); // Basic operation without any further specification
    }
}
