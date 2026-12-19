// Dll : mscorlib.dll
// Namespace: System
[ComVisible(true)]
[Serializable]
public abstract class Enum : ValueType, IComparable, IFormattable, IConvertible // TypeDefIndex: 40147
{

	// Fields
	private static readonly char[] enumSeperatorCharArray; // 0x0
	private const string enumSeperator = ", ";

	// Methods

	// RVA: 0x8BAAC64 Offset: 0x8BAAC64 VA: 0x8BAAC64
	private static Enum.ValuesAndNames GetCachedValuesAndNames(RuntimeType enumType, bool getNames) { }

	// RVA: 0x8BAAE50 Offset: 0x8BAAE50 VA: 0x8BAAE50
	private static string InternalFormattedHexString(object value) { }

	// RVA: 0x8BAB2C0 Offset: 0x8BAB2C0 VA: 0x8BAB2C0
	private static string InternalFormat(RuntimeType eT, object value) { }

	// RVA: 0x8BAB53C Offset: 0x8BAB53C VA: 0x8BAB53C
	private static string InternalFlagsFormat(RuntimeType eT, object value) { }

	// RVA: 0x8BAB7E0 Offset: 0x8BAB7E0 VA: 0x8BAB7E0
	internal static ulong ToUInt64(object value) { }

	// RVA: 0x8BAB9B0 Offset: 0x8BAB9B0 VA: 0x8BAB9B0
	private static int InternalCompareTo(object o1, object o2) { }

	// RVA: 0x8BAB9B4 Offset: 0x8BAB9B4 VA: 0x8BAB9B4
	internal static RuntimeType InternalGetUnderlyingType(RuntimeType enumType) { }

	// RVA: 0x8BAADFC Offset: 0x8BAADFC VA: 0x8BAADFC
	private static bool GetEnumValuesAndNames(RuntimeType enumType, out ulong[] values, out string[] names) { }

	// RVA: 0x8BAB9B8 Offset: 0x8BAB9B8 VA: 0x8BAB9B8
	private static object InternalBoxEnum(RuntimeType enumType, long value) { }

