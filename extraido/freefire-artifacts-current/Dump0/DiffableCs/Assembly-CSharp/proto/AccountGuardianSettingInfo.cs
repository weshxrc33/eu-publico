// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountGuardianSettingInfo : IMessage // TypeDefIndex: 6892
{

	// Fields
	[ProtoMember(1)]
	public AccountGuardianTimeLimitSetting time_limit_setting; // 0x10
	[ProtoMember(2)]
	public AccountGuardianTextChatSetting text_chat_setting; // 0x18
	[ProtoMember(3)]
	public AccountGuardianVoiceChatSetting voice_chat_setting; // 0x20

	// Methods

	// RVA: 0x3A886C4 Offset: 0x3A886C4 VA: 0x3A886C4
	public void .ctor() { }

	// RVA: 0x3A886CC Offset: 0x3A886CC VA: 0x3A886CC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
