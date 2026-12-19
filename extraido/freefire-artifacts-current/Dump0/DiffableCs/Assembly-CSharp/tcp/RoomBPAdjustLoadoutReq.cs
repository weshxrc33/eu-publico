// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomBPAdjustLoadoutReq // TypeDefIndex: 2197
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] skill_ids; // 0x18
	[ProtoMember(3)]
	public uint pet_skill_id; // 0x20
	[ProtoMember(4)]
	public uint loadout_id; // 0x24
	[ProtoMember(5)]
	public uint pet_id; // 0x28

	// Methods

	// RVA: 0x220DBF8 Offset: 0x220DBF8 VA: 0x220DBF8
	public void .ctor() { }
}
