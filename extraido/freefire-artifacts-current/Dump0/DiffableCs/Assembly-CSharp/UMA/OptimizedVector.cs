// Dll : Assembly-CSharp.dll
// Namespace: UMA
public static class OptimizedVector // TypeDefIndex: 1157
{

	// Methods

	// RVA: 0x1AC57FC Offset: 0x1AC57FC VA: 0x1AC57FC
	private static int FloatToByte(float x) { }

	// RVA: 0x1AC58DC Offset: 0x1AC58DC VA: 0x1AC58DC
	private static float ByteToFloat(uint x) { }

	// RVA: 0x1AC58F0 Offset: 0x1AC58F0 VA: 0x1AC58F0
	public static uint ConvertToUInt(ref Vector3 normal) { }

	// RVA: 0x1AC5998 Offset: 0x1AC5998 VA: 0x1AC5998
	public static uint ConvertToUInt(ref Vector4 normal) { }

	// RVA: 0x1AC5A60 Offset: 0x1AC5A60 VA: 0x1AC5A60
	public static void ConvertToVector4(uint data, out Vector4 res) { }

	// RVA: 0x1AC5B10 Offset: 0x1AC5B10 VA: 0x1AC5B10
	public static void ConvertToVector3(uint data, out Vector3 res) { }

	// RVA: 0x1AC5BC8 Offset: 0x1AC5BC8 VA: 0x1AC5BC8
	public static Vector3[] ConvertToVector3s(uint[] ops) { }

	// RVA: 0x1AC5D74 Offset: 0x1AC5D74 VA: 0x1AC5D74
	public static Vector4[] ConvertToVector4s(uint[] ops) { }

	// RVA: 0x1AC5F14 Offset: 0x1AC5F14 VA: 0x1AC5F14
	public static uint[] ConvertFromVector4sToUInts(Vector4[] vs) { }

	// RVA: 0x1AC5FE4 Offset: 0x1AC5FE4 VA: 0x1AC5FE4
	public static uint[] ConvertFromVector3sToUInts(Vector3[] vs) { }
}
