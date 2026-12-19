// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
internal sealed class Converter // TypeDefIndex: 40803
{

	// Fields
	private static int primitiveTypeEnumLength; // 0x0
	private static Type[] typeA; // 0x8
	private static Type[] arrayTypeA; // 0x10
	private static string[] valueA; // 0x18
	private static TypeCode[] typeCodeA; // 0x20
	private static InternalPrimitiveTypeE[] codeA; // 0x28
	internal static Type typeofISerializable; // 0x30
	internal static Type typeofString; // 0x38
	internal static Type typeofConverter; // 0x40
	internal static Type typeofBoolean; // 0x48
	internal static Type typeofByte; // 0x50
	internal static Type typeofChar; // 0x58
	internal static Type typeofDecimal; // 0x60
	internal static Type typeofDouble; // 0x68
	internal static Type typeofInt16; // 0x70
	internal static Type typeofInt32; // 0x78
	internal static Type typeofInt64; // 0x80
	internal static Type typeofSByte; // 0x88
	internal static Type typeofSingle; // 0x90
	internal static Type typeofTimeSpan; // 0x98
	internal static Type typeofDateTime; // 0xA0
	internal static Type typeofUInt16; // 0xA8
	internal static Type typeofUInt32; // 0xB0
	internal static Type typeofUInt64; // 0xB8
	internal static Type typeofObject; // 0xC0
	internal static Type typeofSystemVoid; // 0xC8
	internal static Assembly urtAssembly; // 0xD0
	internal static string urtAssemblyString; // 0xD8
	internal static Type typeofTypeArray; // 0xE0
	internal static Type typeofObjectArray; // 0xE8
	internal static Type typeofStringArray; // 0xF0
	internal static Type typeofBooleanArray; // 0xF8
	internal static Type typeofByteArray; // 0x100
	internal static Type typeofCharArray; // 0x108
	internal static Type typeofDecimalArray; // 0x110
	internal static Type typeofDoubleArray; // 0x118
	internal static Type typeofInt16Array; // 0x120
	internal static Type typeofInt32Array; // 0x128
	internal static Type typeofInt64Array; // 0x130
	internal static Type typeofSByteArray; // 0x138
	internal static Type typeofSingleArray; // 0x140
	internal static Type typeofTimeSpanArray; // 0x148
	internal static Type typeofDateTimeArray; // 0x150
	internal static Type typeofUInt16Array; // 0x158
	internal static Type typeofUInt32Array; // 0x160
	internal static Type typeofUInt64Array; // 0x168
	internal static Type typeofMarshalByRefObject; // 0x170

	// Methods

	// RVA: 0x8A3BF70 Offset: 0x8A3BF70 VA: 0x8A3BF70
	internal static InternalPrimitiveTypeE ToCode(Type type) { }

	// RVA: 0x8A41108 Offset: 0x8A41108 VA: 0x8A41108
	internal static bool IsWriteAsByteArray(InternalPrimitiveTypeE code) { }

	// RVA: 0x8A41124 Offset: 0x8A41124 VA: 0x8A41124
	internal static int TypeLength(InternalPrimitiveTypeE code) { }

	// RVA: 0x8A3CC4C Offset: 0x8A3CC4C VA: 0x8A3CC4C
	internal static Type ToArrayType(InternalPrimitiveTypeE code) { }

	// RVA: 0x8A415F8 Offset: 0x8A415F8 VA: 0x8A415F8
	private static void InitTypeA() { }

	// RVA: 0x8A41148 Offset: 0x8A41148 VA: 0x8A41148
	private static void InitArrayTypeA() { }

	// RVA: 0x8A3CB3C Offset: 0x8A3CB3C VA: 0x8A3CB3C
	internal static Type ToType(InternalPrimitiveTypeE code) { }

	// RVA: 0x8A41AA8 Offset: 0x8A41AA8 VA: 0x8A41AA8
	internal static Array CreatePrimitiveArray(InternalPrimitiveTypeE code, int length) { }

	// RVA: 0x8A3B950 Offset: 0x8A3B950 VA: 0x8A3B950
	internal static bool IsPrimitiveArray(Type type, out object typeInformation) { }

	// RVA: 0x8A41BD8 Offset: 0x8A41BD8 VA: 0x8A41BD8
	private static void InitValueA() { }

	// RVA: 0x8A3CA2C Offset: 0x8A3CA2C VA: 0x8A3CA2C
	internal static string ToComType(InternalPrimitiveTypeE code) { }

	// RVA: 0x8A41FC8 Offset: 0x8A41FC8 VA: 0x8A41FC8
	private static void InitTypeCodeA() { }

	// RVA: 0x8A4218C Offset: 0x8A4218C VA: 0x8A4218C
	internal static TypeCode ToTypeCode(InternalPrimitiveTypeE code) { }

	// RVA: 0x8A4229C Offset: 0x8A4229C VA: 0x8A4229C
	private static void InitCodeA() { }

	// RVA: 0x8A40FF8 Offset: 0x8A40FF8 VA: 0x8A40FF8
	internal static InternalPrimitiveTypeE ToPrimitiveTypeEnum(TypeCode typeCode) { }

	// RVA: 0x8A4244C Offset: 0x8A4244C VA: 0x8A4244C
	internal static object FromString(string value, InternalPrimitiveTypeE code) { }

	// RVA: 0x8A42550 Offset: 0x8A42550 VA: 0x8A42550
	private static void .cctor() { }
}
