// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopWordFilter // TypeDefIndex: 7077
{

	// Fields
	[ProtoMember(1)]
	public EWorkshop.WordFilterType word_filter_type; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string filter_content; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string str_id; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string block_id; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string language; // 0x30

	// Methods

	// RVA: 0x3A8B67C Offset: 0x3A8B67C VA: 0x3A8B67C
	public void .ctor() { }
}
