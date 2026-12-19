// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountGuardianTextChatSetting : IMessage // TypeDefIndex: 6894
{

	// Fields
	[ProtoMember(1)]
	public bool init; // 0x10
	[ProtoMember(2)]
	public GuardianTextChatSetting setting; // 0x18

	// Methods

	// RVA: 0x3A88BFC Offset: 0x3A88BFC VA: 0x3A88BFC
	public void .ctor() { }

	// RVA: 0x3A88C04 Offset: 0x3A88C04 VA: 0x3A88C04 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
