// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MonopolyEventDesc // TypeDefIndex: 10604
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint phase; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string event_title; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string event_desc; // 0x20
	[ProtoMember(5)]
	public MonopolyEventOption event_option1; // 0x28
	[ProtoMember(6)]
	public MonopolyEventOption event_option2; // 0x30
	[ProtoMember(7)]
	public bool is_mission; // 0x38
	[ProtoMember(8)]
	public uint weight; // 0x3C

	// Methods

	// RVA: 0x3FBA554 Offset: 0x3FBA554 VA: 0x3FBA554
	public void .ctor() { }
}
