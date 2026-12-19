// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSuperFighterSettingRes // TypeDefIndex: 8628
{

	// Fields
	[ProtoMember(1)]
	public SuperFighterSettingDesc setting_desc; // 0x10
	[ProtoMember(2)]
	public List<SuperFighterBoxingDesc> boxing_descs; // 0x18
	[ProtoMember(3)]
	public List<SuperFighterEnemyDesc> enemy_descs; // 0x20

	// Methods

	// RVA: 0x3C9EB80 Offset: 0x3C9EB80 VA: 0x3C9EB80
	public void .ctor() { }
}
