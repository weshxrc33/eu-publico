// Dll : UnityEngine.AndroidJNIModule.dll
// Namespace: UnityEngine
[UsedByNativeCode]
internal sealed class _AndroidJNIHelper // TypeDefIndex: 44017
{

	// Methods

	// RVA: 0x8D0E234 Offset: 0x8D0E234 VA: 0x8D0E234
	public static IntPtr CreateJavaProxy(IntPtr player, IntPtr delegateHandle, AndroidJavaProxy proxy) { }

	// RVA: 0x8D0E2DC Offset: 0x8D0E2DC VA: 0x8D0E2DC
	public static IntPtr CreateJavaRunnable(AndroidJavaRunnable jrunnable) { }

	[RequiredByNativeCode]
	// RVA: 0x8D0E340 Offset: 0x8D0E340 VA: 0x8D0E340
	public static IntPtr InvokeJavaProxyMethod(AndroidJavaProxy proxy, IntPtr jmethodName, IntPtr jargs) { }

	// RVA: 0x8D0E4C0 Offset: 0x8D0E4C0 VA: 0x8D0E4C0
	public static void CreateJNIArgArray(object[] args, Span<jvalue> ret) { }

	// RVA: 0x8D0F7FC Offset: 0x8D0F7FC VA: 0x8D0F7FC
	public static object UnboxArray(AndroidJavaObject obj) { }

	// RVA: 0x8D0A08C Offset: 0x8D0A08C VA: 0x8D0A08C
	public static object Unbox(AndroidJavaObject obj) { }

	// RVA: 0x8D09134 Offset: 0x8D09134 VA: 0x8D09134
	public static AndroidJavaObject Box(object obj) { }

	// RVA: 0x8D0FF08 Offset: 0x8D0FF08 VA: 0x8D0FF08
	public static void DeleteJNIArgArray(object[] args, Span<jvalue> jniArgs) { }

	// RVA: 0x8D0EAD4 Offset: 0x8D0EAD4 VA: 0x8D0EAD4
	public static IntPtr ConvertToJNIArray(Array array) { }

	// RVA: -1 Offset: -1
	public static ArrayType ConvertFromJNIArray<ArrayType>(IntPtr array) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79F8CDC Offset: 0x79F8CDC VA: 0x79F8CDC
	|-_AndroidJNIHelper.ConvertFromJNIArray<bool>
	|
	|-RVA: 0x79F9598 Offset: 0x79F9598 VA: 0x79F9598
	|-_AndroidJNIHelper.ConvertFromJNIArray<char>
	|
	|-RVA: 0x79F9E48 Offset: 0x79F9E48 VA: 0x79F9E48
	|-_AndroidJNIHelper.ConvertFromJNIArray<double>
	|
	|-RVA: 0x79FA6FC Offset: 0x79FA6FC VA: 0x79FA6FC
	|-_AndroidJNIHelper.ConvertFromJNIArray<short>
	|
	|-RVA: 0x79FAFB8 Offset: 0x79FAFB8 VA: 0x79FAFB8
	|-_AndroidJNIHelper.ConvertFromJNIArray<int>
	|
	|-RVA: 0x79FB868 Offset: 0x79FB868 VA: 0x79FB868
	|-_AndroidJNIHelper.ConvertFromJNIArray<long>
	|
	|-RVA: 0x79FC120 Offset: 0x79FC120 VA: 0x79FC120
	|-_AndroidJNIHelper.ConvertFromJNIArray<object>
	|
	|-RVA: 0x79FC9E0 Offset: 0x79FC9E0 VA: 0x79FC9E0
	|-_AndroidJNIHelper.ConvertFromJNIArray<sbyte>
	|
	|-RVA: 0x79FD29C Offset: 0x79FD29C VA: 0x79FD29C
	|-_AndroidJNIHelper.ConvertFromJNIArray<float>
	|
	|-RVA: 0x79FDB50 Offset: 0x79FDB50 VA: 0x79FDB50
	|-_AndroidJNIHelper.ConvertFromJNIArray<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D10B60 Offset: 0x8D10B60 VA: 0x8D10B60
	public static IntPtr GetConstructorID(IntPtr jclass, object[] args) { }

	// RVA: 0x8D10CB0 Offset: 0x8D10CB0 VA: 0x8D10CB0
	public static IntPtr GetMethodID(IntPtr jclass, string methodName, object[] args, bool isStatic) { }

