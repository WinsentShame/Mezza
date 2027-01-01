namespace Mezza.ActiveRenderInfo;

public static unsafe class RenderInfo
{
    private static JClass* clazz;
    private static JFieldID* modelview_field;
    private static JFieldID* projection_field;
    private static JMethodID* float_get;

    private static bool Init(ref JniEnv env)
    {
        if (clazz != null)
            return true;

        JClass* cls = ClassLoader.FindClass("auz");

        if (cls == null)
            return false;

        modelview_field = env.GetStaticFieldID(cls, "b", "Ljava/nio/FloatBuffer;");
        projection_field = env.GetStaticFieldID(cls, "c", "Ljava/nio/FloatBuffer;");

        if (modelview_field == null || projection_field == null)
        {
            env.ExceptionClear();
            return false;
        }

        clazz = cls;
        return true;
    }

    public static bool ClipMatrix(float[] clip)
    {
        if (Jni.env == null || clip == null || clip.Length < 16)
            return false;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return false;

        JObject* mv = env.GetStaticObjectField(clazz, modelview_field);
        JObject* pj = env.GetStaticObjectField(clazz, projection_field);

        if (mv == null || pj == null)
            return false;

        if (float_get == null)
        {
            JClass* buf_cls = env.GetObjectClass(mv);

            if (buf_cls == null)
                return false;

            float_get = env.GetMethodID(buf_cls, "get", "(I)F");

            if (float_get == null)
            {
                env.ExceptionClear();
                return false;
            }
        }

        float[] m = new float[16];
        float[] p = new float[16];

        for (int i = 0; i < 16; i++)
        {
            JValue arg = default;
            arg.I = i;

            m[i] = env.CallFloatMethodA(mv, float_get, &arg);
            p[i] = env.CallFloatMethodA(pj, float_get, &arg);
        }

        for (int c = 0; c < 4; c++)
        {
            for (int r = 0; r < 4; r++)
            {
                float sum = 0f;

                for (int k = 0; k < 4; k++)
                    sum += p[k * 4 + r] * m[c * 4 + k];

                clip[c * 4 + r] = sum;
            }
        }

        return true;
    }

    public static bool WorldToScreen(float[] clip, double x, double y, double z, float w, float h, out float sx, out float sy)
    {
        sx = 0f;
        sy = 0f;

        double cx = clip[0] * x + clip[4] * y + clip[8] * z + clip[12];
        double cy = clip[1] * x + clip[5] * y + clip[9] * z + clip[13];
        double cw = clip[3] * x + clip[7] * y + clip[11] * z + clip[15];

        if (cw <= 0.0001)
            return false;

        double ndc_x = cx / cw;
        double ndc_y = cy / cw;

        sx = (float)((ndc_x * 0.5 + 0.5) * w);
        sy = (float)((0.5 - ndc_y * 0.5) * h);

        return true;
    }

}
