using Mezza.EntityLivingBase;
using Mezza.Minecraft;

namespace Mezza;

public sealed unsafe class NoJumpDelay : MezModule
{
    private static readonly ThePlayer the_player = new ThePlayer();
    private static readonly JumpTicks jump_ticks = new JumpTicks();

    public readonly CheckboxSetting enabled_setting;

    public NoJumpDelay() : base("NoJumpDelay", ModuleCategory.movement)
    {
        enabled_setting = new CheckboxSetting("Enabled");

        AddSetting(enabled_setting);
    }

    public override void OnTick()
    {
        if (!enabled_setting.value)
            return;

        if (Jni.env == null)
            return;

        JObject* self = the_player.Current;

        if (self == null)
            return;

        if (jump_ticks.Get(self) != 0)
            jump_ticks.Set(self, 0);
    }
}
