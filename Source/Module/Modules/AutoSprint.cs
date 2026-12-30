using Mezza.Entity;
using Mezza.KeyBinding;
using Mezza.Minecraft;

namespace Mezza;

public sealed unsafe class AutoSprint : MezModule
{
    private static readonly GetMinecraft get_minecraft = new GetMinecraft();
    private static readonly ThePlayer the_player = new ThePlayer();
    private static readonly KeyBindSprintPressed pressed = new KeyBindSprintPressed();
    private static readonly IsSprinting is_sprinting = new IsSprinting();
    private static readonly SetSprinting set_sprinting = new SetSprinting();

    private static bool was_sprinting;

    public readonly CheckboxSetting enabled_setting;
    public readonly DropdownSetting type_setting;

    public AutoSprint() : base("AutoSprint", ModuleCategory.movement)
    {
        enabled_setting = new CheckboxSetting("Enabled");
        type_setting = new DropdownSetting("Type", 0, "Default", "Keep");

        AddSetting(enabled_setting);
        AddSetting(type_setting);
    }

    public override void OnTick()
    {
        if (!enabled_setting.value)
            return;

        if (get_minecraft.Current == null)
            return;

        pressed.SetBoolean(true);

        if (type_setting.index != 1)
        {
            was_sprinting = false;
            return;
        }

        if (the_player.Current == null)
            return;

        bool sprinting = is_sprinting.Boolean;

        if (was_sprinting && !sprinting)
            set_sprinting.SetBoolean(true);

        was_sprinting = sprinting;
    }

    public override void OnDisable()
    {
        was_sprinting = false;

        if (get_minecraft.Current == null)
            return;

        pressed.SetBoolean(false);
    }
}
