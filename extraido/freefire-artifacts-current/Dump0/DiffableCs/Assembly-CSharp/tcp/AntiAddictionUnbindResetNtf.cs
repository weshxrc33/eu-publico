// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AntiAddictionUnbindResetNtf // TypeDefIndex: 1604
{

	// Fields
	[ProtoMember(1)]
	public long history_update_ts; // 0x10
	[ProtoMember(2)]
	public uint history_seconds; // 0x18
	[ProtoMember(3)]
	public AntiAddictionGuardianSetting guardian_setting; // 0x20

	// Methods

	// RVA: 0x2200C08 Offset: 0x2200C08 VA: 0x2200C08
	public void .ctor() { }
}
