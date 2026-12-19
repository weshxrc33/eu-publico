// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SpectatorInteractionInfo // TypeDefIndex: 7577
{

	// Fields
	[ProtoMember(1)]
	public ulong spectator_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string spectator_name; // 0x18
	[ProtoMember(3)]
	public bool is_friend; // 0x20
	[ProtoMember(4)]
	public bool liked; // 0x21
	[ProtoMember(5)]
	public uint gift_count; // 0x24
	[ProtoMember(6)]
	public List<SpectateRewardInfo> spectate_rewards; // 0x28
	[ProtoMember(7)]
	public bool is_lobby_visit; // 0x30

	// Methods

	// RVA: 0x3A957A8 Offset: 0x3A957A8 VA: 0x3A957A8
	public void .ctor() { }
}
