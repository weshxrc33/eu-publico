// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CupRuleDesc : IMessage // TypeDefIndex: 10653
{

	// Fields
	[ProtoMember(1)]
	public uint limited_level; // 0x10
	[ProtoMember(2)]
	public uint limited_rank; // 0x14
	[ProtoMember(3)]
	public uint upper_limited_level; // 0x18
	[ProtoMember(4)]
	public uint upper_limited_rank; // 0x1C
	[ProtoMember(5)]
	public uint player_count_limit; // 0x20
	[ProtoMember(6)]
	public uint cup_type; // 0x24

	// Methods

	// RVA: 0x3FBC94C Offset: 0x3FBC94C VA: 0x3FBC94C
	public void .ctor() { }

	// RVA: 0x3FBC954 Offset: 0x3FBC954 VA: 0x3FBC954 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
