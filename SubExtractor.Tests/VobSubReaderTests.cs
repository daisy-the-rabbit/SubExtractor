using System.Diagnostics;
using System.IO;
using System.Text;
using DvdNavigatorCrm;

namespace SubExtractor.Tests;

public class VobSubReaderTests
{
    sealed class CountingStorage : ISubtitleStorage
    {
        public int Packets { get; private set; }

        public void AddHeader(string dvdDirectoryPath, int ifoNumber, int trackNumber, int angle) { }
        public void AddVideoAudioInfo(VideoAttributes video, IList<AudioStreamItem> audio) { }
        public void AddPalette(IList<int> yuvColors) { }
        public void AddStream(int streamId, SubpictureAttributes subAttributes) { }
        public void AddSubtitlePacket(int streamId, byte[] buffer, int offset, int length, double pts) => this.Packets++;
        public void AddCellStartOffsets(double previousPtsOffset, SaverCellType cellType, long filePosition, double firstCellPts, double firstAudioPts, double firstVideoPts) { }
        public void Close() { }
    }

    [Fact]
    public void ManyTimestampsDoNotRescanTheWholeFile()
    {
        // One subtitle packet that claims 65535 bytes, followed by 50000 padding packets.
        // Every timestamp points at it, so each one used to scan to the end of the file.
        string folder = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(folder);
        try
        {
            using (FileStream sub = File.Create(Path.Combine(folder, "test.sub")))
            {
                sub.Write([0, 0, 1, 0xBA, 0x44, 0, 4, 0, 4, 1, 1, 0x89, 0xC3, 0xF8]);
                sub.Write([0, 0, 1, 0xBD, 0, 8, 0x81, 0, 0, 0x20, 0xFF, 0xFF, 0, 0]);
                for (int padding = 0; padding < 50000; padding++)
                {
                    sub.Write([0, 0, 1, 0xBE, 0, 0]);
                }
            }
            StringBuilder index = new StringBuilder("id: en, index: 0\n");
            for (int timestamp = 0; timestamp < 5000; timestamp++)
            {
                index.Append("timestamp: 00:00:01:000, filepos: 000000000\n");
            }
            string indexPath = Path.Combine(folder, "test.idx");
            File.WriteAllText(indexPath, index.ToString());

            CountingStorage storage = new CountingStorage();
            Stopwatch timer = Stopwatch.StartNew();
            VobSubReader.ReadSubs(indexPath, storage);

            Assert.Equal(0, storage.Packets);
            Assert.True(timer.Elapsed < TimeSpan.FromSeconds(2), $"took {timer.Elapsed}");
        }
        finally
        {
            Directory.Delete(folder, true);
        }
    }
}
