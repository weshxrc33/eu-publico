// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SeasonYearDesc : IMessage // TypeDefIndex: 10377
{

	// Fields
	[ProtoMember(1)]
	public uint season_year_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string season_year_start; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string season_year_end; // 0x20
	[ProtoMember(4, IsPacked = true)]
	public uint[] br_index; // 0x28
	[ProtoMember(5, IsPacked = true)]
	public uint[] cs_index; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string season_year_cdn; // 0x38
	[ProtoMember(7)]
	[DefaultValue("")]
	public string season_year_name; // 0x40
	[ProtoMember(8)]
	public uint group_id; // 0x48
	[ProtoMember(9)]
	public uint sharing_activity_id; // 0x4C
	[ProtoMember(14)]
	public uint SeasonRuleWebType; // 0x50
	[DefaultValue("")]
	[ProtoMember(15)]
	public string RankMainPageBG; // 0x58
	[ProtoMember(16)]
	[DefaultValue("")]
	public string RankMainPageChestReward; // 0x60
	[ProtoMember(17)]
	[DefaultValue("")]
	public string RankChestRewardBG; // 0x68
	[ProtoMember(18)]
	[DefaultValue("")]
	public string RankChestRewardCharacter; // 0x70
	[ProtoMember(19)]
	[DefaultValue("")]
	public string RankResultPageBG; // 0x78
	[DefaultValue("")]
	[ProtoMember(20)]
	public string RankChestCDN; // 0x80
	[DefaultValue("")]
	[ProtoMember(21)]
	public string RankRewardPageBG; // 0x88
	[ProtoMember(22, IsPacked = true)]
	public uint[] BRRank; // 0x90
	[ProtoMember(23, IsPacked = true)]
	public uint[] SeasonYearBRScore; // 0x98
	[ProtoMember(24, IsPacked = true)]
	public uint[] CSRank; // 0xA0
	[ProtoMember(25, IsPacked = true)]
	public uint[] SeasonYearCSScore; // 0xA8
	[ProtoMember(26)]
	[DefaultValue("")]
	public string RankMainPageBGForGold; // 0xB0
	[DefaultValue("")]
	[ProtoMember(27)]
	public string RankMainPageBGForSilver; // 0xB8
	[DefaultValue("")]
	[ProtoMember(28)]
	public string RankResultPageBGForGold; // 0xC0
	[DefaultValue("")]
	[ProtoMember(29)]
	public string RankResultPageBGForSilver; // 0xC8
	[DefaultValue("")]
	[ProtoMember(30)]
	public string RankInheritanceBG; // 0xD0

	// Methods

	// RVA: 0x3EBE07C Offset: 0x3EBE07C VA: 0x3EBE07C
	public void .ctor() { }

	// RVA: 0x3EBE1D0 Offset: 0x3EBE1D0 VA: 0x3EBE1D0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
