// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopAccumulatedDataBasicInfo // TypeDefIndex: 7114
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string acc_data_sheet_name; // 0x10
	[ProtoMember(2)]
	public List<string> acc_data_keys; // 0x18
	[ProtoMember(3)]
	public long create_time; // 0x20
	[ProtoMember(4)]
	public long clear_start_time; // 0x28
	[ProtoMember(5)]
	public uint clear_interval_hours; // 0x30
	[ProtoMember(6)]
	public long last_clear_time; // 0x38
	[ProtoMember(7)]
	public uint clear_interval_unit; // 0x40
	[ProtoMember(8)]
	public bool disable_auto_clear; // 0x44
	[ProtoMember(9)]
	public int timezone_offset; // 0x48
	[ProtoMember(10)]
	public bool timezone_set_by_player; // 0x4C

	// Methods

	// RVA: 0x3A8CDD4 Offset: 0x3A8CDD4 VA: 0x3A8CDD4
	public void .ctor() { }
}
