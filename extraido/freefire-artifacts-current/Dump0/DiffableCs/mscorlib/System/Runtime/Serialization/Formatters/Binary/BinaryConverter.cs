// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
internal static class BinaryConverter // TypeDefIndex: 40781
{

	// Methods

	// RVA: 0x8A3B5CC Offset: 0x8A3B5CC VA: 0x8A3B5CC
	internal static BinaryTypeEnum GetBinaryTypeInfo(Type type, WriteObjectInfo objectInfo, string typeName, ObjectWriter objectWriter, out object typeInformation, out int assemId) { }

	// RVA: 0x8A3BCC4 Offset: 0x8A3BCC4 VA: 0x8A3BCC4
	internal static BinaryTypeEnum GetParserBinaryTypeInfo(Type type, out object typeInformation) { }

	// RVA: 0x8A3C0E8 Offset: 0x8A3C0E8 VA: 0x8A3C0E8
	internal static void WriteTypeInfo(BinaryTypeEnum binaryTypeEnum, object typeInformation, int assemId, __BinaryWriter sout) { }

	// RVA: 0x8A3C45C Offset: 0x8A3C45C VA: 0x8A3C45C
	internal static object ReadTypeInfo(BinaryTypeEnum binaryTypeEnum, __BinaryParser input, out int assemId) { }

	// RVA: 0x8A3C648 Offset: 0x8A3C648 VA: 0x8A3C648
	internal static void TypeFromInfo(BinaryTypeEnum binaryTypeEnum, object typeInformation, ObjectReader objectReader, BinaryAssemblyInfo assemblyInfo, out InternalPrimitiveTypeE primitiveTypeEnum, out string typeString, out Type type, out bool isVariant) { }
}
