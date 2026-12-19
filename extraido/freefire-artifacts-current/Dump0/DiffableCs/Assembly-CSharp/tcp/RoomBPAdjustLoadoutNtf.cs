// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomBPAdjustLoadoutNtf // TypeDefIndex: 2198
{

	// Fields
	[ProtoMember(1)]
	public ulong room_id; // 0x10
	[ProtoMember(2)]
	public ulong account_id; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] skill_ids; // 0x20
	[ProtoMember(4)]
	public uint pet_skill_id; // 0x28
	[ProtoMember(5)]
	public uint loadout_id; // 0x2C
	[ProtoMember(6)]
	public uint pet_id; // 0x30

	// Methods

	// RVA: 0x220DC00 Offset: 0x220DC00 VA: 0x220DC00
	public void .ctor() { }
}
