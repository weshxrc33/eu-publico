// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SeventhBDataDesc // TypeDefIndex: 10900
{

	// Fields
	[ProtoMember(1)]
	public uint chapter_id; // 0x10
	[ProtoMember(2)]
	public uint choose_id; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string query_data; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string loc_key; // 0x20
	[DefaultValue("")]
	[ProtoMember(5)]
	public string backup_query_data; // 0x28
	[DefaultValue("")]
	[ProtoMember(6)]
	public string backup_loc_key; // 0x30
	[ProtoMember(7)]
	public bool is_data_null; // 0x38
	[DefaultValue("")]
	[ProtoMember(8)]
	public string final_loc_key; // 0x40
	[DefaultValue("")]
	[ProtoMember(9)]
	public string main_data; // 0x48

	// Methods

	// RVA: 0x40AA8A8 Offset: 0x40AA8A8 VA: 0x40AA8A8
	public void .ctor() { }
}
