// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GlooWorldModuleDesc // TypeDefIndex: 10908
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint item_id; // 0x14
	[ProtoMember(3)]
	public bool is_free_gift; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string item_icon; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string cdnid; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string title; // 0x30
	[DefaultValue("")]
	[ProtoMember(7)]
	public string brief_desc; // 0x38
	[ProtoMember(8)]
	[DefaultValue("")]
	public string detail_desc; // 0x40
	[ProtoMember(9)]
	[DefaultValue("")]
	public string effect; // 0x48
	[DefaultValue("")]
	[ProtoMember(10)]
	public string Param; // 0x50
	[ProtoMember(11)]
	public uint gopos; // 0x58
	[ProtoMember(12)]
	[DefaultValue("")]
	public string sub_gopos; // 0x60

	// Methods

	// RVA: 0x40AB55C Offset: 0x40AB55C VA: 0x40AB55C
	public void .ctor() { }
}
