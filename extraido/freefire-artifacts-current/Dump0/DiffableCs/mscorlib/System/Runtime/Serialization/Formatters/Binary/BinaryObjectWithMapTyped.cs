// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
internal sealed class BinaryObjectWithMapTyped // TypeDefIndex: 40795
{

	// Fields
	internal BinaryHeaderEnum binaryHeaderEnum; // 0x10
	internal int objectId; // 0x14
	internal string name; // 0x18
	internal int numMembers; // 0x20
	internal string[] memberNames; // 0x28
	internal BinaryTypeEnum[] binaryTypeEnumA; // 0x30
	internal object[] typeInformationA; // 0x38
	internal int[] memberAssemIds; // 0x40
	internal int assemId; // 0x48

	// Methods

	// RVA: 0x8A3EB78 Offset: 0x8A3EB78 VA: 0x8A3EB78
	internal void .ctor() { }

	// RVA: 0x8A3EB80 Offset: 0x8A3EB80 VA: 0x8A3EB80
	internal void .ctor(BinaryHeaderEnum binaryHeaderEnum) { }

	// RVA: 0x8A3EBAC Offset: 0x8A3EBAC VA: 0x8A3EBAC
	internal void Set(int objectId, string name, int numMembers, string[] memberNames, BinaryTypeEnum[] binaryTypeEnumA, object[] typeInformationA, int[] memberAssemIds, int assemId) { }

	// RVA: 0x8A3EC68 Offset: 0x8A3EC68 VA: 0x8A3EC68 Slot: 4
	public void Write(__BinaryWriter sout) { }

	// RVA: 0x8A3EECC Offset: 0x8A3EECC VA: 0x8A3EECC Slot: 5
	public void Read(__BinaryParser input) { }
}
