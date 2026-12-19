// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSAntiAddictionSwitchDescRes : IMessage // TypeDefIndex: 8288
{

	// Fields
	[ProtoMember(1)]
	public AntiAddictionSwitchDesc anti_addiction_switch_desc; // 0x10
	[ProtoMember(2)]
	public List<PhoneNumControlDesc> phone_num_control_list; // 0x18
	[ProtoMember(3)]
	public List<DailyRechargeLimitDesc> daily_recharge_limit_descs; // 0x20
	[ProtoMember(4)]
	public AntiAddictionCommonConfigDesc br_common_config_desc; // 0x28
	[ProtoMember(5)]
	public List<AntiAddictionAgeConfigDesc> br_config_descs; // 0x30
	[ProtoMember(6)]
	public List<AntiAddictionConfigDesc> config_descs; // 0x38
	[ProtoMember(7)]
	public AntiAddictionCommonConfigDesc tr_common_config_desc; // 0x40
	[ProtoMember(8)]
	public List<AntiAddictionAgeConfigDesc> tr_config_descs; // 0x48

	// Methods

	// RVA: 0x3BB17AC Offset: 0x3BB17AC VA: 0x3BB17AC
	public void .ctor() { }

	// RVA: 0x3BB1958 Offset: 0x3BB1958 VA: 0x3BB1958 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
