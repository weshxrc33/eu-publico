// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BoybandBCardDesc // TypeDefIndex: 10755
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint card_chip_id; // 0x14
	[ProtoMember(3)]
	public uint card_num; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string card_name; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string card_res; // 0x28
	[ProtoMember(6)]
	public List<AwardDesc> rewards; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string card_color; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string card_des; // 0x40

	// Methods

	// RVA: 0x3FC0CA8 Offset: 0x3FC0CA8 VA: 0x3FC0CA8
	public void .ctor() { }
}
