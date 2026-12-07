using System.IO;
using System.Text;
using DvdSubOcr;

namespace SubExtractor.Tests;

public class SupPaletteTests
{
    static void Segment(MemoryStream stream, byte type, byte[] body)
    {
        stream.Write([0x50, 0x47, 0, 0, 0, 0, 0, 0, 0, 0, type, (byte)(body.Length >> 8), (byte)body.Length]);
        stream.Write(body);
    }

    static void Picture(MemoryStream stream, byte compositionState, bool paletteUpdate, byte alpha, byte luma)
    {
        Segment(stream, 0x16, [0, 16, 0, 16, 0x10, 0, 0, compositionState, (byte)(paletteUpdate ? 0x80 : 0), 0, 1,
            0, 0, 0, 0, 0, 0, 0, 0]);
        Segment(stream, 0x14, [0, 0, 1, luma, 128, 128, alpha]);
        Segment(stream, 0x15, [0, 0, 0, 0xC0, 0, 0, 5, 0, 1, 0, 1, 1]);
        Segment(stream, 0x80, []);
    }

    [Fact]
    public void PaletteHistoryKeepsItsMeaning()
    {
        MemoryStream stream = new MemoryStream();
        Picture(stream, 0x80, false, alpha: 200, luma: 100);
        Picture(stream, 0x00, false, alpha: 50, luma: 150);  // fade: alpha stays 200, colour changes
        Picture(stream, 0x00, true, alpha: 255, luma: 200);  // palette update replaces the previous entry
        Picture(stream, 0x00, false, alpha: 40, luma: 60);   // fade on top of the replacement
        stream.Position = 0;

        IList<PcsData> pictures = BluRaySupParser.ParseBluRaySup(stream, new StringBuilder());

        Assert.Equal(4, pictures.Count);
        Assert.Equal(new[] { 200, 200, 255, 255 }, pictures.Select(p => p.Palette.GetAlpha(1)));
        Assert.Equal(new[] { 100, 150, 200, 60 }, pictures.Select(p => p.Palette.GetYCbCr(1)[0]));
    }
}
