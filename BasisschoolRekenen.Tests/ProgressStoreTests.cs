using System.Text.Json;
using BasisschoolRekenen_WinUI;

namespace BasisschoolRekenen.Tests;

[TestClass]
public sealed class ProgressStoreTests
{
    /// <summary>
    /// Checks that progress can be saved and loaded, including files from older versions.
    /// </summary>
    [TestMethod]
    public void ProgressIsSavedAndLoadedAndOlderFilesRemainReadable()
    {
        var file = Path.Combine(Path.GetTempPath(), $"basisschool-rekenen-test-{Guid.NewGuid():N}.json");
        try
        {
            Assert.AreEqual(0, ProgressStore.Load(file).Stars);
            File.WriteAllText(file, """{"CompletedRounds":2,"CorrectFirstTime":15}""");
            var old = ProgressStore.Load(file);
            Assert.AreEqual(2, old.CompletedRounds);
            Assert.AreEqual(0, old.Stars);
            old.Stars = 3;
            ProgressStore.Save(file, old);
            var saved = ProgressStore.Load(file);
            Assert.AreEqual(2, saved.CompletedRounds);
            Assert.AreEqual(15, saved.CorrectFirstTime);
            Assert.AreEqual(3, saved.Stars);
        }
        finally
        {
            File.Delete(file);
        }
    }

    /// <summary>
    /// Checks that invalid progress is reported instead of being replaced.
    /// </summary>
    [TestMethod]
    public void InvalidProgressIsReportedRatherThanReplaced()
    {
        var file = Path.Combine(Path.GetTempPath(), $"basisschool-rekenen-test-{Guid.NewGuid():N}.json");
        try
        {
            File.WriteAllText(file, "not json");
            Assert.ThrowsExactly<JsonException>(() => ProgressStore.Load(file));
            Assert.AreEqual("not json", File.ReadAllText(file));
        }
        finally
        {
            File.Delete(file);
        }
    }
}
