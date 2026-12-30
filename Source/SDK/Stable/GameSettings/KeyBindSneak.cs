namespace Mezza.GameSettings;

public sealed unsafe class KeyBindSneak : MSDK
{
    private static readonly GameSettings game_settings = new GameSettings();

    public KeyBindSneak() : base("avh", "ad", "Lavb;")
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

