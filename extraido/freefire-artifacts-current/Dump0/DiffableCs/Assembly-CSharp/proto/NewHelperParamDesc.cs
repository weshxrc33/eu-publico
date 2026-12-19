// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NewHelperParamDesc : IMessage // TypeDefIndex: 10907
{

	// Fields
	[ProtoMember(1)]
	public bool is_open; // 0x10
	[ProtoMember(2)]
	public bool is_high_light_open; // 0x11
	[ProtoMember(3)]
	public bool is_match_review_open; // 0x12
	[ProtoMember(4)]
	public bool is_daily_report_open; // 0x13
	[ProtoMember(5)]
	public uint daily_report_show_least_match_cnt; // 0x14
	[ProtoMember(6)]
	public uint high_light_show_least_match_cnt; // 0x18
	[ProtoMember(7)]
	public uint br_min_calibration; // 0x1C
	[ProtoMember(8)]
	public uint cs_min_calibration; // 0x20
	[ProtoMember(9, IsPacked = true)]
	public uint[] user_ab_test_id; // 0x28

	// Methods

	// RVA: 0x40AB38C Offset: 0x40AB38C VA: 0x40AB38C
	public void .ctor() { }

	// RVA: 0x40AB394 Offset: 0x40AB394 VA: 0x40AB394 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
