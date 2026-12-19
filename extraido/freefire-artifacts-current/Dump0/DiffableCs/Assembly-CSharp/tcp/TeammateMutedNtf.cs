// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class TeammateMutedNtf // TypeDefIndex: 1692
{

	// Fields
	[ProtoMember(1)]
	public ulong muted_account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string muted_nickname; // 0x18
	[ProtoMember(3)]
	public long mute_mic_expire_time; // 0x20
	[ProtoMember(4)]
	public uint behavior_rule_id; // 0x28

	// Methods

	// RVA: 0x2201BA0 Offset: 0x2201BA0 VA: 0x2201BA0
	public void .ctor() { }
}
