using System.Runtime.InteropServices;
using Native.Overlay;

namespace Mezza;

public static unsafe class Entry
{
    private static readonly Overlay overlay = new();
    private static bool menu_open = true;
    private static bool insert_down;

    [UnmanagedCallersOnly(EntryPoint = "DllProcessAttach")]
    public static void Main(nint h_module)
    {
        while (true)
        {
            if (Jni.Attach())
            {
                JObject* mc = new Minecraft.GetMinecraft().Current;

                if (mc != null)
                    break;
            }

            Thread.Sleep(200);
        }

        ModuleManager.Init();

        overlay.Draw = Draw;
        overlay.Setup = Setup;
        overlay.Start(h_module);
        Jni.vm->Functions->DetachCurrentThread(Jni.vm);
    }


    private static void Setup(nint io)
    {
        ImGuiIO.SetIniFilename(io, 0);
        Fonts.Load();
    }

    private static void Draw()
    {
        if (Jni.env == null)
            Jni.Attach();

        ModuleManager.Tick();
        Binds.Tick();

        bool insert = (Win32.GetAsyncKeyState(0x2D) & 0x8000) != 0;

        if (insert && !insert_down)
            menu_open = !menu_open;

        insert_down = insert;

        ImGuiIO.SetMouseDrawCursor(ImGui.GetIO(), menu_open);
        ImGui.SetNextFrameWantCaptureMouse(menu_open);
        WndProcHook.Enabled = menu_open;
        WndProcHook.CaptureAllMouse = menu_open;

        if (Fonts.main != 0)
        {
            ImGui.PushFont(Fonts.main);
            ImGui.SetCurrentFont(Fonts.main, 15f, 15f);
        }

        ModuleManager.Render(ImGui.GetForegroundDrawList());

        if (menu_open)
        {
            Menu.Draw();
            ArrayList.ProcessDrag();
        }

        if (Fonts.main != 0)
            ImGui.PopFont();
    }
}
