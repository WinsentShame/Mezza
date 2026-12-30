using System.Globalization;
using System.Text;

namespace Mezza;

public sealed class Config : MezModule
{
    private static readonly string config_dir = Path.Combine(Environment.CurrentDirectory, "MezzaConfigs");
    private static long last_refresh;

    private readonly DropdownSetting config_setting;

    public Config() : base("Config", ModuleCategory.misc)
    {
        in_arraylist = false;
        bindable = false;

        config_setting = new DropdownSetting("Config", 0, GetConfigs());

        AddSetting(config_setting);
        AddSetting(new ButtonSetting("Save", SaveSelected));
        AddSetting(new ButtonSetting("Load", LoadSelected));

        SetEnabled(true);
    }


    public override void OnTick()
    {
        long now = Environment.TickCount64;

        if (now - last_refresh < 2000)
            return;

        last_refresh = now;
        RefreshConfigs();
    }

    private static string[] GetConfigs()
    {
        try
        {
            if (!Directory.Exists(config_dir))
                Directory.CreateDirectory(config_dir);

            string[] files = Directory.GetFiles(config_dir, "*.txt");
            string[] names = new string[files.Length];

            for (int i = 0; i < files.Length; i++)
                names[i] = Path.GetFileNameWithoutExtension(files[i]);

            Array.Sort(names, StringComparer.OrdinalIgnoreCase);

            if (names.Length == 0)
                return new[] { "default" };

            return names;
        }
        catch
        {
            return new[] { "default" };
        }
    }

    private void RefreshConfigs()
    {
        if (config_setting == null)
            return;

        string current = config_setting.options.Length > 0
            ? config_setting.options[config_setting.index]
            : "";

        config_setting.options = GetConfigs();

        int index = Array.IndexOf(config_setting.options, current);

        if (index >= 0)
            config_setting.index = index;
        else if (config_setting.index >= config_setting.options.Length)
            config_setting.index = config_setting.options.Length - 1;

        if (config_setting.index < 0)
            config_setting.index = 0;
    }

    private void SaveSelected()
    {
        try
        {
            string name = config_setting.options.Length > 0
                ? config_setting.options[config_setting.index]
                : "default";

            Directory.CreateDirectory(config_dir);

            StringBuilder builder = new StringBuilder();

            for (int i = 0; i < ModuleManager.modules.Count; i++)
            {
                MezModule module = ModuleManager.modules[i];

                for (int j = 0; j < module.settings.Count; j++)
                {
                    MezSetting setting = module.settings[j];

                    if (setting is CheckboxSetting checkbox)
                        builder.Append(module.name).Append('.').Append(setting.name).Append('=').Append(checkbox.value ? "1" : "0").Append('\n');
                    else if (setting is TrackbarSetting trackbar)
                        builder.Append(module.name).Append('.').Append(setting.name).Append('=').Append(trackbar.value.ToString("R", CultureInfo.InvariantCulture)).Append('\n');
                    else if (setting is DropdownSetting dropdown)
                        builder.Append(module.name).Append('.').Append(setting.name).Append('=').Append(dropdown.index.ToString(CultureInfo.InvariantCulture)).Append('\n');
                }

                builder.Append(module.name).Append(".Bind=").Append(module.bind.ToString(CultureInfo.InvariantCulture)).Append('\n');
            }

            File.WriteAllText(Path.Combine(config_dir, name + ".txt"), builder.ToString());
            RefreshConfigs();
        }
        catch
        {
        }
    }

    private void LoadSelected()
    {
        try
        {
            if (config_setting.options.Length == 0)
                return;

            string name = config_setting.options[config_setting.index];
            string path = Path.Combine(config_dir, name + ".txt");

            if (!File.Exists(path))
                return;

            string[] lines = File.ReadAllLines(path);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                int eq = line.IndexOf('=');
                if (eq <= 0)
                    continue;

                string key = line.Substring(0, eq);
                string value = line.Substring(eq + 1);

                int dot = key.IndexOf('.');
                if (dot <= 0)
                    continue;

                string module_name = key.Substring(0, dot);
                string setting_name = key.Substring(dot + 1);

                MezModule? module = ModuleManager.Get(module_name);
                if (module == null)
                    continue;

                if (setting_name == "Bind")
                {
                    if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int bind_vk))
                        module.bind = bind_vk;

                    continue;
                }

                for (int j = 0; j < module.settings.Count; j++)
                {
                    MezSetting setting = module.settings[j];
                    if (setting.name != setting_name)
                        continue;

                    if (setting is CheckboxSetting checkbox)
                    {
                        bool on = value == "1" || value.Equals("true", StringComparison.OrdinalIgnoreCase);
                        checkbox.value = on;

                        if (setting.name == "Enabled")
                            module.SetEnabled(on);
                    }
                    else if (setting is TrackbarSetting trackbar)
                    {
                        if (float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out float parsed))
                            trackbar.value = parsed;
                    }
                    else if (setting is DropdownSetting dropdown)
                    {
                        if (int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
                        {
                            if (parsed < 0)
                                parsed = 0;

                            if (dropdown.options.Length > 0 && parsed >= dropdown.options.Length)
                                parsed = dropdown.options.Length - 1;

                            dropdown.index = parsed;
                        }
                    }

                    break;
                }
            }
        }
        catch { }
    }
}
