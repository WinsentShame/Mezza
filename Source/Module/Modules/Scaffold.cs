using Mezza.Entity;
using Mezza.EntityPlayer;
using Mezza.GameSettings;
using Mezza.KeyBinding;
using Mezza.Minecraft;
using Mezza.Util;
using Mezza.World;

namespace Mezza;

public sealed unsafe class Scaffold : MezModule
{
    private const double eye_height = 1.62;

    private static readonly ThePlayer the_player = new ThePlayer();
    private static readonly TheWorld the_world = new TheWorld();
    private static readonly IsAirBlock is_air_block = new IsAirBlock();
    private static readonly GetHeldItem get_held_item = new GetHeldItem();
    private static readonly RotationYaw rotation_yaw = new RotationYaw();
    private static readonly RotationPitch rotation_pitch = new RotationPitch();
    private static readonly PosX pos_x = new PosX();
    private static readonly PosY pos_y = new PosY();
    private static readonly PosZ pos_z = new PosZ();
    private static readonly EntityWidth entity_width = new EntityWidth();
    private static readonly OnGround on_ground = new OnGround();
    private static readonly IsSneaking is_sneaking = new IsSneaking();
    private static readonly KeyBindSneakPressed key_bind_sneak_pressed = new KeyBindSneakPressed();
    private static readonly KeyBindUseItemPressed key_bind_use_item_pressed = new KeyBindUseItemPressed();
    private static readonly RightClickDelayTimer right_click_delay_timer = new RightClickDelayTimer();

    public readonly CheckboxSetting enabled_setting;
    public readonly CheckboxSetting auto_sneak_setting;
    public readonly TrackbarSetting edge_setting;
    public readonly TrackbarSetting pitch_check_setting;
    public readonly TrackbarSetting release_time_setting;
    public readonly TrackbarSetting place_delay_setting;

    private static bool active;
    private static bool sneak_phase;
    private static long phase_time;
    private static long last_target_time;
    private static long last_log;
    private static bool use_forced;
    private static bool sneak_forced;
    private static bool sneak_latched;
    private static double last_move_x;
    private static double last_move_z;
    private static long last_move_time;
    private static double last_dir_x;
    private static double last_dir_z;
    private static long last_pitch_ok_time;

    public Scaffold() : base("Scaffold", ModuleCategory.movement)
    {
        enabled_setting = new CheckboxSetting("Enabled");
        auto_sneak_setting = new CheckboxSetting("Auto Sneak");
        edge_setting = new TrackbarSetting("Edge", 0.05f, 0.01f, 0.30f, "0.00");
        pitch_check_setting = new TrackbarSetting("Pitch Check", 30f, 0f, 90f, "0");
        release_time_setting = new TrackbarSetting("Release Time", 50f, 0f, 300f, "0");
        place_delay_setting = new TrackbarSetting("Place Delay", 100f, 0f, 500f, "0");

        AddSetting(enabled_setting);
        AddSetting(auto_sneak_setting);
        AddSetting(edge_setting);
        AddSetting(pitch_check_setting);
        AddSetting(release_time_setting);
        AddSetting(place_delay_setting);
    }

