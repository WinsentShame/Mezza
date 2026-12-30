using Mezza.Minecraft;

namespace Mezza.PlayerControllerMP;

public sealed unsafe class OnPlayerRightClick : MSDK
{
    private static readonly PlayerController player_controller = new PlayerController();

    public OnPlayerRightClick() : base("bda", "a", "(Lbew;Lbdb;Lzx;Lcj;Lcq;Laui;)Z")
    {
    }

    public bool Call(JObject* player, JObject* world, JObject* stack, JObject* pos, JObject* face, JObject* hit)
    {
        if (Jni.env == null)
            return false;

        ref JniEnv env = ref *Jni.env;

        if (!Init(ref env))
            return false;

        JObject* controller = player_controller.Current;

        if (controller == null)
            return false;

        JValue* args = stackalloc JValue[6];
        args[0].L = player;
        args[1].L = world;
        args[2].L = stack;
        args[3].L = pos;
        args[4].L = face;
        args[5].L = hit;

        return env.CallBooleanMethodA(controller, method, args);
    }
}
