using System.Numerics;
using Native.Overlay;

namespace Mezza;

public static class Button
{
    public const float height = 24f;

    public static bool Draw(string id, string label, Vector2 pos, float width)
    {
        nint draw = ImGui.GetWindowDrawList();

        ImGui.SetCursorScreenPos(pos.X, pos.Y);
        bool pressed = ImGui.InvisibleButton("##button_" + id, new Vector2(width, height));
        bool hovered = ImGui.IsItemHovered();

        float hover_anim = WidgetStyle.Animate("button_" + id, hovered ? 1f : 0f, 20f);

        ImGui.AddRectFilled(draw, pos, new Vector2(pos.X + width, pos.Y + height), WidgetStyle.Mix(WidgetStyle.control, WidgetStyle.control_hover, hover_anim), 2f);
        ImGui.AddRect(draw, pos, new Vector2(pos.X + width, pos.Y + height), WidgetStyle.Mix(WidgetStyle.control_hover, WidgetStyle.accent, hover_anim), 2f, 0, 1f);

        WidgetStyle.TextCentered(draw, pos, new Vector2(pos.X + width, pos.Y + height), WidgetStyle.Mix(WidgetStyle.text_dim, WidgetStyle.text, hover_anim), label);

        return pressed;
    }
}
