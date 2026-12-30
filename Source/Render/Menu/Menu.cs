using System.Globalization;
using System.Numerics;
using Native.Overlay;

namespace Mezza;

public static class Menu
{
    private const float window_width = 780f;
    private const float window_height = 540f;
    private const float tabs_top = 18f;
    private const float tabs_height = 34f;
    private const float divider_y = 60f;
    private const float content_top = 76f;
    private const float list_width = 152f;

    private static int current_category;
    private static string selected_module = "Auto Clicker";
    private static float content_anim = 1f;

    public static void Draw()
    {
        WidgetStyle.BeginFrame();

        Vector2 screen_center = ImGuiViewport.GetCenter(ImGui.GetMainViewport());

        ImGui.SetNextWindowSize(new Vector2(window_width, window_height), ImGuiCond.Always);
        ImGui.SetNextWindowPos(new Vector2(screen_center.X - window_width * 0.5f, screen_center.Y - window_height * 0.5f), ImGuiCond.Always);

        ImGui.PushStyleVarVec(ImGuiStyleVar.WindowPadding, new Vector2(0f, 0f));
        ImGui.PushStyleVar(ImGuiStyleVar.WindowBorderSize, 0f);
        ImGui.PushStyleVar(ImGuiStyleVar.WindowRounding, 4f);
        ImGui.PushStyleColorU32(ImGuiCol.WindowBg, 0);

        bool open = ImGui.Begin("##mezza", ImGuiWindow.NoTitleBar | ImGuiWindow.NoResize | ImGuiWindow.NoCollapse | ImGuiWindow.NoMove | ImGuiWindow.NoScrollbar | ImGuiWindow.NoScrollWithMouse);

        if (open)
        {
            Vector2 origin = ImGui.GetWindowPos();
            nint draw = ImGui.GetWindowDrawList();

            ImGui.AddRectFilled(draw, origin, new Vector2(origin.X + window_width, origin.Y + window_height), WidgetStyle.background, 4f);

            DrawCategoryTabs(draw, origin);

            content_anim = WidgetStyle.Approach(content_anim, 1f, 18f);
            float content_offset = (1f - content_anim) * 28f;

            ImGui.PushClipRect(
                new Vector2(origin.X, origin.Y + content_top - 2f),
                new Vector2(origin.X + window_width, origin.Y + window_height),
                true);

            DrawModuleList(draw, new Vector2(origin.X + content_offset, origin.Y));
            DrawSettings(draw, new Vector2(origin.X + content_offset, origin.Y));

            ImGui.PopClipRect();
        }

        ImGui.End();

        ImGui.PopStyleColor(1);
        ImGui.PopStyleVar(3);
    }

