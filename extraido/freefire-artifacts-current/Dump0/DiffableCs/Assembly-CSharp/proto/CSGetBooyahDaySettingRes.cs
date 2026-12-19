// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetBooyahDaySettingRes // TypeDefIndex: 8600
{

	// Fields
	[ProtoMember(1)]
	public BooyahDaySettingDesc setting; // 0x10
	[ProtoMember(2)]
	public List<BigEventTokenTipsDesc> exchange_token_tips; // 0x18
	[ProtoMember(3)]
	public List<BigEventTokenTipsDesc> sugar_token_tips; // 0x20
	[ProtoMember(4)]
	public List<BooyahDayProcessRewardDesc> process_reward_info; // 0x28
	[ProtoMember(5)]
	public List<BigEventProcessSettingDesc> process_setting; // 0x30
	[ProtoMember(6)]
	public List<BooyahDaySignInDesc> sign_in; // 0x38

	// Methods

	// RVA: 0x3C9E380 Offset: 0x3C9E380 VA: 0x3C9E380
	public void .ctor() { }
}
