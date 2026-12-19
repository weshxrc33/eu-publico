// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AntiAddictionAgeAuthInfo : IMessage // TypeDefIndex: 7424
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public EAntiAddiction.AuthState auth_state; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string age_type; // 0x20
	[ProtoMember(4)]
	public long sync_time; // 0x28
	[ProtoMember(5)]
	public long last_refresh_time; // 0x30
	[ProtoMember(6)]
	public long re_auth_time; // 0x38
	[ProtoMember(7)]
	[DefaultValue("")]
	public string policy_region; // 0x40

	// Methods

	// RVA: 0x3A92BF4 Offset: 0x3A92BF4 VA: 0x3A92BF4
	public void .ctor() { }

	// RVA: 0x3A92C68 Offset: 0x3A92C68 VA: 0x3A92C68 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
