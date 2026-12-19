// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GuardianTimeLimitSetting : IMessage // TypeDefIndex: 6896
{

	// Fields
	[ProtoMember(1)]
	public bool unlimited; // 0x10
	[ProtoMember(2)]
	public long time_limit_seconds; // 0x18

	// Methods

	// RVA: 0x3A88F2C Offset: 0x3A88F2C VA: 0x3A88F2C
	public void .ctor() { }

	// RVA: 0x3A88F34 Offset: 0x3A88F34 VA: 0x3A88F34 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
