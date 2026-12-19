// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSutoritoAttackRes // TypeDefIndex: 8644
{

	// Fields
	[ProtoMember(1)]
	public uint player_damage; // 0x10
	[ProtoMember(2)]
	public ELimitedEvent.SutoritoManner enemy_manner; // 0x14
	[ProtoMember(3)]
	public uint enemy_damage; // 0x18
	[ProtoMember(4)]
	public ELimitedEvent.SutoritoResult result; // 0x1C
	[ProtoMember(5)]
	public bool is_big_reward; // 0x20
	[ProtoMember(6)]
	public AwardDesc reward; // 0x28

	// Methods

	// RVA: 0x3C9EF68 Offset: 0x3C9EF68 VA: 0x3C9EF68
	public void .ctor() { }
}
