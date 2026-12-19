// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAccountAllPVEInfoRes // TypeDefIndex: 9244
{

	// Fields
	[ProtoMember(2)]
	public HuntingGroundDetailedInfo hunting_ground_info; // 0x10
	[ProtoMember(3)]
	public List<HuntingGroundLikePVEInfo> hgl_pve_info; // 0x18
	[ProtoMember(4)]
	public PlayerTalentInfo talent; // 0x20
	[ProtoMember(5)]
	public bool has_talent_daily_reward; // 0x28
	[ProtoMember(6, IsPacked = true)]
	public uint[] display_leaderboard_ids; // 0x30

	// Methods

	// RVA: 0x3CB02F8 Offset: 0x3CB02F8 VA: 0x3CB02F8
	public void .ctor() { }
}
