using Native.Overlay;
using System.Numerics;

namespace Mezza;

public static class Trackbar
{
    public const float height = 42f;

    private static readonly Dictionary<string, float> shown_values = new();

    public static bool Draw(string id, string label, Vector2 pos, float width, ref float value, float min, float max, string? display = null)
    {
        nint draw = ImGui.GetWindowDrawList();

        ImGui.AddText(draw, pos, WidgetStyle.text, label);

        string value_text = display ?? value.ToString("0.##");
        Vector2 value_size = ImGui.CalcTextSize(value_text, false, 0f);
        ImGui.AddText(draw, new Vector2(pos.X + width - value_size.X, pos.Y), WidgetStyle.text_dim, value_text);

        float track_y = pos.Y + 26f;
        float pad = 6f;
        float x0 = pos.X + pad;
        float x1 = pos.X + width - pad;

        ImGui.SetCursorScreenPos(pos.X, track_y - 10f);
        ImGui.InvisibleButton("##trackbar_" + id, new Vector2(width, 20f));
        bool active = ImGui.IsItemActive();
        bool hovered = ImGui.IsItemHovered();

        bool changed = false;
        if (active)
        {
            float t = (ImGui.GetMousePos().X - x0) / (x1 - x0);
            if (t < 0f) t = 0f;
            if (t > 1f) t = 1f;

            float next = min + t * (max - min);
            if (next != value)
            {
                value = next;
                changed = true;
            }
        }

        if (!shown_values.TryGetValue(id, out float anim))
            anim = value;

        anim = WidgetStyle.Approach(anim, value, 22f);
        shown_values[id] = anim;

        float normalized = (anim - min) / (max - min);
        if (normalized < 0f) normalized = 0f;
        if (normalized > 1f) normalized = 1f;
        float thumb_x = x0 + (x1 - x0) * normalized;

        ImGui.AddRectFilled(draw, new Vector2(x0, track_y - 2f), new Vector2(x1, track_y + 2f), WidgetStyle.control, 2f);
        ImGui.AddRectFilled(draw, new Vector2(x0, track_y - 2f), new Vector2(thumb_x, track_y + 2f), WidgetStyle.accent, 2f);

        if (active || hovered)
            ImGui.AddCircleFilled(draw, new Vector2(thumb_x, track_y), 8f, WidgetStyle.accent_soft);

        ImGui.AddCircleFilled(draw, new Vector2(thumb_x, track_y), 5f, WidgetStyle.accent);

        return changed;
    }
}
