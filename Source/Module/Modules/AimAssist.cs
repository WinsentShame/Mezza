using System.Diagnostics;
using Mezza.Entity;
using Mezza.EntityPlayer;
using Mezza.GameSettings;
using Mezza.Item;
using Mezza.Minecraft;
using Mezza.Util;
using Mezza.World;

namespace Mezza;

public sealed unsafe class AimAssist : MezModule
{
    private const double eye_height = 1.62;

    private static readonly ThePlayer the_player = new ThePlayer();
    private static readonly TheWorld the_world = new TheWorld();
    private static readonly IsAirBlock is_air_block = new IsAirBlock();
    private static readonly PlayerList player_list = new PlayerList();
    private static readonly RotationYaw rotation_yaw = new RotationYaw();
    private static readonly RotationPitch rotation_pitch = new RotationPitch();
    private static readonly RotationPrevYaw prev_rotation_yaw = new RotationPrevYaw();
    private static readonly RotationPrevPitch prev_rotation_pitch = new RotationPrevPitch();
    private static readonly PosX pos_x = new PosX();
    private static readonly PosY pos_y = new PosY();
    private static readonly PosZ pos_z = new PosZ();
    private static readonly PrevPosX prev_pos_x = new PrevPosX();
    private static readonly PrevPosY prev_pos_y = new PrevPosY();
    private static readonly PrevPosZ prev_pos_z = new PrevPosZ();
    private static readonly TimerPartialTicks timer_partial_ticks = new TimerPartialTicks();
    private static readonly GetHeldItem get_held_item = new GetHeldItem();
    private static readonly KeyBindAttackPressed key_bind_attack_pressed = new KeyBindAttackPressed();

    private static JObject* cached_stack;
    private static bool cached_weapon;
    private static JObject* locked_target;

    public readonly CheckboxSetting enabled_setting;
    public readonly CheckboxSetting only_click_setting;
    public readonly CheckboxSetting target_lock_setting;
    public readonly TrackbarSetting click_cooldown_setting;
    public readonly TrackbarSetting horizontal_speed_setting;
    public readonly TrackbarSetting vertical_speed_setting;
    public readonly TrackbarSetting fov_setting;
    public readonly TrackbarSetting distance_setting;
    public readonly CheckboxSetting break_blocks_setting;
    public readonly CheckboxSetting weapon_only_setting;
    public readonly DropdownSetting target_setting;

    public AimAssist() : base("AimAssist", ModuleCategory.combat)
    {
        enabled_setting = new CheckboxSetting("Enabled");
        only_click_setting = new CheckboxSetting("Only click");
        target_lock_setting = new CheckboxSetting("Target Lock");
        click_cooldown_setting = new TrackbarSetting("Click Cooldown", 200f, 0f, 1000f, "0");
        horizontal_speed_setting = new TrackbarSetting("Horizontal Speed", 4f, 0.5f, 30f, "0.0");
        vertical_speed_setting = new TrackbarSetting("Vertical Speed", 3f, 0f, 30f, "0.0");
        fov_setting = new TrackbarSetting("FOV", 90f, 10f, 180f, "0");
        distance_setting = new TrackbarSetting("Distance", 8f, 1f, 30f, "0.0");
        break_blocks_setting = new CheckboxSetting("Break Blocks");
        weapon_only_setting = new CheckboxSetting("Weapon Only");
        target_setting = new DropdownSetting("Target", 0, "Head", "Body", "Legs");

        AddSetting(enabled_setting);
        AddSetting(only_click_setting);
        AddSetting(target_lock_setting);
        AddSetting(click_cooldown_setting);
        AddSetting(horizontal_speed_setting);
        AddSetting(vertical_speed_setting);
        AddSetting(fov_setting);
        AddSetting(distance_setting);
        AddSetting(break_blocks_setting);
        AddSetting(weapon_only_setting);
        AddSetting(target_setting);
    }

    private static long last_log;
    private static long last_time;
    private static long last_click_time;

