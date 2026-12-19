// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ContentPublishChecklistDesc // TypeDefIndex: 10710
{

	// Fields
	[ProtoMember(1)]
	public uint content_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string content; // 0x18
	[ProtoMember(3)]
	public uint score_weight_max; // 0x20
	[ProtoMember(4)]
	public bool is_open; // 0x24

	// Methods

	// RVA: 0x3FBE45C Offset: 0x3FBE45C VA: 0x3FBE45C
	public void .ctor() { }
}
