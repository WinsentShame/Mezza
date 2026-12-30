using Native.Overlay;

namespace Mezza;

public static class Binds
{
    private static readonly bool[] prev = new bool[256];

    public static string? listening;

    public static void Tick()
    {
        for (int vk = 1; vk < 256; vk++)
        {
            bool down = (Win32.GetAsyncKeyState(vk) & 0x8000) != 0;
            bool pressed = down && !prev[vk];
            prev[vk] = down;

            if (!pressed)
                continue;

            if (listening != null)
            {
                MezModule? module = ModuleManager.Get(listening);

                if (module != null)
                    module.bind = vk == 0x1B ? 0 : vk;

                listening = null;
                continue;
            }

            for (int i = 0; i < ModuleManager.modules.Count; i++)
            {
                MezModule module = ModuleManager.modules[i];

                if (module.bindable && module.bind == vk)
                    module.Toggle();
            }
        }
    }

    public static string KeyName(int vk)
    {
        if (vk >= 0x30 && vk <= 0x39) return ((char)vk).ToString();
        if (vk >= 0x41 && vk <= 0x5A) return ((char)vk).ToString();

        switch (vk)
        {
            case 0x01: return "LMB";
            case 0x02: return "RMB";
            case 0x04: return "MMB";
            case 0x10: return "Shift";
            case 0x11: return "Ctrl";
            case 0x12: return "Alt";
            case 0x20: return "Space";
            case 0x0D: return "Enter";
            case 0x1B: return "Escape";
        }

        return "0x" + vk.ToString("X2");
    }
}
