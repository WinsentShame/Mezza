using Mezza;
using Mezza.GameSettings;

public sealed unsafe class KeyBindUseItemPressed : MSDK
{
    private static readonly KeyBindUseItem key_bind_use_item = new KeyBindUseItem();

    public KeyBindUseItemPressed() : base("avb", "h", "Z")
    {
    }

    protected override bool ReadBoolean(ref JniEnv env)
    {
        JObject* key_binding = key_bind_use_item.Current;

        if (key_binding == null)
            return false;

        return env.GetBooleanField(key_binding, field);
    }

    protected override void WriteBoolean(ref JniEnv env, bool value)
    {
        JObject* key_binding = key_bind_use_item.Current;

        if (key_binding == null)
            return;

        env.SetBooleanField(key_binding, field, value);
    }
}
