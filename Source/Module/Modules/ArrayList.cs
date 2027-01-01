using System.Numerics;
using Native.Overlay;

namespace Mezza;

public sealed class ArrayList : MezModule
{
    private const float padding = 6f;

    private static readonly List<MezModule> sorted = new();

    public readonly CheckboxSetting enabled_setting;
    public readonly TrackbarSetting font_size_setting;
    public readonly TrackbarSetting opacity_setting;
    public readonly TrackbarSetting x_setting;
    public readonly TrackbarSetting y_setting;

    public ArrayList() : base("ArrayList", ModuleCategory.visuals)
    {
        enabled_setting = new CheckboxSetting("Enabled", true);
        font_size_setting = new TrackbarSetting("Font Size", 15f, 8f, 30f, "0");
        opacity_setting = new TrackbarSetting("Opacity", 100f, 1f, 100f, "0");
        x_setting = new TrackbarSetting("X", 99f, 0f, 100f, "0");
        y_setting = new TrackbarSetting("Y", 1f, 0f, 100f, "0");

        AddSetting(enabled_setting);
        AddSetting(font_size_setting);
        AddSetting(opacity_setting);
        AddSetting(x_setting);
        AddSetting(y_setting);
    }

    public override void OnRender(nint draw)
    {
        sorted.Clear();

        for (int i = 0; i < ModuleManager.modules.Count; i++)
        {
            MezModule module = ModuleManager.modules[i];

            if (module == this || !module.enabled || !module.in_arraylist)
                continue;

            sorted.Add(module);
        }

        if (sorted.Count == 0)
            return;

        float font_size = font_size_setting.value;

        bool pushed = Fonts.main != 0;

        if (pushed)
        {
            ImGui.PushFont(Fonts.main);
            ImGui.SetCurrentFont(Fonts.main, font_size, font_size);
        }

        sorted.Sort((a, b) => ImGui.CalcTextSize(b.name, false, 0f).X.CompareTo(ImGui.CalcTextSize(a.name, false, 0f).X));

        float text_width = 0f;

        for (int i = 0; i < sorted.Count; i++)
        {
            float w = ImGui.CalcTextSize(sorted[i].name, false, 0f).X;
            if (w > text_width) text_width = w;
        }

        float width = text_width + padding * 2f;
        float row_height = font_size + 5f;
        float height = sorted.Count * row_height;

        Vector2 center = ImGuiViewport.GetCenter(ImGui.GetMainViewport());
        float screen_w = center.X * 2f;
        float screen_h = center.Y * 2f;

        float px = screen_w * (x_setting.value / 100f);
        float py = screen_h * (y_setting.value / 100f);

        if (px + width > screen_w)
            px = screen_w - width;

        if (py + height > screen_h)
            py = screen_h - height;

        Vector2 position = new Vector2(px, py);

        ImGui.SetNextWindowPos(position, ImGuiCond.Always);
        ImGui.SetNextWindowSize(new Vector2(width, height), ImGuiCond.Always);

        ImGui.PushStyleVarVec(ImGuiStyleVar.WindowPadding, new Vector2(0f, 0f));
        ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0f);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding, 0f);
        ImGui.PushStyleColorU32(ImGuiCol.WindowBg, 0);

        bool open = ImGui.Begin("##arraylist", ImGuiWindow.NoTitleBar | ImGuiWindow.NoResize | ImGuiWindow.NoCollapse | ImGuiWindow.NoMove | ImGuiWindow.NoScrollbar | ImGuiWindow.NoScrollWithMouse | ImGuiWindow.NoSavedSettings | ImGuiWindow.NoFocusOnAppearing | ImGuiWindow.NoNav);

        if (open)
        {
            nint list_draw = ImGui.GetWindowDrawList();
            float opacity = opacity_setting.value / 100f;
            uint row_color = WidgetStyle.WithAlpha(WidgetStyle.panel, opacity);
            uint text_color = WidgetStyle.WithAlpha(WidgetStyle.accent, opacity);

            for (int i = 0; i < sorted.Count; i++)
            {
                string name = sorted[i].name;
                Vector2 size = ImGui.CalcTextSize(name, false, 0f);
                float row_y = position.Y + i * row_height;
                float row_width = size.X + padding * 2f;
                float row_x = position.X + width - row_width;

                ImGui.AddRectFilled(list_draw, new Vector2(row_x, row_y), new Vector2(row_x + row_width, row_y + row_height - 2f), row_color, 2f);
                ImGui.AddText(list_draw, new Vector2(row_x + padding, row_y + (row_height - 2f - size.Y) * 0.5f + 1f), text_color, name);
            }
        }

        ImGui.End();

        ImGui.PopStyleColor(1);
        ImGui.PopStyleVar(3);

        if (pushed)
            ImGui.PopFont();
    }
}
