using Mezza;
using Native.Overlay;
using System.Runtime.InteropServices;

public static class Fonts
{
    public static nint main;
    public static nint logo;

    public static void Load()
    {
        Stream? stream = null;

        foreach (string name in typeof(Fonts).Assembly.GetManifestResourceNames())
        {
            if (name.EndsWith("SchuelerSuperHyperXPDXPlus.ttf", StringComparison.OrdinalIgnoreCase))
            {
                stream = typeof(Fonts).Assembly.GetManifestResourceStream(name);
                break;
            }
        }

        if (stream == null)
        {
            Log.Error("font resource not found");
            return;
        }

        byte[] data = new byte[stream.Length];
        stream.ReadExactly(data);
        stream.Dispose();

        nint atlas = ImFontAtlas.Create();
        main = AddFont(atlas, data);
        logo = AddFont(atlas, data);
        ImGui.RegisterFontAtlas(atlas);

        if (main == 0)
            Log.Error("font load failed");
    }

    private static nint AddFont(nint atlas, byte[] data)
    {
        nint buffer = ImGui.MemAlloc((nuint)data.Length);
        Marshal.Copy(data, 0, buffer, data.Length);
        return ImFontAtlas.AddFontFromMemoryTTF(atlas, buffer, data.Length, 0f, 0, ImFontAtlas.GetGlyphRangesCyrillic(atlas));
    }
}
