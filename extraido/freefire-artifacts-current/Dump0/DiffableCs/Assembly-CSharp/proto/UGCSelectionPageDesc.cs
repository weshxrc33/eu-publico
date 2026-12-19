// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class UGCSelectionPageDesc // TypeDefIndex: 10707
{

	// Fields
	[ProtoMember(1)]
	public uint slot_id; // 0x10
	[ProtoMember(2)]
	public uint slot_mode; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string map_code; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string cdn_cover; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string map_name; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string tag_name; // 0x30
	[ProtoMember(7)]
	public bool loc_id_enable; // 0x38
	[ProtoMember(8)]
	public long start_time; // 0x40
	[ProtoMember(9)]
	public long end_time; // 0x48
	[ProtoMember(10)]
	public uint map_pool_type; // 0x50

	// Methods

	// RVA: 0x3FBE33C Offset: 0x3FBE33C VA: 0x3FBE33C
	public void .ctor() { }
}
