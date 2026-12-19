// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSquadTreasureDescsRes : IMessage // TypeDefIndex: 9747
{

	// Fields
	[ProtoMember(1)]
	public SquadTreasureSettingDesc squad_treasure_setting_desc; // 0x10
	[ProtoMember(2)]
	public List<SquadTreasureAwardDesc> squad_treasure_award_desc; // 0x18

	// Methods

	// RVA: 0x3DB22EC Offset: 0x3DB22EC VA: 0x3DB22EC
	public void .ctor() { }

	// RVA: 0x3DB2378 Offset: 0x3DB2378 VA: 0x3DB2378 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
