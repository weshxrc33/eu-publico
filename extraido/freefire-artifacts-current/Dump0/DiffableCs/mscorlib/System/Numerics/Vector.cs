// Dll : mscorlib.dll
// Namespace: System.Numerics
[Intrinsic]
public static class Vector // TypeDefIndex: 41124
{

	// Properties
	public static bool IsHardwareAccelerated { get; }

	// Methods

	// RVA: -1 Offset: -1
	public static Vector<T> Equals<T>(Vector<T> left, Vector<T> right) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79F8394 Offset: 0x79F8394 VA: 0x79F8394
	|-Vector.Equals<ushort>
	|
	|-RVA: 0x79F846C Offset: 0x79F846C VA: 0x79F846C
	|-Vector.Equals<__Il2CppFullySharedGenericStructType>
	*/

	[Intrinsic]
	// RVA: 0x8A955AC Offset: 0x8A955AC VA: 0x8A955AC
	public static bool get_IsHardwareAccelerated() { }

	[CLSCompliant(false)]
	// RVA: -1 Offset: -1
	public static Vector<ulong> AsVectorUInt64<T>(Vector<T> value) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79F81CC Offset: 0x79F81CC VA: 0x79F81CC
	|-Vector.AsVectorUInt64<ushort>
	|
	|-RVA: 0x79F82A0 Offset: 0x79F82A0 VA: 0x79F82A0
	|-Vector.AsVectorUInt64<__Il2CppFullySharedGenericStructType>
	*/
}
