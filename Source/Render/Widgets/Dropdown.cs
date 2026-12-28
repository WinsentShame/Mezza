using System.Numerics;
using Native.Overlay;

namespace Mezza;

public static class Dropdown
{
    public const float height = 46f;
    private const float box_height = 26f;

    public static bool Draw(string id, string label, Vector2 pos, float width, string[] options, ref int index)
    {
        nint draw = ImGui.GetWindowDrawList();

        ImGui.AddText(draw, pos, WidgetStyle.text_dim, label);

        Vector2 box_pos = new Vector2(pos.X, pos.Y + 18f);

        ImGui.SetCursorScreenPos(box_pos.X, box_pos.Y);
        bool pressed = ImGui.InvisibleButton("##dropdown_" + id, new Vector2(width, box_height));
        bool hovered = ImGui.IsItemHovered();

        float hover_anim = WidgetStyle.Animate("dropdown_hover_" + id, hovered ? 1f : 0f, 22f);

        ImGui.AddRectFilled(draw, box_pos, new Vector2(box_pos.X + width, box_pos.Y + box_height), WidgetStyle.Mix(WidgetStyle.panel, WidgetStyle.control_hover, hover_anim), 3f);
        ImGui.AddRect(draw, box_pos, new Vector2(box_pos.X + width, box_pos.Y + box_height), WidgetStyle.Mix(WidgetStyle.control_hover, WidgetStyle.accent, hover_anim), 3f, 0, 1f);

        string current = options[index];
        Vector2 text_size = ImGui.CalcTextSize(current, false, 0f);
        ImGui.AddText(draw, new Vector2(box_pos.X + 8f, box_pos.Y + (box_height - text_size.Y) * 0.5f), WidgetStyle.text, current);

        float line_x = box_pos.X + width - 14f;
        float line_y = box_pos.Y + box_height * 0.5f;
        for (int i = -1; i <= 1; i++)
            ImGui.AddLine(draw, new Vector2(line_x - 4f, line_y + i * 4f), new Vector2(line_x + 4f, line_y + i * 4f), WidgetStyle.text_mute, 1.2f);

        if (pressed && options.Length > 0)
        {
            index = (index + 1) % options.Length;
            return true;
        }

        return false;
    }
}
