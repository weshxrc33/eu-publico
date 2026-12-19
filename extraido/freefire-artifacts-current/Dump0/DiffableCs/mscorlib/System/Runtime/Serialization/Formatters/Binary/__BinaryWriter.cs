// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
internal sealed class __BinaryWriter // TypeDefIndex: 40805
{

	// Fields
	internal Stream sout; // 0x10
	internal FormatterTypeStyle formatterTypeStyle; // 0x18
	internal Hashtable objectMapTable; // 0x20
	internal ObjectWriter objectWriter; // 0x28
	internal BinaryWriter dataWriter; // 0x30
	internal int m_nestedObjectCount; // 0x38
	private int nullCount; // 0x3C
	internal BinaryMethodCall binaryMethodCall; // 0x40
	internal BinaryMethodReturn binaryMethodReturn; // 0x48
	internal BinaryObject binaryObject; // 0x50
	internal BinaryObjectWithMap binaryObjectWithMap; // 0x58
	internal BinaryObjectWithMapTyped binaryObjectWithMapTyped; // 0x60
	internal BinaryObjectString binaryObjectString; // 0x68
	internal BinaryArray binaryArray; // 0x70
	private byte[] byteBuffer; // 0x78
	private int chunkSize; // 0x80
	internal MemberPrimitiveUnTyped memberPrimitiveUnTyped; // 0x88
	internal MemberPrimitiveTyped memberPrimitiveTyped; // 0x90
	internal ObjectNull objectNull; // 0x98
	internal MemberReference memberReference; // 0xA0
	internal BinaryAssembly binaryAssembly; // 0xA8

	// Methods

	// RVA: 0x8A439F4 Offset: 0x8A439F4 VA: 0x8A439F4
	internal void .ctor(Stream sout, ObjectWriter objectWriter, FormatterTypeStyle formatterTypeStyle) { }

	// RVA: 0x8A43E34 Offset: 0x8A43E34 VA: 0x8A43E34
	internal void WriteBegin() { }

	// RVA: 0x8A43E38 Offset: 0x8A43E38 VA: 0x8A43E38
	internal void WriteEnd() { }

	// RVA: 0x8A43E70 Offset: 0x8A43E70 VA: 0x8A43E70
	internal void WriteBoolean(bool value) { }

	// RVA: 0x8A3C394 Offset: 0x8A3C394 VA: 0x8A3C394
	internal void WriteByte(byte value) { }

	// RVA: 0x8A43EB0 Offset: 0x8A43EB0 VA: 0x8A43EB0
	private void WriteBytes(byte[] value) { }

	// RVA: 0x8A43EF0 Offset: 0x8A43EF0 VA: 0x8A43EF0
	private void WriteBytes(byte[] byteA, int offset, int size) { }

	// RVA: 0x8A43F4C Offset: 0x8A43F4C VA: 0x8A43F4C
	internal void WriteChar(char value) { }

	// RVA: 0x8A43F90 Offset: 0x8A43F90 VA: 0x8A43F90
	internal void WriteChars(char[] value) { }

	// RVA: 0x8A43FD4 Offset: 0x8A43FD4 VA: 0x8A43FD4
	internal void WriteDecimal(Decimal value) { }

	// RVA: 0x8A4411C Offset: 0x8A4411C VA: 0x8A4411C
	internal void WriteSingle(float value) { }

	// RVA: 0x8A44168 Offset: 0x8A44168 VA: 0x8A44168
	internal void WriteDouble(double value) { }

	// RVA: 0x8A441B4 Offset: 0x8A441B4 VA: 0x8A441B4
	internal void WriteInt16(short value) { }

	// RVA: 0x8A3C418 Offset: 0x8A3C418 VA: 0x8A3C418
	internal void WriteInt32(int value) { }

	// RVA: 0x8A441F8 Offset: 0x8A441F8 VA: 0x8A441F8
	internal void WriteInt64(long value) { }

	// RVA: 0x8A4423C Offset: 0x8A4423C VA: 0x8A4423C
	internal void WriteSByte(sbyte value) { }

	// RVA: 0x8A3C3D4 Offset: 0x8A3C3D4 VA: 0x8A3C3D4
	internal void WriteString(string value) { }

	// RVA: 0x8A4427C Offset: 0x8A4427C VA: 0x8A4427C
	internal void WriteTimeSpan(TimeSpan value) { }

	// RVA: 0x8A44318 Offset: 0x8A44318 VA: 0x8A44318
	internal void WriteDateTime(DateTime value) { }

	// RVA: 0x8A443B4 Offset: 0x8A443B4 VA: 0x8A443B4
	internal void WriteUInt16(ushort value) { }

	// RVA: 0x8A443F8 Offset: 0x8A443F8 VA: 0x8A443F8
	internal void WriteUInt32(uint value) { }

	// RVA: 0x8A4443C Offset: 0x8A4443C VA: 0x8A4443C
	internal void WriteUInt64(ulong value) { }

