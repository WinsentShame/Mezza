using Mezza.Entity;
using Mezza.Minecraft;
using Mezza.Util;
using Mezza.World;

namespace Mezza;

public sealed unsafe class HitBoxes : MezModule
{
    private static readonly ThePlayer the_player = new ThePlayer();
    private static readonly PlayerList player_list = new PlayerList();
    private static readonly PosX pos_x = new PosX();
    private static readonly PosY pos_y = new PosY();
    private static readonly PosZ pos_z = new PosZ();
    private static readonly EntityWidth entity_width = new EntityWidth();
    private static readonly EntityHeight entity_height = new EntityHeight();
    private static readonly EntityBoundingBox entity_bounding_box = new EntityBoundingBox();

    public readonly CheckboxSetting enabled_setting;
    public readonly TrackbarSetting expand_setting;
    public readonly CheckboxSetting vertical_setting;

    public HitBoxes() : base("HitBoxes", ModuleCategory.combat)
    {
        enabled_setting = new CheckboxSetting("Enabled");
        expand_setting = new TrackbarSetting("Expand", 0.02f, 0.01f, 0.03f, "0.00");

        vertical_setting = new CheckboxSetting("Vertical");

        AddSetting(enabled_setting);
        AddSetting(expand_setting);
        AddSetting(vertical_setting);
    }

    public override void OnTick()
    {
        if (!enabled_setting.value)
            return;

        if (Jni.env == null)
            return;

        ref JniEnv env = ref *Jni.env;

        JObject* self = the_player.Current;

        if (self == null)
            return;

        JObject* list = player_list.Current;

        if (list == null)
            return;

        int count = player_list.Size(list);

        if (count <= 0)
            return;

        double expand = expand_setting.value;
        double expand_y = vertical_setting.value ? expand : 0;

        for (int i = 0; i < count; i++)
        {
            JObject* entity = player_list.Get(list, i);

            if (entity == null || env.IsSameObject(entity, self))
                continue;

            JObject* box = entity_bounding_box.Get(entity);

            if (box == null)
                continue;

            double x = pos_x.Get(entity);
            double y = pos_y.Get(entity);
            double z = pos_z.Get(entity);

            double half = entity_width.Get(entity) / 2.0;

            AxisAlignedBB.SetBounds(box,
                x - half - expand, y - expand_y, z - half - expand,
                x + half + expand, y + entity_height.Get(entity) + expand_y, z + half + expand);
        }
    }
}
