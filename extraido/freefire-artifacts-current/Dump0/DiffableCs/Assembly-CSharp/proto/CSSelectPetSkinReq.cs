// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSelectPetSkinReq // TypeDefIndex: 7683
{

	// Fields
	[ProtoMember(1)]
	public uint pet_id; // 0x10
	[ProtoMember(2)]
	public uint skin_id; // 0x14
	[ProtoMember(3)]
	public bool is_selected; // 0x18
	[ProtoMember(4)]
	public ulong group_id; // 0x20
	[ProtoMember(5)]
	public ulong room_id; // 0x28

	// Methods

	// RVA: 0x3A98DA8 Offset: 0x3A98DA8 VA: 0x3A98DA8
	public void .ctor() { }
}
