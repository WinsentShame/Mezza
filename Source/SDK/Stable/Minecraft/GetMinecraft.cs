namespace Mezza.Minecraft;

public sealed unsafe class GetMinecraft : MSDK
{
    public GetMinecraft() : base("ave", "A", "()Lave;", true)
    {
    }

    protected override JObject* Read(ref JniEnv env)
    {
        return env.CallStaticObjectMethod(clazz, method);
    }
}
