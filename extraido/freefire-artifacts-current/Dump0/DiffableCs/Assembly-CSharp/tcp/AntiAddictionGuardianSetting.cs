// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AntiAddictionGuardianSetting // TypeDefIndex: 2431
{

	// Fields
	[ProtoMember(1)]
	public GuardianTimeLimitSetting time_limit_setting; // 0x10
	[ProtoMember(2)]
	public GuardianTextChatSetting text_chat_setting; // 0x18
	[ProtoMember(3)]
	public GuardianVoiceChatSetting voice_chat_setting; // 0x20

	// Methods

	// RVA: 0x2316D10 Offset: 0x2316D10 VA: 0x2316D10
	public void .ctor() { }
}
