using Mezza.Entity;
using Mezza.GameSettings;
using Mezza.Minecraft;
using Mezza.Util;
using Mezza.World;

namespace Mezza;

public sealed unsafe class BackTrack : MezModule
{
    private static readonly ThePlayer the_player = new ThePlayer();
    private static readonly PlayerList player_list = new PlayerList();
    private static readonly PosX pos_x = new PosX();
    private static readonly PosY pos_y = new PosY();
    private static readonly PosZ pos_z = new PosZ();
    private static readonly EntityId entity_id = new EntityId();
    private static readonly KeyBindAttackPressed key_bind_attack_pressed = new KeyBindAttackPressed();
    private static readonly ObjectMouseOver object_mouse_over = new ObjectMouseOver();

    public readonly CheckboxSetting enabled_setting;
    public readonly TrackbarSetting latency_setting;
    public readonly TrackbarSetting distance_setting;
    public readonly TrackbarSetting cooldown_setting;
    public readonly CheckboxSetting render_setting;

    private static bool active;
    private static bool prev_click;
    private static int target_id;
    private static double saved_x;
    private static double saved_y;
    private static double saved_z;
    private static long start_time;
    private static long cooldown_until;

    private static Thread? holder_thread;
    private static volatile bool hold_active;
    private static volatile nint hold_ref;
    private static double hold_x;
    private static double hold_y;
    private static double hold_z;

    public BackTrack() : base("BackTrack", ModuleCategory.combat)
    {
        enabled_setting = new CheckboxSetting("Enabled");
        latency_setting = new TrackbarSetting("Latency", 100f, 0f, 500f, "0");
        distance_setting = new TrackbarSetting("Target Distance", 4f, 1f, 6f, "0.0");
        cooldown_setting = new TrackbarSetting("Cooldown", 1f, 0f, 10f, "0.0");
        render_setting = new CheckboxSetting("Render Server Pos");

        AddSetting(enabled_setting);
        AddSetting(latency_setting);
        AddSetting(distance_setting);
        AddSetting(cooldown_setting);
        AddSetting(render_setting);
    }

    public override void OnEnable()
    {
        if (holder_thread == null)
        {
            holder_thread = new Thread(HolderLoop);
            holder_thread.IsBackground = true;
            holder_thread.Start();
        }
    }

    private static void HolderLoop()
    {
        while (true)
        {
            if (!hold_active || hold_ref == 0)
            {
                Thread.Sleep(1);
                continue;
            }

            if (Jni.env == null)
                Jni.Attach();

            if (Jni.env == null)
            {
                Thread.Sleep(1);
                continue;
            }

            JObject* target = (JObject*)hold_ref;

            OtherPlayerMP.Hold(target, hold_x, hold_y, hold_z);

            if (pos_x.Get(target) != hold_x || pos_y.Get(target) != hold_y || pos_z.Get(target) != hold_z)
                EntitySetPosition.Call(target, hold_x, hold_y, hold_z);

            Thread.Sleep(0);
        }
    }

    public override void OnTick()
    {
        if (!enabled_setting.value)
        {
            active = false;
            hold_active = false;
            return;
        }

        if (Jni.env == null)
            return;

        ref JniEnv env = ref *Jni.env;

        JObject* self = the_player.Current;
        JObject* list = player_list.Current;

        if (self == null || list == null)
        {
            active = false;
            hold_active = false;
            return;
        }

        long now = Environment.TickCount64;

        if (active)
        {
            if (key_bind_attack_pressed.Boolean)
            {
                JObject* mop_click = object_mouse_over.Current;
                JObject* hit_click = mop_click != null ? MovingObjectPosition.GetEntityHit(mop_click) : null;

                Log.Info($"bt ac click hit={(hit_click != null)} same={(hit_click != null && entity_id.Get(hit_click) == target_id)}");
            }

            if (now - start_time >= (long)latency_setting.value)
            {
                active = false;
                hold_active = false;
                cooldown_until = now + (long)(cooldown_setting.value * 1000f);
                return;
            }

            if (FindById(list, target_id) == null)
            {
                active = false;
                hold_active = false;
                cooldown_until = now;
                return;
            }

            return;
        }

        if (now < cooldown_until)
            return;

        bool click = key_bind_attack_pressed.Boolean;
        bool click_edge = click && !prev_click;
        prev_click = click;

        if (!click_edge)
            return;

        JObject* mop = object_mouse_over.Current;

        if (mop == null)
            return;

        JObject* hit = MovingObjectPosition.GetEntityHit(mop);

        if (hit == null || env.IsSameObject(hit, self) || !InPlayerList(list, hit))
            return;

        double dx = pos_x.Get(hit) - pos_x.Get(self);
        double dy = pos_y.Get(hit) - pos_y.Get(self);
        double dz = pos_z.Get(hit) - pos_z.Get(self);

        double dist = distance_setting.value;

        if (dx * dx + dy * dy + dz * dz > dist * dist)
            return;

        active = true;
        target_id = entity_id.Get(hit);
        saved_x = pos_x.Get(hit);
        saved_y = pos_y.Get(hit);
        saved_z = pos_z.Get(hit);
        start_time = now;

        if (hold_ref != 0)
        {
            env.DeleteGlobalRef((JObject*)hold_ref);
            hold_ref = 0;
        }

        hold_x = saved_x;
        hold_y = saved_y;
        hold_z = saved_z;
        hold_ref = (nint)env.NewGlobalRef(hit);
        hold_active = true;
    }

    private static JObject* FindById(JObject* list, int id)
    {
        int count = player_list.Size(list);

        for (int i = 0; i < count; i++)
        {
            JObject* entity = player_list.Get(list, i);

            if (entity == null)
                continue;

            if (entity_id.Get(entity) == id)
                return entity;
        }

        return null;
    }

    private static bool InPlayerList(JObject* list, JObject* entity)
    {
        ref JniEnv env = ref *Jni.env;

        int count = player_list.Size(list);

        for (int i = 0; i < count; i++)
        {
            JObject* player = player_list.Get(list, i);

            if (player != null && env.IsSameObject(player, entity))
                return true;
        }

        return false;
    }
}
