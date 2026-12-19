// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
internal sealed class __BinaryParser // TypeDefIndex: 40816
{

	// Fields
	internal ObjectReader objectReader; // 0x10
	internal Stream input; // 0x18
	internal long topId; // 0x20
	internal long headerId; // 0x28
	internal SizedArray objectMapIdTable; // 0x30
	internal SizedArray assemIdToAssemblyTable; // 0x38
	internal SerStack stack; // 0x40
	internal BinaryTypeEnum expectedType; // 0x48
	internal object expectedTypeInformation; // 0x50
	internal ParseRecord PRS; // 0x58
	private BinaryAssemblyInfo systemAssemblyInfo; // 0x60
	private BinaryReader dataReader; // 0x68
	private static Encoding encoding; // 0x0
	private SerStack opPool; // 0x70
	private BinaryObject binaryObject; // 0x78
	private BinaryObjectWithMap bowm; // 0x80
	private BinaryObjectWithMapTyped bowmt; // 0x88
	internal BinaryObjectString objectString; // 0x90
	internal BinaryCrossAppDomainString crossAppDomainString; // 0x98
	internal MemberPrimitiveTyped memberPrimitiveTyped; // 0xA0
	private byte[] byteBuffer; // 0xA8
	internal MemberPrimitiveUnTyped memberPrimitiveUnTyped; // 0xB0
	internal MemberReference memberReference; // 0xB8
	internal ObjectNull objectNull; // 0xC0
	internal static MessageEnd messageEnd; // 0x8

	// Properties
	internal BinaryAssemblyInfo SystemAssemblyInfo { get; }
	internal SizedArray ObjectMapIdTable { get; }
	internal SizedArray AssemIdToAssemblyTable { get; }
	internal ParseRecord prs { get; }

	// Methods

	// RVA: 0x8A4FD74 Offset: 0x8A4FD74 VA: 0x8A4FD74
	internal void .ctor(Stream stream, ObjectReader objectReader) { }

	// RVA: 0x8A4FF1C Offset: 0x8A4FF1C VA: 0x8A4FF1C
	internal BinaryAssemblyInfo get_SystemAssemblyInfo() { }

	// RVA: 0x8A4FFE8 Offset: 0x8A4FFE8 VA: 0x8A4FFE8
	internal SizedArray get_ObjectMapIdTable() { }

	// RVA: 0x8A5016C Offset: 0x8A5016C VA: 0x8A5016C
	internal SizedArray get_AssemIdToAssemblyTable() { }

	// RVA: 0x8A502F4 Offset: 0x8A502F4 VA: 0x8A502F4
	internal ParseRecord get_prs() { }

	// RVA: 0x8A50384 Offset: 0x8A50384 VA: 0x8A50384
	internal void Run() { }

	// RVA: 0x8A50DD8 Offset: 0x8A50DD8 VA: 0x8A50DD8
	internal void ReadBegin() { }

	// RVA: 0x8A5405C Offset: 0x8A5405C VA: 0x8A5405C
	internal void ReadEnd() { }

	// RVA: 0x8A54964 Offset: 0x8A54964 VA: 0x8A54964
	internal bool ReadBoolean() { }

	// RVA: 0x8A5499C Offset: 0x8A5499C VA: 0x8A5499C
	internal byte ReadByte() { }

	// RVA: 0x8A549D4 Offset: 0x8A549D4 VA: 0x8A549D4
	internal byte[] ReadBytes(int length) { }

	// RVA: 0x8A54A18 Offset: 0x8A54A18 VA: 0x8A54A18
	internal void ReadBytes(byte[] byteA, int offset, int size) { }

	// RVA: 0x8A54AB4 Offset: 0x8A54AB4 VA: 0x8A54AB4
	internal char ReadChar() { }

	// RVA: 0x8A54AF0 Offset: 0x8A54AF0 VA: 0x8A54AF0
	internal char[] ReadChars(int length) { }

	// RVA: 0x8A54B34 Offset: 0x8A54B34 VA: 0x8A54B34
	internal Decimal ReadDecimal() { }

	// RVA: 0x8A54C14 Offset: 0x8A54C14 VA: 0x8A54C14
	internal float ReadSingle() { }

	// RVA: 0x8A54C50 Offset: 0x8A54C50 VA: 0x8A54C50
	internal double ReadDouble() { }

	// RVA: 0x8A54C8C Offset: 0x8A54C8C VA: 0x8A54C8C
	internal short ReadInt16() { }

