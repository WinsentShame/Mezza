namespace Mezza.Entity
{
    public sealed unsafe class PrevPosZ : MSDK
    {
        public PrevPosZ() : base("pk", "r", "D")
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
