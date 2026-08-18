// --------------------------------------------------------------------------------------------------------------------
// <copyright file="ImportExportTests.cs" company="Hämmer Electronics">
//   Copyright (c) All rights reserved.
// </copyright>
// <summary>
//   A class to test the import and export of the blacklist file.
// </summary>
// --------------------------------------------------------------------------------------------------------------------

namespace WordCloudGenerator.Tests;

/// <summary>
/// A class to test the import and export of the blacklist file.
/// </summary>
[TestClass]
public class ImportExportTests
{
    /// <summary>
    /// The import and export class under test.
    /// </summary>
    private readonly IImportExport importExport = new TheImportExport();

    /// <summary>
    /// The directory the blacklist files of a single test are written to.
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
    /// Checks whether the written blacklists are returned unchanged when the file is loaded again.
    /// </summary>
    [TestMethod]
    public void WriteAndLoadReturnsTheSameBlacklists()
    {
        var file = this.GetTestFileName();

        this.importExport.WriteDataToXmlFile(TestDataProvider.GetBlacklistModel(), file);
        var loadedModel = this.importExport.LoadConfigFromXmlFile(file);

        Assert.IsNotNull(loadedModel);
        Assert.AreEqual(2, loadedModel.Blacklists.Count);
        Assert.AreEqual("Software", loadedModel.Blacklists[0].Name);
        Assert.AreEqual(3, loadedModel.Blacklists[0].FilterList.Count);
        Assert.AreEqual("a", loadedModel.Blacklists[0].FilterList[0].Item);
        Assert.AreEqual("c", loadedModel.Blacklists[0].FilterList[2].Item);
        Assert.AreEqual("Empty", loadedModel.Blacklists[1].Name);
        Assert.AreEqual(0, loadedModel.Blacklists[1].FilterList.Count);
    }

    /// <summary>
    /// Checks whether the written file is an indented UTF-8 document with the type name as its root element.
    /// The main form reads the file from the directory of the executable, so the format has to stay readable
    /// for a file that a user edited by hand.
    /// </summary>
    [TestMethod]
    public void WriteDataToXmlFileWritesAnIndentedUtf8Document()
    {
        var file = this.GetTestFileName();

        this.importExport.WriteDataToXmlFile(TestDataProvider.GetBlacklistModel(), file);
        var content = File.ReadAllText(file);

        StringAssert.StartsWith(content, "<?xml version=\"1.0\" encoding=\"utf-8\"?>");
        StringAssert.Contains(content, "<BlacklistModel");
        StringAssert.Contains(content, "\r\n    <Blacklists>");
        StringAssert.Contains(content, "<Name>Software</Name>");
    }

    /// <summary>
    /// Checks whether a missing file is reported instead of returning an empty model. Both forms check
    /// <see cref="File.Exists(string)"/> before they load, so the exception only shows up if that check is
    /// dropped.
    /// </summary>
    [TestMethod]
    public void LoadConfigFromAMissingFileThrowsAFileNotFoundException()
    {
        var file = Path.Combine(this.testDirectory, "Missing.xml");

        Assert.ThrowsExactly<FileNotFoundException>(() => this.importExport.LoadConfigFromXmlFile(file));
    }

    /// <summary>
    /// Gets the name of the blacklist file of the running test.
    /// </summary>
    /// <returns>The full path of the blacklist file.</returns>
    private string GetTestFileName()
    {
        return Path.Combine(this.testDirectory, "Blacklist.xml");
    }
}
