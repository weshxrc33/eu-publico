// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GuardianVoiceChatSetting : IMessage // TypeDefIndex: 2434
{

	// Fields
	[ProtoMember(1)]
	public bool init; // 0x10
	[ProtoMember(2)]
	public GuardianChatSetting chat_setting; // 0x18

	// Methods

	// RVA: 0x2316EB8 Offset: 0x2316EB8 VA: 0x2316EB8
	public void .ctor() { }

	// RVA: 0x2316EC0 Offset: 0x2316EC0 VA: 0x2316EC0 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
