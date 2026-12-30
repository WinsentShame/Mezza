using Mezza.Minecraft;

namespace Mezza.GameSettings;

public sealed unsafe class KeyBindAttack : MSDK
{
    private static readonly GameSettings game_settings = new GameSettings();

    public KeyBindAttack() : base("avh", "ai", "Lavb;")
    {
    }

    protected override JObject* Read(ref JniEnv env)
    {
        JObject* settings = game_settings.Current;

        if (settings == null)
            return null;

        return env.GetObjectField(settings, field);
    }
}

public sealed unsafe class KeyBindAttackPressed : MSDK
{
    private static readonly KeyBindAttack key_bind_attack = new KeyBindAttack();

    public KeyBindAttackPressed() : base("avb", "h", "Z")
    {
    }

    protected override bool ReadBoolean(ref JniEnv env)
    {
        JObject* key_binding = key_bind_attack.Current;

        if (key_binding == null)
            return false;

        return env.GetBooleanField(key_binding, field);
    }
}
