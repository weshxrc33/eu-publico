// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GuardianTextChatSetting : IMessage // TypeDefIndex: 2433
{

	// Fields
	[ProtoMember(1)]
	public bool init; // 0x10
	[ProtoMember(2)]
	public GuardianChatSetting chat_setting; // 0x18

	// Methods

	// RVA: 0x2316D20 Offset: 0x2316D20 VA: 0x2316D20
	public void .ctor() { }

	// RVA: 0x2316D28 Offset: 0x2316D28 VA: 0x2316D28 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
