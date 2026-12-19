// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SuperFighterEnemyDesc // TypeDefIndex: 10569
{

	// Fields
	[ProtoMember(1)]
	public uint stage; // 0x10
	[ProtoMember(2)]
	public uint light_punch; // 0x14
	[ProtoMember(3)]
	public uint heavy_punch; // 0x18
	[ProtoMember(4)]
	public uint unique_punch; // 0x1C
	[ProtoMember(5)]
	public uint enemy_health; // 0x20
	[ProtoMember(6)]
	public uint player_health; // 0x24
	[ProtoMember(7)]
	public AwardDesc reward; // 0x28

	// Methods

	// RVA: 0x3FB97E0 Offset: 0x3FB97E0 VA: 0x3FB97E0
	public void .ctor() { }
}
