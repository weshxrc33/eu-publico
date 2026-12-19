// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopSheetBasicInfo // TypeDefIndex: 7097
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string sheet_name; // 0x10
	[ProtoMember(2)]
	public long create_time; // 0x18
	[ProtoMember(3)]
	public long delete_time; // 0x20
	[ProtoMember(4)]
	public uint sheet_type; // 0x28
	[ProtoMember(5)]
	public List<WorkshopMultiColumnHeader> multi_column_header; // 0x30
	[ProtoMember(6)]
	public long clear_start_time; // 0x38
	[ProtoMember(7)]
	public uint clear_interval_hours; // 0x40
	[ProtoMember(8)]
	public long last_clear_time; // 0x48
	[ProtoMember(9)]
	[DefaultValue("")]
	public string replace_sheet_name; // 0x50
	[ProtoMember(10)]
	public uint clear_interval_unit; // 0x58
	[ProtoMember(11)]
	public bool disable_auto_clear; // 0x5C
	[ProtoMember(12)]
	public int timezone_offset; // 0x60
	[ProtoMember(13)]
	public bool timezone_set_by_player; // 0x64

	// Methods

	// RVA: 0x3A8C278 Offset: 0x3A8C278 VA: 0x3A8C278
	public void .ctor() { }
}
