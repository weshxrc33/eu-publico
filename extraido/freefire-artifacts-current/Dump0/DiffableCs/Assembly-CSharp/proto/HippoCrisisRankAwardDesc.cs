// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class HippoCrisisRankAwardDesc : IMessage // TypeDefIndex: 10938
{

	// Fields
	[ProtoMember(1)]
	public uint season_id; // 0x10
	[ProtoMember(2)]
	public uint rank; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string rank_desc; // 0x18
	[ProtoMember(4)]
	public List<AwardDesc> rank_awards; // 0x20

	// Methods

	// RVA: 0x40AC84C Offset: 0x40AC84C VA: 0x40AC84C
	public void .ctor() { }

	// RVA: 0x40AC904 Offset: 0x40AC904 VA: 0x40AC904 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
