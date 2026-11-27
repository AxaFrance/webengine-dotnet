using System.Text.Json;
using ModelContextProtocol.Protocol;

namespace AxaFrance.WebEngine.Mcp.Extensions;

/// <summary>
/// Builds an MCP tool result containing the screenshot image plus dimension metadata.
/// Dimensions are read from the PNG IHDR header, so no imaging library is required.
/// </summary>
internal static class ScreenshotContent
{
    public static IEnumerable<ContentBlock> Create(byte[] pngBytes, string sessionId, string surface)
    {
        var (width, height) = ReadPngSize(pngBytes);
        var metadata = new
        {
            sessionId,
            surface,
            format = "png",
            original = new { width, height },
            delivered = new { width, height },
            scale = 1.0,
            resized = false,
            note = "The image is returned at the original resolution. Snapshot bounds use the same coordinates as the image."
        };

        return
        [
            ImageContentBlock.FromBytes(pngBytes, "image/png"),
            new TextContentBlock { Text = JsonSerializer.Serialize(metadata) }
        ];
    }

    private static (int Width, int Height) ReadPngSize(byte[] bytes)
    {
        if (bytes.Length < 24
            || bytes[0] != 0x89 || bytes[1] != (byte)'P' || bytes[2] != (byte)'N' || bytes[3] != (byte)'G')
        {
            return (0, 0);
        }

        var width = (int)((uint)bytes[16] << 24 | (uint)bytes[17] << 16 | (uint)bytes[18] << 8 | bytes[19]);
        var height = (int)((uint)bytes[20] << 24 | (uint)bytes[21] << 16 | (uint)bytes[22] << 8 | bytes[23]);
        return (width, height);
    }
}
