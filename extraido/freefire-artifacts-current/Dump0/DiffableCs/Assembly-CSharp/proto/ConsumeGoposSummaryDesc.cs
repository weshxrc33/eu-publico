// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ConsumeGoposSummaryDesc // TypeDefIndex: 10916
{

	// Fields
	[ProtoMember(1)]
	public uint channel; // 0x10
	[ProtoMember(2)]
	public uint priority; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string name; // 0x18
	[ProtoMember(4)]
	public uint gopos_format; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string subgopos_format; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string channel_key; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string channel_icon; // 0x38

	// Methods

	// RVA: 0x40ABA10 Offset: 0x40ABA10 VA: 0x40ABA10
	public void .ctor() { }
}
