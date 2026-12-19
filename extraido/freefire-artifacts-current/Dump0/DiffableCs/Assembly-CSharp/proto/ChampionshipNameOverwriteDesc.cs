// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ChampionshipNameOverwriteDesc : IMessage // TypeDefIndex: 10481
{

	// Fields
	[ProtoMember(1)]
	public uint championship_type; // 0x10
	[ProtoMember(2)]
	public uint championship_id; // 0x14
	[ProtoMember(3)]
	public uint name_type; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string language; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string content; // 0x28

	// Methods

	// RVA: 0x3EC8058 Offset: 0x3EC8058 VA: 0x3EC8058
	public void .ctor() { }

	// RVA: 0x3EC80CC Offset: 0x3EC80CC VA: 0x3EC80CC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
