// Dll : mscorlib.dll
// Namespace: System
[Extension]
public static class Convert // TypeDefIndex: 39963
{

	// Fields
	private static readonly sbyte[] s_decodingMap; // 0x0
	internal static readonly Type[] ConvertTypes; // 0x8
	private static readonly Type EnumType; // 0x10
	internal static readonly char[] base64Table; // 0x18
	public static readonly object DBNull; // 0x20

	// Methods

	// RVA: 0x8ADEA74 Offset: 0x8ADEA74 VA: 0x8ADEA74
	private static bool TryDecodeFromUtf16(ReadOnlySpan<char> utf16, Span<byte> bytes, out int consumed, out int written) { }

	// RVA: 0x8ADEE20 Offset: 0x8ADEE20 VA: 0x8ADEE20
	private static int Decode(ref char encodedChars, ref sbyte decodingMap) { }

	// RVA: 0x8ADEE70 Offset: 0x8ADEE70 VA: 0x8ADEE70
	private static void WriteThreeLowOrderBytes(ref byte destination, int value) { }

	// RVA: 0x8ADEE88 Offset: 0x8ADEE88 VA: 0x8ADEE88
	public static TypeCode GetTypeCode(object value) { }

	// RVA: 0x8ADEF78 Offset: 0x8ADEF78 VA: 0x8ADEF78
	public static object ChangeType(object value, TypeCode typeCode, IFormatProvider provider) { }

	// RVA: 0x8AD835C Offset: 0x8AD835C VA: 0x8AD835C
	internal static object DefaultToType(IConvertible value, Type targetType, IFormatProvider provider) { }

	// RVA: 0x8ADF950 Offset: 0x8ADF950 VA: 0x8ADF950
	public static object ChangeType(object value, Type conversionType) { }

	// RVA: 0x8ADFA1C Offset: 0x8ADFA1C VA: 0x8ADFA1C
	public static object ChangeType(object value, Type conversionType, IFormatProvider provider) { }

	// RVA: 0x8AE041C Offset: 0x8AE041C VA: 0x8AE041C
	private static void ThrowCharOverflowException() { }

	// RVA: 0x8AE0470 Offset: 0x8AE0470 VA: 0x8AE0470
	private static void ThrowByteOverflowException() { }

	// RVA: 0x8AE04C4 Offset: 0x8AE04C4 VA: 0x8AE04C4
	private static void ThrowSByteOverflowException() { }

	// RVA: 0x8AE0518 Offset: 0x8AE0518 VA: 0x8AE0518
	private static void ThrowInt16OverflowException() { }

	// RVA: 0x8AE056C Offset: 0x8AE056C VA: 0x8AE056C
	private static void ThrowUInt16OverflowException() { }

	// RVA: 0x8AE05C0 Offset: 0x8AE05C0 VA: 0x8AE05C0
	private static void ThrowInt32OverflowException() { }

	// RVA: 0x8AE0614 Offset: 0x8AE0614 VA: 0x8AE0614
	private static void ThrowUInt32OverflowException() { }

	// RVA: 0x8AE0668 Offset: 0x8AE0668 VA: 0x8AE0668
	private static void ThrowInt64OverflowException() { }

	// RVA: 0x8AE06BC Offset: 0x8AE06BC VA: 0x8AE06BC
	private static void ThrowUInt64OverflowException() { }

	// RVA: 0x8AE0710 Offset: 0x8AE0710 VA: 0x8AE0710
	public static bool ToBoolean(object value) { }

