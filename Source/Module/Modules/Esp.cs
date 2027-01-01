using System.Numerics;
using Native.Overlay;
using Mezza.ActiveRenderInfo;
using Mezza.Entity;
using Mezza.Minecraft;
using Mezza.Util;
using Mezza.World;

namespace Mezza;

public sealed unsafe class Esp : MezModule
{
    private static readonly ThePlayer the_player = new ThePlayer();
    private static readonly PlayerList player_list = new PlayerList();
    private static readonly EntityId entity_id = new EntityId();
    private static readonly EntityBoundingBox entity_bounding_box = new EntityBoundingBox();
    private static readonly PosX pos_x = new PosX();
    private static readonly PosY pos_y = new PosY();
    private static readonly PosZ pos_z = new PosZ();
    private static readonly PrevPosX prev_pos_x = new PrevPosX();
    private static readonly PrevPosY prev_pos_y = new PrevPosY();
    private static readonly PrevPosZ prev_pos_z = new PrevPosZ();
    private static readonly TimerPartialTicks timer_partial_ticks = new TimerPartialTicks();

    public readonly CheckboxSetting enabled_setting;
    public readonly TrackbarSetting opacity_setting;
    public readonly TrackbarSetting distance_setting;

    private static readonly float[] clip = new float[16];
    private static long last_log;
    private static long last_log2;
    private static long last_log3;

    public Esp() : base("ESP", ModuleCategory.visuals)
    {
        enabled_setting = new CheckboxSetting("Enabled");
        opacity_setting = new TrackbarSetting("Opacity", 100f, 1f, 100f, "0");
        distance_setting = new TrackbarSetting("Distance", 64f, 1f, 256f, "0");

        AddSetting(enabled_setting);
        AddSetting(opacity_setting);
        AddSetting(distance_setting);
    }

    public override void OnRender(nint draw)
    {
        if (!enabled_setting.value)
            return;

        if (Jni.env == null)
            return;

        JObject* self = the_player.Current;
        JObject* list = player_list.Current;

        if (self == null || list == null)
            return;

        if (!RenderInfo.ClipMatrix(clip))
            return;

        long now = Environment.TickCount64;

        if (now - last_log > 1000)
        {
            last_log = now;
            Log.Info($"esp clip {clip[0]:0.000} {clip[5]:0.000} {clip[10]:0.000} {clip[11]:0.000} {clip[15]:0.000} | {clip[12]:0.0} {clip[13]:0.0} {clip[14]:0.0}");
        }

        Vector2 center = ImGuiViewport.GetCenter(ImGui.GetMainViewport());
        float screen_w = center.X * 2f;
        float screen_h = center.Y * 2f;

        float opacity = opacity_setting.value / 100f;
        uint color = WidgetStyle.WithAlpha(WidgetStyle.accent, opacity);

        int count = player_list.Size(list);
        int self_id = entity_id.Get(self);
        int drawn = 0;

        double partial = timer_partial_ticks.Float;
        double cam_x = prev_pos_x.Get(self) + (pos_x.Get(self) - prev_pos_x.Get(self)) * partial;
        double cam_y = prev_pos_y.Get(self) + (pos_y.Get(self) - prev_pos_y.Get(self)) * partial;
        double cam_z = prev_pos_z.Get(self) + (pos_z.Get(self) - prev_pos_z.Get(self)) * partial;

        for (int i = 0; i < count; i++)
        {
            JObject* entity = player_list.Get(list, i);

            if (entity == null)
                continue;

            if (entity_id.Get(entity) == self_id)
                continue;

            double ex = prev_pos_x.Get(entity) + (pos_x.Get(entity) - prev_pos_x.Get(entity)) * partial;
            double ey = prev_pos_y.Get(entity) + (pos_y.Get(entity) - prev_pos_y.Get(entity)) * partial;
            double ez = prev_pos_z.Get(entity) + (pos_z.Get(entity) - prev_pos_z.Get(entity)) * partial;

            double dx = ex - cam_x;
            double dy = ey - cam_y;
            double dz = ez - cam_z;

            if (dx * dx + dy * dy + dz * dz > distance_setting.value * distance_setting.value)
                continue;

            JObject* box = entity_bounding_box.Get(entity);

            if (box == null)
                continue;

            double min_x = AxisAlignedBB.MinX(box);
            double min_y = AxisAlignedBB.MinY(box);
            double min_z = AxisAlignedBB.MinZ(box);
            double max_x = AxisAlignedBB.MaxX(box);
            double max_y = AxisAlignedBB.MaxY(box);
            double max_z = AxisAlignedBB.MaxZ(box);

            double off_x = ex - pos_x.Get(entity);
            double off_y = ey - pos_y.Get(entity);
            double off_z = ez - pos_z.Get(entity);

            if (now - last_log2 > 1000)
            {
                last_log2 = now;
                Log.Info($"esp ent pos={pos_x.Get(entity):0.0},{pos_y.Get(entity):0.0},{pos_z.Get(entity):0.0} box={min_x:0.0},{min_y:0.0},{min_z:0.0},{max_x:0.0},{max_y:0.0},{max_z:0.0} wrow={clip[3]:0.000},{clip[7]:0.000},{clip[11]:0.000},{clip[15]:0.000}");
            }

            float x1 = float.MaxValue;
            float y1 = float.MaxValue;
            float x2 = float.MinValue;
            float y2 = float.MinValue;
            bool any = false;

            for (int corner = 0; corner < 8; corner++)
            {
                double px_world = ((corner & 1) == 0 ? min_x : max_x) + off_x;
                double py_world = ((corner & 2) == 0 ? min_y : max_y) + off_y;
                double pz_world = ((corner & 4) == 0 ? min_z : max_z) + off_z;

                double rx = px_world - cam_x;
                double ry = py_world - cam_y;
                double rz = pz_world - cam_z;

                if (!RenderInfo.WorldToScreen(clip, rx, ry, rz, screen_w, screen_h, out float sx, out float sy))
                    continue;

                any = true;

                if (sx < x1) x1 = sx;
                if (sy < y1) y1 = sy;
                if (sx > x2) x2 = sx;
                if (sy > y2) y2 = sy;
            }

            if (!any)
                continue;

            if (x2 < 0f || y2 < 0f || x1 > screen_w || y1 > screen_h)
                continue;

            ImGui.AddRect(draw, new Vector2(x1, y1), new Vector2(x2, y2), color, 0f, 0, 1.5f);
            drawn++;
        }

        if (now - last_log3 > 1000)
        {
            last_log3 = now;
            Log.Info($"esp players={count} drawn={drawn}");
        }
    }
}
