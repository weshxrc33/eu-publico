// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountGuardianVoiceChatSetting : IMessage // TypeDefIndex: 6895
{

	// Fields
	[ProtoMember(1)]
	public bool init; // 0x10
	[ProtoMember(2)]
	public GuardianVoiceChatSetting setting; // 0x18

	// Methods

	// RVA: 0x3A88D94 Offset: 0x3A88D94 VA: 0x3A88D94
	public void .ctor() { }

	// RVA: 0x3A88D9C Offset: 0x3A88D9C VA: 0x3A88D9C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
