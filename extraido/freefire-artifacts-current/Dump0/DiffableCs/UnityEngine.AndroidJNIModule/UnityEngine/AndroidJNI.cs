// Dll : UnityEngine.AndroidJNIModule.dll
// Namespace: UnityEngine
[StaticAccessor("AndroidJNIBindingsHelpers")]
[NativeConditional(<IsFreeFunction>k__BackingField = , <externEndRenderOverlays>k__BackingField = , TargetFlyPostion = , SuperEmotePosition1 = , )]
[NativeHeader(preWillRenderCanvases = , <Header>k__BackingField = , <HasExplicitThis>k__BackingField = , mDeIceWallInside = , WishingTree = , m_LerpBeginAnimColor = , nullReferenceDelegate = , overflowDelegate = , PlayerSpawnPoint = , <Message>k__BackingField = , Center = , arithmeticDelegate = , circles = , CheckPortal = , overflowDelegate = , PlayerSpawnPoint = , <Message>k__BackingField = , <isMask>k__BackingField = , nullReferenceDelegate = , ItemMaterialNode1_NoAlpha = , Circles = , ioDelegate = , m_Materials = , DoubleColon = , )]
public static class AndroidJNI // TypeDefIndex: 44020
{

	// Methods

	[ThreadSafe]
	// RVA: 0x8D12A68 Offset: 0x8D12A68 VA: 0x8D12A68
	public static int AttachCurrentThread() { }

	[ThreadSafe]
	// RVA: 0x8D12AA8 Offset: 0x8D12AA8 VA: 0x8D12AA8
	public static int DetachCurrentThread() { }

	[ThreadSafe]
	// RVA: 0x8D12AE8 Offset: 0x8D12AE8 VA: 0x8D12AE8
	public static IntPtr FindClass(string name) { }

	[ThreadSafe]
	// RVA: 0x8D12B38 Offset: 0x8D12B38 VA: 0x8D12B38
	public static IntPtr FromReflectedMethod(IntPtr refMethod) { }

	[ThreadSafe]
	// RVA: 0x8D12B88 Offset: 0x8D12B88 VA: 0x8D12B88
	public static IntPtr ExceptionOccurred() { }

	[ThreadSafe]
	// RVA: 0x8D12BC8 Offset: 0x8D12BC8 VA: 0x8D12BC8
	public static void ExceptionClear() { }

	[ThreadSafe]
	// RVA: 0x8D116A0 Offset: 0x8D116A0 VA: 0x8D116A0
	public static int PushLocalFrame(int capacity) { }

	[ThreadSafe]
	// RVA: 0x8D12C08 Offset: 0x8D12C08 VA: 0x8D12C08
	public static IntPtr PopLocalFrame(IntPtr ptr) { }

	[ThreadSafe]
	// RVA: 0x8D079F0 Offset: 0x8D079F0 VA: 0x8D079F0
	public static IntPtr NewGlobalRef(IntPtr obj) { }

	[ThreadSafe]
	// RVA: 0x8D12C58 Offset: 0x8D12C58 VA: 0x8D12C58
	internal static void QueueDeleteGlobalRef(IntPtr obj) { }

	[ThreadSafe]
	// RVA: 0x8D0B320 Offset: 0x8D0B320 VA: 0x8D0B320
	public static IntPtr NewWeakGlobalRef(IntPtr obj) { }

	[ThreadSafe]
	// RVA: 0x8D0B168 Offset: 0x8D0B168 VA: 0x8D0B168
	public static void DeleteWeakGlobalRef(IntPtr obj) { }

	[ThreadSafe]
	// RVA: 0x8D0AC78 Offset: 0x8D0AC78 VA: 0x8D0AC78
	public static IntPtr NewLocalRef(IntPtr obj) { }

	[ThreadSafe]
	// RVA: 0x8D12CA8 Offset: 0x8D12CA8 VA: 0x8D12CA8
	public static void DeleteLocalRef(IntPtr obj) { }

	[ThreadSafe]
	// RVA: 0x8D0AD50 Offset: 0x8D0AD50 VA: 0x8D0AD50
	public static bool IsSameObject(IntPtr obj1, IntPtr obj2) { }

