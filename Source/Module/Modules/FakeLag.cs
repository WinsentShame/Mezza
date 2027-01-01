using Mezza.GameSettings;
using Mezza.KeyBinding;
using Mezza.Netty;
using Mezza.Network;
using Mezza.Util;

namespace Mezza;

public sealed unsafe class FakeLag : MezModule
{
    private static readonly TheChannel the_channel = new TheChannel();
    private static readonly KeyBindAttackPressed key_bind_attack_pressed = new KeyBindAttackPressed();

    public readonly CheckboxSetting enabled_setting;
    public readonly DropdownSetting mode_setting;
    public readonly TrackbarSetting delay_setting;
    public readonly TrackbarSetting offset_setting;

    private static long applied_delay = -1;
    private static long last_log;
    private static long bypass_until;
    private static bool prev_attack;

    public FakeLag() : base("FakeLag", ModuleCategory.misc)
    {
        enabled_setting = new CheckboxSetting("Enabled");
        mode_setting = new DropdownSetting("Mode", 0, "Latency", "Dynamic", "Repel");
        delay_setting = new TrackbarSetting("Delay", 100f, 0f, 1000f, "0");
        offset_setting = new TrackbarSetting("Transmission Offset", 0f, 0f, 200f, "0");

        AddSetting(enabled_setting);
        AddSetting(mode_setting);
        AddSetting(delay_setting);
        AddSetting(offset_setting);
    }

    public override void OnTick()
    {
        if (!enabled_setting.value)
            return;

        if (Jni.env == null)
            return;

        JObject* channel = the_channel.Current;

        long now_ms = Environment.TickCount64;

        if (now_ms - last_log > 500)
        {
            last_log = now_ms;
            Log.Info($"fl ch={channel != null} has={NettyTraffic.Has(channel)} delay={delay_setting.value} bypass={now_ms < bypass_until}");
        }

        if (channel == null)
            return;

        bool attack = key_bind_attack_pressed.Boolean;

        if (attack && !prev_attack)
            bypass_until = now_ms + 150;

        prev_attack = attack;

        long delay = now_ms < bypass_until ? 0 : (long)delay_setting.value;

        if (delay <= 0)
        {
            if (applied_delay != 0)
            {
                applied_delay = 0;
                NettyTraffic.Apply(channel, 0);
            }

            return;
        }

        if (delay != applied_delay || !NettyTraffic.Has(channel))
        {
            applied_delay = delay;
            NettyTraffic.Apply(channel, delay);
        }
    }

    public override void OnDisable()
    {
        if (Jni.env == null)
            return;

        JObject* channel = the_channel.Current;

        if (channel != null)
            NettyTraffic.Apply(channel, 0);

        applied_delay = -1;
        bypass_until = 0;
        prev_attack = false;
    }
}