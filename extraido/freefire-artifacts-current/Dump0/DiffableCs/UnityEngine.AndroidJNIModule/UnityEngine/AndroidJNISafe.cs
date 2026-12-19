// Dll : UnityEngine.AndroidJNIModule.dll
// Namespace: UnityEngine
internal class AndroidJNISafe // TypeDefIndex: 44021
{

	// Methods

	// RVA: 0x8D15BFC Offset: 0x8D15BFC VA: 0x8D15BFC
	public static void CheckException() { }

	// RVA: 0x8D07BE4 Offset: 0x8D07BE4 VA: 0x8D07BE4
	public static void QueueDeleteGlobalRef(IntPtr globalref) { }

	// RVA: 0x8D085AC Offset: 0x8D085AC VA: 0x8D085AC
	public static void DeleteWeakGlobalRef(IntPtr globalref) { }

	// RVA: 0x8D0B8B4 Offset: 0x8D0B8B4 VA: 0x8D0B8B4
	public static void DeleteLocalRef(IntPtr localref) { }

	// RVA: 0x8D0D438 Offset: 0x8D0D438 VA: 0x8D0D438
	public static IntPtr NewString(string chars) { }

	// RVA: 0x8D1600C Offset: 0x8D1600C VA: 0x8D1600C
	public static string GetStringChars(IntPtr str) { }

	// RVA: 0x8D0B7D4 Offset: 0x8D0B7D4 VA: 0x8D0B7D4
	public static IntPtr GetObjectClass(IntPtr ptr) { }

	// RVA: 0x8D0CF38 Offset: 0x8D0CF38 VA: 0x8D0CF38
	public static IntPtr GetStaticMethodID(IntPtr clazz, string name, string sig) { }

	// RVA: 0x8D0D130 Offset: 0x8D0D130 VA: 0x8D0D130
	public static IntPtr GetMethodID(IntPtr obj, string name, string sig) { }

	// RVA: 0x8D116F0 Offset: 0x8D116F0 VA: 0x8D116F0
	public static IntPtr GetFieldID(IntPtr clazz, string name, string sig) { }

	// RVA: 0x8D117E8 Offset: 0x8D117E8 VA: 0x8D117E8
	public static IntPtr GetStaticFieldID(IntPtr clazz, string name, string sig) { }

	// RVA: 0x8D10F14 Offset: 0x8D10F14 VA: 0x8D10F14
	public static IntPtr FromReflectedMethod(IntPtr refMethod) { }

	// RVA: 0x8D0B4BC Offset: 0x8D0B4BC VA: 0x8D0B4BC
	public static IntPtr FindClass(string name) { }

