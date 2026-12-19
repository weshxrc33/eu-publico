// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSRenamePetReq // TypeDefIndex: 7681
{

	// Fields
	[ProtoMember(1)]
	public uint pet_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string name; // 0x18
	[ProtoMember(3)]
	public ulong group_id; // 0x20
	[ProtoMember(4)]
	public ulong room_id; // 0x28

	// Methods

	// RVA: 0x3A98CE0 Offset: 0x3A98CE0 VA: 0x3A98CE0
	public void .ctor() { }
}