    public override void OnTick()
    {
        if (!enabled_setting.value)
            return;

        if (Jni.env == null)
            return;

        ref JniEnv env = ref *Jni.env;

        long now_ms = Environment.TickCount64;
        bool log = now_ms - last_log > 1000;

        if (log)
            last_log = now_ms;

        long now_ts = Stopwatch.GetTimestamp();
        double dt = last_time == 0 ? 1.0 / 60.0 : (double)(now_ts - last_time) / Stopwatch.Frequency;

        last_time = now_ts;

        if (dt > 0.2)
            dt = 0.2;

        bool click = key_bind_attack_pressed.Boolean;

        if (click)
            last_click_time = now_ms;

        bool click_active = click || now_ms - last_click_time <= click_cooldown_setting.value;

        if (log) Log.Info($"aa click={click} only_click={only_click_setting.value} click_active={click_active}");

        if (locked_target != null && (!target_lock_setting.value || !click_active))
        {
            env.DeleteGlobalRef(locked_target);
            locked_target = null;
        }

        if (only_click_setting.value && !click_active)
            return;

        JObject* self = the_player.Current;
        JObject* world = the_world.Current;

        if (log) Log.Info($"aa self={(nint)self:X} world={(nint)world:X}");

        if (self == null || world == null)
            return;

        if (weapon_only_setting.value && !WeaponHeld())
            return;

        JObject* list = player_list.Current;

        if (list == null)
        {
            if (log) Log.Info("aa list null");
            return;
        }

        int count = player_list.Size(list);

        if (log) Log.Info($"aa list={(nint)list:X} count={count}");

        if (count <= 0)
            return;

        double partial = timer_partial_ticks.Float;

        float cur_yaw = rotation_yaw.Get(self);
        float cur_pitch = rotation_pitch.Get(self);
        double my_x = prev_pos_x.Get(self) + (pos_x.Get(self) - prev_pos_x.Get(self)) * partial;
        double my_y = prev_pos_y.Get(self) + (pos_y.Get(self) - prev_pos_y.Get(self)) * partial + eye_height;
        double my_z = prev_pos_z.Get(self) + (pos_z.Get(self) - prev_pos_z.Get(self)) * partial;

        if (log) Log.Info($"aa yaw={cur_yaw} pitch={cur_pitch} pos={my_x:F1} {my_y:F1} {my_z:F1}");

        if (break_blocks_setting.value && LookingAtBlock(my_x, my_y, my_z, cur_yaw, cur_pitch))
            return;

        float fov = fov_setting.value;
        float max_distance = distance_setting.value;

        JObject* locked = target_lock_setting.value && click_active ? locked_target : null;
        JObject* best_entity = null;
        bool found = false;
        float best_angle = fov;
        float best_yaw = 0f;
        float best_pitch = 0f;
        int candidates = 0;
        double min_dist = double.MaxValue;

        for (int i = 0; i < count; i++)
        {
            JObject* entity = player_list.Get(list, i);

            if (entity == null)
                continue;

            if (locked != null && !env.IsSameObject(entity, locked))
                continue;

            if (env.IsSameObject(entity, self))
                continue;

            double tx = prev_pos_x.Get(entity) + (pos_x.Get(entity) - prev_pos_x.Get(entity)) * partial;
            double ty = prev_pos_y.Get(entity) + (pos_y.Get(entity) - prev_pos_y.Get(entity)) * partial;
            double tz = prev_pos_z.Get(entity) + (pos_z.Get(entity) - prev_pos_z.Get(entity)) * partial;

            double aim_y = ty + TargetOffset();

            double dx = tx - my_x;
            double dy = aim_y - my_y;
            double dz = tz - my_z;

            double dist = Math.Sqrt(dx * dx + dy * dy + dz * dz);

            if (dist < min_dist)
                min_dist = dist;

            if (dist > max_distance)
                continue;

            candidates++;

            float target_yaw = (float)(Math.Atan2(dz, dx) * 180.0 / Math.PI) - 90f;
            float target_pitch = (float)(-Math.Atan2(dy, Math.Sqrt(dx * dx + dz * dz)) * 180.0 / Math.PI);

            float dyaw = Wrap(target_yaw - cur_yaw);
            float dpitch = vertical_speed_setting.value > 0f ? target_pitch - cur_pitch : 0f;
            float angle = (float)Math.Sqrt(dyaw * dyaw + dpitch * dpitch);

            if (locked == null && (angle > fov || angle >= best_angle))
                continue;

            if (!HasLineOfSight(my_x, my_y, my_z, tx, aim_y, tz))
                continue;

            found = true;
            best_entity = entity;
            best_angle = angle;
            best_yaw = target_yaw;
            best_pitch = target_pitch;
        }

        if (target_lock_setting.value && click_active && locked_target != null && !found)
        {
            env.DeleteGlobalRef(locked_target);
            locked_target = null;
        }

        if (log) Log.Info($"aa cand={candidates} found={found} min_dist={min_dist:F1} max={max_distance:F1}");

        if (!found)
            return;

        if (target_lock_setting.value && click_active && locked_target == null && best_entity != null)
            locked_target = env.NewGlobalRef(best_entity);

        float move_yaw = Wrap(best_yaw - cur_yaw);
        float move_pitch = best_pitch - cur_pitch;

        float hs = horizontal_speed_setting.value * (float)(dt * 20.0);
        float vs = vertical_speed_setting.value * (float)(dt * 20.0);

        if (move_yaw > hs) move_yaw = hs;
        else if (move_yaw < -hs) move_yaw = -hs;

        if (move_pitch > vs) move_pitch = vs;
        else if (move_pitch < -vs) move_pitch = -vs;

        float new_yaw = cur_yaw + move_yaw;
        float new_pitch = cur_pitch + move_pitch;

        if (new_pitch > 90f) new_pitch = 90f;
        if (new_pitch < -90f) new_pitch = -90f;

        rotation_yaw.Set(self, new_yaw);
        rotation_pitch.Set(self, new_pitch);
        prev_rotation_yaw.Set(self, new_yaw);
        prev_rotation_pitch.Set(self, new_pitch);
    }

