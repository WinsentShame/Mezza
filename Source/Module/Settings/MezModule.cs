namespace Mezza;

public abstract class MezModule
{
    public readonly string name;
    public readonly string category;
    public readonly string description;

    public bool enabled;
    public bool in_arraylist = true;
    public readonly List<MezSetting> settings = new();

    protected MezModule(string name, string category, string description = "")
    {
        this.name = name;
        this.category = category;
        this.description = description;
    }

    protected void AddSetting(MezSetting setting)
    {
        settings.Add(setting);

        if (setting is CheckboxSetting checkbox && setting.name == "Enabled")
            enabled = checkbox.value;
    }

    public void Toggle()
    {
        SetEnabled(!enabled);
    }

    public void SetEnabled(bool value)
    {
        if (enabled == value)
            return;

        enabled = value;

        if (enabled) OnEnable();
        else OnDisable();
    }

    public virtual void OnEnable() { }
    public virtual void OnDisable() { }
    public virtual void OnTick() { }
    public virtual void OnRender(nint draw) { }
}
