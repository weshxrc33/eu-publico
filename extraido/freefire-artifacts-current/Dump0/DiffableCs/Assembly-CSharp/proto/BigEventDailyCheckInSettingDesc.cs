// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BigEventDailyCheckInSettingDesc // TypeDefIndex: 10785
{

	// Fields
	[ProtoMember(1)]
	public uint event_id; // 0x10
	[ProtoMember(2)]
	public uint login_day_num; // 0x14
	[ProtoMember(3)]
	public List<AwardDesc> awards; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string show_login_story; // 0x20
	[ProtoMember(5)]
	public bool is_grand_award; // 0x28

	// Methods

	// RVA: 0x3FC1D5C Offset: 0x3FC1D5C VA: 0x3FC1D5C
	public void .ctor() { }
}