    private double TargetOffset()
    {
        return target_setting.index switch
        {
            0 => 1.62,
            1 => 0.9,
            _ => 0.3,
        };
    }

    private static float Wrap(float angle)
    {
        angle %= 360f;
        if (angle > 180f) angle -= 360f;
        if (angle < -180f) angle += 360f;
        return angle;
    }

    private bool WeaponHeld()
    {
        JObject* stack = get_held_item.Current;

        if (stack == null)
            return false;

        ref JniEnv env = ref *Jni.env;

        if (cached_stack != null && env.IsSameObject(stack, cached_stack))
            return cached_weapon;

        cached_weapon = ItemStackWeapon.IsWeapon(stack);
        cached_stack = env.NewGlobalRef(stack);

        return cached_weapon;
    }

    private static bool LookingAtBlock(double eye_x, double eye_y, double eye_z, float yaw, float pitch)
    {
        double yaw_rad = yaw * Math.PI / 180.0;
        double pitch_rad = pitch * Math.PI / 180.0;

        double dir_x = -Math.Sin(yaw_rad) * Math.Cos(pitch_rad);
        double dir_y = -Math.Sin(pitch_rad);
        double dir_z = Math.Cos(yaw_rad) * Math.Cos(pitch_rad);

        for (double d = 0.5; d <= 4.5; d += 0.25)
        {
            JObject* pos = BlockPos.New(
                (int)Math.Floor(eye_x + dir_x * d),
                (int)Math.Floor(eye_y + dir_y * d),
                (int)Math.Floor(eye_z + dir_z * d));

            if (pos == null)
                continue;

            if (!is_air_block.Check(pos))
                return true;
        }

        return false;
    }

    private static bool HasLineOfSight(double x0, double y0, double z0, double x1, double y1, double z1)
    {
        double dx = x1 - x0;
        double dy = y1 - y0;
        double dz = z1 - z0;

        double dist = Math.Sqrt(dx * dx + dy * dy + dz * dz);
        int steps = (int)(dist / 0.25);

        for (int i = 1; i < steps; i++)
        {
            double t = (double)i / steps;

            JObject* pos = BlockPos.New((int)Math.Floor(x0 + dx * t), (int)Math.Floor(y0 + dy * t), (int)Math.Floor(z0 + dz * t));

            if (pos == null)
                continue;

            if (!is_air_block.Check(pos))
                return false;
        }

        return true;
    }
}
