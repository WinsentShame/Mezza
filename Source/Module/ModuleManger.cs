namespace Mezza;

public static class ModuleManager
{
    public static readonly List<MezModule> modules = new();

    public static void Init()
    {
        modules.Add(new AutoSprint());
        modules.Add(new AutoClicker());
        modules.Add(new ArrayList());
        modules.Add(new AimAssist());
        modules.Add(new Config());
        modules.Add(new HitBoxes());
        modules.Add(new Scaffold());
        modules.Add(new FakeLag());
        modules.Add(new BackTrack());
        modules.Add(new JumpReset());
        modules.Add(new FpsCounter());
        modules.Add(new NoJumpDelay());
        modules.Add(new Esp());
        modules.Add(new HitSelect());
    }

    public static void Tick()
    {
        for (int i = 0; i < modules.Count; i++)
        {
            MezModule module = modules[i];
            if (module.enabled)
                module.OnTick();
        }
    }

    public static void Render(nint draw)
    {
        for (int i = 0; i < modules.Count; i++)
        {
            MezModule module = modules[i];
            if (module.enabled)
                module.OnRender(draw);
        }
    }

    public static MezModule? Get(string name)
    {
        for (int i = 0; i < modules.Count; i++)
        {
            if (modules[i].name == name)
                return modules[i];
        }

        return null;
    }
}