	// RVA: -1 Offset: -1
	public static IntPtr GetMethodID<ReturnType>(IntPtr jclass, string methodName, object[] args, bool isStatic) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79FE630 Offset: 0x79FE630 VA: 0x79FE630
	|-_AndroidJNIHelper.GetMethodID<bool>
	|
	|-RVA: 0x79FE6BC Offset: 0x79FE6BC VA: 0x79FE6BC
	|-_AndroidJNIHelper.GetMethodID<char>
	|
	|-RVA: 0x79FE748 Offset: 0x79FE748 VA: 0x79FE748
	|-_AndroidJNIHelper.GetMethodID<double>
	|
	|-RVA: 0x79FE7D4 Offset: 0x79FE7D4 VA: 0x79FE7D4
	|-_AndroidJNIHelper.GetMethodID<short>
	|
	|-RVA: 0x79FE860 Offset: 0x79FE860 VA: 0x79FE860
	|-_AndroidJNIHelper.GetMethodID<int>
	|
	|-RVA: 0x79FE8EC Offset: 0x79FE8EC VA: 0x79FE8EC
	|-_AndroidJNIHelper.GetMethodID<long>
	|
	|-RVA: 0x79FE978 Offset: 0x79FE978 VA: 0x79FE978
	|-_AndroidJNIHelper.GetMethodID<object>
	|
	|-RVA: 0x79FEA04 Offset: 0x79FEA04 VA: 0x79FEA04
	|-_AndroidJNIHelper.GetMethodID<sbyte>
	|
	|-RVA: 0x79FEA90 Offset: 0x79FEA90 VA: 0x79FEA90
	|-_AndroidJNIHelper.GetMethodID<float>
	|
	|-RVA: 0x79FEB1C Offset: 0x79FEB1C VA: 0x79FEB1C
	|-_AndroidJNIHelper.GetMethodID<__Il2CppFullySharedGenericType>
	*/

	// RVA: -1 Offset: -1
	public static IntPtr GetFieldID<ReturnType>(IntPtr jclass, string fieldName, bool isStatic) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79FE4B0 Offset: 0x79FE4B0 VA: 0x79FE4B0
	|-_AndroidJNIHelper.GetFieldID<object>
	|
	|-RVA: 0x79FE570 Offset: 0x79FE570 VA: 0x79FE570
	|-_AndroidJNIHelper.GetFieldID<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8D10CF4 Offset: 0x8D10CF4 VA: 0x8D10CF4
	public static IntPtr GetConstructorID(IntPtr jclass, string signature) { }

	// RVA: 0x8D10FF4 Offset: 0x8D10FF4 VA: 0x8D10FF4
	public static IntPtr GetMethodID(IntPtr jclass, string methodName, string signature, bool isStatic) { }

	// RVA: 0x8D1122C Offset: 0x8D1122C VA: 0x8D1122C
	private static IntPtr GetMethodIDFallback(IntPtr jclass, string methodName, string signature, bool isStatic) { }

	// RVA: 0x8D112D8 Offset: 0x8D112D8 VA: 0x8D112D8
	public static IntPtr GetFieldID(IntPtr jclass, string fieldName, string signature, bool isStatic) { }

	// RVA: 0x8D11934 Offset: 0x8D11934 VA: 0x8D11934
	public static string GetSignature(object obj) { }

	// RVA: 0x8D10B8C Offset: 0x8D10B8C VA: 0x8D10B8C
	public static string GetSignature(object[] args) { }

	// RVA: -1 Offset: -1
	public static string GetSignature<ReturnType>(object[] args) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79FEBCC Offset: 0x79FEBCC VA: 0x79FEBCC
	|-_AndroidJNIHelper.GetSignature<bool>
	|
	|-RVA: 0x79FEDB0 Offset: 0x79FEDB0 VA: 0x79FEDB0
	|-_AndroidJNIHelper.GetSignature<char>
	|
	|-RVA: 0x79FEF94 Offset: 0x79FEF94 VA: 0x79FEF94
	|-_AndroidJNIHelper.GetSignature<double>
	|
	|-RVA: 0x79FF178 Offset: 0x79FF178 VA: 0x79FF178
	|-_AndroidJNIHelper.GetSignature<short>
	|
	|-RVA: 0x79FF35C Offset: 0x79FF35C VA: 0x79FF35C
	|-_AndroidJNIHelper.GetSignature<int>
	|
	|-RVA: 0x79FF540 Offset: 0x79FF540 VA: 0x79FF540
	|-_AndroidJNIHelper.GetSignature<long>
	|
	|-RVA: 0x79FF724 Offset: 0x79FF724 VA: 0x79FF724
	|-_AndroidJNIHelper.GetSignature<object>
	|
	|-RVA: 0x79FF908 Offset: 0x79FF908 VA: 0x79FF908
	|-_AndroidJNIHelper.GetSignature<sbyte>
	|
	|-RVA: 0x79FFAEC Offset: 0x79FFAEC VA: 0x79FFAEC
	|-_AndroidJNIHelper.GetSignature<float>
	|
	|-RVA: 0x79FFCD0 Offset: 0x79FFCD0 VA: 0x79FFCD0
	|-_AndroidJNIHelper.GetSignature<__Il2CppFullySharedGenericType>
	*/
}
