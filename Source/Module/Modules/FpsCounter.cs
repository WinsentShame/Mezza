using System.Numerics;
using Native.Overlay;

namespace Mezza;

public sealed class FpsCounter : MezModule
{
    private const float padding = 6f;

    public readonly CheckboxSetting enabled_setting;
    public readonly TrackbarSetting font_size_setting;
    public readonly TrackbarSetting opacity_setting;
    public readonly TrackbarSetting x_setting;
    public readonly TrackbarSetting y_setting;

    private static int frames;
    private static long last_tick;
    private static int fps;

    public FpsCounter() : base("FpsCounter", ModuleCategory.visuals)
    {
        enabled_setting = new CheckboxSetting("Enabled", true);
        font_size_setting = new TrackbarSetting("Font Size", 15f, 8f, 30f, "0");
        opacity_setting = new TrackbarSetting("Opacity", 100f, 1f, 100f, "0");
        x_setting = new TrackbarSetting("X", 1f, 0f, 100f, "0");
        y_setting = new TrackbarSetting("Y", 1f, 0f, 100f, "0");

        AddSetting(enabled_setting);
        AddSetting(font_size_setting);
        AddSetting(opacity_setting);
        AddSetting(x_setting);
        AddSetting(y_setting);
    }

    public override void OnRender(nint draw)
    {
        long now = Environment.TickCount64;

        frames++;

        if (last_tick == 0)
            last_tick = now;

        long elapsed = now - last_tick;

        if (elapsed >= 500)
        {
            fps = (int)(frames * 1000L / elapsed);
            frames = 0;
            last_tick = now;
        }

        float font_size = font_size_setting.value;

        bool pushed = Fonts.main != 0;

        if (pushed)
        {
            ImGui.PushFont(Fonts.main);
            ImGui.SetCurrentFont(Fonts.main, font_size, font_size);
        }

        string text = $"{fps} FPS";
        Vector2 size = ImGui.CalcTextSize(text, false, 0f);

        Vector2 center = ImGuiViewport.GetCenter(ImGui.GetMainViewport());
        float screen_w = center.X * 2f;
        float screen_h = center.Y * 2f;

        float x = screen_w * (x_setting.value / 100f);
        float y = screen_h * (y_setting.value / 100f);

        float width = size.X + padding * 2f;
        float height = size.Y + padding * 2f;

        if (x + width > screen_w)
            x = screen_w - width;

        if (y + height > screen_h)
            y = screen_h - height;

        ImGui.SetNextWindowPos(new Vector2(x, y), ImGuiCond.Always);
        ImGui.SetNextWindowSize(new Vector2(width, height), ImGuiCond.Always);

        ImGui.PushStyleVarVec(ImGuiStyleVar.WindowPadding, new Vector2(0f, 0f));
        ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0f);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding, 0f);
        ImGui.PushStyleColorU32(ImGuiCol.WindowBg, 0);

        bool open = ImGui.Begin("##fps", ImGuiWindow.NoTitleBar | ImGuiWindow.NoResize | ImGuiWindow.NoCollapse | ImGuiWindow.NoMove | ImGuiWindow.NoScrollbar | ImGuiWindow.NoScrollWithMouse | ImGuiWindow.NoSavedSettings | ImGuiWindow.NoFocusOnAppearing | ImGuiWindow.NoNav);

        if (open)
        {
            nint fps_draw = ImGui.GetWindowDrawList();
            float opacity = opacity_setting.value / 100f;
            uint bg = WidgetStyle.WithAlpha(WidgetStyle.panel, opacity);
            uint fg = WidgetStyle.WithAlpha(WidgetStyle.accent, opacity);

            ImGui.AddRectFilled(fps_draw, new Vector2(x, y), new Vector2(x + width, y + height), bg, 2f);
            ImGui.AddText(fps_draw, new Vector2(x + padding, y + padding), fg, text);
        }

        ImGui.End();

        ImGui.PopStyleColor(1);
        ImGui.PopStyleVar(3);

        if (pushed)
            ImGui.PopFont();
    }





}
