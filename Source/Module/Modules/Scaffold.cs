using Mezza.Entity;
using Mezza.EntityLivingBase;
using Mezza.EntityPlayer;
using Mezza.Minecraft;
using Mezza.PlayerControllerMP;
using Mezza.Util;
using Mezza.World;

namespace Mezza;

public sealed unsafe class Scaffold : MezModule
{
    private static readonly ThePlayer the_player = new ThePlayer();
    private static readonly TheWorld the_world = new TheWorld();
    private static readonly PosX pos_x = new PosX();
    private static readonly PosY pos_y = new PosY();
    private static readonly PosZ pos_z = new PosZ();
    private static readonly EyeHeight eye_height = new EyeHeight();
    private static readonly IsAirBlock is_air_block = new IsAirBlock();
    private static readonly GetHeldItem get_held_item = new GetHeldItem();
    private static readonly OnPlayerRightClick on_player_right_click = new OnPlayerRightClick();
    private static readonly SwingItem swing_item = new SwingItem();

    private static long last_place;
    private static long last_log;

    private static bool armed;
    private static JObject* armed_hit;
    private static JObject* armed_support;
    private static JObject* armed_face;

    public readonly CheckboxSetting enabled_setting;

    public Scaffold() : base("Scaffold", ModuleCategory.movement)
    {
        enabled_setting = new CheckboxSetting("Enabled");

        AddSetting(enabled_setting);
    }

    public override void OnDisable()
    {
        SendQueueHook.active = false;
        SendQueueHook.applied = false;
        armed = false;
    }

    public override void OnTick()
    {
        if (!enabled_setting.value)
            return;

        if (!SendQueueHook.Prepare())
            return;

        if (Jni.env == null)
            return;

        long now = Environment.TickCount64;

        if (now - last_log > 1000)
        {
            last_log = now;
            Log.Info($"sq calls={SendQueueHook.calls} repl={SendQueueHook.replaced} applied={SendQueueHook.applied} active={SendQueueHook.active} armed={armed}");
        }

        if (armed)
        {
            if (!SendQueueHook.applied)
                return;

            SendQueueHook.applied = false;
            armed = false;

            JObject* player = the_player.Current;
            JObject* world = the_world.Current;
            JObject* held = get_held_item.Current;

            if (player != null && world != null && held != null && armed_support != null && armed_face != null && armed_hit != null)
            {
                if (on_player_right_click.Call(player, world, held, armed_support, armed_face, armed_hit))
                {
                    swing_item.Call();
                    last_place = now;
                }
            }

            return;
        }

        if (now - last_place < 200)
            return;

        JObject* p = the_player.Current;
        JObject* w = the_world.Current;

        if (p == null || w == null)
            return;

        JObject* h = get_held_item.Current;

        if (h == null)
            return;

        int px = (int)Math.Floor(pos_x.Double);
        int py = (int)Math.Floor(pos_y.Double) - 1;
        int pz = (int)Math.Floor(pos_z.Double);

        for (int dy = 0; dy <= 1; dy++)
        {
            int y = py - dy;

            bool center_air = false;

            JObject* center = BlockPos.New(px, y, pz);

            if (center != null)
                center_air = is_air_block.Check(center);

            if (TryPlace(p, w, h, px, y, pz))
                return;

            if (!center_air)
                break;
        }
    }

    private static bool TryPlace(JObject* player, JObject* world, JObject* held, int x, int y, int z)
    {
        if (Jni.env == null)
            return false;

        ref JniEnv env = ref *Jni.env;

        JObject* target = BlockPos.New(x, y, z);

        if (target == null)
            return false;

        if (!is_air_block.Check(target))
            return false;

        JObjectArray* faces = EnumFacing.Values();

        if (faces == null)
            return false;

        int face_count = env.GetArrayLength((JArray*)faces);

        for (int i = 0; i < face_count; i++)
        {
            JObject* face = env.GetObjectArrayElement(faces, i);

            if (face == null)
                continue;

            JObject* support = BlockPos.Offset(target, face);

            if (support == null)
                continue;

            if (is_air_block.Check(support))
                continue;

            JObject* click_face = EnumFacing.GetOpposite(face);

            if (click_face == null)
                continue;

            int fx = EnumFacing.GetFrontX(face);
            int fy = EnumFacing.GetFrontY(face);
            int fz = EnumFacing.GetFrontZ(face);

            double hit_x = x + 0.5 + fx * 0.5;
            double hit_y = y + 0.5 + fy * 0.5;
            double hit_z = z + 0.5 + fz * 0.5;

            if (fy != 0)
            {
                hit_x += (Random.Shared.NextDouble() - 0.5) * 0.5;
                hit_z += (Random.Shared.NextDouble() - 0.5) * 0.5;
            }
            else if (fx != 0)
            {
                hit_y += (Random.Shared.NextDouble() - 0.5) * 0.5;
                hit_z += (Random.Shared.NextDouble() - 0.5) * 0.5;
            }
            else
            {
                hit_x += (Random.Shared.NextDouble() - 0.5) * 0.5;
                hit_y += (Random.Shared.NextDouble() - 0.5) * 0.5;
            }

            double dist_x = hit_x - pos_x.Double;
            double dist_y = hit_y - (pos_y.Double + eye_height.Float);
            double dist_z = hit_z - pos_z.Double;

            if (dist_x * dist_x + dist_y * dist_y + dist_z * dist_z > 9.0)
                continue;

            JObject* hit = Vec3.New(hit_x, hit_y, hit_z);

            if (hit == null)
                continue;

            SetLook(hit_x, hit_y, hit_z);

            armed_hit = hit;
            armed_support = support;
            armed_face = click_face;
            armed = true;

            return true;
        }

        return false;
    }

    private static void SetLook(double hit_x, double hit_y, double hit_z)
    {
        double eye_x = pos_x.Double;
        double eye_y = pos_y.Double + eye_height.Float;
        double eye_z = pos_z.Double;

        double dx = hit_x - eye_x;
        double dy = hit_y - eye_y;
        double dz = hit_z - eye_z;

        double horizontal = Math.Sqrt(dx * dx + dz * dz);

        float yaw = (float)(Math.Atan2(dz, dx) * 180.0 / Math.PI) - 90f;

        if (yaw > 180f) yaw -= 360f;
        if (yaw < -180f) yaw += 360f;

        SendQueueHook.applied = false;
        SendQueueHook.target_yaw = yaw;
        SendQueueHook.target_pitch = (float)(-Math.Atan2(dy, horizontal) * 180.0 / Math.PI);
        SendQueueHook.active = true;
    }
}
