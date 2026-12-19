// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BooyahgoEventDesc // TypeDefIndex: 10609
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string event_title; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string event_desc; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string event_result; // 0x28
	[ProtoMember(5)]
	public uint weight; // 0x30

	// Methods

	// RVA: 0x3FBA7A8 Offset: 0x3FBA7A8 VA: 0x3FBA7A8
	public void .ctor() { }
}
