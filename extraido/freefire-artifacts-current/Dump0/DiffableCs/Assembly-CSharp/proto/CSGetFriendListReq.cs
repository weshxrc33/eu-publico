// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetFriendListReq // TypeDefIndex: 8114
{

	// Fields
	[ProtoMember(1)]
	public bool need_presence; // 0x10
	[ProtoMember(2)]
	public bool need_stats; // 0x11
	[ProtoMember(3)]
	public bool need_ranking_stats; // 0x12
	[ProtoMember(4)]
	public bool need_casual_stats; // 0x13
	[ProtoMember(5)]
	public bool need_cs_ranking_stats; // 0x14
	[ProtoMember(6)]
	public uint need_periodic_ranking_game_mode; // 0x18
	[ProtoMember(7)]
	public bool need_veteran_info; // 0x1C
	[ProtoMember(8)]
	public bool need_pve_stats; // 0x1D
	[ProtoMember(9)]
	public bool online_notify; // 0x1E
	[ProtoMember(10)]
	public bool need_hippo_ranking_stats; // 0x1F

	// Methods

	// RVA: 0x3BA6CA8 Offset: 0x3BA6CA8 VA: 0x3BA6CA8
	public void .ctor() { }

	// RVA: 0x3BA6CB0 Offset: 0x3BA6CB0 VA: 0x3BA6CB0 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x3BA6DF8 Offset: 0x3BA6DF8 VA: 0x3BA6DF8 Slot: 2
	public override int GetHashCode() { }
}
