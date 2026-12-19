// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopDataStorage // TypeDefIndex: 7099
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string sheet_name; // 0x10
	[ProtoMember(2)]
	public List<WorkshopDataStorageContent> contents; // 0x18
	[ProtoMember(3)]
	public uint sheet_type; // 0x20
	[ProtoMember(4)]
	public List<WorkshopMultiColumnHeader> multi_column_header; // 0x28
	[ProtoMember(5)]
	public long clear_start_time; // 0x30
	[ProtoMember(6)]
	public uint clear_interval_hours; // 0x38
	[ProtoMember(7)]
	public uint clear_interval_unit; // 0x3C
	[ProtoMember(8)]
	public bool disable_auto_clear; // 0x40
	[ProtoMember(9)]
	public int timezone_offset; // 0x44
	[ProtoMember(10)]
	public bool timezone_set_by_player; // 0x48
	[ProtoMember(11)]
	public EWorkshop.DataStorageSheetErrorType sheet_error; // 0x4C

	// Methods

	// RVA: 0x3A8C3CC Offset: 0x3A8C3CC VA: 0x3A8C3CC
	public void .ctor() { }
}
