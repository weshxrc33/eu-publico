// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetFestivalAttendanceInfoRes // TypeDefIndex: 7901
{

	// Fields
	[ProtoMember(1)]
	public List<FestivalAttendanceItem> attendance; // 0x10
	[ProtoMember(2)]
	public bool is_signed_today; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string act_text1; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string act_text2; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string act_text3; // 0x30
	[ProtoMember(7)]
	public long start_time; // 0x38
	[ProtoMember(8)]
	public long end_time; // 0x40
	[ProtoMember(9)]
	public bool is_in_attendance_time; // 0x48
	[ProtoMember(10)]
	public uint festival_item_id1; // 0x4C
	[ProtoMember(11)]
	public uint festival_item_id2; // 0x50

	// Methods

	// RVA: 0x3B9E1AC Offset: 0x3B9E1AC VA: 0x3B9E1AC
	public void .ctor() { }
}
