// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GuardianTimeLimitSetting // TypeDefIndex: 2432
{

	// Fields
	[ProtoMember(1)]
	public bool init; // 0x10
	[ProtoMember(2)]
	public bool unlimited; // 0x11
	[ProtoMember(3)]
	public long time_limit_seconds; // 0x18

	// Methods

	// RVA: 0x2316D18 Offset: 0x2316D18 VA: 0x2316D18
	public void .ctor() { }
}
