// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSFFWS03GetManagerInfoRes // TypeDefIndex: 8765
{

	// Fields
	[ProtoMember(1)]
	public List<FFWS03TeamCardsInfo> team_cards_info; // 0x10
	[ProtoMember(2)]
	public bool check_in_today; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string name; // 0x20
	[ProtoMember(4)]
	public uint match_score; // 0x28
	[ProtoMember(5)]
	public uint team_kills_count; // 0x2C
	[ProtoMember(6)]
	public uint booyah_count; // 0x30
	[ProtoMember(7)]
	public uint trained_count_per_day; // 0x34
	[ProtoMember(8)]
	public uint match_count_per_day; // 0x38
	[ProtoMember(9)]
	public List<FFWS03ClaimedMilestoneInfo> claimed_milestone_info; // 0x40
	[ProtoMember(10)]
	public uint curr_match_count; // 0x48

	// Methods

	// RVA: 0x3CA1610 Offset: 0x3CA1610 VA: 0x3CA1610
	public void .ctor() { }
}
