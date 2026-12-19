// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AntiAddictionAgeAuthInfo : IMessage // TypeDefIndex: 2436
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint auth_state; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string age_type; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string policy_region; // 0x28

	// Methods

	// RVA: 0x23171B8 Offset: 0x23171B8 VA: 0x23171B8
	public void .ctor() { }

	// RVA: 0x231722C Offset: 0x231722C VA: 0x231722C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