	// RVA: -1 Offset: -1
	public static bool TryParse<TEnum>(string value, out TEnum result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78FDD0C Offset: 0x78FDD0C VA: 0x78FDD0C
	|-Enum.TryParse<Int32Enum>
	|
	|-RVA: 0x78FDDBC Offset: 0x78FDDBC VA: 0x78FDDBC
	|-Enum.TryParse<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	public static bool TryParse<TEnum>(string value, bool ignoreCase, out TEnum result) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x78FDEA0 Offset: 0x78FDEA0 VA: 0x78FDEA0
	|-Enum.TryParse<Int32Enum>
	|
	|-RVA: 0x78FE060 Offset: 0x78FE060 VA: 0x78FE060
	|-Enum.TryParse<__Il2CppFullySharedGenericStructType>
	*/

	[ComVisible(true)]
	// RVA: 0x8BAB9BC Offset: 0x8BAB9BC VA: 0x8BAB9BC
	public static object Parse(Type enumType, string value) { }

	[ComVisible(true)]
	// RVA: 0x8BABA28 Offset: 0x8BABA28 VA: 0x8BABA28
	public static object Parse(Type enumType, string value, bool ignoreCase) { }

	// RVA: 0x8BABBB4 Offset: 0x8BABBB4 VA: 0x8BABBB4
	private static bool TryParseEnum(Type enumType, string value, bool ignoreCase, ref Enum.EnumResult parseResult) { }

	[ComVisible(true)]
	// RVA: 0x8BAC690 Offset: 0x8BAC690 VA: 0x8BAC690
	public static Type GetUnderlyingType(Type enumType) { }

	[ComVisible(true)]
	// RVA: 0x8BACF34 Offset: 0x8BACF34 VA: 0x8BACF34
	public static Array GetValues(Type enumType) { }

	// RVA: 0x8BAD02C Offset: 0x8BAD02C VA: 0x8BAD02C
	internal static ulong[] InternalGetValues(RuntimeType enumType) { }

	[ComVisible(true)]
	// RVA: 0x8BAB43C Offset: 0x8BAB43C VA: 0x8BAB43C
	public static string GetName(Type enumType, object value) { }

	[ComVisible(true)]
	// RVA: 0x8BAD0BC Offset: 0x8BAD0BC VA: 0x8BAD0BC
	public static string[] GetNames(Type enumType) { }

	// RVA: 0x8BAD1B4 Offset: 0x8BAD1B4 VA: 0x8BAD1B4
	internal static string[] InternalGetNames(RuntimeType enumType) { }

	[ComVisible(true)]
	// RVA: 0x8BAC788 Offset: 0x8BAC788 VA: 0x8BAC788
	public static object ToObject(Type enumType, object value) { }

	[ComVisible(true)]
	// RVA: 0x8BAE51C Offset: 0x8BAE51C VA: 0x8BAE51C
	public static bool IsDefined(Type enumType, object value) { }

	// RVA: 0x8BAE61C Offset: 0x8BAE61C VA: 0x8BAE61C
	private object get_value() { }

	// RVA: 0x8BAE620 Offset: 0x8BAE620 VA: 0x8BAE620
	internal object GetValue() { }

	// RVA: 0x8BAE624 Offset: 0x8BAE624 VA: 0x8BAE624
	private bool InternalHasFlag(Enum flags) { }

	// RVA: 0x8BAE628 Offset: 0x8BAE628 VA: 0x8BAE628
	private int get_hashcode() { }

	// RVA: 0x8BAE62C Offset: 0x8BAE62C VA: 0x8BAE62C Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8BAE634 Offset: 0x8BAE634 VA: 0x8BAE634 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8BAE638 Offset: 0x8BAE638 VA: 0x8BAE638 Slot: 3
	public override string ToString() { }

	[Obsolete("The provider argument is not used. Please use ToString(String).")]
	// RVA: 0x8BAE70C Offset: 0x8BAE70C VA: 0x8BAE70C Slot: 5
	public string ToString(string format, IFormatProvider provider) { }

	// RVA: 0x8BAE9A0 Offset: 0x8BAE9A0 VA: 0x8BAE9A0 Slot: 4
	public int CompareTo(object target) { }

	// RVA: 0x8BAE710 Offset: 0x8BAE710 VA: 0x8BAE710
	public string ToString(string format) { }

	[Obsolete("The provider argument is not used. Please use ToString().")]
	// RVA: 0x8BAEBAC Offset: 0x8BAEBAC VA: 0x8BAEBAC Slot: 21
	public string ToString(IFormatProvider provider) { }

	// RVA: 0x8BAEBDC Offset: 0x8BAEBDC VA: 0x8BAEBDC
	public bool HasFlag(Enum flag) { }

	// RVA: 0x8BAED7C Offset: 0x8BAED7C VA: 0x8BAED7C Slot: 6
	public TypeCode GetTypeCode() { }

	// RVA: 0x8BAF204 Offset: 0x8BAF204 VA: 0x8BAF204 Slot: 7
	private bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	// RVA: 0x8BAF2C8 Offset: 0x8BAF2C8 VA: 0x8BAF2C8 Slot: 8
	private char System.IConvertible.ToChar(IFormatProvider provider) { }

	// RVA: 0x8BAF38C Offset: 0x8BAF38C VA: 0x8BAF38C Slot: 9
	private sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	// RVA: 0x8BAF450 Offset: 0x8BAF450 VA: 0x8BAF450 Slot: 10
	private byte System.IConvertible.ToByte(IFormatProvider provider) { }

	// RVA: 0x8BAF514 Offset: 0x8BAF514 VA: 0x8BAF514 Slot: 11
	private short System.IConvertible.ToInt16(IFormatProvider provider) { }

	// RVA: 0x8BAF5D8 Offset: 0x8BAF5D8 VA: 0x8BAF5D8 Slot: 12
	private ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	// RVA: 0x8BAF69C Offset: 0x8BAF69C VA: 0x8BAF69C Slot: 13
	private int System.IConvertible.ToInt32(IFormatProvider provider) { }

	// RVA: 0x8BAF760 Offset: 0x8BAF760 VA: 0x8BAF760 Slot: 14
	private uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	// RVA: 0x8BAF824 Offset: 0x8BAF824 VA: 0x8BAF824 Slot: 15
	private long System.IConvertible.ToInt64(IFormatProvider provider) { }

	// RVA: 0x8BAF8E8 Offset: 0x8BAF8E8 VA: 0x8BAF8E8 Slot: 16
	private ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	// RVA: 0x8BAF9AC Offset: 0x8BAF9AC VA: 0x8BAF9AC Slot: 17
	private float System.IConvertible.ToSingle(IFormatProvider provider) { }

	// RVA: 0x8BAFA70 Offset: 0x8BAFA70 VA: 0x8BAFA70 Slot: 18
	private double System.IConvertible.ToDouble(IFormatProvider provider) { }

	// RVA: 0x8BAFB34 Offset: 0x8BAFB34 VA: 0x8BAFB34 Slot: 19
	private Decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	// RVA: 0x8BAFBF8 Offset: 0x8BAFBF8 VA: 0x8BAFBF8 Slot: 20
	private DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	// RVA: 0x8BAFCE4 Offset: 0x8BAFCE4 VA: 0x8BAFCE4 Slot: 22
	private object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	[ComVisible(true)]
	[CLSCompliant(false)]
	// RVA: 0x8BAD45C Offset: 0x8BAD45C VA: 0x8BAD45C
	public static object ToObject(Type enumType, sbyte value) { }

	[ComVisible(true)]
	// RVA: 0x8BAD674 Offset: 0x8BAD674 VA: 0x8BAD674
	public static object ToObject(Type enumType, short value) { }

	[ComVisible(true)]
	// RVA: 0x8BAD244 Offset: 0x8BAD244 VA: 0x8BAD244
	public static object ToObject(Type enumType, int value) { }

	[ComVisible(true)]
	// RVA: 0x8BADCBC Offset: 0x8BADCBC VA: 0x8BADCBC
	public static object ToObject(Type enumType, byte value) { }

	[CLSCompliant(false)]
	[ComVisible(true)]
	// RVA: 0x8BADED4 Offset: 0x8BADED4 VA: 0x8BADED4
	public static object ToObject(Type enumType, ushort value) { }

	[CLSCompliant(false)]
	[ComVisible(true)]
	// RVA: 0x8BADAA4 Offset: 0x8BADAA4 VA: 0x8BADAA4
	public static object ToObject(Type enumType, uint value) { }

	[ComVisible(true)]
	// RVA: 0x8BAD88C Offset: 0x8BAD88C VA: 0x8BAD88C
	public static object ToObject(Type enumType, long value) { }

	[CLSCompliant(false)]
	[ComVisible(true)]
	// RVA: 0x8BACD1C Offset: 0x8BACD1C VA: 0x8BACD1C
	public static object ToObject(Type enumType, ulong value) { }

	// RVA: 0x8BAE0EC Offset: 0x8BAE0EC VA: 0x8BAE0EC
	private static object ToObject(Type enumType, char value) { }

	// RVA: 0x8BAE304 Offset: 0x8BAE304 VA: 0x8BAE304
	private static object ToObject(Type enumType, bool value) { }

	// RVA: 0x8BAFD60 Offset: 0x8BAFD60 VA: 0x8BAFD60
	protected void .ctor() { }

	// RVA: 0x8BAFD68 Offset: 0x8BAFD68 VA: 0x8BAFD68
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
private enum ParseFailureKind // TypeDefIndex: 40144
{

	// Fields
	public int value__; // 0x0
	public const Enum.ParseFailureKind None = 0;
	public const Enum.ParseFailureKind Argument = 1;
	public const Enum.ParseFailureKind ArgumentNull = 2;
	public const Enum.ParseFailureKind ArgumentWithParameter = 3;
	public const Enum.ParseFailureKind UnhandledException = 4;
}

// Dll : mscorlib.dll
// Namespace: 
private struct EnumResult // TypeDefIndex: 40145
{

	// Fields
	internal object parsedEnum; // 0x0
	internal bool canThrow; // 0x8
	internal Enum.ParseFailureKind m_failure; // 0xC
	internal string m_failureMessageID; // 0x10
	internal string m_failureParameter; // 0x18
	internal object m_failureMessageFormatArgument; // 0x20
	internal Exception m_innerException; // 0x28

	// Methods

	// RVA: 0x8BABB38 Offset: 0x8BABB38 VA: 0x8BABB38
	internal void Init(bool canMethodThrow) { }

	// RVA: 0x8BACD0C Offset: 0x8BACD0C VA: 0x8BACD0C
	internal void SetFailure(Exception unhandledException) { }

	// RVA: 0x8BAC5B0 Offset: 0x8BAC5B0 VA: 0x8BAC5B0
	internal void SetFailure(Enum.ParseFailureKind failure, string failureParameter) { }

	// RVA: 0x8BAC614 Offset: 0x8BAC614 VA: 0x8BAC614
	internal void SetFailure(Enum.ParseFailureKind failure, string failureMessageID, object failureMessageFormatArgument) { }

	// RVA: 0x8BAC40C Offset: 0x8BAC40C VA: 0x8BAC40C
	internal Exception GetEnumParseException() { }
}

// Dll : mscorlib.dll
// Namespace: 
private class ValuesAndNames // TypeDefIndex: 40146
{

	// Fields
	public ulong[] Values; // 0x10
	public string[] Names; // 0x18

	// Methods

	// RVA: 0x8BAAE00 Offset: 0x8BAAE00 VA: 0x8BAAE00
	public void .ctor(ulong[] values, string[] names) { }
}
