// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AttendanceList // TypeDefIndex: 7878
{

	// Fields
	[ProtoMember(1)]
	public List<AttendanceItem> attendance; // 0x10
	[ProtoMember(2)]
	public long end_time; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string url; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string loc_key; // 0x28
	[ProtoMember(5)]
	public bool is_signed_today; // 0x30
	[ProtoMember(6)]
	public EAttendance.AttendanceType attendance_type; // 0x34
	[ProtoMember(7)]
	public long start_time; // 0x38
	[ProtoMember(8)]
	public uint attendance_config_id; // 0x40

	// Methods

	// RVA: 0x3B9DBA8 Offset: 0x3B9DBA8 VA: 0x3B9DBA8
	public void .ctor() { }
}
