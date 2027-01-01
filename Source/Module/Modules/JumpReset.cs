using Mezza.Entity;
using Mezza.EntityLivingBase;
using Mezza.KeyBinding;
using Mezza.Minecraft;
using Mezza.Util;

namespace Mezza;

public sealed unsafe class JumpReset : MezModule
{
    private static readonly ThePlayer the_player = new ThePlayer();
    private static readonly HurtResistantTime hurt_resistant_time = new HurtResistantTime();
    private static readonly OnGround on_ground = new OnGround();
    private static readonly IsInWater is_in_water = new IsInWater();
    private static readonly ObjectMouseOver object_mouse_over = new ObjectMouseOver();
    private static readonly MotionY motion_y = new MotionY();
    private static readonly KeyBindJumpPressed key_bind_jump_pressed = new KeyBindJumpPressed();

    public readonly CheckboxSetting enabled_setting;
    public readonly TrackbarSetting chance_setting;
    public readonly TrackbarSetting accuracy_setting;
    public readonly CheckboxSetting only_targeting_setting;
    public readonly CheckboxSetting water_check_setting;

    private static int prev_hurt;
    private static long delayed_jump_at;
    private static bool jump_forced;
    private static long jump_until;

    public JumpReset() : base("JumpReset", ModuleCategory.combat)
    {
        enabled_setting = new CheckboxSetting("Enabled");
        chance_setting = new TrackbarSetting("Chance", 100f, 0f, 100f, "0");
        accuracy_setting = new TrackbarSetting("Accuracy", 100f, 0f, 100f, "0");
        only_targeting_setting = new CheckboxSetting("Only When Targeting");
        water_check_setting = new CheckboxSetting("Water Check");

        AddSetting(enabled_setting);
        AddSetting(chance_setting);
        AddSetting(accuracy_setting);
        AddSetting(only_targeting_setting);
        AddSetting(water_check_setting);
    }

    public override void OnTick()
    {
        if (Jni.env == null)
            return;

        long now = Environment.TickCount64;

        if (jump_forced && now >= jump_until)
            ReleaseJump();

        if (!enabled_setting.value)
        {
            ReleaseJump();
            prev_hurt = 0;
            delayed_jump_at = 0;
            return;
        }

        JObject* self = the_player.Current;

        if (self == null)
        {
            ReleaseJump();
            return;
        }

        int hurt = hurt_resistant_time.Get(self);
        bool fresh = hurt > prev_hurt;
        prev_hurt = hurt;

        if (fresh)
            Log.Info($"jr hit hurt={hurt} og={on_ground.Get(self)} my={motion_y.Get(self):0.00}");

        if (delayed_jump_at != 0 && now >= delayed_jump_at)
        {
            delayed_jump_at = 0;
            Log.Info("jr delayed jump");
            ForceJump(now);
        }

        if (!fresh)
            return;

        if (!on_ground.Get(self))
        {
            Log.Info("jr skip ground");
            return;
        }

        if (motion_y.Get(self) < 0.2)
        {
            Log.Info("jr skip kb");
            return;
        }

        if (water_check_setting.value && is_in_water.Get(self))
        {
            Log.Info("jr skip water");
            return;
        }

        if (only_targeting_setting.value)
        {
            JObject* mop = object_mouse_over.Current;
            JObject* hit = mop != null ? MovingObjectPosition.GetEntityHit(mop) : null;

            if (hit == null)
            {
                Log.Info("jr skip target");
                return;
            }
        }

        if (Random.Shared.NextDouble() * 100.0 > chance_setting.value)
        {
            Log.Info("jr skip chance");
            return;
        }

        if (Random.Shared.NextDouble() * 100.0 > accuracy_setting.value)
        {
            delayed_jump_at = now + 60 + Random.Shared.Next(60);
            Log.Info($"jr delay ms={delayed_jump_at - now}");
            return;
        }

        ForceJump(now);
    }

    private static void ForceJump(long now)
    {
        if (!jump_forced)
        {
            jump_forced = true;
            key_bind_jump_pressed.SetBoolean(true);
        }

        jump_until = now + 50;

        Log.Info("jr jump");
    }

    private static void ReleaseJump()
    {
        if (!jump_forced)
            return;

        jump_forced = false;
        key_bind_jump_pressed.SetBoolean(false);
    }
}
