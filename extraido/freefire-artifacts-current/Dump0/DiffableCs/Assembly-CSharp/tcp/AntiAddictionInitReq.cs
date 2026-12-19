// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AntiAddictionInitReq // TypeDefIndex: 1600
{

	// Fields
	[ProtoMember(1)]
	public uint age_state; // 0x10
	[ProtoMember(2)]
	public long history_update_ts; // 0x18
	[ProtoMember(3)]
	public uint history_seconds; // 0x20
	[ProtoMember(4)]
	public bool is_reconnect; // 0x24
	[ProtoMember(5)]
	public AntiAddictionGuardianSetting guardian_setting; // 0x28
	[ProtoMember(6)]
	public AntiAddictionAgeAuthInfo auth_info; // 0x30

	// Methods

	// RVA: 0x2200BE8 Offset: 0x2200BE8 VA: 0x2200BE8
	public void .ctor() { }
}