    private static void DrawCategoryTabs(nint draw, Vector2 origin)
    {
        nint logo_font = Fonts.logo != 0 ? Fonts.logo : Fonts.main;

        if (logo_font != 0)
        {
            ImGui.PushFont(logo_font);
            ImGui.SetCurrentFont(logo_font, 22f, 22f);
        }

        Vector2 logo_size = ImGui.CalcTextSize("MEZZA", false, 0f);
        float logo_x = origin.X + 18f + (list_width - 30f) * 0.5f - logo_size.X * 0.5f;

        ImGui.AddText(draw, new Vector2(logo_x, origin.Y + tabs_top + (tabs_height - logo_size.Y) * 0.5f), WidgetStyle.text_mute, "MEZZA");

        if (logo_font != 0)
            ImGui.PopFont();

        float total_width = 0f;

        for (int i = 0; i < ModuleCategory.all.Length; i++)
        {
            Vector2 text_size = ImGui.CalcTextSize(ModuleCategory.all[i], false, 0f);
            total_width += 24f + text_size.X + 16f;
        }

        total_width += (ModuleCategory.all.Length - 1) * 2f;

        float region_start = logo_x + logo_size.X + 24f;
        float region_end = origin.X + window_width - 18f;
        float x = region_start + (region_end - region_start - total_width) * 0.5f;
        float y = origin.Y + tabs_top;

        for (int i = 0; i < ModuleCategory.all.Length; i++)
        {
            Vector2 text_size = ImGui.CalcTextSize(ModuleCategory.all[i], false, 0f);
            float width = 24f + text_size.X + 16f;

            ImGui.SetCursorScreenPos(x, y);
            if (ImGui.InvisibleButton("##category_" + i, new Vector2(width, tabs_height)))
            {
                if (current_category != i)
                {
                    current_category = i;
                    SelectFirstModule();
                    content_anim = 0f;
                }
            }

            bool active = current_category == i;
            bool hovered = ImGui.IsItemHovered();

            float active_anim = WidgetStyle.Animate("category_active_" + i, active ? 1f : 0f, 16f);
            float hover_anim = WidgetStyle.Animate("category_hover_" + i, hovered ? 1f : 0f, 22f);

            uint color = WidgetStyle.Mix(WidgetStyle.text_dim, WidgetStyle.text, active_anim);
            color = WidgetStyle.Mix(color, WidgetStyle.text, hover_anim * 0.5f);

            DrawCategoryIcon(draw, i, new Vector2(x + 8f, y + tabs_height * 0.5f), color);
            ImGui.AddText(draw, new Vector2(x + 22f, y + (tabs_height - text_size.Y) * 0.5f), color, ModuleCategory.all[i]);

            if (active_anim > 0.01f)
                ImGui.AddRectFilled(draw, new Vector2(x, origin.Y + divider_y - 2f), new Vector2(x + width, origin.Y + divider_y), WidgetStyle.WithAlpha(WidgetStyle.accent, active_anim), 1f);

            x += width + 2f;
        }

        ImGui.AddRectFilled(draw, new Vector2(origin.X + 18f, origin.Y + divider_y), new Vector2(origin.X + window_width - 18f, origin.Y + divider_y + 1f), WidgetStyle.border);
    }

    private static void SelectFirstModule()
    {
        for (int i = 0; i < ModuleManager.modules.Count; i++)
        {
            if (ModuleManager.modules[i].category == ModuleCategory.all[current_category])
            {
                selected_module = ModuleManager.modules[i].name;
                return;
            }
        }

        selected_module = "";
    }

    private static void DrawCategoryIcon(nint draw, int index, Vector2 center, uint color)
    {
        switch (index)
        {
            case 0:
                ImGui.AddCircle(draw, center, 6f, color, 0, 1.5f);
                ImGui.AddCircleFilled(draw, center, 2f, color);
                break;
            case 1:
                ImGui.AddLine(draw, new Vector2(center.X + 2f, center.Y - 7f), new Vector2(center.X - 3f, center.Y + 1f), color, 1.5f);
                ImGui.AddLine(draw, new Vector2(center.X - 3f, center.Y + 1f), new Vector2(center.X + 1f, center.Y + 1f), color, 1.5f);
                ImGui.AddLine(draw, new Vector2(center.X + 1f, center.Y + 1f), new Vector2(center.X - 2f, center.Y + 7f), color, 1.5f);
                break;
            case 2:
                ImGui.AddCircle(draw, center, 6f, color, 0, 1.5f);
                ImGui.AddCircleFilled(draw, center, 2f, color);
                break;
            case 3:
                ImGui.AddLine(draw, new Vector2(center.X - 6f, center.Y), new Vector2(center.X + 6f, center.Y), color, 1.5f);
                ImGui.AddLine(draw, new Vector2(center.X, center.Y - 6f), new Vector2(center.X, center.Y + 6f), color, 1.5f);
                break;
            default:
                ImGui.AddCircleFilled(draw, new Vector2(center.X - 5f, center.Y), 1.5f, color);
                ImGui.AddCircleFilled(draw, center, 1.5f, color);
                ImGui.AddCircleFilled(draw, new Vector2(center.X + 5f, center.Y), 1.5f, color);
                break;
        }
    }

    private static void DrawModuleList(nint draw, Vector2 origin)
    {
        float x = origin.X + 18f;
        float width = list_width - 30f;
        float y = origin.Y + content_top + 8f;

        for (int i = 0; i < ModuleManager.modules.Count; i++)
        {
            MezModule module = ModuleManager.modules[i];

            if (module.category != ModuleCategory.all[current_category])
                continue;

            DrawModuleRow(draw, module, new Vector2(x, y), width);
            y += 30f;
        }
    }

