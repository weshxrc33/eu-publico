// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSFFWS03StartMatchRes // TypeDefIndex: 8778
{

	// Fields
	[ProtoMember(1)]
	public uint match_id; // 0x10
	[ProtoMember(2)]
	public uint rank; // 0x14
	[ProtoMember(3)]
	public uint score; // 0x18
	[ProtoMember(4)]
	public uint kills; // 0x1C
	[ProtoMember(5)]
	public uint match_score; // 0x20
	[ProtoMember(6)]
	public uint team_kills_count; // 0x24
	[ProtoMember(7)]
	public uint booyah_count; // 0x28
	[ProtoMember(8)]
	public uint match_count_per_day; // 0x2C
	[ProtoMember(9)]
	public List<FFWS03TeamCardsInfo> team_cards_info; // 0x30
	[ProtoMember(10)]
	public ExchangeChangeData rewards; // 0x38
	[ProtoMember(11)]
	public uint curr_match_count; // 0x40

	// Methods

	// RVA: 0x3CA1990 Offset: 0x3CA1990 VA: 0x3CA1990
	public void .ctor() { }
}
