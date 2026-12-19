// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopAccumulatedData // TypeDefIndex: 7113
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string acc_data_sheet_name; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string acc_data_key; // 0x18
	[ProtoMember(3)]
	public long acc_data_value; // 0x20
	[ProtoMember(4)]
	public long update_time; // 0x28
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

	// Methods

	// RVA: 0x3A8CD60 Offset: 0x3A8CD60 VA: 0x3A8CD60
	public void .ctor() { }
}
