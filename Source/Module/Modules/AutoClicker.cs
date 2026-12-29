namespace Mezza;

public sealed class AutoClicker : MezModule
{
    public readonly CheckboxSetting enabled_setting;
    public readonly TrackbarSetting cps_setting;

    public AutoClicker() : base("Auto Clicker", "Combat")
    {
        enabled_setting = new CheckboxSetting("Enabled", true);
        cps_setting = new TrackbarSetting("Clicks Per Second", 12f, 0f, 20f);

        AddSetting(enabled_setting);
        AddSetting(cps_setting);
    }
}
