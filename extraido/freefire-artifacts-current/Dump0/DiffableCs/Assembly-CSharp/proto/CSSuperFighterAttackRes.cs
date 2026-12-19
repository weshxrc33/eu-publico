// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSuperFighterAttackRes // TypeDefIndex: 8631
{

	// Fields
	[ProtoMember(1)]
	public uint player_damage; // 0x10
	[ProtoMember(2)]
	public ELimitedEvent.SuperFighterManner enemy_manner; // 0x14
	[ProtoMember(3)]
	public uint enemy_damage; // 0x18
	[ProtoMember(4)]
	public ELimitedEvent.SuperFighterResult result; // 0x1C
	[ProtoMember(5)]
	public bool is_big_reward; // 0x20
	[ProtoMember(6)]
	public AwardDesc reward; // 0x28

	// Methods

	// RVA: 0x3C9EC70 Offset: 0x3C9EC70 VA: 0x3C9EC70
	public void .ctor() { }
}