	// RVA: 0x8D0BF94 Offset: 0x8D0BF94 VA: 0x8D0BF94
	public static IntPtr NewObject(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D160EC Offset: 0x8D160EC VA: 0x8D160EC
	public static IntPtr GetStaticObjectField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x8D161DC Offset: 0x8D161DC VA: 0x8D161DC
	public static string GetStaticStringField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x8D162CC Offset: 0x8D162CC VA: 0x8D162CC
	public static char GetStaticCharField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x8D163BC Offset: 0x8D163BC VA: 0x8D163BC
	public static double GetStaticDoubleField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x8D164B8 Offset: 0x8D164B8 VA: 0x8D164B8
	public static float GetStaticFloatField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x8D165B4 Offset: 0x8D165B4 VA: 0x8D165B4
	public static long GetStaticLongField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x8D166A4 Offset: 0x8D166A4 VA: 0x8D166A4
	public static short GetStaticShortField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x8D16794 Offset: 0x8D16794 VA: 0x8D16794
	public static sbyte GetStaticSByteField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x8D16884 Offset: 0x8D16884 VA: 0x8D16884
	public static bool GetStaticBooleanField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x8D16974 Offset: 0x8D16974 VA: 0x8D16974
	public static int GetStaticIntField(IntPtr clazz, IntPtr fieldID) { }

	// RVA: 0x8D0C7E4 Offset: 0x8D0C7E4 VA: 0x8D0C7E4
	public static void CallStaticVoidMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D0D518 Offset: 0x8D0D518 VA: 0x8D0D518
	public static IntPtr CallStaticObjectMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x8D12930 Offset: 0x8D12930 VA: 0x8D12930
	public static IntPtr CallStaticObjectMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D0DD68 Offset: 0x8D0DD68 VA: 0x8D0DD68
	public static string CallStaticStringMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x8D16A64 Offset: 0x8D16A64 VA: 0x8D16A64
	public static string CallStaticStringMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D16B9C Offset: 0x8D16B9C VA: 0x8D16B9C
	public static char CallStaticCharMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D16CD4 Offset: 0x8D16CD4 VA: 0x8D16CD4
	public static double CallStaticDoubleMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D16E18 Offset: 0x8D16E18 VA: 0x8D16E18
	public static float CallStaticFloatMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D16F5C Offset: 0x8D16F5C VA: 0x8D16F5C
	public static long CallStaticLongMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D17094 Offset: 0x8D17094 VA: 0x8D17094
	public static short CallStaticShortMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D171CC Offset: 0x8D171CC VA: 0x8D171CC
	public static sbyte CallStaticSByteMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D17304 Offset: 0x8D17304 VA: 0x8D17304
	public static bool CallStaticBooleanMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D0AF9C Offset: 0x8D0AF9C VA: 0x8D0AF9C
	public static int CallStaticIntMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D1743C Offset: 0x8D1743C VA: 0x8D1743C
	public static IntPtr GetObjectField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x8D1752C Offset: 0x8D1752C VA: 0x8D1752C
	public static string GetStringField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x8D1761C Offset: 0x8D1761C VA: 0x8D1761C
	public static char GetCharField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x8D1770C Offset: 0x8D1770C VA: 0x8D1770C
	public static double GetDoubleField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x8D17808 Offset: 0x8D17808 VA: 0x8D17808
	public static float GetFloatField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x8D17904 Offset: 0x8D17904 VA: 0x8D17904
	public static long GetLongField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x8D179F4 Offset: 0x8D179F4 VA: 0x8D179F4
	public static short GetShortField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x8D17AE4 Offset: 0x8D17AE4 VA: 0x8D17AE4
	public static sbyte GetSByteField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x8D17BD4 Offset: 0x8D17BD4 VA: 0x8D17BD4
	public static bool GetBooleanField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x8D17CC4 Offset: 0x8D17CC4 VA: 0x8D17CC4
	public static int GetIntField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x8D0C4EC Offset: 0x8D0C4EC VA: 0x8D0C4EC
	public static void CallVoidMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D0DC00 Offset: 0x8D0DC00 VA: 0x8D0DC00
	public static IntPtr CallObjectMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x8D17DB4 Offset: 0x8D17DB4 VA: 0x8D17DB4
	public static IntPtr CallObjectMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D17EEC Offset: 0x8D17EEC VA: 0x8D17EEC
	public static string CallStringMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D18024 Offset: 0x8D18024 VA: 0x8D18024
	public static char CallCharMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D1815C Offset: 0x8D1815C VA: 0x8D1815C
	public static double CallDoubleMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D182A0 Offset: 0x8D182A0 VA: 0x8D182A0
	public static float CallFloatMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D183E4 Offset: 0x8D183E4 VA: 0x8D183E4
	public static long CallLongMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D1851C Offset: 0x8D1851C VA: 0x8D1851C
	public static short CallShortMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D18654 Offset: 0x8D18654 VA: 0x8D18654
	public static sbyte CallSByteMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D1878C Offset: 0x8D1878C VA: 0x8D1878C
	public static bool CallBooleanMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D188C4 Offset: 0x8D188C4 VA: 0x8D188C4
	public static int CallIntMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	// RVA: 0x8D189FC Offset: 0x8D189FC VA: 0x8D189FC
	public static char[] FromCharArray(IntPtr array) { }

	// RVA: 0x8D18ADC Offset: 0x8D18ADC VA: 0x8D18ADC
	public static double[] FromDoubleArray(IntPtr array) { }

	// RVA: 0x8D18BBC Offset: 0x8D18BBC VA: 0x8D18BBC
	public static float[] FromFloatArray(IntPtr array) { }

	// RVA: 0x8D18C9C Offset: 0x8D18C9C VA: 0x8D18C9C
	public static long[] FromLongArray(IntPtr array) { }

	// RVA: 0x8D18D7C Offset: 0x8D18D7C VA: 0x8D18D7C
	public static short[] FromShortArray(IntPtr array) { }

	// RVA: 0x8D18E5C Offset: 0x8D18E5C VA: 0x8D18E5C
	public static byte[] FromByteArray(IntPtr array) { }

	// RVA: 0x8D18F3C Offset: 0x8D18F3C VA: 0x8D18F3C
	public static sbyte[] FromSByteArray(IntPtr array) { }

	// RVA: 0x8D1901C Offset: 0x8D1901C VA: 0x8D1901C
	public static bool[] FromBooleanArray(IntPtr array) { }

	// RVA: 0x8D190FC Offset: 0x8D190FC VA: 0x8D190FC
	public static int[] FromIntArray(IntPtr array) { }

	// RVA: 0x8D10A54 Offset: 0x8D10A54 VA: 0x8D10A54
	public static IntPtr ToObjectArray(IntPtr[] array, IntPtr type) { }

	// RVA: 0x8D10878 Offset: 0x8D10878 VA: 0x8D10878
	public static IntPtr ToCharArray(char[] array) { }

	// RVA: 0x8D10774 Offset: 0x8D10774 VA: 0x8D10774
	public static IntPtr ToDoubleArray(double[] array) { }

	// RVA: 0x8D10670 Offset: 0x8D10670 VA: 0x8D10670
	public static IntPtr ToFloatArray(float[] array) { }

	// RVA: 0x8D1056C Offset: 0x8D1056C VA: 0x8D1056C
	public static IntPtr ToLongArray(long[] array) { }

	// RVA: 0x8D10468 Offset: 0x8D10468 VA: 0x8D10468
	public static IntPtr ToShortArray(short[] array) { }

	// RVA: 0x8D10284 Offset: 0x8D10284 VA: 0x8D10284
	public static IntPtr ToByteArray(byte[] array) { }

	// RVA: 0x8D10364 Offset: 0x8D10364 VA: 0x8D10364
	public static IntPtr ToSByteArray(sbyte[] array) { }

	// RVA: 0x8D101A4 Offset: 0x8D101A4 VA: 0x8D101A4
	public static IntPtr ToBooleanArray(bool[] array) { }

	// RVA: 0x8D100A0 Offset: 0x8D100A0 VA: 0x8D100A0
	public static IntPtr ToIntArray(int[] array) { }

	// RVA: 0x8D0A970 Offset: 0x8D0A970 VA: 0x8D0A970
	public static IntPtr GetObjectArrayElement(IntPtr array, int index) { }

	// RVA: 0x8D07EE8 Offset: 0x8D07EE8 VA: 0x8D07EE8
	public static int GetArrayLength(IntPtr array) { }
}