    public override void OnTick()
    {
        if (!enabled_setting.value)
        {
            Stop();
            return;
        }

        if (Jni.env == null)
            return;

        JObject* self = the_player.Current;
        JObject* world = the_world.Current;

        if (self == null || world == null)
        {
            Stop();
            return;
        }

        JObject* held = get_held_item.Current;

        if (held == null)
        {
            Stop();
            return;
        }

        long now_ms = Environment.TickCount64;

        float cur_yaw = rotation_yaw.Get(self);
        float cur_pitch = rotation_pitch.Get(self);

        double eye_x = pos_x.Get(self);
        double eye_y = pos_y.Get(self) + eye_height;
        double eye_z = pos_z.Get(self);

        double step_x = eye_x - last_move_x;
        double step_z = eye_z - last_move_z;

        if (Math.Abs(step_x) + Math.Abs(step_z) > 0.01)
        {
            last_move_time = now_ms;
            last_dir_x = step_x;
            last_dir_z = step_z;
        }

        last_move_x = eye_x;
        last_move_z = eye_z;

        double yaw_rad = cur_yaw * Math.PI / 180.0;
        double look_dir_x = -Math.Sin(yaw_rad);
        double look_dir_z = Math.Cos(yaw_rad);

        bool moving_back = last_dir_x * look_dir_x + last_dir_z * look_dir_z <= 0.0;

        JObject* block;
        JObject* face;
        int place_x;
        int place_y;
        int place_z;
        double hit_x;
        double hit_y;
        double hit_z;

        bool looking = FindLookedBlock(eye_x, eye_y, eye_z, cur_yaw, cur_pitch,
            out block, out face, out place_x, out place_y, out place_z,
            out hit_x, out hit_y, out hit_z);

        if (looking && !IsUnderPlayer(self, place_x, place_y, place_z))
            looking = false;

        if (looking)
            last_target_time = now_ms;

        bool recent = looking || now_ms - last_target_time < 500;

        bool pitch_ok = pitch_check_setting.value <= 0f || cur_pitch >= pitch_check_setting.value;

        if (pitch_ok)
            last_pitch_ok_time = now_ms;

        bool pitch_hold = pitch_ok || now_ms - last_pitch_ok_time < 300;

        if (now_ms - last_log > 50)
        {
            last_log = now_ms;
            Log.Info($"sc og={on_ground.Get(self)} edge={IsOnEdge(self, edge_setting.value)} look={looking} recent={recent} pitch={cur_pitch:F1} pok={pitch_ok} ph={pitch_hold} sf={sneak_forced} snk={is_sneaking.Get(self)} act={active} sp={sneak_phase} mv={now_ms - last_move_time < 250} bk={moving_back} lt={sneak_latched}");
        }

        double dir_len = Math.Sqrt(last_dir_x * last_dir_x + last_dir_z * last_dir_z);
        bool back_void = false;

        if (dir_len > 0.001)
        {
            JObject* front = BlockPos.New(
                (int)Math.Floor(eye_x + last_dir_x / dir_len * 0.5),
                (int)Math.Floor(pos_y.Get(self) - 0.1),
                (int)Math.Floor(eye_z + last_dir_z / dir_len * 0.5));

            back_void = front != null && is_air_block.Check(front);
        }

        bool sneak_base = on_ground.Get(self) && IsOnEdge(self, edge_setting.value) && pitch_hold;

        if (sneak_base && moving_back && back_void && (now_ms - last_move_time < 250 || active || sneak_phase || now_ms - last_target_time < 800))
            sneak_latched = true;
        else if (!sneak_base)
            sneak_latched = false;

        if (auto_sneak_setting.value)
            ForceSneak(sneak_latched);
        else
        {
            sneak_latched = false;
            ForceSneak(false);
        }

        if (!recent || !pitch_ok)
        {
            ForceUse(false);
            active = false;
            sneak_phase = false;
            return;
        }

        bool on_edge = on_ground.Get(self) && IsOnEdge(self, edge_setting.value);

        if (!active)
        {
            if (!on_edge || !is_sneaking.Get(self))
                return;

            active = true;
            sneak_phase = false;
            phase_time = now_ms;
            return;
        }

        if (!sneak_phase)
        {
            if (now_ms - phase_time < release_time_setting.value)
                return;

            right_click_delay_timer.Set(0);
            ForceUse(true);
            sneak_phase = true;
            phase_time = now_ms;
        }
        else
        {
            if (now_ms - phase_time < place_delay_setting.value)
                return;

            ForceUse(false);
            sneak_phase = false;
            active = false;
            phase_time = now_ms;
        }
    }

    private void Stop()
    {
        active = false;
        sneak_phase = false;
        sneak_latched = false;
        ForceUse(false);
        ForceSneak(false);
    }

    private static void ForceUse(bool value)
    {
        if (use_forced == value)
            return;

        use_forced = value;
        key_bind_use_item_pressed.SetBoolean(value);
    }

    private static void ForceSneak(bool value)
    {
        if (sneak_forced == value)
            return;

        sneak_forced = value;
        key_bind_sneak_pressed.SetBoolean(value);
        Log.Info($"sc sneak_forced={value}");
    }

