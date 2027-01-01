using Mezza.Entity;
using Mezza.GameSettings;
using Mezza.KeyBinding;
using Mezza.Minecraft;
using Mezza.Util;
using Native.Overlay;

namespace Mezza;

public sealed unsafe class HitSelect : MezModule
{
    private static readonly ThePlayer the_player = new ThePlayer();
    private static readonly ObjectMouseOver object_mouse_over = new ObjectMouseOver();
    private static readonly HurtResistantTime hurt_resistant_time = new HurtResistantTime();
    private static readonly OnGround on_ground = new OnGround();
    private static readonly MotionY motion_y = new MotionY();
    private static readonly FallDistance fall_distance = new FallDistance();
    private static readonly KeyBindAttackPressed key_bind_attack_pressed = new KeyBindAttackPressed();
    private static readonly EntityId entity_id = new EntityId();

    public readonly CheckboxSetting enabled_setting;
    public readonly TrackbarSetting chance_setting;
    public readonly DropdownSetting mode_setting;
    public readonly DropdownSetting preference_setting;

    private static int prev_target_id;
    private static int prev_target_hurt;
    private static bool suppressed;
    private static long pause_until;
    private static bool active_decided;
    private static bool active_allowed;
    private static long last_log;

    public HitSelect() : base("HitSelect", ModuleCategory.combat)
    {
        enabled_setting = new CheckboxSetting("Enabled");
        chance_setting = new TrackbarSetting("Chance", 100f, 0f, 100f, "0");
        mode_setting = new DropdownSetting("Mode", 0, "Pause", "Active");
        preference_setting = new DropdownSetting("Preference", 0, "KB Reduction", "Critical Hits");

        AddSetting(enabled_setting);
        AddSetting(chance_setting);
        AddSetting(mode_setting);
        AddSetting(preference_setting);
    }

    public override void OnTick()
    {
        if (!enabled_setting.value)
        {
            Reset();
            return;
        }

        if (Jni.env == null)
            return;

        long now = Environment.TickCount64;

        if (suppressed && mode_setting.index == 0 && now >= pause_until)
        {
            Log.Info("hs resume");
            Release();
        }

        JObject* self = the_player.Current;

        if (self == null)
        {
            Release();
            return;
        }

        JObject* mop = object_mouse_over.Current;
        JObject* target = mop != null ? MovingObjectPosition.GetEntityHit(mop) : null;
        int target_hurt = target != null ? hurt_resistant_time.Get(target) : 0;
        int target_id = target != null ? entity_id.Get(target) : 0;

        if (target != null && target_id != prev_target_id)
        {
            prev_target_id = target_id;
            prev_target_hurt = 0;
        }

        bool pause;

        if (mode_setting.index == 0)
        {
            if (target != null && target_hurt > prev_target_hurt && target_hurt > 10)
            {
                if (Random.Shared.NextDouble() * 100.0 <= chance_setting.value)
                {
                    pause_until = now + 500;
                    Log.Info($"hs hit hurt={target_hurt} pause=500");
                }
            }

            pause = now < pause_until;
        }
        else
        {
            bool want;

            if (preference_setting.index == 0)
                want = target != null && target_hurt > 10;
            else
                want = target != null && !CanCrit(self);

            if (!want)
            {
                active_decided = false;
                active_allowed = false;
            }
            else if (!active_decided)
            {
                active_decided = true;
                active_allowed = Random.Shared.NextDouble() * 100.0 <= chance_setting.value;
            }

            pause = want && active_allowed;
        }

        if (pause)
        {
            if (!suppressed)
            {
                suppressed = true;
                Log.Info($"hs pause hurt={target_hurt}");
            }

            key_bind_attack_pressed.SetBoolean(false);
        }
        else if (suppressed)
        {
            Log.Info("hs resume");
            Release();
        }

        if (now - last_log > 1000)
        {
            last_log = now;
            Log.Info($"hs sup={suppressed} hurt={target_hurt} pressed={key_bind_attack_pressed.Boolean} lmb={(Win32.GetAsyncKeyState(0x01) & 0x8000) != 0} mop={(nint)mop:X} tgt={(nint)target:X}");
        }

        if (target != null)
            prev_target_hurt = target_hurt;
    }

    public override void OnDisable()
    {
        Reset();
    }

    private static bool CanCrit(JObject* self)
    {
        return !on_ground.Get(self) && motion_y.Get(self) < 0.0 && fall_distance.Get(self) > 0.0f;
    }

    private static void Reset()
    {
        Release();
        prev_target_id = 0;
        prev_target_hurt = 0;
        pause_until = 0;
        active_decided = false;
        active_allowed = false;
    }

    private static void Release()
    {
        if (!suppressed)
            return;

        suppressed = false;
        key_bind_attack_pressed.SetBoolean((Win32.GetAsyncKeyState(0x01) & 0x8000) != 0);
    }
}
