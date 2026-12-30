namespace Mezza.GameSettings;

public sealed unsafe class KeyBindJump : MSDK
{
    private static readonly GameSettings game_settings = new GameSettings();

    public KeyBindJump() : base("avh", "ac", "Lavb;")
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

