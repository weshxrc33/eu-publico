// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetClanMainPageInfoRes // TypeDefIndex: 8003
{

	// Fields
	[ProtoMember(1)]
	public ClanInfo clan_info; // 0x10
	[ProtoMember(2)]
	public List<ClanMemberWithAccountInfo> member_list; // 0x18
	[ProtoMember(3)]
	public List<ClanActivenessRecord> activeness_records; // 0x20
	[ProtoMember(4)]
	public long activeness_refresh_time; // 0x28
	[ProtoMember(5, IsPacked = true)]
	public uint[] claimed_act_award_level; // 0x30

	// Methods

	// RVA: 0x3BA32D0 Offset: 0x3BA32D0 VA: 0x3BA32D0
	public void .ctor() { }
}
