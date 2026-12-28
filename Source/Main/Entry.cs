using System.Runtime.InteropServices;
using Native.Overlay;

namespace Mezza;

public static class Entry
{
    private static readonly Overlay overlay = new();
    private static bool menu_open = true;

    [UnmanagedCallersOnly(EntryPoint = "DllProcessAttach")]
    public static void Main(nint h_module)
    {
        overlay.Draw = Draw;
        overlay.Setup = Setup;
        overlay.Start(h_module);
    }

    private static void Setup(nint io)
    {
        ImGuiIO.SetIniFilename(io, 0);
        Fonts.Load();
    }


    private static void Draw()
    {
        if (ImGui.IsKeyPressed(ImGuiKey.Insert, false))
            menu_open = !menu_open;

        ImGuiIO.SetMouseDrawCursor(ImGui.GetIO(), menu_open);
        ImGui.SetNextFrameWantCaptureMouse(menu_open);
        WndProcHook.CaptureAllMouse = menu_open;

        if (!menu_open)
            return;

        if (Fonts.main != 0)
            ImGui.PushFont(Fonts.main);

        Menu.Draw();

        if (Fonts.main != 0)
            ImGui.PopFont();
    }


}