    private static bool IsOnEdge(JObject* self, double half)
    {
        double x = pos_x.Get(self);
        double z = pos_z.Get(self);

        int by = (int)Math.Floor(pos_y.Get(self) - 0.1);

        for (int i = 0; i < 4; i++)
        {
            int cx = (int)Math.Floor(x + ((i & 1) == 0 ? -half : half));
            int cz = (int)Math.Floor(z + ((i & 2) == 0 ? -half : half));

            JObject* pos = BlockPos.New(cx, by, cz);

            if (pos == null)
                continue;

            if (is_air_block.Check(pos))
                return true;
        }

        return false;
    }

    private static bool IsUnderPlayer(JObject* self, int bx, int by, int bz)
    {
        if (by != (int)Math.Floor(pos_y.Get(self) - 0.1))
            return false;

        double half = entity_width.Get(self) * 0.5;

        double x = pos_x.Get(self);
        double z = pos_z.Get(self);

        if (x + half <= bx || x - half >= bx + 1)
            return false;

        if (z + half <= bz || z - half >= bz + 1)
            return false;

        return true;
    }

    private static bool FindLookedBlock(double eye_x, double eye_y, double eye_z, float yaw, float pitch,
        out JObject* block, out JObject* face, out int place_x, out int place_y, out int place_z,
        out double hit_x, out double hit_y, out double hit_z)
    {
        block = null;
        face = null;
        place_x = 0;
        place_y = 0;
        place_z = 0;
        hit_x = 0;
        hit_y = 0;
        hit_z = 0;

        double yaw_rad = yaw * Math.PI / 180.0;
        double pitch_rad = pitch * Math.PI / 180.0;

        double dir_x = -Math.Sin(yaw_rad) * Math.Cos(pitch_rad);
        double dir_y = -Math.Sin(pitch_rad);
        double dir_z = Math.Cos(yaw_rad) * Math.Cos(pitch_rad);

        int prev_bx = 0;
        int prev_by = 0;
        int prev_bz = 0;
        bool has_prev = false;

        for (double d = 0.05; d <= 4.5; d += 0.05)
        {
            int bx = (int)Math.Floor(eye_x + dir_x * d);
            int by = (int)Math.Floor(eye_y + dir_y * d);
            int bz = (int)Math.Floor(eye_z + dir_z * d);

            if (has_prev && bx == prev_bx && by == prev_by && bz == prev_bz)
                continue;

            JObject* pos = BlockPos.New(bx, by, bz);

            if (pos == null)
                break;

            if (is_air_block.Check(pos))
            {
                prev_bx = bx;
                prev_by = by;
                prev_bz = bz;
                has_prev = true;
                continue;
            }

            int fx = has_prev ? prev_bx - bx : 0;
            int fy = has_prev ? prev_by - by : 0;
            int fz = has_prev ? prev_bz - bz : 0;

            JObject* look_face = FindFacing(fx, fy, fz);

            if (look_face == null || EnumFacing.GetFrontY(look_face) != 0)
                return false;

            block = pos;
            face = look_face;

            place_x = bx + fx;
            place_y = by + fy;
            place_z = bz + fz;

            hit_x = bx + 0.5 + fx * 0.5;
            hit_y = by + 0.5 + fy * 0.5;
            hit_z = bz + 0.5 + fz * 0.5;

            return true;
        }

        return false;
    }

    private static JObject* FindFacing(int fx, int fy, int fz)
    {
        ref JniEnv env = ref *Jni.env;

        JObjectArray* faces = EnumFacing.Values();

        if (faces == null)
            return null;

        int count = env.GetArrayLength((JArray*)faces);

        for (int i = 0; i < count; i++)
        {
            JObject* face = env.GetObjectArrayElement(faces, i);

            if (face == null)
                continue;

            if (EnumFacing.GetFrontX(face) == fx && EnumFacing.GetFrontY(face) == fy && EnumFacing.GetFrontZ(face) == fz)
                return face;
        }

        return null;
    }
}
    