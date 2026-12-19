// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization.Formatters.Binary
internal sealed class BinaryObjectWithMap // TypeDefIndex: 40794
{

	// Fields
	internal BinaryHeaderEnum binaryHeaderEnum; // 0x10
	internal int objectId; // 0x14
	internal string name; // 0x18
	internal int numMembers; // 0x20
	internal string[] memberNames; // 0x28
	internal int assemId; // 0x30

	// Methods

	// RVA: 0x8A3E814 Offset: 0x8A3E814 VA: 0x8A3E814
	internal void .ctor() { }

	// RVA: 0x8A3E81C Offset: 0x8A3E81C VA: 0x8A3E81C
	internal void .ctor(BinaryHeaderEnum binaryHeaderEnum) { }

	// RVA: 0x8A3E848 Offset: 0x8A3E848 VA: 0x8A3E848
	internal void Set(int objectId, string name, int numMembers, string[] memberNames, int assemId) { }

	// RVA: 0x8A3E8B0 Offset: 0x8A3E8B0 VA: 0x8A3E8B0 Slot: 4
	public void Write(__BinaryWriter sout) { }

	// RVA: 0x8A3EA40 Offset: 0x8A3EA40 VA: 0x8A3EA40 Slot: 5
	public void Read(__BinaryParser input) { }

	// RVA: 0x8A3EB74 Offset: 0x8A3EB74 VA: 0x8A3EB74
	public void Dump() { }
}
