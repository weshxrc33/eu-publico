// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopPushDetailDesc // TypeDefIndex: 10724
{

	// Fields
	[ProtoMember(1)]
	public uint push_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string language; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string title; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string content; // 0x28
	[ProtoMember(5)]
	public uint go_pos; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string sub_go_pos; // 0x38

	// Methods

	// RVA: 0x3FBE82C Offset: 0x3FBE82C VA: 0x3FBE82C
	public void .ctor() { }
}
