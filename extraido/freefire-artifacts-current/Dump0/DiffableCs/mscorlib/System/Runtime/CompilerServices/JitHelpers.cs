// Dll : mscorlib.dll
// Namespace: System.Runtime.CompilerServices
internal static class JitHelpers // TypeDefIndex: 40940
{

	// Methods

	// RVA: -1 Offset: -1
	internal static T UnsafeCast<T>(object o) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795FD78 Offset: 0x795FD78 VA: 0x795FD78
	|-JitHelpers.UnsafeCast<object>
	*/

	// RVA: -1 Offset: -1
	internal static int UnsafeEnumCast<T>(T val) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795FDDC Offset: 0x795FDDC VA: 0x795FDDC
	|-JitHelpers.UnsafeEnumCast<Int32Enum>
	|
	|-RVA: 0x795FE40 Offset: 0x795FE40 VA: 0x795FE40
	|-JitHelpers.UnsafeEnumCast<UInt32Enum>
	|
	|-RVA: 0x795FEA4 Offset: 0x795FEA4 VA: 0x795FEA4
	|-JitHelpers.UnsafeEnumCast<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	internal static long UnsafeEnumCastLong<T>(T val) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x795FFC0 Offset: 0x795FFC0 VA: 0x795FFC0
	|-JitHelpers.UnsafeEnumCastLong<__Il2CppFullySharedGenericStructType>
	*/
}
