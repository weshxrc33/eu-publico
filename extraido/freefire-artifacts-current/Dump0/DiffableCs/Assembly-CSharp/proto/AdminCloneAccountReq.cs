// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AdminCloneAccountReq // TypeDefIndex: 7409
{

	// Fields
	[ProtoMember(1)]
	public ulong from_account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string from_account_lock_region; // 0x18
	[ProtoMember(3)]
	public ulong to_account_id; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string to_account_lock_region; // 0x28
	[ProtoMember(5)]
	public bool clone_stats; // 0x30
	[ProtoMember(6)]
	public bool clone_weapon_power; // 0x31

	// Methods

	// RVA: 0x3A922C4 Offset: 0x3A922C4 VA: 0x3A922C4
	public void .ctor() { }
}
