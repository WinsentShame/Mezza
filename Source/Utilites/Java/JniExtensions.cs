using System.Runtime.InteropServices;

namespace Mezza
{
    public static unsafe class JniExtensions
    {
            public static string? JStringToString(this ref JniEnv env, JString* jstring)
        {
            fixed (JniEnv* envPtr = &env)
            {
                if (jstring == null)
                    return null;

                byte* utfChars = env.Functions->GetStringUTFChars(envPtr, jstring, null);

                if (utfChars == null)
                    return null;

                try
                {
                    int len = env.Functions->GetStringUTFLength(envPtr, jstring);
                    return Marshal.PtrToStringUTF8((nint)utfChars, len);
                }
                finally { env.Functions->ReleaseStringUTFChars(envPtr, jstring, utfChars); }
            }
        }

        public static int GetJavaVM(this ref JniEnv env, JavaVM** vm)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetJavaVM(envPtr, vm);
            }
        }

        public static void GetStringRegion(this ref JniEnv env, JString* str, int start, int len, ushort* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->GetStringRegion(envPtr, str, start, len, buf);
            }
        }

        public static void GetStringUTFRegion(this ref JniEnv env, JString* str, int start, int len, byte* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->GetStringUTFRegion(envPtr, str, start, len, buf);
            }
        }

        public static void* GetPrimitiveArrayCritical(this ref JniEnv env, JArray* array, byte* isCopy)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetPrimitiveArrayCritical(envPtr, array, isCopy);
            }
        }

        public static void ReleasePrimitiveArrayCritical(this ref JniEnv env, JArray* array, void* carray, int mode)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->ReleasePrimitiveArrayCritical(envPtr, array, carray, mode);
            }
        }

        public static ushort* GetStringCritical(this ref JniEnv env, JString* str, byte* isCopy)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetStringCritical(envPtr, str, isCopy);
            }
        }

        public static void ReleaseStringCritical(this ref JniEnv env, JString* str, ushort* chars)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->ReleaseStringCritical(envPtr, str, chars);
            }
        }

        public static JWeak* NewWeakGlobalRef(this ref JniEnv env, JObject* obj)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->NewWeakGlobalRef(envPtr, obj);
            }
        }

        public static void DeleteWeakGlobalRef(this ref JniEnv env, JWeak* obj)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->DeleteWeakGlobalRef(envPtr, obj);
            }
        }

        public static bool ExceptionCheck(this ref JniEnv env)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->ExceptionCheck(envPtr) != 0;
            }
        }

        public static JObject* NewDirectByteBuffer(this ref JniEnv env, void* address, long capacity)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->NewDirectByteBuffer(envPtr, address, capacity);
            }
        }

        public static void* GetDirectBufferAddress(this ref JniEnv env, JObject* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetDirectBufferAddress(envPtr, buf);
            }
        }

        public static long GetDirectBufferCapacity(this ref JniEnv env, JObject* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetDirectBufferCapacity(envPtr, buf);
            }
        }

        public static JObjectRefType GetObjectRefType(this ref JniEnv env, JObject* obj)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetObjectRefType(envPtr, obj);
            }
        }

        public static JObject* GetModule(this ref JniEnv env, JClass* klass)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetModule(envPtr, klass);
            }
        }

        public static bool IsVirtualThread(this ref JniEnv env, JObject* thread)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->IsVirtualThread(envPtr, thread) != 0;
            }
        }

        public static JFieldID* GetStaticFieldID(this ref JniEnv env, JClass* klass, string name, string sig)
        {
            fixed (JniEnv* envPtr = &env)
            fixed (byte* nPtr = JniHelper.GetUtf8Bytes(name))
            fixed (byte* sPtr = JniHelper.GetUtf8Bytes(sig))
            {
                return env.Functions->GetStaticFieldID(envPtr, klass, nPtr, sPtr);
            }
        }

        public static JObject* GetStaticObjectField(this ref JniEnv env, JClass* klass, JFieldID* fieldID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetStaticObjectField(envPtr, klass, fieldID);
            }
        }

        public static bool GetStaticBooleanField(this ref JniEnv env, JClass* klass, JFieldID* fieldID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetStaticBooleanField(envPtr, klass, fieldID) != 0;
            }
        }

        public static sbyte GetStaticByteField(this ref JniEnv env, JClass* klass, JFieldID* fieldID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetStaticByteField(envPtr, klass, fieldID);
            }
        }

        public static ushort GetStaticCharField(this ref JniEnv env, JClass* klass, JFieldID* fieldID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetStaticCharField(envPtr, klass, fieldID);
            }
        }

        public static short GetStaticShortField(this ref JniEnv env, JClass* klass, JFieldID* fieldID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetStaticShortField(envPtr, klass, fieldID);
            }
        }

        public static int GetStaticIntField(this ref JniEnv env, JClass* klass, JFieldID* fieldID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetStaticIntField(envPtr, klass, fieldID);
            }
        }

        public static long GetStaticLongField(this ref JniEnv env, JClass* klass, JFieldID* fieldID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetStaticLongField(envPtr, klass, fieldID);
            }
        }

        public static float GetStaticFloatField(this ref JniEnv env, JClass* klass, JFieldID* fieldID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetStaticFloatField(envPtr, klass, fieldID);
            }
        }

        public static double GetStaticDoubleField(this ref JniEnv env, JClass* klass, JFieldID* fieldID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetStaticDoubleField(envPtr, klass, fieldID);
            }
        }

        public static void SetStaticObjectField(this ref JniEnv env, JClass* klass, JFieldID* fieldID, JObject* value)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetStaticObjectField(envPtr, klass, fieldID, value);
            }
        }

        public static void SetStaticBooleanField(this ref JniEnv env, JClass* klass, JFieldID* fieldID, bool value)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetStaticBooleanField(envPtr, klass, fieldID, value ? (byte)1 : (byte)0);
            }
        }

        public static void SetStaticByteField(this ref JniEnv env, JClass* klass, JFieldID* fieldID, sbyte value)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetStaticByteField(envPtr, klass, fieldID, value);
            }
        }

        public static void SetStaticCharField(this ref JniEnv env, JClass* klass, JFieldID* fieldID, ushort value)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetStaticCharField(envPtr, klass, fieldID, value);
            }
        }

        public static void SetStaticShortField(this ref JniEnv env, JClass* klass, JFieldID* fieldID, short value)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetStaticShortField(envPtr, klass, fieldID, value);
            }
        }

        public static void SetStaticIntField(this ref JniEnv env, JClass* klass, JFieldID* fieldID, int value)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetStaticIntField(envPtr, klass, fieldID, value);
            }
        }

        public static void SetStaticLongField(this ref JniEnv env, JClass* klass, JFieldID* fieldID, long value)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetStaticLongField(envPtr, klass, fieldID, value);
            }
        }

        public static void SetStaticFloatField(this ref JniEnv env, JClass* klass, JFieldID* fieldID, float value)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetStaticFloatField(envPtr, klass, fieldID, value);
            }
        }

        public static void SetStaticDoubleField(this ref JniEnv env, JClass* klass, JFieldID* fieldID, double value)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetStaticDoubleField(envPtr, klass, fieldID, value);
            }
        }

        public static JFieldID* GetFieldID(this ref JniEnv env, JClass* klass, string name, string sig)
        {
            fixed (JniEnv* envPtr = &env)
            fixed (byte* nPtr = JniHelper.GetUtf8Bytes(name))
            fixed (byte* sPtr = JniHelper.GetUtf8Bytes(sig))
            {
                return env.Functions->GetFieldID(envPtr, klass, nPtr, sPtr);
            }
        }

        public static JObject* GetObjectField(this ref JniEnv env, JObject* obj, JFieldID* fieldID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetObjectField(envPtr, obj, fieldID);
            }
        }

        public static bool GetBooleanField(this ref JniEnv env, JObject* obj, JFieldID* fieldID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetBooleanField(envPtr, obj, fieldID) != 0;
            }
        }

        public static sbyte GetByteField(this ref JniEnv env, JObject* obj, JFieldID* fieldID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetByteField(envPtr, obj, fieldID);
            }
        }

        public static ushort GetCharField(this ref JniEnv env, JObject* obj, JFieldID* fieldID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetCharField(envPtr, obj, fieldID);
            }
        }

        public static short GetShortField(this ref JniEnv env, JObject* obj, JFieldID* fieldID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetShortField(envPtr, obj, fieldID);
            }
        }

        public static int GetIntField(this ref JniEnv env, JObject* obj, JFieldID* fieldID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetIntField(envPtr, obj, fieldID);
            }
        }

        public static long GetLongField(this ref JniEnv env, JObject* obj, JFieldID* fieldID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetLongField(envPtr, obj, fieldID);
            }
        }

        public static float GetFloatField(this ref JniEnv env, JObject* obj, JFieldID* fieldID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetFloatField(envPtr, obj, fieldID);
            }
        }

        public static double GetDoubleField(this ref JniEnv env, JObject* obj, JFieldID* fieldID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetDoubleField(envPtr, obj, fieldID);
            }
        }

        public static void SetObjectField(this ref JniEnv env, JObject* obj, JFieldID* fieldID, JObject* value)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetObjectField(envPtr, obj, fieldID, value);
            }
        }

        public static void SetBooleanField(this ref JniEnv env, JObject* obj, JFieldID* fieldID, bool value)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetBooleanField(envPtr, obj, fieldID, value ? (byte)1 : (byte)0);
            }
        }

        public static void SetByteField(this ref JniEnv env, JObject* obj, JFieldID* fieldID, sbyte value)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetByteField(envPtr, obj, fieldID, value);
            }
        }

        public static void SetCharField(this ref JniEnv env, JObject* obj, JFieldID* fieldID, ushort value)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetCharField(envPtr, obj, fieldID, value);
            }
        }

        public static void SetShortField(this ref JniEnv env, JObject* obj, JFieldID* fieldID, short value)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetShortField(envPtr, obj, fieldID, value);
            }
        }

        public static void SetIntField(this ref JniEnv env, JObject* obj, JFieldID* fieldID, int value)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetIntField(envPtr, obj, fieldID, value);
            }
        }

        public static void SetLongField(this ref JniEnv env, JObject* obj, JFieldID* fieldID, long value)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetLongField(envPtr, obj, fieldID, value);
            }
        }

        public static void SetFloatField(this ref JniEnv env, JObject* obj, JFieldID* fieldID, float value)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetFloatField(envPtr, obj, fieldID, value);
            }
        }

        public static void SetDoubleField(this ref JniEnv env, JObject* obj, JFieldID* fieldID, double value)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetDoubleField(envPtr, obj, fieldID, value);
            }
        }

        public static int GetVersion(this ref JniEnv env)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetVersion(envPtr);
            }
        }

        public static JClass* DefineClass(this ref JniEnv env, byte* name, JObject* loader, sbyte* buf, int bufLen)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->DefineClass(envPtr, name, loader, buf, bufLen);
            }
        }

        public static JClass* FindClass(this ref JniEnv env, byte* name)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->FindClass(envPtr, name);
            }
        }

        public static JMethodID* FromReflectedMethod(this ref JniEnv env, JObject* method)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->FromReflectedMethod(envPtr, method);
            }
        }

        public static JFieldID* FromReflectedField(this ref JniEnv env, JObject* field)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->FromReflectedField(envPtr, field);
            }
        }

        public static JObject* ToReflectedMethod(this ref JniEnv env, JClass* klass, JMethodID* methodID, byte isStatic)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->ToReflectedMethod(envPtr, klass, methodID, isStatic);
            }
        }

        public static JClass* GetSuperclass(this ref JniEnv env, JClass* klass)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetSuperclass(envPtr, klass);
            }
        }

        public static bool IsAssignableFrom(this ref JniEnv env, JClass* klass1, JClass* klass2)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->IsAssignableFrom(envPtr, klass1, klass2) != 0;
            }
        }

        public static JObject* ToReflectedField(this ref JniEnv env, JClass* klass, JFieldID* fieldID, byte isStatic)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->ToReflectedField(envPtr, klass, fieldID, isStatic);
            }
        }

        public static int Throw(this ref JniEnv env, JThrowable* throwable)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->Throw(envPtr, throwable);
            }
        }

        public static int ThrowNew(this ref JniEnv env, JClass* klass, byte* message)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->ThrowNew(envPtr, klass, message);
            }
        }

        public static JThrowable* ExceptionOccurred(this ref JniEnv env)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->ExceptionOccurred(envPtr);
            }
        }

        public static void ExceptionDescribe(this ref JniEnv env)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->ExceptionDescribe(envPtr);
            }
        }

        public static void ExceptionClear(this ref JniEnv env)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->ExceptionClear(envPtr);
            }
        }

        public static void FatalError(this ref JniEnv env, byte* msg)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->FatalError(envPtr, msg);
            }
        }

        public static int PushLocalFrame(this ref JniEnv env, int capacity)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->PushLocalFrame(envPtr, capacity);
            }
        }

        public static JObject* PopLocalFrame(this ref JniEnv env, JObject* result)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->PopLocalFrame(envPtr, result);
            }
        }

        public static JObject* NewGlobalRef(this ref JniEnv env, JObject* obj)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->NewGlobalRef(envPtr, obj);
            }
        }

        public static void DeleteGlobalRef(this ref JniEnv env, JObject* obj)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->DeleteGlobalRef(envPtr, obj);
            }
        }

        public static void DeleteLocalRef(this ref JniEnv env, JObject* obj)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->DeleteLocalRef(envPtr, obj);
            }
        }

        public static bool IsSameObject(this ref JniEnv env, JObject* obj1, JObject* obj2)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->IsSameObject(envPtr, obj1, obj2) != 0;
            }
        }

        public static JObject* NewLocalRef(this ref JniEnv env, JObject* obj)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->NewLocalRef(envPtr, obj);
            }
        }

        public static int EnsureLocalCapacity(this ref JniEnv env, int capacity)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->EnsureLocalCapacity(envPtr, capacity);
            }
        }

        public static JObject* AllocObject(this ref JniEnv env, JClass* klass)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->AllocObject(envPtr, klass);
            }
        }

        public static JObject* NewObject(this ref JniEnv env, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->NewObject(envPtr, klass, methodID);
            }
        }

        public static JObject* NewObjectA(this ref JniEnv env, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->NewObjectA(envPtr, klass, methodID, args);
            }
        }

        public static JClass* GetObjectClass(this ref JniEnv env, JObject* obj)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetObjectClass(envPtr, obj);
            }
        }

        public static bool IsInstanceOf(this ref JniEnv env, JObject* obj, JClass* klass)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->IsInstanceOf(envPtr, obj, klass) != 0;
            }
        }

        public static JMethodID* GetMethodID(this ref JniEnv env, JClass* klass, string name, string sig)
        {
            fixed (byte* nP = JniHelper.GetUtf8Bytes(name))
            fixed (byte* sP = JniHelper.GetUtf8Bytes(sig))
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetMethodID(envPtr, klass, nP, sP);
            }
        }

        public static JClass* FindClass(this ref JniEnv env, string className)
        {
            fixed (JniEnv* envPtr = &env)
            fixed (byte* nameBytes = JniHelper.GetUtf8Bytes(className))
            {
                return env.Functions->FindClass(envPtr, nameBytes);
            }
        }

        public static JClass* FindClassGlobalRef(this ref JniEnv env, string className)
        {
            fixed (JniEnv* envPtr = &env)
            fixed (byte* nameBytes = JniHelper.GetUtf8Bytes(className))
            {
                var localRef = env.Functions->FindClass(envPtr, nameBytes);
                var globalRef = env.Functions->NewGlobalRef(envPtr, (JObject*)localRef);
                env.Functions->DeleteLocalRef(envPtr, (JObject*)localRef);

                return (JClass*)globalRef;
            }
        }
        public static JMethodID* GetStaticMethodID(this ref JniEnv env, JClass* klass, string name, string sig)
        {
            fixed (JniEnv* envPtr = &env)
            fixed (byte* nameBytes = JniHelper.GetUtf8Bytes(name))
            fixed (byte* sigBytes = JniHelper.GetUtf8Bytes(sig))
            {
                return env.Functions->GetStaticMethodID(envPtr, klass, nameBytes, sigBytes);
            }
        }

        public static JObject* CallStaticObjectMethod(this ref JniEnv env, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallStaticObjectMethod(envPtr, klass, methodID);
            }
        }

        public static JObject* CallStaticObjectMethodA(this ref JniEnv env, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallStaticObjectMethodA(envPtr, klass, methodID, args);
            }
        }

        public static bool CallStaticBooleanMethod(this ref JniEnv env, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallStaticBooleanMethod(envPtr, klass, methodID) != 0;
            }
        }

        public static bool CallStaticBooleanMethodA(this ref JniEnv env, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallStaticBooleanMethodA(envPtr, klass, methodID, args) != 0;
            }
        }

        public static sbyte CallStaticByteMethod(this ref JniEnv env, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallStaticByteMethod(envPtr, klass, methodID);
            }
        }

        public static sbyte CallStaticByteMethodA(this ref JniEnv env, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallStaticByteMethodA(envPtr, klass, methodID, args);
            }
        }

        public static ushort CallStaticCharMethod(this ref JniEnv env, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallStaticCharMethod(envPtr, klass, methodID);
            }
        }

        public static ushort CallStaticCharMethodA(this ref JniEnv env, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallStaticCharMethodA(envPtr, klass, methodID, args);
            }
        }

        public static short CallStaticShortMethod(this ref JniEnv env, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallStaticShortMethod(envPtr, klass, methodID);
            }
        }

        public static short CallStaticShortMethodA(this ref JniEnv env, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallStaticShortMethodA(envPtr, klass, methodID, args);
            }
        }

        public static int CallStaticIntMethod(this ref JniEnv env, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallStaticIntMethod(envPtr, klass, methodID);
            }
        }

        public static int CallStaticIntMethodA(this ref JniEnv env, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallStaticIntMethodA(envPtr, klass, methodID, args);
            }
        }

        public static long CallStaticLongMethod(this ref JniEnv env, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallStaticLongMethod(envPtr, klass, methodID);
            }
        }

        public static long CallStaticLongMethodA(this ref JniEnv env, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallStaticLongMethodA(envPtr, klass, methodID, args);
            }
        }

        public static float CallStaticFloatMethod(this ref JniEnv env, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallStaticFloatMethod(envPtr, klass, methodID);
            }
        }

        public static float CallStaticFloatMethodA(this ref JniEnv env, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallStaticFloatMethodA(envPtr, klass, methodID, args);
            }
        }

        public static double CallStaticDoubleMethod(this ref JniEnv env, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallStaticDoubleMethod(envPtr, klass, methodID);
            }
        }

        public static double CallStaticDoubleMethodA(this ref JniEnv env, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallStaticDoubleMethodA(envPtr, klass, methodID, args);
            }
        }

        public static void CallStaticVoidMethod(this ref JniEnv env, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->CallStaticVoidMethod(envPtr, klass, methodID);
            }
        }

        public static void CallStaticVoidMethodA(this ref JniEnv env, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->CallStaticVoidMethodA(envPtr, klass, methodID, args);
            }
        }

        public static JObject* CallObjectMethod(this ref JniEnv env, JObject* obj, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallObjectMethod(envPtr, obj, methodID);
            }
        }

        public static JObject* CallObjectMethodA(this ref JniEnv env, JObject* obj, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallObjectMethodA(envPtr, obj, methodID, args);
            }
        }

        public static bool CallBooleanMethod(this ref JniEnv env, JObject* obj, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallBooleanMethod(envPtr, obj, methodID) != 0;
            }
        }

        public static bool CallBooleanMethodA(this ref JniEnv env, JObject* obj, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallBooleanMethodA(envPtr, obj, methodID, args) != 0;
            }
        }

        public static sbyte CallByteMethod(this ref JniEnv env, JObject* obj, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallByteMethod(envPtr, obj, methodID);
            }
        }

        public static sbyte CallByteMethodA(this ref JniEnv env, JObject* obj, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallByteMethodA(envPtr, obj, methodID, args);
            }
        }

        public static ushort CallCharMethod(this ref JniEnv env, JObject* obj, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallCharMethod(envPtr, obj, methodID);
            }
        }

        public static ushort CallCharMethodA(this ref JniEnv env, JObject* obj, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallCharMethodA(envPtr, obj, methodID, args);
            }
        }

        public static short CallShortMethod(this ref JniEnv env, JObject* obj, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallShortMethod(envPtr, obj, methodID);
            }
        }

        public static short CallShortMethodA(this ref JniEnv env, JObject* obj, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallShortMethodA(envPtr, obj, methodID, args);
            }
        }

        public static int CallIntMethod(this ref JniEnv env, JObject* obj, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallIntMethod(envPtr, obj, methodID);
            }
        }

        public static int CallIntMethodA(this ref JniEnv env, JObject* obj, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallIntMethodA(envPtr, obj, methodID, args);
            }
        }

        public static long CallLongMethod(this ref JniEnv env, JObject* obj, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallLongMethod(envPtr, obj, methodID);
            }
        }

        public static long CallLongMethodA(this ref JniEnv env, JObject* obj, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallLongMethodA(envPtr, obj, methodID, args);
            }
        }

        public static float CallFloatMethod(this ref JniEnv env, JObject* obj, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallFloatMethod(envPtr, obj, methodID);
            }
        }

        public static float CallFloatMethodA(this ref JniEnv env, JObject* obj, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallFloatMethodA(envPtr, obj, methodID, args);
            }
        }

        public static double CallDoubleMethod(this ref JniEnv env, JObject* obj, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallDoubleMethod(envPtr, obj, methodID);
            }
        }

        public static double CallDoubleMethodA(this ref JniEnv env, JObject* obj, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallDoubleMethodA(envPtr, obj, methodID, args);
            }
        }

        public static void CallVoidMethod(this ref JniEnv env, JObject* obj, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->CallVoidMethod(envPtr, obj, methodID);
            }
        }

        public static void CallVoidMethodA(this ref JniEnv env, JObject* obj, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->CallVoidMethodA(envPtr, obj, methodID, args);
            }
        }

        public static JObject* CallNonvirtualObjectMethod(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallNonvirtualObjectMethod(envPtr, obj, klass, methodID);
            }
        }

        public static JObject* CallNonvirtualObjectMethodA(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallNonvirtualObjectMethodA(envPtr, obj, klass, methodID, args);
            }
        }

        public static bool CallNonvirtualBooleanMethod(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallNonvirtualBooleanMethod(envPtr, obj, klass, methodID) != 0;
            }
        }

        public static bool CallNonvirtualBooleanMethodA(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallNonvirtualBooleanMethodA(envPtr, obj, klass, methodID, args) != 0;
            }
        }

        public static sbyte CallNonvirtualByteMethod(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallNonvirtualByteMethod(envPtr, obj, klass, methodID);
            }
        }

        public static sbyte CallNonvirtualByteMethodA(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallNonvirtualByteMethodA(envPtr, obj, klass, methodID, args);
            }
        }

        public static ushort CallNonvirtualCharMethod(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallNonvirtualCharMethod(envPtr, obj, klass, methodID);
            }
        }

        public static ushort CallNonvirtualCharMethodA(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallNonvirtualCharMethodA(envPtr, obj, klass, methodID, args);
            }
        }

        public static short CallNonvirtualShortMethod(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallNonvirtualShortMethod(envPtr, obj, klass, methodID);
            }
        }

        public static short CallNonvirtualShortMethodA(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallNonvirtualShortMethodA(envPtr, obj, klass, methodID, args);
            }
        }

        public static int CallNonvirtualIntMethod(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallNonvirtualIntMethod(envPtr, obj, klass, methodID);
            }
        }

        public static int CallNonvirtualIntMethodA(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallNonvirtualIntMethodA(envPtr, obj, klass, methodID, args);
            }
        }

        public static long CallNonvirtualLongMethod(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallNonvirtualLongMethod(envPtr, obj, klass, methodID);
            }
        }

        public static long CallNonvirtualLongMethodA(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallNonvirtualLongMethodA(envPtr, obj, klass, methodID, args);
            }
        }

        public static float CallNonvirtualFloatMethod(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallNonvirtualFloatMethod(envPtr, obj, klass, methodID);
            }
        }

        public static float CallNonvirtualFloatMethodA(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallNonvirtualFloatMethodA(envPtr, obj, klass, methodID, args);
            }
        }

        public static double CallNonvirtualDoubleMethod(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallNonvirtualDoubleMethod(envPtr, obj, klass, methodID);
            }
        }

        public static double CallNonvirtualDoubleMethodA(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->CallNonvirtualDoubleMethodA(envPtr, obj, klass, methodID, args);
            }
        }

        public static void CallNonvirtualVoidMethod(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->CallNonvirtualVoidMethod(envPtr, obj, klass, methodID);
            }
        }

        public static void CallNonvirtualVoidMethodA(this ref JniEnv env, JObject* obj, JClass* klass, JMethodID* methodID, JValue* args)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->CallNonvirtualVoidMethodA(envPtr, obj, klass, methodID, args);
            }
        }

        public static JString* NewString(this ref JniEnv env, ushort* unicode, int len)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->NewString(envPtr, unicode, len);
            }
        }

        public static int GetStringLength(this ref JniEnv env, JString* str)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetStringLength(envPtr, str);
            }
        }

        public static ushort* GetStringChars(this ref JniEnv env, JString* str, byte* isCopy)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetStringChars(envPtr, str, isCopy);
            }
        }

        public static void ReleaseStringChars(this ref JniEnv env, JString* str, ushort* chars)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->ReleaseStringChars(envPtr, str, chars);
            }
        }

        public static JString* NewStringUTF(this ref JniEnv env, string str)
        {
            fixed (JniEnv* envPtr = &env)
            fixed (byte* utfChars = JniHelper.GetUtf8Bytes(str))
            {
                return env.Functions->NewStringUTF(envPtr, utfChars);
            }
        }

        public static int GetStringUTFLength(this ref JniEnv env, JString* str)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetStringUTFLength(envPtr, str);
            }
        }

        public static byte* GetStringUTFChars(this ref JniEnv env, JString* str, byte* isCopy)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetStringUTFChars(envPtr, str, isCopy);
            }
        }

        public static void ReleaseStringUTFChars(this ref JniEnv env, JString* str, byte* chars)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->ReleaseStringUTFChars(envPtr, str, chars);
            }
        }

        public static int GetArrayLength(this ref JniEnv env, JArray* array)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetArrayLength(envPtr, array);
            }
        }

        public static JObjectArray* NewObjectArray(this ref JniEnv env, int length, JClass* elementClass, JObject* initialElement)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->NewObjectArray(envPtr, length, elementClass, initialElement);
            }
        }

        public static JObject* GetObjectArrayElement(this ref JniEnv env, JObjectArray* array, int index)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetObjectArrayElement(envPtr, array, index);
            }
        }

        public static void SetObjectArrayElement(this ref JniEnv env, JObjectArray* array, int index, JObject* value)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetObjectArrayElement(envPtr, array, index, value);
            }
        }

        public static JBooleanArray* NewBooleanArray(this ref JniEnv env, int length)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->NewBooleanArray(envPtr, length);
            }
        }

        public static JByteArray* NewByteArray(this ref JniEnv env, int length)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->NewByteArray(envPtr, length);
            }
        }

        public static JCharArray* NewCharArray(this ref JniEnv env, int length)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->NewCharArray(envPtr, length);
            }
        }

        public static JShortArray* NewShortArray(this ref JniEnv env, int length)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->NewShortArray(envPtr, length);
            }
        }

        public static JIntArray* NewIntArray(this ref JniEnv env, int length)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->NewIntArray(envPtr, length);
            }
        }

        public static JLongArray* NewLongArray(this ref JniEnv env, int length)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->NewLongArray(envPtr, length);
            }
        }

        public static JFloatArray* NewFloatArray(this ref JniEnv env, int length)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->NewFloatArray(envPtr, length);
            }
        }

        public static JDoubleArray* NewDoubleArray(this ref JniEnv env, int length)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->NewDoubleArray(envPtr, length);
            }
        }

        public static byte* GetBooleanArrayElements(this ref JniEnv env, JBooleanArray* array, byte* isCopy)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetBooleanArrayElements(envPtr, array, isCopy);
            }
        }

        public static sbyte* GetByteArrayElements(this ref JniEnv env, JByteArray* array, byte* isCopy)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetByteArrayElements(envPtr, array, isCopy);
            }
        }

        public static ushort* GetCharArrayElements(this ref JniEnv env, JCharArray* array, byte* isCopy)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetCharArrayElements(envPtr, array, isCopy);
            }
        }

        public static short* GetShortArrayElements(this ref JniEnv env, JShortArray* array, byte* isCopy)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetShortArrayElements(envPtr, array, isCopy);
            }
        }

        public static int* GetIntArrayElements(this ref JniEnv env, JIntArray* array, byte* isCopy)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetIntArrayElements(envPtr, array, isCopy);
            }
        }

        public static long* GetLongArrayElements(this ref JniEnv env, JLongArray* array, byte* isCopy)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetLongArrayElements(envPtr, array, isCopy);
            }
        }

        public static float* GetFloatArrayElements(this ref JniEnv env, JFloatArray* array, byte* isCopy)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetFloatArrayElements(envPtr, array, isCopy);
            }
        }

        public static double* GetDoubleArrayElements(this ref JniEnv env, JDoubleArray* array, byte* isCopy)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetDoubleArrayElements(envPtr, array, isCopy);
            }
        }

        public static void ReleaseBooleanArrayElements(this ref JniEnv env, JBooleanArray* array, byte* elems, int mode)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->ReleaseBooleanArrayElements(envPtr, array, elems, mode);
            }
        }

        public static void ReleaseByteArrayElements(this ref JniEnv env, JByteArray* array, sbyte* elems, int mode)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->ReleaseByteArrayElements(envPtr, array, elems, mode);
            }
        }

        public static void ReleaseCharArrayElements(this ref JniEnv env, JCharArray* array, ushort* elems, int mode)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->ReleaseCharArrayElements(envPtr, array, elems, mode);
            }
        }

        public static void ReleaseShortArrayElements(this ref JniEnv env, JShortArray* array, short* elems, int mode)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->ReleaseShortArrayElements(envPtr, array, elems, mode);
            }
        }

        public static void ReleaseIntArrayElements(this ref JniEnv env, JIntArray* array, int* elems, int mode)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->ReleaseIntArrayElements(envPtr, array, elems, mode);
            }
        }

        public static void ReleaseLongArrayElements(this ref JniEnv env, JLongArray* array, long* elems, int mode)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->ReleaseLongArrayElements(envPtr, array, elems, mode);
            }
        }

        public static void ReleaseFloatArrayElements(this ref JniEnv env, JFloatArray* array, float* elems, int mode)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->ReleaseFloatArrayElements(envPtr, array, elems, mode);
            }
        }

        public static void ReleaseDoubleArrayElements(this ref JniEnv env, JDoubleArray* array, double* elems, int mode)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->ReleaseDoubleArrayElements(envPtr, array, elems, mode);
            }
        }

        public static void GetBooleanArrayRegion(this ref JniEnv env, JBooleanArray* array, int start, int length, byte* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->GetBooleanArrayRegion(envPtr, array, start, length, buf);
            }
        }

        public static void GetByteArrayRegion(this ref JniEnv env, JByteArray* array, int start, int length, sbyte* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->GetByteArrayRegion(envPtr, array, start, length, buf);
            }
        }

        public static void GetCharArrayRegion(this ref JniEnv env, JCharArray* array, int start, int length, ushort* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->GetCharArrayRegion(envPtr, array, start, length, buf);
            }
        }

        public static void GetShortArrayRegion(this ref JniEnv env, JShortArray* array, int start, int length, short* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->GetShortArrayRegion(envPtr, array, start, length, buf);
            }
        }

        public static void GetIntArrayRegion(this ref JniEnv env, JIntArray* array, int start, int length, int* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->GetIntArrayRegion(envPtr, array, start, length, buf);
            }
        }

        public static void GetLongArrayRegion(this ref JniEnv env, JLongArray* array, int start, int length, long* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->GetLongArrayRegion(envPtr, array, start, length, buf);
            }
        }

        public static void GetFloatArrayRegion(this ref JniEnv env, JFloatArray* array, int start, int length, float* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->GetFloatArrayRegion(envPtr, array, start, length, buf);
            }
        }

        public static void GetDoubleArrayRegion(this ref JniEnv env, JDoubleArray* array, int start, int length, double* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->GetDoubleArrayRegion(envPtr, array, start, length, buf);
            }
        }

        public static void SetBooleanArrayRegion(this ref JniEnv env, JBooleanArray* array, int start, int length, byte* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetBooleanArrayRegion(envPtr, array, start, length, buf);
            }
        }

        public static void SetByteArrayRegion(this ref JniEnv env, JByteArray* array, int start, int length, sbyte* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetByteArrayRegion(envPtr, array, start, length, buf);
            }
        }
        public static void SetCharArrayRegion(this ref JniEnv env, JCharArray* array, int start, int length, ushort* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetCharArrayRegion(envPtr, array, start, length, buf);
            }
        }

        public static void SetShortArrayRegion(this ref JniEnv env, JShortArray* array, int start, int length, short* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetShortArrayRegion(envPtr, array, start, length, buf);
            }
        }

        public static void SetIntArrayRegion(this ref JniEnv env, JIntArray* array, int start, int length, int* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetIntArrayRegion(envPtr, array, start, length, buf);
            }
        }

        public static void SetLongArrayRegion(this ref JniEnv env, JLongArray* array, int start, int length, long* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetLongArrayRegion(envPtr, array, start, length, buf);
            }
        }

        public static void SetFloatArrayRegion(this ref JniEnv env, JFloatArray* array, int start, int length, float* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetFloatArrayRegion(envPtr, array, start, length, buf);
            }
        }

        public static void SetDoubleArrayRegion(this ref JniEnv env, JDoubleArray* array, int start, int length, double* buf)
        {
            fixed (JniEnv* envPtr = &env)
            {
                env.Functions->SetDoubleArrayRegion(envPtr, array, start, length, buf);
            }
        }

        public static JObject* ToReflectedMethod(this ref JniEnv env, JClass* klass, JMethodID* methodID, bool isStatic)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->ToReflectedMethod(envPtr, klass, methodID, isStatic ? (byte)1 : (byte)0);
            }
        }

        public static JObject* ToReflectedField(this ref JniEnv env, JClass* klass, JFieldID* fieldID, bool isStatic)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->ToReflectedField(envPtr, klass, fieldID, isStatic ? (byte)1 : (byte)0);
            }
        }

        public static JMethodID* GetMethodID(this ref JniEnv env, JClass* klass, byte* name, byte* sig)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->GetMethodID(envPtr, klass, name, sig);
            }
        }

        public static int RegisterNatives(this ref JniEnv env, JClass* klass, JniNativeMethod* methods, int methodsCount)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->RegisterNatives(envPtr, klass, methods, methodsCount);
            }
        }

        public static int UnregisterNatives(this ref JniEnv env, JClass* klass)
        {
            fixed (JniEnv* envPtr = &env)
            {
                return env.Functions->UnregisterNatives(envPtr, klass);
            }
        }

            public static int DestroyJavaVM(this ref JavaVM vm)
        {
            fixed (JavaVM* jvmPtr = &vm)
            {
                return vm.Functions->DestroyJavaVM(jvmPtr);
            }
        }
        public static int AttachCurrentThread(this ref JavaVM vm, void** env, JavaVMAttachArgs* attachArgs)
        {
            fixed (JavaVM* jvmPtr = &vm)
            {
                return vm.Functions->AttachCurrentThread(jvmPtr, env, attachArgs);
            }
        }
        public static int DetachCurrentThread(this ref JavaVM vm)
        {
            fixed (JavaVM* vmPtr = &vm)
            {
                return vm.Functions->DetachCurrentThread(vmPtr);
            }
        }

        public static int GetEnv(this ref JavaVM vm, void** env, int version)
        {
            fixed (JavaVM* vmPtr = &vm)
            {
                return vm.Functions->GetEnv(vmPtr, env, version);
            }
        }

        public static int AttachCurrentThreadAsDaemon(this ref JavaVM vm, void** env, JavaVMAttachArgs* args)
        {
            fixed (JavaVM* vmPtr = &vm)
            {
                return vm.Functions->AttachCurrentThreadAsDaemon(vmPtr, env, args);
            }
        }
}
}
