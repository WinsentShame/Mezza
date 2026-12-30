using Mezza.GameSettings;

namespace Mezza.KeyBinding
{
    public sealed unsafe class KeyBindJumpPressed : MSDK
    {
        private static readonly KeyBindJump key_bind_jump = new KeyBindJump();

        public KeyBindJumpPressed() : base("avb", "h", "Z")
        {
        }

        protected override bool ReadBoolean(ref JniEnv env)
        {
            JObject* key_binding = key_bind_jump.Current;

            if (key_binding == null)
                return false;

            return env.GetBooleanField(key_binding, field);
        }

        protected override void WriteBoolean(ref JniEnv env, bool value)
        {
            JObject* key_binding = key_bind_jump.Current;

            if (key_binding == null)
                return;

            env.SetBooleanField(key_binding, field, value);
        }
    }
}
