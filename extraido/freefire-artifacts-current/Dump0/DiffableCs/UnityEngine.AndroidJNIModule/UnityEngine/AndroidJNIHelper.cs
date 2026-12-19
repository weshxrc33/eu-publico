// Dll : UnityEngine.AndroidJNIModule.dll
// Namespace: UnityEngine
[NativeConditional("PLATFORM_ANDROID")]
[StaticAccessor("AndroidJNIBindingsHelpers")]
[UsedByNativeCode(, <externBeginRenderOverlays>k__BackingField = , mDeIceWallInside = , WishingTree = )]
[NativeHeader(divideByZeroDelegate = , <SlideNumber>k__BackingField = , <externRenderOverlaysBefore>k__BackingField = , m_BeginPlayTime = , , circles = , CheckPortal = , overflowDelegate = , PlayerSpawnPoint = , <Message>k__BackingField = , <isMask>k__BackingField = , nullReferenceDelegate = , ItemMaterialNode1_NoAlpha = , Circles = , ioDelegate = , m_Materials = , DoubleColon = , )]
public static class AndroidJNIHelper // TypeDefIndex: 44019
{

	// Methods

	// RVA: 0x8D10CAC Offset: 0x8D10CAC VA: 0x8D10CAC
	public static IntPtr GetConstructorID(IntPtr javaClass, string signature) { }

	// RVA: 0x8D0B59C Offset: 0x8D0B59C VA: 0x8D0B59C
	public static IntPtr GetMethodID(IntPtr javaClass, string methodName, string signature, bool isStatic) { }

	// RVA: 0x8D12790 Offset: 0x8D12790 VA: 0x8D12790
	public static IntPtr GetFieldID(IntPtr javaClass, string fieldName, string signature, bool isStatic) { }

	// RVA: 0x8D0F798 Offset: 0x8D0F798 VA: 0x8D0F798
	public static IntPtr CreateJavaRunnable(AndroidJavaRunnable jrunnable) { }

	// RVA: 0x8D0B1B8 Offset: 0x8D0B1B8 VA: 0x8D0B1B8
	public static IntPtr CreateJavaProxy(AndroidJavaProxy proxy) { }

	// RVA: 0x8D0BE70 Offset: 0x8D0BE70 VA: 0x8D0BE70
	public static void CreateJNIArgArray(object[] args, Span<jvalue> jniArgs) { }

	// RVA: 0x8D127D4 Offset: 0x8D127D4 VA: 0x8D127D4
	public static void DeleteJNIArgArray(object[] args, Span<jvalue> jniArgs) { }

	// RVA: 0x8D0BBB0 Offset: 0x8D0BBB0 VA: 0x8D0BBB0
	public static IntPtr GetConstructorID(IntPtr jclass, object[] args) { }

	// RVA: 0x8D0C2E0 Offset: 0x8D0C2E0 VA: 0x8D0C2E0
	public static IntPtr GetMethodID(IntPtr jclass, string methodName, object[] args, bool isStatic) { }

	// RVA: -1 Offset: -1
	public static ArrayType ConvertFromJNIArray<ArrayType>(IntPtr array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78625F4 Offset: 0x78625F4 VA: 0x78625F4
	|-AndroidJNIHelper.ConvertFromJNIArray<bool>
	|
	|-RVA: 0x7862658 Offset: 0x7862658 VA: 0x7862658
	|-AndroidJNIHelper.ConvertFromJNIArray<char>
	|
	|-RVA: 0x78626BC Offset: 0x78626BC VA: 0x78626BC
	|-AndroidJNIHelper.ConvertFromJNIArray<double>
	|
	|-RVA: 0x7862720 Offset: 0x7862720 VA: 0x7862720
	|-AndroidJNIHelper.ConvertFromJNIArray<short>
	|
	|-RVA: 0x7862784 Offset: 0x7862784 VA: 0x7862784
	|-AndroidJNIHelper.ConvertFromJNIArray<int>
	|
	|-RVA: 0x78627E8 Offset: 0x78627E8 VA: 0x78627E8
	|-AndroidJNIHelper.ConvertFromJNIArray<long>
	|
	|-RVA: 0x786284C Offset: 0x786284C VA: 0x786284C
	|-AndroidJNIHelper.ConvertFromJNIArray<object>
	|
	|-RVA: 0x78628B0 Offset: 0x78628B0 VA: 0x78628B0
	|-AndroidJNIHelper.ConvertFromJNIArray<sbyte>
	|
	|-RVA: 0x7862914 Offset: 0x7862914 VA: 0x7862914
	|-AndroidJNIHelper.ConvertFromJNIArray<float>
	|
	|-RVA: 0x7862978 Offset: 0x7862978 VA: 0x7862978
	|-AndroidJNIHelper.ConvertFromJNIArray<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static IntPtr GetMethodID<ReturnType>(IntPtr jclass, string methodName, object[] args, bool isStatic) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7862BB8 Offset: 0x7862BB8 VA: 0x7862BB8
	|-AndroidJNIHelper.GetMethodID<bool>
	|
	|-RVA: 0x7862C38 Offset: 0x7862C38 VA: 0x7862C38
	|-AndroidJNIHelper.GetMethodID<char>
	|
	|-RVA: 0x7862CB8 Offset: 0x7862CB8 VA: 0x7862CB8
	|-AndroidJNIHelper.GetMethodID<double>
	|
	|-RVA: 0x7862D38 Offset: 0x7862D38 VA: 0x7862D38
	|-AndroidJNIHelper.GetMethodID<short>
	|
	|-RVA: 0x7862DB8 Offset: 0x7862DB8 VA: 0x7862DB8
	|-AndroidJNIHelper.GetMethodID<int>
	|
	|-RVA: 0x7862E38 Offset: 0x7862E38 VA: 0x7862E38
	|-AndroidJNIHelper.GetMethodID<long>
	|
	|-RVA: 0x7862EB8 Offset: 0x7862EB8 VA: 0x7862EB8
	|-AndroidJNIHelper.GetMethodID<object>
	|
	|-RVA: 0x7862F38 Offset: 0x7862F38 VA: 0x7862F38
	|-AndroidJNIHelper.GetMethodID<sbyte>
	|
	|-RVA: 0x7862FB8 Offset: 0x7862FB8 VA: 0x7862FB8
	|-AndroidJNIHelper.GetMethodID<float>
	|
	|-RVA: 0x7863038 Offset: 0x7863038 VA: 0x7863038
	|-AndroidJNIHelper.GetMethodID<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static IntPtr GetFieldID<FieldType>(IntPtr jclass, string fieldName, bool isStatic) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7862AA4 Offset: 0x7862AA4 VA: 0x7862AA4
	|-AndroidJNIHelper.GetFieldID<object>
	|
	|-RVA: 0x7862B14 Offset: 0x7862B14 VA: 0x7862B14
	|-AndroidJNIHelper.GetFieldID<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D127D8 Offset: 0x8D127D8 VA: 0x8D127D8
	private static IntPtr Box(jvalue val, string boxedClass, string signature) { }

	// RVA: 0x8D0AACC Offset: 0x8D0AACC VA: 0x8D0AACC
	public static IntPtr Box(int value) { }

	// RVA: 0x8D0AA60 Offset: 0x8D0AA60 VA: 0x8D0AA60
	public static IntPtr Box(bool value) { }
}
