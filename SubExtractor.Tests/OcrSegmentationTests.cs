using System.Diagnostics;
using System.Runtime.InteropServices;
using DvdSubExtractor;
using DvdSubOcr;

namespace SubExtractor.Tests;

public class OcrSegmentationTests
{
    static byte[] Solid(int width, int height)
    {
        byte[] data = new byte[width * height];
        Array.Fill(data, (byte)1);
        return data;
    }

    [Fact]
    public void BlockAtTheMaximumWidthIsEncoded()
    {
        IList<BlockEncode> blocks = new ContiguousEncode(Solid(996, 1), 0, 996, 1, 996).FindEncodes([1], null);

        BlockEncode block = Assert.Single(blocks);
        Assert.Equal(996, block.Width);
    }

    [Theory]
    [InlineData(1000)]
    [InlineData(4092)]
    public void BlockTooWideForTheWidthPrefixIsSkipped(int width)
    {
        IList<BlockEncode> blocks = new ContiguousEncode(Solid(width, 1), 0, width, 1, width).FindEncodes([1], null);

        Assert.Empty(blocks);
    }

    [Fact]
    public void SeparatePixelGroupsBecomeSections()
    {
        byte[] data = new byte[200 * 20];
        data[5 * 200 + 10] = 1;
        data[5 * 200 + 150] = 1;

        IList<RectangleWithColors> sections = new ContiguousEncode(data, 0, 200, 20, 200).FindSections([1], false);

        Assert.Equal(2, sections.Count);
    }

    [Fact]
    public void ScatteredPixelGridIsRejectedQuickly()
    {
        // Pixels 33 x 7 apart never merge, which made section finding quadratic.
        const int size = 1024;
        byte[] data = new byte[size * size];
        for (int y = 0; y < size; y += 7)
        {
            for (int x = 0; x < size; x += 33)
            {
                data[y * size + x] = 1;
            }
        }

        Stopwatch timer = Stopwatch.StartNew();
        IList<RectangleWithColors> sections = new ContiguousEncode(data, 0, size, size, size).FindSections([1], false);

        Assert.Empty(sections);
        Assert.True(timer.Elapsed < TimeSpan.FromSeconds(5), $"took {timer.Elapsed}");
    }

    [Fact]
    public void SectionBelowTheTopIsEncodedFromItsOwnRows()
    {
        // An L shape at (30, 25) in a 64x40 bitmap; the section copy must start at row 25.
        Color[] palette = new Color[16];
        palette[1] = Color.White;
        using SubtitleBitmap bitmap = new SubtitleBitmap(0, 0, 64, 40, 0, 1000, palette, false);
        byte[] pixels = new byte[bitmap.Stride * 40];
        byte[] glyph = new byte[8 * 8];
        for (int y = 0; y < 8; y++)
        {
            for (int x = 0; x < 5; x++)
            {
                if ((x == 0) || (y == 7))
                {
                    pixels[(25 + y) * bitmap.Stride + 30 + x] = 1;
                    glyph[y * 8 + x] = 1;
                }
            }
        }
        Marshal.Copy(pixels, 0, bitmap.Data, pixels.Length);

        RectangleWithColors section = Assert.Single(
            new ContiguousEncode(pixels, 0, 64, 40, bitmap.Stride).FindSections([1], false));
        OcrRectangle ocrRectangle = new OcrRectangle(bitmap, Point.Empty, new OcrMap(), 0,
            section.Rectangle, section.ColorIndexes, false);

        string expected = Assert.Single(new ContiguousEncode(glyph, 0, 5, 8, 8).FindEncodes([1], null)).FullEncode;
        Assert.Equal(expected, Assert.Single(ocrRectangle.Blocks).FullEncode);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AutomaticSplitOfALargeBlockReturnsQuickly(bool isHighDef)
    {
        BlockEncode block = Assert.Single(new ContiguousEncode(Solid(600, 600), 0, 600, 600, 600).FindEncodes([1], null));
        CharacterSplit split = new CharacterSplit(block, new OcrMap(), 0);

        Stopwatch timer = Stopwatch.StartNew();
        bool found = split.AutoTestSplits(new CharacterSplit.SplitResult(), true, isHighDef);

        Assert.False(found);
        Assert.True(timer.Elapsed < TimeSpan.FromSeconds(5), $"took {timer.Elapsed}");
    }
}
