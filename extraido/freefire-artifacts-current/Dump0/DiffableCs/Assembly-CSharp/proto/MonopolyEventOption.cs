// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class MonopolyEventOption // TypeDefIndex: 10605
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string event_option; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string event_result; // 0x18
	[ProtoMember(3)]
	public EMiniGame.MonopolyEventResultType event_result_type; // 0x20
	[ProtoMember(4)]
	public uint event_result_value; // 0x24

	// Methods

	// RVA: 0x3FBA5C8 Offset: 0x3FBA5C8 VA: 0x3FBA5C8
	public void .ctor() { }
}
