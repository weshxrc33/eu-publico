// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FourSymbolsRoadDesc // TypeDefIndex: 10576
{

	// Fields
	[ProtoMember(1)]
	public uint node_id; // 0x10
	[ProtoMember(2)]
	public ELimitedEvent.FourSymbolsID symbol_id; // 0x14
	[ProtoMember(3)]
	public ELimitedEvent.FourSymbolsRoadNodeType node_type; // 0x18
	[ProtoMember(4)]
	public List<AwardDesc> awards; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string node_title; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string node_text; // 0x30
	[ProtoMember(7)]
	public uint start_time; // 0x38
	[ProtoMember(8)]
	public uint token_num_required; // 0x3C

	// Methods

	// RVA: 0x3FB99D8 Offset: 0x3FB99D8 VA: 0x3FB99D8
	public void .ctor() { }
}
