namespace Mezza;

public static unsafe class Jni
{
    [ThreadStatic] public static JniEnv* env;
    public static JavaVM* vm;

    public static bool Attach()
    {
        JavaVM* got_vm = null;
        int count = 0;
        if (JniNative.JNI_GetCreatedJavaVMs(&got_vm, 1, &count) != 0 || count < 1 || got_vm == null) return false;
        vm = got_vm;

        void* e = null;
        int rc = vm->Functions->GetEnv(vm, &e, JniConstants.JNI_VERSION_1_8);

        if (rc != JniConstants.JNI_OK || e == null)
        {
            JavaVMAttachArgs args = default;
            args.Version = JniConstants.JNI_VERSION_1_8;
            rc = vm->Functions->AttachCurrentThread(vm, &e, &args);
            if (rc != JniConstants.JNI_OK || e == null) return false;
        }

        env = (JniEnv*)e;
        return true;
    }

    public static bool AttachWithRetry(int attempts = 300, int delay_ms = 200)
    {
        for (int i = 0; i < attempts; i++)
        {
            try { if (Attach()) return true; } catch { }
            Thread.Sleep(delay_ms);
        }
        return false;
    }
}