	// RVA: 0x8D12CF8 Offset: 0x8D12CF8 VA: 0x8D12CF8
	public static IntPtr NewObject(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D12D94 Offset: 0x8D12D94 VA: 0x8D12D94
	public static IntPtr NewObjectA(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	[ThreadSafe]
	// RVA: 0x8D12E00 Offset: 0x8D12E00 VA: 0x8D12E00
	public static IntPtr GetObjectClass(IntPtr obj) { }

	[ThreadSafe]
	// RVA: 0x8D12E50 Offset: 0x8D12E50 VA: 0x8D12E50
	public static IntPtr GetMethodID(IntPtr clazz, string name, string sig) { }

	[ThreadSafe]
	// RVA: 0x8D12EBC Offset: 0x8D12EBC VA: 0x8D12EBC
	public static IntPtr GetFieldID(IntPtr clazz, string name, string sig) { }

	[ThreadSafe]
	// RVA: 0x8D12F28 Offset: 0x8D12F28 VA: 0x8D12F28
	public static IntPtr GetStaticMethodID(IntPtr clazz, string name, string sig) { }

	[ThreadSafe]
	// RVA: 0x8D12F94 Offset: 0x8D12F94 VA: 0x8D12F94
	public static IntPtr GetStaticFieldID(IntPtr clazz, string name, string sig) { }

	// RVA: 0x8D13000 Offset: 0x8D13000 VA: 0x8D13000
	public static IntPtr NewString(string chars) { }

	[ThreadSafe]
	// RVA: 0x8D13050 Offset: 0x8D13050 VA: 0x8D13050
	private static IntPtr NewStringFromStr(string chars) { }

	[ThreadSafe]
	// RVA: 0x8D0E470 Offset: 0x8D0E470 VA: 0x8D0E470
	public static string GetStringChars(IntPtr str) { }

	// RVA: 0x8D130A0 Offset: 0x8D130A0 VA: 0x8D130A0
	public static string CallStringMethod(IntPtr obj, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x8D13190 Offset: 0x8D13190 VA: 0x8D13190
	public static string CallStringMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D1322C Offset: 0x8D1322C VA: 0x8D1322C
	public static string CallStringMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D13298 Offset: 0x8D13298 VA: 0x8D13298
	public static IntPtr CallObjectMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D13334 Offset: 0x8D13334 VA: 0x8D13334
	public static IntPtr CallObjectMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D133A0 Offset: 0x8D133A0 VA: 0x8D133A0
	public static int CallIntMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D1343C Offset: 0x8D1343C VA: 0x8D1343C
	public static int CallIntMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D134A8 Offset: 0x8D134A8 VA: 0x8D134A8
	public static bool CallBooleanMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D13544 Offset: 0x8D13544 VA: 0x8D13544
	public static bool CallBooleanMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D135B0 Offset: 0x8D135B0 VA: 0x8D135B0
	public static short CallShortMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D1364C Offset: 0x8D1364C VA: 0x8D1364C
	public static short CallShortMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D136B8 Offset: 0x8D136B8 VA: 0x8D136B8
	public static sbyte CallSByteMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D13754 Offset: 0x8D13754 VA: 0x8D13754
	public static sbyte CallSByteMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D137C0 Offset: 0x8D137C0 VA: 0x8D137C0
	public static char CallCharMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D1385C Offset: 0x8D1385C VA: 0x8D1385C
	public static char CallCharMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D138C8 Offset: 0x8D138C8 VA: 0x8D138C8
	public static float CallFloatMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D13964 Offset: 0x8D13964 VA: 0x8D13964
	public static float CallFloatMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D139D0 Offset: 0x8D139D0 VA: 0x8D139D0
	public static double CallDoubleMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D13A6C Offset: 0x8D13A6C VA: 0x8D13A6C
	public static double CallDoubleMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D13AD8 Offset: 0x8D13AD8 VA: 0x8D13AD8
	public static long CallLongMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D13B74 Offset: 0x8D13B74 VA: 0x8D13B74
	public static long CallLongMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D13BE0 Offset: 0x8D13BE0 VA: 0x8D13BE0
	public static void CallVoidMethod(IntPtr obj, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D13C7C Offset: 0x8D13C7C VA: 0x8D13C7C
	public static void CallVoidMethodUnsafe(IntPtr obj, IntPtr methodID, jvalue* args) { }

	[ThreadSafe]
	// RVA: 0x8D13CE8 Offset: 0x8D13CE8 VA: 0x8D13CE8
	public static string GetStringField(IntPtr obj, IntPtr fieldID) { }

	[ThreadSafe]
	// RVA: 0x8D13D4C Offset: 0x8D13D4C VA: 0x8D13D4C
	public static IntPtr GetObjectField(IntPtr obj, IntPtr fieldID) { }

	[ThreadSafe]
	// RVA: 0x8D13DB0 Offset: 0x8D13DB0 VA: 0x8D13DB0
	public static bool GetBooleanField(IntPtr obj, IntPtr fieldID) { }

	[ThreadSafe]
	// RVA: 0x8D13E14 Offset: 0x8D13E14 VA: 0x8D13E14
	public static sbyte GetSByteField(IntPtr obj, IntPtr fieldID) { }

	[ThreadSafe]
	// RVA: 0x8D13E78 Offset: 0x8D13E78 VA: 0x8D13E78
	public static char GetCharField(IntPtr obj, IntPtr fieldID) { }

	[ThreadSafe]
	// RVA: 0x8D13EDC Offset: 0x8D13EDC VA: 0x8D13EDC
	public static short GetShortField(IntPtr obj, IntPtr fieldID) { }

	[ThreadSafe]
	// RVA: 0x8D13F40 Offset: 0x8D13F40 VA: 0x8D13F40
	public static int GetIntField(IntPtr obj, IntPtr fieldID) { }

	[ThreadSafe]
	// RVA: 0x8D13FA4 Offset: 0x8D13FA4 VA: 0x8D13FA4
	public static long GetLongField(IntPtr obj, IntPtr fieldID) { }

	[ThreadSafe]
	// RVA: 0x8D14008 Offset: 0x8D14008 VA: 0x8D14008
	public static float GetFloatField(IntPtr obj, IntPtr fieldID) { }

	[ThreadSafe]
	// RVA: 0x8D1406C Offset: 0x8D1406C VA: 0x8D1406C
	public static double GetDoubleField(IntPtr obj, IntPtr fieldID) { }

	// RVA: 0x8D140D0 Offset: 0x8D140D0 VA: 0x8D140D0
	public static string CallStaticStringMethod(IntPtr clazz, IntPtr methodID, jvalue[] args) { }

	// RVA: 0x8D141C0 Offset: 0x8D141C0 VA: 0x8D141C0
	public static string CallStaticStringMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D1425C Offset: 0x8D1425C VA: 0x8D1425C
	public static string CallStaticStringMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D142C8 Offset: 0x8D142C8 VA: 0x8D142C8
	public static IntPtr CallStaticObjectMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D14364 Offset: 0x8D14364 VA: 0x8D14364
	public static IntPtr CallStaticObjectMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D143D0 Offset: 0x8D143D0 VA: 0x8D143D0
	public static int CallStaticIntMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D1446C Offset: 0x8D1446C VA: 0x8D1446C
	public static int CallStaticIntMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D144D8 Offset: 0x8D144D8 VA: 0x8D144D8
	public static bool CallStaticBooleanMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D14574 Offset: 0x8D14574 VA: 0x8D14574
	public static bool CallStaticBooleanMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D145E0 Offset: 0x8D145E0 VA: 0x8D145E0
	public static short CallStaticShortMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D1467C Offset: 0x8D1467C VA: 0x8D1467C
	public static short CallStaticShortMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D146E8 Offset: 0x8D146E8 VA: 0x8D146E8
	public static sbyte CallStaticSByteMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D14784 Offset: 0x8D14784 VA: 0x8D14784
	public static sbyte CallStaticSByteMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D147F0 Offset: 0x8D147F0 VA: 0x8D147F0
	public static char CallStaticCharMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D1488C Offset: 0x8D1488C VA: 0x8D1488C
	public static char CallStaticCharMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D148F8 Offset: 0x8D148F8 VA: 0x8D148F8
	public static float CallStaticFloatMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D14994 Offset: 0x8D14994 VA: 0x8D14994
	public static float CallStaticFloatMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D14A00 Offset: 0x8D14A00 VA: 0x8D14A00
	public static double CallStaticDoubleMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D14A9C Offset: 0x8D14A9C VA: 0x8D14A9C
	public static double CallStaticDoubleMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D14B08 Offset: 0x8D14B08 VA: 0x8D14B08
	public static long CallStaticLongMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D14BA4 Offset: 0x8D14BA4 VA: 0x8D14BA4
	public static long CallStaticLongMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	// RVA: 0x8D14C10 Offset: 0x8D14C10 VA: 0x8D14C10
	public static void CallStaticVoidMethod(IntPtr clazz, IntPtr methodID, Span<jvalue> args) { }

	[ThreadSafe]
	// RVA: 0x8D14CAC Offset: 0x8D14CAC VA: 0x8D14CAC
	public static void CallStaticVoidMethodUnsafe(IntPtr clazz, IntPtr methodID, jvalue* args) { }

	[ThreadSafe]
	// RVA: 0x8D14D18 Offset: 0x8D14D18 VA: 0x8D14D18
	public static string GetStaticStringField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafe]
	// RVA: 0x8D14D7C Offset: 0x8D14D7C VA: 0x8D14D7C
	public static IntPtr GetStaticObjectField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafe]
	// RVA: 0x8D14DE0 Offset: 0x8D14DE0 VA: 0x8D14DE0
	public static bool GetStaticBooleanField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafe]
	// RVA: 0x8D14E44 Offset: 0x8D14E44 VA: 0x8D14E44
	public static sbyte GetStaticSByteField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafe]
	// RVA: 0x8D14EA8 Offset: 0x8D14EA8 VA: 0x8D14EA8
	public static char GetStaticCharField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafe]
	// RVA: 0x8D14F0C Offset: 0x8D14F0C VA: 0x8D14F0C
	public static short GetStaticShortField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafe]
	// RVA: 0x8D14F70 Offset: 0x8D14F70 VA: 0x8D14F70
	public static int GetStaticIntField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafe]
	// RVA: 0x8D14FD4 Offset: 0x8D14FD4 VA: 0x8D14FD4
	public static long GetStaticLongField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafe]
	// RVA: 0x8D15038 Offset: 0x8D15038 VA: 0x8D15038
	public static float GetStaticFloatField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafe]
	// RVA: 0x8D1509C Offset: 0x8D1509C VA: 0x8D1509C
	public static double GetStaticDoubleField(IntPtr clazz, IntPtr fieldID) { }

	[ThreadSafe]
	// RVA: 0x8D15100 Offset: 0x8D15100 VA: 0x8D15100
	public static IntPtr ToBooleanArray(bool[] array) { }

	[ThreadSafe]
	[Obsolete("AndroidJNI.ToByteArray is obsolete. Use AndroidJNI.ToSByteArray method instead")]
	// RVA: 0x8D15150 Offset: 0x8D15150 VA: 0x8D15150
	public static IntPtr ToByteArray(byte[] array) { }

	// RVA: 0x8D151A0 Offset: 0x8D151A0 VA: 0x8D151A0
	public static IntPtr ToSByteArray(sbyte[] array) { }

	[ThreadSafe]
	// RVA: 0x8D15218 Offset: 0x8D15218 VA: 0x8D15218
	public static IntPtr ToSByteArray(sbyte* array, int length) { }

	// RVA: 0x8D1527C Offset: 0x8D1527C VA: 0x8D1527C
	public static IntPtr ToCharArray(char[] array) { }

	[ThreadSafe]
	// RVA: 0x8D152F4 Offset: 0x8D152F4 VA: 0x8D152F4
	public static IntPtr ToCharArray(char* array, int length) { }

	// RVA: 0x8D15358 Offset: 0x8D15358 VA: 0x8D15358
	public static IntPtr ToShortArray(short[] array) { }

	[ThreadSafe]
	// RVA: 0x8D153D0 Offset: 0x8D153D0 VA: 0x8D153D0
	public static IntPtr ToShortArray(short* array, int length) { }

	// RVA: 0x8D15434 Offset: 0x8D15434 VA: 0x8D15434
	public static IntPtr ToIntArray(int[] array) { }

	[ThreadSafe]
	// RVA: 0x8D154AC Offset: 0x8D154AC VA: 0x8D154AC
	public static IntPtr ToIntArray(int* array, int length) { }

	// RVA: 0x8D15510 Offset: 0x8D15510 VA: 0x8D15510
	public static IntPtr ToLongArray(long[] array) { }

	[ThreadSafe]
	// RVA: 0x8D15588 Offset: 0x8D15588 VA: 0x8D15588
	public static IntPtr ToLongArray(long* array, int length) { }

	// RVA: 0x8D155EC Offset: 0x8D155EC VA: 0x8D155EC
	public static IntPtr ToFloatArray(float[] array) { }

	[ThreadSafe]
	// RVA: 0x8D15664 Offset: 0x8D15664 VA: 0x8D15664
	public static IntPtr ToFloatArray(float* array, int length) { }

	// RVA: 0x8D156C8 Offset: 0x8D156C8 VA: 0x8D156C8
	public static IntPtr ToDoubleArray(double[] array) { }

	[ThreadSafe]
	// RVA: 0x8D15740 Offset: 0x8D15740 VA: 0x8D15740
	public static IntPtr ToDoubleArray(double* array, int length) { }

	[ThreadSafe]
	// RVA: 0x8D157A4 Offset: 0x8D157A4 VA: 0x8D157A4
	public static IntPtr ToObjectArray(IntPtr* array, int length, IntPtr arrayClass) { }

	// RVA: 0x8D15810 Offset: 0x8D15810 VA: 0x8D15810
	public static IntPtr ToObjectArray(IntPtr[] array, IntPtr arrayClass) { }

	[ThreadSafe]
	// RVA: 0x8D15878 Offset: 0x8D15878 VA: 0x8D15878
	public static bool[] FromBooleanArray(IntPtr array) { }

	[ThreadSafe]
	[Obsolete("AndroidJNI.FromByteArray is obsolete. Use AndroidJNI.FromSByteArray method instead")]
	// RVA: 0x8D158C8 Offset: 0x8D158C8 VA: 0x8D158C8
	public static byte[] FromByteArray(IntPtr array) { }

	[ThreadSafe]
	// RVA: 0x8D15918 Offset: 0x8D15918 VA: 0x8D15918
	public static sbyte[] FromSByteArray(IntPtr array) { }

	[ThreadSafe]
	// RVA: 0x8D15968 Offset: 0x8D15968 VA: 0x8D15968
	public static char[] FromCharArray(IntPtr array) { }

	[ThreadSafe]
	// RVA: 0x8D159B8 Offset: 0x8D159B8 VA: 0x8D159B8
	public static short[] FromShortArray(IntPtr array) { }

	[ThreadSafe]
	// RVA: 0x8D15A08 Offset: 0x8D15A08 VA: 0x8D15A08
	public static int[] FromIntArray(IntPtr array) { }

	[ThreadSafe]
	// RVA: 0x8D15A58 Offset: 0x8D15A58 VA: 0x8D15A58
	public static long[] FromLongArray(IntPtr array) { }

	[ThreadSafe]
	// RVA: 0x8D15AA8 Offset: 0x8D15AA8 VA: 0x8D15AA8
	public static float[] FromFloatArray(IntPtr array) { }

	[ThreadSafe]
	// RVA: 0x8D15AF8 Offset: 0x8D15AF8 VA: 0x8D15AF8
	public static double[] FromDoubleArray(IntPtr array) { }

	[ThreadSafe]
	// RVA: 0x8D15B48 Offset: 0x8D15B48 VA: 0x8D15B48
	public static int GetArrayLength(IntPtr array) { }

	[ThreadSafe]
	// RVA: 0x8D1097C Offset: 0x8D1097C VA: 0x8D1097C
	public static IntPtr NewObjectArray(int size, IntPtr clazz, IntPtr obj) { }

	[ThreadSafe]
	// RVA: 0x8D15B98 Offset: 0x8D15B98 VA: 0x8D15B98
	public static IntPtr GetObjectArrayElement(IntPtr array, int index) { }

	[ThreadSafe]
	// RVA: 0x8D109E8 Offset: 0x8D109E8 VA: 0x8D109E8
	public static void SetObjectArrayElement(IntPtr array, int index, IntPtr obj) { }
}
