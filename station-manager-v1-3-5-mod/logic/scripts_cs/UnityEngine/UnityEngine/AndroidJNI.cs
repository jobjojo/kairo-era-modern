using System;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class AndroidJNI
{
	private AndroidJNI()
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static int AttachCurrentThread()
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static int DetachCurrentThread()
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static int GetVersion()
	{
		return 0;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr FindClass(string name)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_FindClass(string name, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr FromReflectedMethod(IntPtr refMethod)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_FromReflectedMethod(IntPtr refMethod, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr FromReflectedField(IntPtr refField)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_FromReflectedField(IntPtr refField, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr ToReflectedMethod(IntPtr clazz, IntPtr methodID, bool isStatic)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_ToReflectedMethod(IntPtr clazz, IntPtr methodID, bool isStatic, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr ToReflectedField(IntPtr clazz, IntPtr fieldID, bool isStatic)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_ToReflectedField(IntPtr clazz, IntPtr fieldID, bool isStatic, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr GetSuperclass(IntPtr clazz)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetSuperclass(IntPtr clazz, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static bool IsAssignableFrom(IntPtr clazz1, IntPtr clazz2)
	{
		return false;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static int Throw(IntPtr obj)
	{
		return 0;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static int ThrowNew(IntPtr clazz, string message)
	{
		return 0;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr ExceptionOccurred()
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_ExceptionOccurred(out IntPtr value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static void ExceptionDescribe()
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static void ExceptionClear()
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static void FatalError(string message)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static int PushLocalFrame(int capacity)
	{
		return 0;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr PopLocalFrame(IntPtr ptr)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_PopLocalFrame(IntPtr ptr, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr NewGlobalRef(IntPtr obj)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_NewGlobalRef(IntPtr obj, out IntPtr value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static void DeleteGlobalRef(IntPtr obj)
	{
	}

	[ThreadAndSerializationSafe]
	public static IntPtr NewLocalRef(IntPtr obj)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_NewLocalRef(IntPtr obj, out IntPtr value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static void DeleteLocalRef(IntPtr obj)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static bool IsSameObject(IntPtr obj1, IntPtr obj2)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static int EnsureLocalCapacity(int capacity)
	{
		return 0;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr AllocObject(IntPtr clazz)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_AllocObject(IntPtr clazz, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr NewObject(IntPtr clazz, IntPtr methodID, jvalue[] args)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_NewObject(IntPtr clazz, IntPtr methodID, jvalue[] args, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr GetObjectClass(IntPtr obj)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetObjectClass(IntPtr obj, out IntPtr value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static bool IsInstanceOf(IntPtr obj, IntPtr clazz)
	{
		return false;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr GetMethodID(IntPtr clazz, string name, string sig)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetMethodID(IntPtr clazz, string name, string sig, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr GetFieldID(IntPtr clazz, string name, string sig)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetFieldID(IntPtr clazz, string name, string sig, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr GetStaticMethodID(IntPtr clazz, string name, string sig)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetStaticMethodID(IntPtr clazz, string name, string sig, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr GetStaticFieldID(IntPtr clazz, string name, string sig)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetStaticFieldID(IntPtr clazz, string name, string sig, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr NewStringUTF(string bytes)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_NewStringUTF(string bytes, out IntPtr value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static int GetStringUTFLength(IntPtr str)
	{
		return 0;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static string GetStringUTFChars(IntPtr str)
	{
		return null;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static string CallStringMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
	{
		return null;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr CallObjectMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_CallObjectMethod(IntPtr obj, IntPtr methodID, jvalue[] args, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static int CallIntMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
	{
		return 0;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static bool CallBooleanMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
	{
		return false;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static short CallShortMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
	{
		return 0;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static byte CallByteMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
	{
		return 0;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static char CallCharMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
	{
		return '\0';
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static float CallFloatMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
	{
		return 0f;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static double CallDoubleMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
	{
		return 0.0;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static long CallLongMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
	{
		return 0L;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static void CallVoidMethod(IntPtr obj, IntPtr methodID, jvalue[] args)
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static string GetStringField(IntPtr obj, IntPtr fieldID)
	{
		return null;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr GetObjectField(IntPtr obj, IntPtr fieldID)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetObjectField(IntPtr obj, IntPtr fieldID, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static bool GetBooleanField(IntPtr obj, IntPtr fieldID)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static byte GetByteField(IntPtr obj, IntPtr fieldID)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static char GetCharField(IntPtr obj, IntPtr fieldID)
	{
		return '\0';
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static short GetShortField(IntPtr obj, IntPtr fieldID)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static int GetIntField(IntPtr obj, IntPtr fieldID)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static long GetLongField(IntPtr obj, IntPtr fieldID)
	{
		return 0L;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static float GetFloatField(IntPtr obj, IntPtr fieldID)
	{
		return 0f;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static double GetDoubleField(IntPtr obj, IntPtr fieldID)
	{
		return 0.0;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static void SetStringField(IntPtr obj, IntPtr fieldID, string val)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static void SetObjectField(IntPtr obj, IntPtr fieldID, IntPtr val)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static void SetBooleanField(IntPtr obj, IntPtr fieldID, bool val)
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static void SetByteField(IntPtr obj, IntPtr fieldID, byte val)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static void SetCharField(IntPtr obj, IntPtr fieldID, char val)
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static void SetShortField(IntPtr obj, IntPtr fieldID, short val)
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static void SetIntField(IntPtr obj, IntPtr fieldID, int val)
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static void SetLongField(IntPtr obj, IntPtr fieldID, long val)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static void SetFloatField(IntPtr obj, IntPtr fieldID, float val)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static void SetDoubleField(IntPtr obj, IntPtr fieldID, double val)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static string CallStaticStringMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
	{
		return null;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr CallStaticObjectMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_CallStaticObjectMethod(IntPtr clazz, IntPtr methodID, jvalue[] args, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static int CallStaticIntMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
	{
		return 0;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static bool CallStaticBooleanMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static short CallStaticShortMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static byte CallStaticByteMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static char CallStaticCharMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
	{
		return '\0';
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static float CallStaticFloatMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
	{
		return 0f;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static double CallStaticDoubleMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
	{
		return 0.0;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static long CallStaticLongMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
	{
		return 0L;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static void CallStaticVoidMethod(IntPtr clazz, IntPtr methodID, jvalue[] args)
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static string GetStaticStringField(IntPtr clazz, IntPtr fieldID)
	{
		return null;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr GetStaticObjectField(IntPtr clazz, IntPtr fieldID)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetStaticObjectField(IntPtr clazz, IntPtr fieldID, out IntPtr value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static bool GetStaticBooleanField(IntPtr clazz, IntPtr fieldID)
	{
		return false;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static byte GetStaticByteField(IntPtr clazz, IntPtr fieldID)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static char GetStaticCharField(IntPtr clazz, IntPtr fieldID)
	{
		return '\0';
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static short GetStaticShortField(IntPtr clazz, IntPtr fieldID)
	{
		return 0;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static int GetStaticIntField(IntPtr clazz, IntPtr fieldID)
	{
		return 0;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static long GetStaticLongField(IntPtr clazz, IntPtr fieldID)
	{
		return 0L;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static float GetStaticFloatField(IntPtr clazz, IntPtr fieldID)
	{
		return 0f;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static double GetStaticDoubleField(IntPtr clazz, IntPtr fieldID)
	{
		return 0.0;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static void SetStaticStringField(IntPtr clazz, IntPtr fieldID, string val)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static void SetStaticObjectField(IntPtr clazz, IntPtr fieldID, IntPtr val)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static void SetStaticBooleanField(IntPtr clazz, IntPtr fieldID, bool val)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static void SetStaticByteField(IntPtr clazz, IntPtr fieldID, byte val)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static void SetStaticCharField(IntPtr clazz, IntPtr fieldID, char val)
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static void SetStaticShortField(IntPtr clazz, IntPtr fieldID, short val)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static void SetStaticIntField(IntPtr clazz, IntPtr fieldID, int val)
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static void SetStaticLongField(IntPtr clazz, IntPtr fieldID, long val)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static void SetStaticFloatField(IntPtr clazz, IntPtr fieldID, float val)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static void SetStaticDoubleField(IntPtr clazz, IntPtr fieldID, double val)
	{
	}

	[ThreadAndSerializationSafe]
	public static IntPtr ToBooleanArray(bool[] array)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_ToBooleanArray(bool[] array, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr ToByteArray(byte[] array)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_ToByteArray(byte[] array, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr ToCharArray(char[] array)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_ToCharArray(char[] array, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr ToShortArray(short[] array)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_ToShortArray(short[] array, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr ToIntArray(int[] array)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_ToIntArray(int[] array, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr ToLongArray(long[] array)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_ToLongArray(long[] array, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr ToFloatArray(float[] array)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_ToFloatArray(float[] array, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr ToDoubleArray(double[] array)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_ToDoubleArray(double[] array, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr ToObjectArray(IntPtr[] array, IntPtr arrayClass)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_ToObjectArray(IntPtr[] array, IntPtr arrayClass, out IntPtr value)
	{
		value = default;
	}

	public static IntPtr ToObjectArray(IntPtr[] array)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static bool[] FromBooleanArray(IntPtr array)
	{
		return null;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static byte[] FromByteArray(IntPtr array)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static char[] FromCharArray(IntPtr array)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static short[] FromShortArray(IntPtr array)
	{
		return null;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static int[] FromIntArray(IntPtr array)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static long[] FromLongArray(IntPtr array)
	{
		return null;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static float[] FromFloatArray(IntPtr array)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static double[] FromDoubleArray(IntPtr array)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static IntPtr[] FromObjectArray(IntPtr array)
	{
		return null;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static int GetArrayLength(IntPtr array)
	{
		return 0;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr NewBooleanArray(int size)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_NewBooleanArray(int size, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr NewByteArray(int size)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_NewByteArray(int size, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr NewCharArray(int size)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_NewCharArray(int size, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr NewShortArray(int size)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_NewShortArray(int size, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr NewIntArray(int size)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_NewIntArray(int size, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr NewLongArray(int size)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_NewLongArray(int size, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr NewFloatArray(int size)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_NewFloatArray(int size, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr NewDoubleArray(int size)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_NewDoubleArray(int size, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr NewObjectArray(int size, IntPtr clazz, IntPtr obj)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_NewObjectArray(int size, IntPtr clazz, IntPtr obj, out IntPtr value)
	{
		value = default;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static bool GetBooleanArrayElement(IntPtr array, int index)
	{
		return false;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static byte GetByteArrayElement(IntPtr array, int index)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static char GetCharArrayElement(IntPtr array, int index)
	{
		return '\0';
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static short GetShortArrayElement(IntPtr array, int index)
	{
		return 0;
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static int GetIntArrayElement(IntPtr array, int index)
	{
		return 0;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static long GetLongArrayElement(IntPtr array, int index)
	{
		return 0L;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static float GetFloatArrayElement(IntPtr array, int index)
	{
		return 0f;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static double GetDoubleArrayElement(IntPtr array, int index)
	{
		return 0.0;
	}

	[ThreadAndSerializationSafe]
	public static IntPtr GetObjectArrayElement(IntPtr array, int index)
	{
		return (IntPtr)0;
	}

	[GeneratedByOldBindingsGenerator]
	private static void INTERNAL_CALL_GetObjectArrayElement(IntPtr array, int index, out IntPtr value)
	{
		value = default;
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static void SetBooleanArrayElement(IntPtr array, int index, byte val)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static void SetByteArrayElement(IntPtr array, int index, sbyte val)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static void SetCharArrayElement(IntPtr array, int index, char val)
	{
	}

	[ThreadAndSerializationSafe]
	[GeneratedByOldBindingsGenerator]
	public static void SetShortArrayElement(IntPtr array, int index, short val)
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static void SetIntArrayElement(IntPtr array, int index, int val)
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static void SetLongArrayElement(IntPtr array, int index, long val)
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static void SetFloatArrayElement(IntPtr array, int index, float val)
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static void SetDoubleArrayElement(IntPtr array, int index, double val)
	{
	}

	[GeneratedByOldBindingsGenerator]
	[ThreadAndSerializationSafe]
	public static void SetObjectArrayElement(IntPtr array, int index, IntPtr obj)
	{
	}
}
