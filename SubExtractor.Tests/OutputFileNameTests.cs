using System.IO;
using DvdSubExtractor;

namespace SubExtractor.Tests;

public class OutputFileNameTests
{
    [Theory]
    [InlineData(@"..\..\Escaped\poc")]
    [InlineData("../../Escaped/poc")]
    [InlineData(@"C:\Escaped\poc")]
    [InlineData(@"\\server\share\poc")]
    public void MediaTextCannotLeaveTheOutputFolder(string mediaText)
    {
        string outputDirectory = @"C:\Out";
        string fileName = ExtractData.ToSafeFileName(mediaText) + " Track 1.mpg";

        string fullPath = Path.GetFullPath(Path.Combine(outputDirectory, fileName));

        Assert.Equal(outputDirectory, Path.GetDirectoryName(fullPath));
    }

    [Fact]
    public void OrdinaryNamesAreUnchanged()
    {
        Assert.Equal("MY_MOVIE en", ExtractData.ToSafeFileName("MY_MOVIE en"));
    }
}
