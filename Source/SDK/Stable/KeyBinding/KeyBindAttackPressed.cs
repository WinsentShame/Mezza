using Mezza.GameSettings;

namespace Mezza.KeyBinding
{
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

        protected override void WriteBoolean(ref JniEnv env, bool value)
        {
            JObject* key_binding = key_bind_attack.Current;

            if (key_binding == null)
                return;

            env.SetBooleanField(key_binding, field, value);
        }
    }
}
