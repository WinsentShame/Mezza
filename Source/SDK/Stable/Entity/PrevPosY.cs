namespace Mezza.Entity
{
    public sealed unsafe class PrevPosY : MSDK
    {
        public PrevPosY() : base("pk", "q", "D")
        {
        }

        public double Get(JObject* entity)
        {
            if (Jni.env == null || entity == null)
                return 0;

            ref JniEnv env = ref *Jni.env;

            if (!Init(ref env))
                return 0;

            return env.GetDoubleField(entity, field);
        }
    }
}