	// RVA: 0x8A54CC8 Offset: 0x8A54CC8 VA: 0x8A54CC8
	internal int ReadInt32() { }

	// RVA: 0x8A54D04 Offset: 0x8A54D04 VA: 0x8A54D04
	internal long ReadInt64() { }

	// RVA: 0x8A54D40 Offset: 0x8A54D40 VA: 0x8A54D40
	internal sbyte ReadSByte() { }

	// RVA: 0x8A54D80 Offset: 0x8A54D80 VA: 0x8A54D80
	internal string ReadString() { }

	// RVA: 0x8A54DBC Offset: 0x8A54DBC VA: 0x8A54DBC
	internal TimeSpan ReadTimeSpan() { }

	// RVA: 0x8A54DF8 Offset: 0x8A54DF8 VA: 0x8A54DF8
	internal DateTime ReadDateTime() { }

	// RVA: 0x8A54E94 Offset: 0x8A54E94 VA: 0x8A54E94
	internal ushort ReadUInt16() { }

	// RVA: 0x8A54ED0 Offset: 0x8A54ED0 VA: 0x8A54ED0
	internal uint ReadUInt32() { }

	// RVA: 0x8A54F0C Offset: 0x8A54F0C VA: 0x8A54F0C
	internal ulong ReadUInt64() { }

	// RVA: 0x8A50DDC Offset: 0x8A50DDC VA: 0x8A50DDC
	internal void ReadSerializationHeaderRecord() { }

	// RVA: 0x8A50ECC Offset: 0x8A50ECC VA: 0x8A50ECC
	internal void ReadAssembly(BinaryHeaderEnum binaryHeaderEnum) { }

	// RVA: 0x8A5117C Offset: 0x8A5117C VA: 0x8A5117C
	private void ReadObject() { }

	// RVA: 0x8A5162C Offset: 0x8A5162C VA: 0x8A5162C
	internal void ReadCrossAppDomainMap() { }

	// RVA: 0x8A51804 Offset: 0x8A51804 VA: 0x8A51804
	internal void ReadObjectWithMap(BinaryHeaderEnum binaryHeaderEnum) { }

	// RVA: 0x8A55214 Offset: 0x8A55214 VA: 0x8A55214
	private void ReadObjectWithMap(BinaryObjectWithMap record) { }

	// RVA: 0x8A518C0 Offset: 0x8A518C0 VA: 0x8A518C0
	internal void ReadObjectWithMapTyped(BinaryHeaderEnum binaryHeaderEnum) { }

	// RVA: 0x8A5571C Offset: 0x8A5571C VA: 0x8A5571C
	private void ReadObjectWithMapTyped(BinaryObjectWithMapTyped record) { }

	// RVA: 0x8A5196C Offset: 0x8A5196C VA: 0x8A5196C
	private void ReadObjectString(BinaryHeaderEnum binaryHeaderEnum) { }

	// RVA: 0x8A52C44 Offset: 0x8A52C44 VA: 0x8A52C44
	private void ReadMemberPrimitiveTyped() { }

	// RVA: 0x8A52580 Offset: 0x8A52580 VA: 0x8A52580
	private void ReadArray(BinaryHeaderEnum binaryHeaderEnum) { }

	// RVA: 0x8A55C48 Offset: 0x8A55C48 VA: 0x8A55C48
	private void ReadArrayAsBytes(ParseRecord pr) { }

	// RVA: 0x8A54060 Offset: 0x8A54060 VA: 0x8A54060
	private void ReadMemberPrimitiveUnTyped() { }

	// RVA: 0x8A5349C Offset: 0x8A5349C VA: 0x8A5349C
	private void ReadMemberReference() { }

	// RVA: 0x8A5399C Offset: 0x8A5399C VA: 0x8A5399C
	private void ReadObjectNull(BinaryHeaderEnum binaryHeaderEnum) { }

	// RVA: 0x8A53EA4 Offset: 0x8A53EA4 VA: 0x8A53EA4
	private void ReadMessageEnd() { }

	// RVA: 0x8A55F74 Offset: 0x8A55F74 VA: 0x8A55F74
	internal object ReadValue(InternalPrimitiveTypeE code) { }

	// RVA: 0x8A550E8 Offset: 0x8A550E8 VA: 0x8A550E8
	private ObjectProgress GetOp() { }

	// RVA: 0x8A54858 Offset: 0x8A54858 VA: 0x8A54858
	private void PutOp(ObjectProgress op) { }

	// RVA: 0x8A564A8 Offset: 0x8A564A8 VA: 0x8A564A8
	private static void .cctor() { }
}
