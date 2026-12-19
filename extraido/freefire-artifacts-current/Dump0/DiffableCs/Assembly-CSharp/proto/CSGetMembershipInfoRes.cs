// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetMembershipInfoRes // TypeDefIndex: 8986
{

	// Fields
	[ProtoMember(1)]
	public long membership_end_time; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] pet_ids; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] profile_ids; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] weapon_skin_ids; // 0x28
	[ProtoMember(5)]
	public bool claimed_first_award; // 0x30

	// Methods

	// RVA: 0x3CA6EE8 Offset: 0x3CA6EE8 VA: 0x3CA6EE8
	public void .ctor() { }
}
