using System.Collections.Generic;
using System.Diagnostics;
using System.Numerics;
using Native.Overlay;

namespace Mezza;

public static class WidgetStyle
{
    public const uint accent = 0xFFF56C4A;
    public const uint accent_soft = 0x40F56C4A;
    public const uint background = 0xFF1A1818;
    public const uint sidebar = 0xFF1A1818;
    public const uint panel = 0xFF181816;
    public const uint panel_border = 0xFF6E4836;
    public const uint card = 0xFF2E2A2A;
    public const uint card_hover = 0xFF262222;
    public const uint control = 0xFF262323;
    public const uint control_hover = 0xFF332E2E;
    public const uint border = 0xFF2C2828;
    public const uint text = 0xFFDCD8D8;
    public const uint text_dim = 0xFF908A8A;
    public const uint text_mute = 0xFF605A5A;

    public const float row_height = 30f;

    public static float delta_time = 1f / 60f;
    private static long last_tick;
    private static readonly Dictionary<string, float> animations = new();

    public static void BeginFrame()
    {
        long now = Stopwatch.GetTimestamp();

        if (last_tick == 0)
            last_tick = now;

        float dt = (float)((now - last_tick) / (double)Stopwatch.Frequency);
        last_tick = now;

        if (dt <= 0f) dt = 1f / 60f;
        if (dt > 0.1f) dt = 0.1f;

        delta_time = dt;
    }

    public static float Approach(float current, float target, float speed)
    {
        float factor = 1f - MathF.Exp(-speed * delta_time);
        return current + (target - current) * factor;
    }

    public static float Animate(string id, float target, float speed)
    {
        if (!animations.TryGetValue(id, out float value))
            value = target;

        value = Approach(value, target, speed);
        animations[id] = value;
        return value;
    }

    public static uint Mix(uint from, uint to, float t)
    {
        if (t <= 0f) return from;
        if (t >= 1f) return to;

        Vector4 a = ImGui.ColorConvertU32ToFloat4(from);
        Vector4 b = ImGui.ColorConvertU32ToFloat4(to);

        return ImGui.ColorConvertFloat4ToU32(new Vector4(
            a.X + (b.X - a.X) * t,
            a.Y + (b.Y - a.Y) * t,
            a.Z + (b.Z - a.Z) * t,
            a.W + (b.W - a.W) * t));
    }

    public static uint WithAlpha(uint color, float alpha)
    {
        if (alpha <= 0f) return 0;
        if (alpha >= 1f) return color;

        uint a = (uint)(((color >> 24) & 0xFF) * alpha);
        return (color & 0x00FFFFFF) | (a << 24);
    }

    public static uint Rgba(byte r, byte g, byte b, byte a = 255)
    {
        return (uint)((a << 24) | (b << 16) | (g << 8) | r);
    }

    public static void TextCentered(nint draw, Vector2 min, Vector2 max, uint color, string text)
    {
        Vector2 size = ImGui.CalcTextSize(text, false, 0f);
        ImGui.AddText(draw, new Vector2(min.X + (max.X - min.X - size.X) * 0.5f, min.Y + (max.Y - min.Y - size.Y) * 0.5f), color, text);
    }
}
