// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Chaos24BEventDesc // TypeDefIndex: 10881
{

	// Fields
	[ProtoMember(1)]
	public uint play_event_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string affix_title; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string br_affix; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string cs_affix; // 0x28
	[ProtoMember(5)]
	public uint affix_cdnid; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string affix_publicize; // 0x38

	// Methods

	// RVA: 0x40A9578 Offset: 0x40A9578 VA: 0x40A9578
	public void .ctor() { }
}
