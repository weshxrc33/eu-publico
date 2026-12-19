// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChampionshipScoreRewardDesc : IMessage // TypeDefIndex: 10480
{

	// Fields
	[ProtoMember(1)]
	public uint championship_type; // 0x10
	[ProtoMember(2)]
	public uint championship_id; // 0x14
	[ProtoMember(3)]
	public uint lower_bound; // 0x18
	[ProtoMember(4)]
	public uint upper_bound; // 0x1C
	[ProtoMember(5)]
	public List<AwardDesc> end_award; // 0x20

	// Methods

	// RVA: 0x3EC7D68 Offset: 0x3EC7D68 VA: 0x3EC7D68
	public void .ctor() { }

	// RVA: 0x3EC7DF4 Offset: 0x3EC7DF4 VA: 0x3EC7DF4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
