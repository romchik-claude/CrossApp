using Core.Configuration;
using Core.Domain;
using Core.Storage;
using Xunit;

namespace Core.Tests;

public sealed class ConfigTests
{
    [Fact]
    public void ResolveFullPath_RelativeDataPath_IsUnderBaseDirectory()
    {
        var storage = new StorageOptions { DataPath = "data", FileName = "orders.json" };
        string baseDir = Path.Combine(Path.GetTempPath(), "app");

        Assert.Equal(Path.GetFullPath(Path.Combine(baseDir, "data", "orders.json")),
            storage.ResolveFullPath(baseDir));
    }

    [Fact]
    public void ResolveFullPath_AbsoluteDataPath_IsUsedAsIs()
    {
        string root = Path.Combine(Path.GetTempPath(), "x");
        var storage = new StorageOptions { DataPath = root, FileName = "f.json" };

        Assert.Equal(Path.GetFullPath(Path.Combine(root, "f.json")), storage.ResolveFullPath("ignored"));
    }

    [Fact]
    public void FileOrderStore_CorruptFile_ThrowsDomainException()
    {
        string path = Path.Combine(Path.GetTempPath(), $"corrupt-{Guid.NewGuid():N}.json");
        try
        {
            File.WriteAllText(path, "{ broken");
            var store = new FileOrderStore(path);

            Assert.Throws<DomainException>(() => store.List());
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void FileOrderStore_SaveAll_WritesAtomically_NoTmpLeft()
    {
        string path = Path.Combine(Path.GetTempPath(), $"atomic-{Guid.NewGuid():N}.json");
        try
        {
            var store = new FileOrderStore(path);
            store.SaveAll(new[] { Order.Create("ORD-T1", "C-1") });

            Assert.True(File.Exists(path));
            Assert.False(File.Exists(path + ".tmp"));
            Assert.Single(new FileOrderStore(path).List());
        }
        finally
        {
            File.Delete(path);
        }
    }
}
