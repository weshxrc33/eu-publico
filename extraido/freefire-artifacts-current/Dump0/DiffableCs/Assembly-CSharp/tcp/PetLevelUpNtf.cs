// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class PetLevelUpNtf // TypeDefIndex: 2049
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint old_level; // 0x14
	[ProtoMember(3)]
	public uint new_level; // 0x18
	[ProtoMember(4)]
	public uint old_exp; // 0x1C
	[ProtoMember(5)]
	public uint new_exp; // 0x20
	[ProtoMember(6)]
	public uint add_exp; // 0x24

	// Methods

	// RVA: 0x220BA44 Offset: 0x220BA44 VA: 0x220BA44
	public void .ctor() { }
}
