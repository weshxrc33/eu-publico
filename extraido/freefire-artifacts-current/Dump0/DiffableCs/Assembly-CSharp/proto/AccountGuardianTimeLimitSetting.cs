// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AccountGuardianTimeLimitSetting : IMessage // TypeDefIndex: 6893
{

	// Fields
	[ProtoMember(1)]
	public bool init; // 0x10
	[ProtoMember(2)]
	public GuardianTimeLimitSetting setting; // 0x18

	// Methods

	// RVA: 0x3A88A64 Offset: 0x3A88A64 VA: 0x3A88A64
	public void .ctor() { }

	// RVA: 0x3A88A6C Offset: 0x3A88A6C VA: 0x3A88A6C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
