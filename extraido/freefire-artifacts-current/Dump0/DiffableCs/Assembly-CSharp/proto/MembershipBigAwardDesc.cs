// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MembershipBigAwardDesc // TypeDefIndex: 10731
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] award_id_list; // 0x18
	[ProtoMember(3)]
	public long start_time_stamp; // 0x20
	[ProtoMember(4)]
	public long end_time_stamp; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string cdn; // 0x30

	// Methods

	// RVA: 0x3FBEF50 Offset: 0x3FBEF50 VA: 0x3FBEF50
	public void .ctor() { }
}
