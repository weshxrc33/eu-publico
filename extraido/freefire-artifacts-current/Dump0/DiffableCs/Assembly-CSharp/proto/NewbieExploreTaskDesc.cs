// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NewbieExploreTaskDesc // TypeDefIndex: 10304
{

	// Fields
	[ProtoMember(1)]
	public uint task_id; // 0x10
	[ProtoMember(2)]
	public uint section_id; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string task_text; // 0x18
	[ProtoMember(4)]
	public EActivity.PreConditionType pre_cdt_type1; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public uint[] pre_cdt_value1; // 0x28
	[ProtoMember(6)]
	public EActivity.PreConditionType pre_cdt_type2; // 0x30
	[ProtoMember(7, IsPacked = true)]
	public uint[] pre_cdt_value2; // 0x38
	[ProtoMember(8)]
	public EActivity.ConditionType cdt_type; // 0x40
	[ProtoMember(9)]
	public uint cdt_value; // 0x44
	[DefaultValue("")]
	[ProtoMember(10)]
	public string url; // 0x48
	[ProtoMember(11)]
	[DefaultValue("")]
	public string url_text; // 0x50
	[DefaultValue("")]
	[ProtoMember(12)]
	public string icon_res; // 0x58

	// Methods

	// RVA: 0x3DC172C Offset: 0x3DC172C VA: 0x3DC172C
	public void .ctor() { }
}
