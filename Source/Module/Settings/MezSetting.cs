namespace Mezza;

public abstract class MezSetting
{
    public readonly string name;

    protected MezSetting(string name)
    {
        this.name = name;
    }
}

public sealed class CheckboxSetting : MezSetting
{
    public bool value;

    public CheckboxSetting(string name, bool value = false) : base(name)
    {
        this.value = value;
    }
}

public sealed class TrackbarSetting : MezSetting
{
    public float value;
    public readonly float min;
    public readonly float max;
    public readonly string format;

    public TrackbarSetting(string name, float value, float min, float max, string format = "0.0") : base(name)
    {
        this.value = value;
        this.min = min;
        this.max = max;
        this.format = format;
    }
}

public sealed class DropdownSetting : MezSetting
{
    public string[] options;
    public int index;

    public DropdownSetting(string name, int index, params string[] options) : base(name)
    {
        this.index = index;
        this.options = options;
    }
}

public sealed class ButtonSetting : MezSetting
{
    public readonly Action action;

    public ButtonSetting(string name, Action action) : base(name)
    {
        this.action = action;
    }
}