	// RVA: 0x8AE081C Offset: 0x8AE081C VA: 0x8AE081C
	public static bool ToBoolean(object value, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE092C Offset: 0x8AE092C VA: 0x8AE092C
	public static bool ToBoolean(sbyte value) { }

	// RVA: 0x8ADA18C Offset: 0x8ADA18C VA: 0x8ADA18C
	public static bool ToBoolean(byte value) { }

	// RVA: 0x8AE0938 Offset: 0x8AE0938 VA: 0x8AE0938
	public static bool ToBoolean(short value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE0944 Offset: 0x8AE0944 VA: 0x8AE0944
	public static bool ToBoolean(ushort value) { }

	// RVA: 0x8AE0950 Offset: 0x8AE0950 VA: 0x8AE0950
	public static bool ToBoolean(int value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE095C Offset: 0x8AE095C VA: 0x8AE095C
	public static bool ToBoolean(uint value) { }

	// RVA: 0x8AE0968 Offset: 0x8AE0968 VA: 0x8AE0968
	public static bool ToBoolean(long value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE0974 Offset: 0x8AE0974 VA: 0x8AE0974
	public static bool ToBoolean(ulong value) { }

	// RVA: 0x8AE0980 Offset: 0x8AE0980 VA: 0x8AE0980
	public static bool ToBoolean(string value) { }

	// RVA: 0x8AE09FC Offset: 0x8AE09FC VA: 0x8AE09FC
	public static bool ToBoolean(string value, IFormatProvider provider) { }

	// RVA: 0x8AE0A78 Offset: 0x8AE0A78 VA: 0x8AE0A78
	public static bool ToBoolean(float value) { }

	// RVA: 0x8AE0A84 Offset: 0x8AE0A84 VA: 0x8AE0A84
	public static bool ToBoolean(double value) { }

	// RVA: 0x8AE0A90 Offset: 0x8AE0A90 VA: 0x8AE0A90
	public static bool ToBoolean(Decimal value) { }

	// RVA: 0x8AE0B08 Offset: 0x8AE0B08 VA: 0x8AE0B08
	public static char ToChar(object value, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE0C18 Offset: 0x8AE0C18 VA: 0x8AE0C18
	public static char ToChar(sbyte value) { }

	// RVA: 0x8ADA2B0 Offset: 0x8ADA2B0 VA: 0x8ADA2B0
	public static char ToChar(byte value) { }

	// RVA: 0x8AE0C7C Offset: 0x8AE0C7C VA: 0x8AE0C7C
	public static char ToChar(short value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE0CDC Offset: 0x8AE0CDC VA: 0x8AE0CDC
	public static char ToChar(ushort value) { }

	// RVA: 0x8AE0CE0 Offset: 0x8AE0CE0 VA: 0x8AE0CE0
	public static char ToChar(int value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE0D44 Offset: 0x8AE0D44 VA: 0x8AE0D44
	public static char ToChar(uint value) { }

	// RVA: 0x8AE0DA8 Offset: 0x8AE0DA8 VA: 0x8AE0DA8
	public static char ToChar(long value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE0E0C Offset: 0x8AE0E0C VA: 0x8AE0E0C
	public static char ToChar(ulong value) { }

	// RVA: 0x8AE0E70 Offset: 0x8AE0E70 VA: 0x8AE0E70
	public static char ToChar(string value) { }

	// RVA: 0x8AE0EF0 Offset: 0x8AE0EF0 VA: 0x8AE0EF0
	public static char ToChar(string value, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE0FAC Offset: 0x8AE0FAC VA: 0x8AE0FAC
	public static sbyte ToSByte(object value, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8AD74D8 Offset: 0x8AD74D8 VA: 0x8AD74D8
	public static sbyte ToSByte(bool value) { }

	[CLSCompliant(false)]
	// RVA: 0x8ADC58C Offset: 0x8ADC58C VA: 0x8ADC58C
	public static sbyte ToSByte(char value) { }

	[CLSCompliant(false)]
	// RVA: 0x8ADA3F8 Offset: 0x8ADA3F8 VA: 0x8ADA3F8
	public static sbyte ToSByte(byte value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE10BC Offset: 0x8AE10BC VA: 0x8AE10BC
	public static sbyte ToSByte(short value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE1120 Offset: 0x8AE1120 VA: 0x8AE1120
	public static sbyte ToSByte(ushort value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE1184 Offset: 0x8AE1184 VA: 0x8AE1184
	public static sbyte ToSByte(int value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE11E8 Offset: 0x8AE11E8 VA: 0x8AE11E8
	public static sbyte ToSByte(uint value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE124C Offset: 0x8AE124C VA: 0x8AE124C
	public static sbyte ToSByte(long value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE12B0 Offset: 0x8AE12B0 VA: 0x8AE12B0
	public static sbyte ToSByte(ulong value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE1314 Offset: 0x8AE1314 VA: 0x8AE1314
	public static sbyte ToSByte(float value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE1394 Offset: 0x8AE1394 VA: 0x8AE1394
	public static sbyte ToSByte(double value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE154C Offset: 0x8AE154C VA: 0x8AE154C
	public static sbyte ToSByte(Decimal value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE15C4 Offset: 0x8AE15C4 VA: 0x8AE15C4
	public static sbyte ToSByte(string value, IFormatProvider provider) { }

	// RVA: 0x8AE15D4 Offset: 0x8AE15D4 VA: 0x8AE15D4
	public static byte ToByte(object value, IFormatProvider provider) { }

	// RVA: 0x8AD75FC Offset: 0x8AD75FC VA: 0x8AD75FC
	public static byte ToByte(bool value) { }

	// RVA: 0x8ADC778 Offset: 0x8ADC778 VA: 0x8ADC778
	public static byte ToByte(char value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE16E4 Offset: 0x8AE16E4 VA: 0x8AE16E4
	public static byte ToByte(sbyte value) { }

	// RVA: 0x8AE1744 Offset: 0x8AE1744 VA: 0x8AE1744
	public static byte ToByte(short value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE17A8 Offset: 0x8AE17A8 VA: 0x8AE17A8
	public static byte ToByte(ushort value) { }

	// RVA: 0x8AE180C Offset: 0x8AE180C VA: 0x8AE180C
	public static byte ToByte(int value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE1870 Offset: 0x8AE1870 VA: 0x8AE1870
	public static byte ToByte(uint value) { }

	// RVA: 0x8AE18D4 Offset: 0x8AE18D4 VA: 0x8AE18D4
	public static byte ToByte(long value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE1938 Offset: 0x8AE1938 VA: 0x8AE1938
	public static byte ToByte(ulong value) { }

	// RVA: 0x8AE199C Offset: 0x8AE199C VA: 0x8AE199C
	public static byte ToByte(float value) { }

	// RVA: 0x8AE1A1C Offset: 0x8AE1A1C VA: 0x8AE1A1C
	public static byte ToByte(double value) { }

	// RVA: 0x8AE1AF8 Offset: 0x8AE1AF8 VA: 0x8AE1AF8
	public static byte ToByte(Decimal value) { }

	// RVA: 0x8AE1B70 Offset: 0x8AE1B70 VA: 0x8AE1B70
	public static byte ToByte(string value) { }

	// RVA: 0x8AE1C5C Offset: 0x8AE1C5C VA: 0x8AE1C5C
	public static byte ToByte(string value, IFormatProvider provider) { }

	// RVA: 0x8AE1CE8 Offset: 0x8AE1CE8 VA: 0x8AE1CE8
	public static short ToInt16(object value, IFormatProvider provider) { }

	// RVA: 0x8AD7720 Offset: 0x8AD7720 VA: 0x8AD7720
	public static short ToInt16(bool value) { }

	// RVA: 0x8ADC95C Offset: 0x8ADC95C VA: 0x8ADC95C
	public static short ToInt16(char value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE1DF8 Offset: 0x8AE1DF8 VA: 0x8AE1DF8
	public static short ToInt16(sbyte value) { }

	// RVA: 0x8ADA5AC Offset: 0x8ADA5AC VA: 0x8ADA5AC
	public static short ToInt16(byte value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE1DFC Offset: 0x8AE1DFC VA: 0x8AE1DFC
	public static short ToInt16(ushort value) { }

	// RVA: 0x8AE1E5C Offset: 0x8AE1E5C VA: 0x8AE1E5C
	public static short ToInt16(int value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE1EC0 Offset: 0x8AE1EC0 VA: 0x8AE1EC0
	public static short ToInt16(uint value) { }

	// RVA: 0x8AE1F24 Offset: 0x8AE1F24 VA: 0x8AE1F24
	public static short ToInt16(long value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE1F88 Offset: 0x8AE1F88 VA: 0x8AE1F88
	public static short ToInt16(ulong value) { }

	// RVA: 0x8AE1FEC Offset: 0x8AE1FEC VA: 0x8AE1FEC
	public static short ToInt16(float value) { }

	// RVA: 0x8AE206C Offset: 0x8AE206C VA: 0x8AE206C
	public static short ToInt16(double value) { }

	// RVA: 0x8AE2148 Offset: 0x8AE2148 VA: 0x8AE2148
	public static short ToInt16(Decimal value) { }

	// RVA: 0x8AE21C0 Offset: 0x8AE21C0 VA: 0x8AE21C0
	public static short ToInt16(string value, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE21D8 Offset: 0x8AE21D8 VA: 0x8AE21D8
	public static ushort ToUInt16(object value, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8AD7844 Offset: 0x8AD7844 VA: 0x8AD7844
	public static ushort ToUInt16(bool value) { }

	[CLSCompliant(false)]
	// RVA: 0x8ADCB00 Offset: 0x8ADCB00 VA: 0x8ADCB00
	public static ushort ToUInt16(char value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE22E8 Offset: 0x8AE22E8 VA: 0x8AE22E8
	public static ushort ToUInt16(sbyte value) { }

	[CLSCompliant(false)]
	// RVA: 0x8ADA6C0 Offset: 0x8ADA6C0 VA: 0x8ADA6C0
	public static ushort ToUInt16(byte value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE234C Offset: 0x8AE234C VA: 0x8AE234C
	public static ushort ToUInt16(short value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE23AC Offset: 0x8AE23AC VA: 0x8AE23AC
	public static ushort ToUInt16(int value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE2410 Offset: 0x8AE2410 VA: 0x8AE2410
	public static ushort ToUInt16(uint value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE2474 Offset: 0x8AE2474 VA: 0x8AE2474
	public static ushort ToUInt16(long value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE24D8 Offset: 0x8AE24D8 VA: 0x8AE24D8
	public static ushort ToUInt16(ulong value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE253C Offset: 0x8AE253C VA: 0x8AE253C
	public static ushort ToUInt16(float value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE25BC Offset: 0x8AE25BC VA: 0x8AE25BC
	public static ushort ToUInt16(double value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE2698 Offset: 0x8AE2698 VA: 0x8AE2698
	public static ushort ToUInt16(Decimal value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE2710 Offset: 0x8AE2710 VA: 0x8AE2710
	public static ushort ToUInt16(string value, IFormatProvider provider) { }

	// RVA: 0x8AE2728 Offset: 0x8AE2728 VA: 0x8AE2728
	public static int ToInt32(object value) { }

	// RVA: 0x8AE2834 Offset: 0x8AE2834 VA: 0x8AE2834
	public static int ToInt32(object value, IFormatProvider provider) { }

	// RVA: 0x8AD7968 Offset: 0x8AD7968 VA: 0x8AD7968
	public static int ToInt32(bool value) { }

	// RVA: 0x8ADCC14 Offset: 0x8ADCC14 VA: 0x8ADCC14
	public static int ToInt32(char value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE2944 Offset: 0x8AE2944 VA: 0x8AE2944
	public static int ToInt32(sbyte value) { }

	// RVA: 0x8ADA7D4 Offset: 0x8ADA7D4 VA: 0x8ADA7D4
	public static int ToInt32(byte value) { }

	// RVA: 0x8AE2948 Offset: 0x8AE2948 VA: 0x8AE2948
	public static int ToInt32(short value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE294C Offset: 0x8AE294C VA: 0x8AE294C
	public static int ToInt32(ushort value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE2950 Offset: 0x8AE2950 VA: 0x8AE2950
	public static int ToInt32(uint value) { }

	// RVA: 0x8AE29B4 Offset: 0x8AE29B4 VA: 0x8AE29B4
	public static int ToInt32(long value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE2A18 Offset: 0x8AE2A18 VA: 0x8AE2A18
	public static int ToInt32(ulong value) { }

	// RVA: 0x8AE2A7C Offset: 0x8AE2A7C VA: 0x8AE2A7C
	public static int ToInt32(float value) { }

	// RVA: 0x8AE1470 Offset: 0x8AE1470 VA: 0x8AE1470
	public static int ToInt32(double value) { }

	// RVA: 0x8AE2AFC Offset: 0x8AE2AFC VA: 0x8AE2AFC
	public static int ToInt32(Decimal value) { }

	// RVA: 0x8AE2B74 Offset: 0x8AE2B74 VA: 0x8AE2B74
	public static int ToInt32(string value) { }

	// RVA: 0x8AE2BF0 Offset: 0x8AE2BF0 VA: 0x8AE2BF0
	public static int ToInt32(string value, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE2C08 Offset: 0x8AE2C08 VA: 0x8AE2C08
	public static uint ToUInt32(object value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE2D14 Offset: 0x8AE2D14 VA: 0x8AE2D14
	public static uint ToUInt32(object value, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8AD7A8C Offset: 0x8AD7A8C VA: 0x8AD7A8C
	public static uint ToUInt32(bool value) { }

	[CLSCompliant(false)]
	// RVA: 0x8ADCD28 Offset: 0x8ADCD28 VA: 0x8ADCD28
	public static uint ToUInt32(char value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE2E24 Offset: 0x8AE2E24 VA: 0x8AE2E24
	public static uint ToUInt32(sbyte value) { }

	[CLSCompliant(false)]
	// RVA: 0x8ADA8E8 Offset: 0x8ADA8E8 VA: 0x8ADA8E8
	public static uint ToUInt32(byte value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE2E88 Offset: 0x8AE2E88 VA: 0x8AE2E88
	public static uint ToUInt32(short value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE2EEC Offset: 0x8AE2EEC VA: 0x8AE2EEC
	public static uint ToUInt32(ushort value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE2EF0 Offset: 0x8AE2EF0 VA: 0x8AE2EF0
	public static uint ToUInt32(int value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE2F54 Offset: 0x8AE2F54 VA: 0x8AE2F54
	public static uint ToUInt32(long value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE2FB8 Offset: 0x8AE2FB8 VA: 0x8AE2FB8
	public static uint ToUInt32(ulong value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE301C Offset: 0x8AE301C VA: 0x8AE301C
	public static uint ToUInt32(float value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE309C Offset: 0x8AE309C VA: 0x8AE309C
	public static uint ToUInt32(double value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE3144 Offset: 0x8AE3144 VA: 0x8AE3144
	public static uint ToUInt32(Decimal value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE31BC Offset: 0x8AE31BC VA: 0x8AE31BC
	public static uint ToUInt32(string value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE3238 Offset: 0x8AE3238 VA: 0x8AE3238
	public static uint ToUInt32(string value, IFormatProvider provider) { }

	// RVA: 0x8AE3250 Offset: 0x8AE3250 VA: 0x8AE3250
	public static long ToInt64(object value) { }

	// RVA: 0x8AE335C Offset: 0x8AE335C VA: 0x8AE335C
	public static long ToInt64(object value, IFormatProvider provider) { }

	// RVA: 0x8AD7BB0 Offset: 0x8AD7BB0 VA: 0x8AD7BB0
	public static long ToInt64(bool value) { }

	// RVA: 0x8ADCE3C Offset: 0x8ADCE3C VA: 0x8ADCE3C
	public static long ToInt64(char value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE346C Offset: 0x8AE346C VA: 0x8AE346C
	public static long ToInt64(sbyte value) { }

	// RVA: 0x8ADA9FC Offset: 0x8ADA9FC VA: 0x8ADA9FC
	public static long ToInt64(byte value) { }

	// RVA: 0x8AE3474 Offset: 0x8AE3474 VA: 0x8AE3474
	public static long ToInt64(short value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE347C Offset: 0x8AE347C VA: 0x8AE347C
	public static long ToInt64(ushort value) { }

	// RVA: 0x8AE3484 Offset: 0x8AE3484 VA: 0x8AE3484
	public static long ToInt64(int value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE348C Offset: 0x8AE348C VA: 0x8AE348C
	public static long ToInt64(uint value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE3494 Offset: 0x8AE3494 VA: 0x8AE3494
	public static long ToInt64(ulong value) { }

	// RVA: 0x8AE34F8 Offset: 0x8AE34F8 VA: 0x8AE34F8
	public static long ToInt64(float value) { }

	// RVA: 0x8AE3578 Offset: 0x8AE3578 VA: 0x8AE3578
	public static long ToInt64(double value) { }

	// RVA: 0x8AE369C Offset: 0x8AE369C VA: 0x8AE369C
	public static long ToInt64(Decimal value) { }

	// RVA: 0x8AE3714 Offset: 0x8AE3714 VA: 0x8AE3714
	public static long ToInt64(string value) { }

	// RVA: 0x8AE3790 Offset: 0x8AE3790 VA: 0x8AE3790
	public static long ToInt64(string value, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE37A8 Offset: 0x8AE37A8 VA: 0x8AE37A8
	public static ulong ToUInt64(object value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE38B4 Offset: 0x8AE38B4 VA: 0x8AE38B4
	public static ulong ToUInt64(object value, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8AD7CD8 Offset: 0x8AD7CD8 VA: 0x8AD7CD8
	public static ulong ToUInt64(bool value) { }

	[CLSCompliant(false)]
	// RVA: 0x8ADCF54 Offset: 0x8ADCF54 VA: 0x8ADCF54
	public static ulong ToUInt64(char value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE39C4 Offset: 0x8AE39C4 VA: 0x8AE39C4
	public static ulong ToUInt64(sbyte value) { }

	[CLSCompliant(false)]
	// RVA: 0x8ADAB14 Offset: 0x8ADAB14 VA: 0x8ADAB14
	public static ulong ToUInt64(byte value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE3A24 Offset: 0x8AE3A24 VA: 0x8AE3A24
	public static ulong ToUInt64(short value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE3A84 Offset: 0x8AE3A84 VA: 0x8AE3A84
	public static ulong ToUInt64(ushort value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE3A8C Offset: 0x8AE3A8C VA: 0x8AE3A8C
	public static ulong ToUInt64(int value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE3AEC Offset: 0x8AE3AEC VA: 0x8AE3AEC
	public static ulong ToUInt64(uint value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE3AF4 Offset: 0x8AE3AF4 VA: 0x8AE3AF4
	public static ulong ToUInt64(long value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE3B58 Offset: 0x8AE3B58 VA: 0x8AE3B58
	public static ulong ToUInt64(float value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE3BD8 Offset: 0x8AE3BD8 VA: 0x8AE3BD8
	public static ulong ToUInt64(double value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE3D08 Offset: 0x8AE3D08 VA: 0x8AE3D08
	public static ulong ToUInt64(Decimal value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE3D80 Offset: 0x8AE3D80 VA: 0x8AE3D80
	public static ulong ToUInt64(string value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE3DFC Offset: 0x8AE3DFC VA: 0x8AE3DFC
	public static ulong ToUInt64(string value, IFormatProvider provider) { }

	// RVA: 0x8AE3E14 Offset: 0x8AE3E14 VA: 0x8AE3E14
	public static float ToSingle(object value) { }

	// RVA: 0x8AE3F20 Offset: 0x8AE3F20 VA: 0x8AE3F20
	public static float ToSingle(object value, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE4030 Offset: 0x8AE4030 VA: 0x8AE4030
	public static float ToSingle(sbyte value) { }

	// RVA: 0x8ADAC2C Offset: 0x8ADAC2C VA: 0x8ADAC2C
	public static float ToSingle(byte value) { }

	// RVA: 0x8AE4038 Offset: 0x8AE4038 VA: 0x8AE4038
	public static float ToSingle(short value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE4040 Offset: 0x8AE4040 VA: 0x8AE4040
	public static float ToSingle(ushort value) { }

	// RVA: 0x8AE4048 Offset: 0x8AE4048 VA: 0x8AE4048
	public static float ToSingle(int value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE4050 Offset: 0x8AE4050 VA: 0x8AE4050
	public static float ToSingle(uint value) { }

	// RVA: 0x8AE4058 Offset: 0x8AE4058 VA: 0x8AE4058
	public static float ToSingle(long value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE4060 Offset: 0x8AE4060 VA: 0x8AE4060
	public static float ToSingle(ulong value) { }

	// RVA: 0x8AE406C Offset: 0x8AE406C VA: 0x8AE406C
	public static float ToSingle(float value) { }

	// RVA: 0x8AE4070 Offset: 0x8AE4070 VA: 0x8AE4070
	public static float ToSingle(double value) { }

	// RVA: 0x8AE4078 Offset: 0x8AE4078 VA: 0x8AE4078
	public static float ToSingle(Decimal value) { }

	// RVA: 0x8AE40E4 Offset: 0x8AE40E4 VA: 0x8AE40E4
	public static float ToSingle(string value) { }

	// RVA: 0x8AE4160 Offset: 0x8AE4160 VA: 0x8AE4160
	public static float ToSingle(string value, IFormatProvider provider) { }

	// RVA: 0x8AD7DE0 Offset: 0x8AD7DE0 VA: 0x8AD7DE0
	public static float ToSingle(bool value) { }

	// RVA: 0x8AE417C Offset: 0x8AE417C VA: 0x8AE417C
	public static double ToDouble(object value) { }

	// RVA: 0x8AE4288 Offset: 0x8AE4288 VA: 0x8AE4288
	public static double ToDouble(object value, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE4398 Offset: 0x8AE4398 VA: 0x8AE4398
	public static double ToDouble(sbyte value) { }

	// RVA: 0x8ADAD44 Offset: 0x8ADAD44 VA: 0x8ADAD44
	public static double ToDouble(byte value) { }

	// RVA: 0x8AE43A0 Offset: 0x8AE43A0 VA: 0x8AE43A0
	public static double ToDouble(short value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE43A8 Offset: 0x8AE43A8 VA: 0x8AE43A8
	public static double ToDouble(ushort value) { }

	// RVA: 0x8AE43B0 Offset: 0x8AE43B0 VA: 0x8AE43B0
	public static double ToDouble(int value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE43B8 Offset: 0x8AE43B8 VA: 0x8AE43B8
	public static double ToDouble(uint value) { }

	// RVA: 0x8AE43C0 Offset: 0x8AE43C0 VA: 0x8AE43C0
	public static double ToDouble(long value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE43C8 Offset: 0x8AE43C8 VA: 0x8AE43C8
	public static double ToDouble(ulong value) { }

	// RVA: 0x8AE43D0 Offset: 0x8AE43D0 VA: 0x8AE43D0
	public static double ToDouble(float value) { }

	// RVA: 0x8AE43D8 Offset: 0x8AE43D8 VA: 0x8AE43D8
	public static double ToDouble(double value) { }

	// RVA: 0x8AE43DC Offset: 0x8AE43DC VA: 0x8AE43DC
	public static double ToDouble(Decimal value) { }

	// RVA: 0x8AE4448 Offset: 0x8AE4448 VA: 0x8AE4448
	public static double ToDouble(string value, IFormatProvider provider) { }

	// RVA: 0x8AD7ED4 Offset: 0x8AD7ED4 VA: 0x8AD7ED4
	public static double ToDouble(bool value) { }

	// RVA: 0x8AE4464 Offset: 0x8AE4464 VA: 0x8AE4464
	public static Decimal ToDecimal(object value) { }

	// RVA: 0x8AE45A0 Offset: 0x8AE45A0 VA: 0x8AE45A0
	public static Decimal ToDecimal(object value, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE46E0 Offset: 0x8AE46E0 VA: 0x8AE46E0
	public static Decimal ToDecimal(sbyte value) { }

	// RVA: 0x8ADAEBC Offset: 0x8ADAEBC VA: 0x8ADAEBC
	public static Decimal ToDecimal(byte value) { }

	// RVA: 0x8AE4768 Offset: 0x8AE4768 VA: 0x8AE4768
	public static Decimal ToDecimal(short value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE47F0 Offset: 0x8AE47F0 VA: 0x8AE47F0
	public static Decimal ToDecimal(ushort value) { }

	// RVA: 0x8AE4878 Offset: 0x8AE4878 VA: 0x8AE4878
	public static Decimal ToDecimal(int value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE4900 Offset: 0x8AE4900 VA: 0x8AE4900
	public static Decimal ToDecimal(uint value) { }

	// RVA: 0x8AE4988 Offset: 0x8AE4988 VA: 0x8AE4988
	public static Decimal ToDecimal(long value) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE4A10 Offset: 0x8AE4A10 VA: 0x8AE4A10
	public static Decimal ToDecimal(ulong value) { }

	// RVA: 0x8AE4A98 Offset: 0x8AE4A98 VA: 0x8AE4A98
	public static Decimal ToDecimal(float value) { }

	// RVA: 0x8AE4B20 Offset: 0x8AE4B20 VA: 0x8AE4B20
	public static Decimal ToDecimal(double value) { }

	// RVA: 0x8AE4BA8 Offset: 0x8AE4BA8 VA: 0x8AE4BA8
	public static Decimal ToDecimal(string value) { }

	// RVA: 0x8AE4CA8 Offset: 0x8AE4CA8 VA: 0x8AE4CA8
	public static Decimal ToDecimal(string value, IFormatProvider provider) { }

	// RVA: 0x8AD8030 Offset: 0x8AD8030 VA: 0x8AD8030
	public static Decimal ToDecimal(bool value) { }

	// RVA: 0x8AE4D5C Offset: 0x8AE4D5C VA: 0x8AE4D5C
	public static DateTime ToDateTime(string value, IFormatProvider provider) { }

	// RVA: 0x8AE4E00 Offset: 0x8AE4E00 VA: 0x8AE4E00
	public static string ToString(object value) { }

	// RVA: 0x8AE4E88 Offset: 0x8AE4E88 VA: 0x8AE4E88
	public static string ToString(object value, IFormatProvider provider) { }

	// RVA: 0x8AE504C Offset: 0x8AE504C VA: 0x8AE504C
	public static string ToString(char value) { }

	// RVA: 0x8AE50D4 Offset: 0x8AE50D4 VA: 0x8AE50D4
	public static string ToString(char value, IFormatProvider provider) { }

	// RVA: 0x8AE51A4 Offset: 0x8AE51A4 VA: 0x8AE51A4
	public static string ToString(int value) { }

	// RVA: 0x8AE5218 Offset: 0x8AE5218 VA: 0x8AE5218
	public static string ToString(int value, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE5240 Offset: 0x8AE5240 VA: 0x8AE5240
	public static string ToString(uint value) { }

	// RVA: 0x8AE52B4 Offset: 0x8AE52B4 VA: 0x8AE52B4
	public static string ToString(long value, IFormatProvider provider) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE52DC Offset: 0x8AE52DC VA: 0x8AE52DC
	public static string ToString(ulong value, IFormatProvider provider) { }

	// RVA: 0x8AE5304 Offset: 0x8AE5304 VA: 0x8AE5304
	public static string ToString(double value, IFormatProvider provider) { }

	// RVA: 0x8AE5330 Offset: 0x8AE5330 VA: 0x8AE5330
	public static string ToString(Decimal value, IFormatProvider provider) { }

	// RVA: 0x8AE53D4 Offset: 0x8AE53D4 VA: 0x8AE53D4
	public static string ToString(DateTime value, IFormatProvider provider) { }

	// RVA: 0x8AE544C Offset: 0x8AE544C VA: 0x8AE544C
	public static byte ToByte(string value, int fromBase) { }

	// RVA: 0x8AE5580 Offset: 0x8AE5580 VA: 0x8AE5580
	public static int ToInt32(string value, int fromBase) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE5664 Offset: 0x8AE5664 VA: 0x8AE5664
	public static uint ToUInt32(string value, int fromBase) { }

	[CLSCompliant(false)]
	// RVA: 0x8AE5748 Offset: 0x8AE5748 VA: 0x8AE5748
	public static ulong ToUInt64(string value, int fromBase) { }

	// RVA: 0x8AE582C Offset: 0x8AE582C VA: 0x8AE582C
	public static string ToString(int value, int toBase) { }

	// RVA: 0x8AE58B4 Offset: 0x8AE58B4 VA: 0x8AE58B4
	public static string ToString(long value, int toBase) { }

	// RVA: 0x8AE593C Offset: 0x8AE593C VA: 0x8AE593C
	public static string ToBase64String(byte[] inArray) { }

	// RVA: 0x8AE5C70 Offset: 0x8AE5C70 VA: 0x8AE5C70
	public static string ToBase64String(byte[] inArray, int offset, int length) { }

	// RVA: 0x8AE5CEC Offset: 0x8AE5CEC VA: 0x8AE5CEC
	public static string ToBase64String(byte[] inArray, int offset, int length, Base64FormattingOptions options) { }

	// RVA: 0x8AE5A0C Offset: 0x8AE5A0C VA: 0x8AE5A0C
	public static string ToBase64String(ReadOnlySpan<byte> bytes, Base64FormattingOptions options = 0) { }

	// RVA: 0x8AE5F70 Offset: 0x8AE5F70 VA: 0x8AE5F70
	private static int ConvertToBase64Array(char* outChars, byte* inData, int offset, int length, bool insertLineBreaks) { }

	// RVA: 0x8AE5EB8 Offset: 0x8AE5EB8 VA: 0x8AE5EB8
	private static int ToBase64_CalculateAndValidateOutputLength(int inputLength, bool insertLineBreaks) { }

	// RVA: 0x8AE61DC Offset: 0x8AE61DC VA: 0x8AE61DC
	public static byte[] FromBase64String(string s) { }

	// RVA: 0x8AE645C Offset: 0x8AE645C VA: 0x8AE645C
	public static bool TryFromBase64Chars(ReadOnlySpan<char> chars, Span<byte> bytes, out int bytesWritten) { }

	// RVA: 0x8AE6C44 Offset: 0x8AE6C44 VA: 0x8AE6C44
	private static void CopyToTempBufferWithoutWhiteSpace(ReadOnlySpan<char> chars, Span<char> tempBuffer, out int consumed, out int charsWritten) { }

	[Extension]
	// RVA: 0x8AE6D7C Offset: 0x8AE6D7C VA: 0x8AE6D7C
	private static bool IsSpace(char c) { }

	// RVA: 0x8AE62B0 Offset: 0x8AE62B0 VA: 0x8AE62B0
	private static byte[] FromBase64CharPtr(char* inputPtr, int inputLength) { }

	// RVA: 0x8AE6D98 Offset: 0x8AE6D98 VA: 0x8AE6D98
	private static int FromBase64_ComputeResultLength(char* inputPtr, int inputLength) { }

	// RVA: 0x8AE6E5C Offset: 0x8AE6E5C VA: 0x8AE6E5C
	private static void .cctor() { }
}