	// RVA: 0x8A44480 Offset: 0x8A44480 VA: 0x8A44480
	internal void WriteObjectEnd(NameInfo memberNameInfo, NameInfo typeNameInfo) { }

	// RVA: 0x8A44484 Offset: 0x8A44484 VA: 0x8A44484
	internal void WriteSerializationHeaderEnd() { }

	// RVA: 0x8A44510 Offset: 0x8A44510 VA: 0x8A44510
	internal void WriteSerializationHeader(int topId, int headerId, int minorVersion, int majorVersion) { }

	// RVA: 0x8A445AC Offset: 0x8A445AC VA: 0x8A445AC
	internal void WriteMethodCall() { }

	// RVA: 0x8A44640 Offset: 0x8A44640 VA: 0x8A44640
	internal void WriteMethodReturn() { }

	// RVA: 0x8A446D4 Offset: 0x8A446D4 VA: 0x8A446D4
	internal void WriteObject(NameInfo nameInfo, NameInfo typeNameInfo, int numMembers, string[] memberNames, Type[] memberTypes, WriteObjectInfo[] memberObjectInfos) { }

	// RVA: 0x8A450D8 Offset: 0x8A450D8 VA: 0x8A450D8
	internal void WriteObjectString(int objectId, string value) { }

	// RVA: 0x8A45194 Offset: 0x8A45194 VA: 0x8A45194
	internal void WriteSingleArray(NameInfo memberNameInfo, NameInfo arrayNameInfo, WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, int length, int lowerBound, Array array) { }

	// RVA: 0x8A45538 Offset: 0x8A45538 VA: 0x8A45538
	private void WriteArrayAsBytes(Array array, int typeLength) { }

	// RVA: 0x8A456C8 Offset: 0x8A456C8 VA: 0x8A456C8
	internal void WriteJaggedArray(NameInfo memberNameInfo, NameInfo arrayNameInfo, WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, int length, int lowerBound) { }

	// RVA: 0x8A4589C Offset: 0x8A4589C VA: 0x8A4589C
	internal void WriteRectangleArray(NameInfo memberNameInfo, NameInfo arrayNameInfo, WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, int rank, int[] lengthA, int[] lowerBoundA) { }

	// RVA: 0x8A45A54 Offset: 0x8A45A54 VA: 0x8A45A54
	internal void WriteObjectByteArray(NameInfo memberNameInfo, NameInfo arrayNameInfo, WriteObjectInfo objectInfo, NameInfo arrayElemTypeNameInfo, int length, int lowerBound, byte[] byteA) { }

	// RVA: 0x8A45AC0 Offset: 0x8A45AC0 VA: 0x8A45AC0
	internal void WriteMember(NameInfo memberNameInfo, NameInfo typeNameInfo, object value) { }

	// RVA: 0x8A45C18 Offset: 0x8A45C18 VA: 0x8A45C18
	internal void WriteNullMember(NameInfo memberNameInfo, NameInfo typeNameInfo) { }

	// RVA: 0x8A45CE8 Offset: 0x8A45CE8 VA: 0x8A45CE8
	internal void WriteMemberObjectRef(NameInfo memberNameInfo, int idRef) { }

	// RVA: 0x8A45DDC Offset: 0x8A45DDC VA: 0x8A45DDC
	internal void WriteMemberNested(NameInfo memberNameInfo) { }

	// RVA: 0x8A45E04 Offset: 0x8A45E04 VA: 0x8A45E04
	internal void WriteMemberString(NameInfo memberNameInfo, NameInfo typeNameInfo, string value) { }

	// RVA: 0x8A45E50 Offset: 0x8A45E50 VA: 0x8A45E50
	internal void WriteItem(NameInfo itemNameInfo, NameInfo typeNameInfo, object value) { }

	// RVA: 0x8A45E94 Offset: 0x8A45E94 VA: 0x8A45E94
	internal void WriteNullItem(NameInfo itemNameInfo, NameInfo typeNameInfo) { }

	// RVA: 0x8A45EA4 Offset: 0x8A45EA4 VA: 0x8A45EA4
	internal void WriteDelayedNullItem() { }

	// RVA: 0x8A45EB4 Offset: 0x8A45EB4 VA: 0x8A45EB4
	internal void WriteItemEnd() { }

	// RVA: 0x8A44E10 Offset: 0x8A44E10 VA: 0x8A44E10
	private void InternalWriteItemNull() { }

	// RVA: 0x8A45EB8 Offset: 0x8A45EB8 VA: 0x8A45EB8
	internal void WriteItemObjectRef(NameInfo nameInfo, int idRef) { }

	// RVA: 0x8A45EF4 Offset: 0x8A45EF4 VA: 0x8A45EF4
	internal void WriteAssembly(Type type, string assemblyString, int assemId, bool isNew) { }

	// RVA: 0x8A3D1B8 Offset: 0x8A3D1B8 VA: 0x8A3D1B8
	internal void WriteValue(InternalPrimitiveTypeE code, object value) { }
}
