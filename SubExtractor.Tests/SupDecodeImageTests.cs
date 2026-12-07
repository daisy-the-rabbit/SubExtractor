using System.Runtime.InteropServices;
using DvdSubOcr;

namespace SubExtractor.Tests;

public class SupDecodeImageTests
{
    static IList<OdsData> Object(int width, int height, byte[] rle)
    {
        return [new OdsData { Size = new Size(width, height), Fragment = new ImageObjectFragment { ImageBuffer = rle } }];
    }

    [Fact]
    public void DecodesRowsAtTheObjectOffset()
    {
        // A 3x2 object placed one byte right of a bitmap with stride 8.
        const int stride = 8;
        byte[] bitmap = new byte[2 * stride];
        byte[] rle = [1, 2, 3, 0, 0, 4, 5, 6, 0, 0];
        GCHandle pin = GCHandle.Alloc(bitmap, GCHandleType.Pinned);
        try
        {
            SupDecoder.DecodeImage(new PcsObject(), Object(3, 2, rle), new int[256], pin.AddrOfPinnedObject() + 1, stride);
        }
        finally
        {
            pin.Free();
        }

        Assert.Equal(new byte[] { 0, 1, 2, 3, 0, 0, 0, 0, 0, 4, 5, 6, 0, 0, 0, 0 }, bitmap);
    }

    [Fact]
    public void WrappedRowOffsetDoesNotWritePastTheBitmap()
    {
        // A 1x1 object 8192 bytes right of the origin of a one-row bitmap with stride 2^20 - 1.
        // 4097 end-of-line codes move to row 4097; 4097 * stride wraps to stride - 4096 in 32-bit
        // arithmetic, which is past the end of the bitmap but inside an h * stride span.
        const int stride = (1 << 20) - 1;
        const int objectOffset = 8192;
        const byte guard = 0xAA;
        byte[] memory = new byte[stride + objectOffset];
        Array.Fill(memory, guard, stride, objectOffset);

        List<byte> rle = [];
        for (int line = 0; line < 4097; line++)
        {
            rle.AddRange([0, 0]);
        }
        rle.Add(5);

        GCHandle pin = GCHandle.Alloc(memory, GCHandleType.Pinned);
        try
        {
            Record.Exception(() => SupDecoder.DecodeImage(new PcsObject(), Object(1, 1, rle.ToArray()),
                new int[256], pin.AddrOfPinnedObject() + objectOffset, stride));
        }
        finally
        {
            pin.Free();
        }

        Assert.All(memory.AsSpan(stride).ToArray(), b => Assert.Equal(guard, b));
    }
}
