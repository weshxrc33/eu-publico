// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountAntiAddictionInfo : IMessage // TypeDefIndex: 6891
{

	// Fields
	[ProtoMember(1)]
	public EAntiAddiction.TotalTimeBanMode ban_mode; // 0x10
	[ProtoMember(2)]
	public uint unban_time; // 0x14
	[ProtoMember(3)]
	public long history_update_ts; // 0x18
	[ProtoMember(4)]
	public uint history_seconds; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string hint_string; // 0x28
	[ProtoMember(6)]
	public uint play_time; // 0x30
	[ProtoMember(7)]
	public AccountGuardianSettingInfo guardian_setting; // 0x38

	// Methods

	// RVA: 0x3A88430 Offset: 0x3A88430 VA: 0x3A88430
	public void .ctor() { }

	// RVA: 0x3A88494 Offset: 0x3A88494 VA: 0x3A88494 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
