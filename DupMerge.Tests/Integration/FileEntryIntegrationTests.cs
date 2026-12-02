using Classes;

namespace DupMerge.Tests.Integration;

/// <summary>
/// <see cref="FileEntry"/> on real files. The block size comes from the disk (usually 1 MiB),
/// so every file here is smaller than one block - the case that failed in issue #2.
/// </summary>
[TestFixture]
[Category("Integration")]
public class FileEntryIntegrationTests {
  private const int MAX_PATH = 260;

  private string _root = null!;

  [SetUp]
  public void SetUp() {
    this._root = Path.Combine(Path.GetTempPath(), $"DupMergeFileEntry_{Guid.NewGuid():N}");
    Directory.CreateDirectory(this._root);
  }

  [TearDown]
  public void TearDown() {
    try {
      Directory.Delete(this._root, true);
    } catch {
      // best effort
    }
  }

  private static byte[] _CreateContent(int length) => Enumerable.Range(0, length).Select(i => (byte)(i * 13 + 1)).ToArray();

  private static FileEntry _CreateEntry(string path, byte[] content) {
    Directory.CreateDirectory(Path.GetDirectoryName(path)!);
    File.WriteAllBytes(path, content);
    return new(new(path));
  }

  // 1 byte, below/at/above the 64-byte SHA-512 threshold, and sizes from the bug report
  [TestCase(1)]
  [TestCase(63)]
  [TestCase(64)]
  [TestCase(65)]
  [TestCase(249)]
  [TestCase(1336)]
  [TestCase(117122)]
  public void Equals_GivenIdenticalFilesSmallerThanOneBlock_ReturnsTrue(int length) {
    var content = _CreateContent(length);
    var first = _CreateEntry(Path.Combine(this._root, "first.bin"), content);
    var second = _CreateEntry(Path.Combine(this._root, "second.bin"), content);

    Assert.That(first.Equals(second), Is.True);
  }

  [TestCase(65)]
  [TestCase(1336)]
  public void Equals_GivenSameSizeFilesDifferingInLastByte_ReturnsFalse(int length) {
    var content = _CreateContent(length);
    var first = _CreateEntry(Path.Combine(this._root, "first.bin"), content);
    content[^1] ^= 0xFF;
    var second = _CreateEntry(Path.Combine(this._root, "second.bin"), content);

    Assert.That(first.Equals(second), Is.False);
  }

  [Test]
  public void Equals_GivenEmptyFiles_ReturnsTrue() {
    var first = _CreateEntry(Path.Combine(this._root, "first.bin"), []);
    var second = _CreateEntry(Path.Combine(this._root, "second.bin"), []);

    Assert.That(first.Equals(second), Is.True);
  }

  [Test]
  public void Equals_GivenIdenticalFilesWithPathsLongerThanMaxPath_ReturnsTrue() {
    var directory = Path.Combine(this._root, new('a', 100), new('b', 100), new('c', 60));
    var content = _CreateContent(1336);
    var firstPath = Path.Combine(directory, "first.tsx");
    var first = _CreateEntry(firstPath, content);
    var second = _CreateEntry(Path.Combine(directory, "second.tsx"), content);

    Assert.That(firstPath.Length, Is.GreaterThan(MAX_PATH), "precondition");
    Assert.That(first.Equals(second), Is.True);
  }
}
