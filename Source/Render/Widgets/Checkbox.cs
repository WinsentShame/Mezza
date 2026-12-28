using System.Numerics;
using Native.Overlay;

namespace Mezza;

public static class Checkbox
{
    public const float row_height = 26f;
    private const float box_size = 14f;

    public static bool Draw(string id, string label, Vector2 pos, float width, ref bool value)
    {
        nint draw = ImGui.GetWindowDrawList();

        ImGui.SetCursorScreenPos(pos.X, pos.Y);
        bool pressed = ImGui.InvisibleButton("##checkbox_" + id, new Vector2(width, row_height));
        bool hovered = ImGui.IsItemHovered();

        if (pressed)
            value = !value;

        float anim = WidgetStyle.Animate("checkbox_" + id, value ? 1f : 0f, 22f);
        float hover_anim = WidgetStyle.Animate("checkbox_hover_" + id, hovered ? 1f : 0f, 22f);

        Vector2 box_min = new Vector2(pos.X, pos.Y + (row_height - box_size) * 0.5f);
        Vector2 box_max = new Vector2(box_min.X + box_size, box_min.Y + box_size);

        ImGui.AddRectFilled(draw, box_min, box_max, WidgetStyle.Mix(WidgetStyle.panel, WidgetStyle.accent, anim), 2f);
        ImGui.AddRect(draw, box_min, box_max, WidgetStyle.Mix(WidgetStyle.text_mute, WidgetStyle.accent, hover_anim), 2f, 0, 1f);

        if (anim > 0.05f)
        {
            float cx = (box_min.X + box_max.X) * 0.5f;
            float cy = (box_min.Y + box_max.Y) * 0.5f;
            uint tick = WidgetStyle.WithAlpha(WidgetStyle.background, anim);

            ImGui.AddLine(draw, new Vector2(cx - 3.5f, cy), new Vector2(cx - 1f, cy + 2.5f), tick, 1.8f);
            ImGui.AddLine(draw, new Vector2(cx - 1f, cy + 2.5f), new Vector2(cx + 3.5f, cy - 2.5f), tick, 1.8f);
        }

        Vector2 text_size = ImGui.CalcTextSize(label, false, 0f);
        ImGui.AddText(draw, new Vector2(pos.X + box_size + 10f, pos.Y + (row_height - text_size.Y) * 0.5f), WidgetStyle.Mix(WidgetStyle.text_dim, WidgetStyle.text, anim), label);

        return pressed;
    }
}
