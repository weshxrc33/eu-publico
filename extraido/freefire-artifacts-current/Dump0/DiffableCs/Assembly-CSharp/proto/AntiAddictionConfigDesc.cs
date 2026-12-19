// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AntiAddictionConfigDesc : IMessage // TypeDefIndex: 10484
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string country; // 0x10
	[ProtoMember(2)]
	public EAntiAddiction.AgeState age; // 0x18
	[ProtoMember(16)]
	public uint total_time1; // 0x1C
	[ProtoMember(17)]
	public EAntiAddiction.TotalTimeBanMode ban_mode1; // 0x20
	[ProtoMember(18)]
	public uint ban_time1; // 0x24
	[DefaultValue("")]
	[ProtoMember(19)]
	public string total_time_hint_string1; // 0x28
	[ProtoMember(20)]
	public uint total_time2; // 0x30
	[ProtoMember(21)]
	public EAntiAddiction.TotalTimeBanMode ban_mode2; // 0x34
	[ProtoMember(22)]
	public uint ban_time2; // 0x38
	[ProtoMember(23)]
	[DefaultValue("")]
	public string total_time_hint_string2; // 0x40
	[ProtoMember(24)]
	public uint total_time3; // 0x48
	[ProtoMember(25)]
	public EAntiAddiction.TotalTimeBanMode ban_mode3; // 0x4C
	[ProtoMember(26)]
	public uint ban_time3; // 0x50
	[DefaultValue("")]
	[ProtoMember(27)]
	public string total_time_hint_string3; // 0x58
	[DefaultValue("")]
	[ProtoMember(28)]
	public string region; // 0x60
	[ProtoMember(33, IsPacked = true)]
	public uint[] chat_switch_list; // 0x68
	[ProtoMember(34, IsPacked = true)]
	public uint[] voice_switch_list; // 0x70

	// Methods

	// RVA: 0x3EC8644 Offset: 0x3EC8644 VA: 0x3EC8644
	public void .ctor() { }

	// RVA: 0x3EC86E8 Offset: 0x3EC86E8 VA: 0x3EC86E8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
