// Dll : mscorlib.dll
// Namespace: System
public static class BitConverter // TypeDefIndex: 39957
{

	// Fields
	[Intrinsic]
	public static readonly bool IsLittleEndian; // 0x0

	// Methods

	// RVA: 0x8AD5388 Offset: 0x8AD5388 VA: 0x8AD5388
	public static byte[] GetBytes(bool value) { }

	// RVA: 0x8AD53F8 Offset: 0x8AD53F8 VA: 0x8AD53F8
	public static byte[] GetBytes(int value) { }

	// RVA: 0x8AD5468 Offset: 0x8AD5468 VA: 0x8AD5468
	public static byte[] GetBytes(long value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AD54D8 Offset: 0x8AD54D8 VA: 0x8AD54D8
	public static byte[] GetBytes(ushort value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AD5548 Offset: 0x8AD5548 VA: 0x8AD5548
	public static byte[] GetBytes(uint value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AD55B8 Offset: 0x8AD55B8 VA: 0x8AD55B8
	public static bool TryWriteBytes(Span<byte> destination, uint value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AD5660 Offset: 0x8AD5660 VA: 0x8AD5660
	public static byte[] GetBytes(ulong value) { }

	// RVA: 0x8AD56D0 Offset: 0x8AD56D0 VA: 0x8AD56D0
	public static byte[] GetBytes(float value) { }

	// RVA: 0x8AD5740 Offset: 0x8AD5740 VA: 0x8AD5740
	public static byte[] GetBytes(double value) { }

	// RVA: 0x8AD57B0 Offset: 0x8AD57B0 VA: 0x8AD57B0
	public static short ToInt16(byte[] value, int startIndex) { }

	// RVA: 0x8AD584C Offset: 0x8AD584C VA: 0x8AD584C
	public static short ToInt16(ReadOnlySpan<byte> value) { }

	// RVA: 0x8AD58D0 Offset: 0x8AD58D0 VA: 0x8AD58D0
	public static int ToInt32(byte[] value, int startIndex) { }

	// RVA: 0x8AD596C Offset: 0x8AD596C VA: 0x8AD596C
	public static int ToInt32(ReadOnlySpan<byte> value) { }

	// RVA: 0x8AD59F0 Offset: 0x8AD59F0 VA: 0x8AD59F0
	public static long ToInt64(byte[] value, int startIndex) { }

	[CLSCompliant(false)]
	// RVA: 0x8AD5A8C Offset: 0x8AD5A8C VA: 0x8AD5A8C
	public static ushort ToUInt16(byte[] value, int startIndex) { }

	[CLSCompliant(false)]
	// RVA: 0x8AD5B28 Offset: 0x8AD5B28 VA: 0x8AD5B28
	public static ushort ToUInt16(ReadOnlySpan<byte> value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AD5BAC Offset: 0x8AD5BAC VA: 0x8AD5BAC
	public static uint ToUInt32(byte[] value, int startIndex) { }

	[CLSCompliant(false)]
	// RVA: 0x8AD5C48 Offset: 0x8AD5C48 VA: 0x8AD5C48
	public static ulong ToUInt64(byte[] value, int startIndex) { }

	// RVA: 0x8AD5CE4 Offset: 0x8AD5CE4 VA: 0x8AD5CE4
	public static float ToSingle(byte[] value, int startIndex) { }

	// RVA: 0x8AD5D80 Offset: 0x8AD5D80 VA: 0x8AD5D80
	public static double ToDouble(byte[] value, int startIndex) { }

	// RVA: 0x8AD5E1C Offset: 0x8AD5E1C VA: 0x8AD5E1C
	public static string ToString(byte[] value, int startIndex, int length) { }

	// RVA: 0x8AD6130 Offset: 0x8AD6130 VA: 0x8AD6130
	public static string ToString(byte[] value) { }

	// RVA: 0x8AD6158 Offset: 0x8AD6158 VA: 0x8AD6158
	public static bool ToBoolean(byte[] value, int startIndex) { }

	// RVA: 0x8AD61EC Offset: 0x8AD61EC VA: 0x8AD61EC
	public static long DoubleToInt64Bits(double value) { }

	// RVA: 0x8AD61F4 Offset: 0x8AD61F4 VA: 0x8AD61F4
	public static double Int64BitsToDouble(long value) { }

	// RVA: 0x8AD61FC Offset: 0x8AD61FC VA: 0x8AD61FC
	public static int SingleToInt32Bits(float value) { }

	// RVA: 0x8AD6204 Offset: 0x8AD6204 VA: 0x8AD6204
	public static float Int32BitsToSingle(int value) { }

	// RVA: 0x8AD620C Offset: 0x8AD620C VA: 0x8AD620C
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 39956
{

	// Fields
	public static readonly BitConverter.<>c <>9; // 0x0
	[TupleElementNames]
	public static SpanAction<char, ValueTuple<byte[], int, int>> <>9__38_0; // 0x8

	// Methods

	// RVA: 0x8AD625C Offset: 0x8AD625C VA: 0x8AD625C
	private static void .cctor() { }

	// RVA: 0x8AD62C0 Offset: 0x8AD62C0 VA: 0x8AD62C0
	public void .ctor() { }

	// RVA: 0x8AD62C8 Offset: 0x8AD62C8 VA: 0x8AD62C8
	internal void <ToString>b__38_0(Span<char> dst, ValueTuple<byte[], int, int> state) { }
}