    private static void DrawModuleRow(nint draw, MezModule module, Vector2 pos, float width)
    {
        float height = 28f;
        bool selected = module.name == selected_module;

        ImGui.SetCursorScreenPos(pos.X, pos.Y);
        if (ImGui.InvisibleButton("##module_" + module.name, new Vector2(width, height)))
            selected_module = module.name;

        bool hovered = ImGui.IsItemHovered();

        float sel_anim = WidgetStyle.Animate("module_sel_" + module.name, selected ? 1f : 0f, 16f);
        float hover_anim = WidgetStyle.Animate("module_hov_" + module.name, hovered ? 1f : 0f, 22f);

        if (hover_anim > 0.01f)
            ImGui.AddRectFilled(draw, pos, new Vector2(pos.X + width, pos.Y + height), WidgetStyle.WithAlpha(WidgetStyle.card_hover, hover_anim), 2f);

        if (sel_anim > 0.01f)
        {
            ImGui.AddRectFilled(draw, pos, new Vector2(pos.X + width, pos.Y + height), WidgetStyle.WithAlpha(WidgetStyle.card, sel_anim), 2f);
            ImGui.AddRectFilled(draw, new Vector2(pos.X, pos.Y + 4f), new Vector2(pos.X + 2f, pos.Y + height - 4f), WidgetStyle.WithAlpha(WidgetStyle.accent, sel_anim));
        }

        Vector2 text_size = ImGui.CalcTextSize(module.name, false, 0f);
        ImGui.AddText(draw, new Vector2(pos.X + 10f, pos.Y + (height - text_size.Y) * 0.5f), WidgetStyle.Mix(WidgetStyle.text_dim, WidgetStyle.text, sel_anim), module.name);
    }

    private static void DrawSettings(nint draw, Vector2 origin)
    {
        float panel_x = origin.X + list_width + 12f;
        float panel_y = origin.Y + content_top;
        float panel_width = window_width - list_width - 12f - 24f;
        float panel_height = window_height - content_top - 20f;

        ImGui.AddRectFilled(draw, new Vector2(panel_x, panel_y), new Vector2(panel_x + panel_width, panel_y + panel_height), WidgetStyle.panel, 2f);
        ImGui.AddRect(draw, new Vector2(panel_x, panel_y), new Vector2(panel_x + panel_width, panel_y + panel_height), WidgetStyle.panel_border, 2f, 0, 1f);

        MezModule? module = ModuleManager.Get(selected_module);
        if (module == null)
            return;

        float inner_x = panel_x + 18f;
        float inner_y = panel_y + 14f;
        float width = panel_width - 36f;
        float y = inner_y;

        for (int i = 0; i < module.settings.Count; i++)
        {
            MezSetting setting = module.settings[i];

            if (setting is CheckboxSetting checkbox)
            {
                bool before = checkbox.value;

                Checkbox.Draw("setting_" + module.name + "_" + i, setting.name, new Vector2(inner_x, y), width, ref checkbox.value);

                if (before != checkbox.value && setting.name == "Enabled")
                    module.SetEnabled(checkbox.value);

                y += Checkbox.row_height;
            }
            else if (setting is DropdownSetting dropdown)
            {
                Dropdown.Draw("setting_" + module.name + "_" + i, setting.name, new Vector2(inner_x, y), width, dropdown.options, ref dropdown.index);
                y += Dropdown.height;
            }
            else if (setting is ButtonSetting button_setting)
            {
                if (Button.Draw("setting_" + module.name + "_" + i, button_setting.name, new Vector2(inner_x, y), width))
                    button_setting.action();

                y += Button.height + 6f;
            }

            else if (setting is TrackbarSetting trackbar)
            {
                Trackbar.Draw("setting_" + module.name + "_" + i, setting.name, new Vector2(inner_x, y), width, ref trackbar.value, trackbar.min, trackbar.max, trackbar.value.ToString(trackbar.format, CultureInfo.InvariantCulture));
                y += Trackbar.height;
            }
        }

        if (module.bindable)
        {
            string bind_label = Binds.listening == module.name
                ? "Bind: press key..."
                : "Bind: " + (module.bind == 0 ? "none" : Binds.KeyName(module.bind));

            if (Button.Draw("bind_" + module.name, bind_label, new Vector2(inner_x, y), width))
                Binds.listening = module.name;

            y += Button.height + 6f;
        }


    }
}
