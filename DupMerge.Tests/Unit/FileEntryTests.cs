using Classes;

namespace DupMerge.Tests.Unit;

/// <summary>
/// Block-wise stream comparison: the last block of a file is usually only partly filled,
/// and must be read with the bytes that are left instead of a full block (issue #2).
/// </summary>
[TestFixture]
[Category("Unit")]
public class FileEntryTests {
  private const int BLOCK_SIZE = 16;

  private static readonly BufferPool _pool = new(BLOCK_SIZE);

  private static byte[] _CreateContent(int length) => Enumerable.Range(0, length).Select(i => (byte)(i * 7 + 3)).ToArray();

  private static bool _Compare(byte[] source, byte[] comparison) {
    using var sourceStream = new MemoryStream(source, false);
    using var comparisonStream = new MemoryStream(comparison, false);
    return FileEntry.AreStreamsEqual(sourceStream, comparisonStream, _pool);
  }

  // empty, 1 byte, block-1, block, block+1, several full blocks, several blocks plus a partial one
  [TestCase(0)]
  [TestCase(1)]
  [TestCase(BLOCK_SIZE - 1)]
  [TestCase(BLOCK_SIZE)]
  [TestCase(BLOCK_SIZE + 1)]
  [TestCase(3 * BLOCK_SIZE)]
  [TestCase(3 * BLOCK_SIZE + 1)]
  public void AreStreamsEqual_GivenSameContent_ReturnsTrue(int length) {
    var content = _CreateContent(length);

    Assert.That(_Compare(content, (byte[])content.Clone()), Is.True);
  }

  [TestCase(1)]
  [TestCase(BLOCK_SIZE - 1)]
  [TestCase(BLOCK_SIZE)]
  [TestCase(BLOCK_SIZE + 1)]
  [TestCase(3 * BLOCK_SIZE + 1)]
  public void AreStreamsEqual_GivenDifferenceInLastByte_ReturnsFalse(int length) {
    var source = _CreateContent(length);
    var comparison = (byte[])source.Clone();
    comparison[^1] ^= 0xFF;

    Assert.That(_Compare(source, comparison), Is.False);
  }

  [TestCase(BLOCK_SIZE + 1)]
  [TestCase(3 * BLOCK_SIZE + 1)]
  public void AreStreamsEqual_GivenDifferenceInFirstByte_ReturnsFalse(int length) {
    var source = _CreateContent(length);
    var comparison = (byte[])source.Clone();
    comparison[0] ^= 0xFF;

    Assert.That(_Compare(source, comparison), Is.False);
  }

  [Test]
  public void AreStreamsEqual_GivenDifferenceInAMiddleBlock_ReturnsFalse() {
    var source = _CreateContent(3 * BLOCK_SIZE + 5);
    var comparison = (byte[])source.Clone();
    comparison[BLOCK_SIZE + BLOCK_SIZE / 2] ^= 0xFF;

    Assert.That(_Compare(source, comparison), Is.False);
  }

  [TestCase(0, 1)]
  [TestCase(BLOCK_SIZE, BLOCK_SIZE + 1)]
  [TestCase(BLOCK_SIZE + 1, BLOCK_SIZE)]
  public void AreStreamsEqual_GivenDifferentLengthsWithSamePrefix_ReturnsFalse(int sourceLength, int comparisonLength) {
    var longer = _CreateContent(Math.Max(sourceLength, comparisonLength));

    Assert.That(_Compare(longer.Take(sourceLength).ToArray(), longer.Take(comparisonLength).ToArray()), Is.False);
  }

  [Test]
  public void AreStreamsEqual_GivenStreamsNotAtStart_ComparesWholeContent() {
    var content = _CreateContent(BLOCK_SIZE + 3);
    using var source = new MemoryStream(content, false) { Position = 5 };
    using var comparison = new MemoryStream((byte[])content.Clone(), false) { Position = BLOCK_SIZE };

    Assert.That(FileEntry.AreStreamsEqual(source, comparison, _pool), Is.True);
  }
}
