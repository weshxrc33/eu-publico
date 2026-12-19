// Dll : Assembly-CSharp.dll
// Namespace: COW
public class DropListConfigInfo : IEventContext // TypeDefIndex: 24999
{

	// Fields
	public uint ID; // 0x10
	public HashSet<uint> GameModes; // 0x18
	public string LocKey; // 0x20
	public string NameLocKey; // 0x28
	public string DescribeKey; // 0x30
	public List<string> TagKey; // 0x38
	public List<string> Color; // 0x40
	public string PresetImage; // 0x48
	public ERoom.DropPresetState UnlimitedAmmo; // 0x50
	public ERoom.DropPresetState UnlimitedThrowables; // 0x54
	public ERoom.DropPresetState AirDrop; // 0x58
	public ERoom.DropPresetState Loadout; // 0x5C
	public ERoom.DropPresetState Vehicle; // 0x60
	public ERoom.DropPresetState Zeppelin; // 0x64
	public ERoom.DropPresetState BanGunSkinAttr; // 0x68
	public ERoom.DropPresetState HideEnemyFashion; // 0x6C
	public ERoom.DropPresetState FriendlyFire; // 0x70
	public ERoom.DropPresetState HideHud; // 0x74
	public uint Revival; // 0x78
	public ERoom.DropPresetState AutoRevival; // 0x7C
	public ERoom.DropPresetState SaveZoneSpeed; // 0x80
	public ERoom.DropPresetState SaveZoneDamage; // 0x84
	public string CDNLink; // 0x88
	public ERoom.DropPresetState HeadShotOnly; // 0x90
	public ERoom.DropPresetState WeaponBox; // 0x94
	public ERoom.DropPresetState ItemGenerator; // 0x98
	public ERoom.DropPresetState GameAffix; // 0x9C
	public ERoom.DropPresetState MoveSafeZone; // 0xA0
	public ERoom.DropPresetState BanPick; // 0xA4
	public ERoom.DropPresetState SoloActiveSkill; // 0xA8
	public bool SkillSwitch; // 0xAC
	public readonly List<uint> SkillLimitProfileIds; // 0xB0
	public readonly List<uint> RestrictedSkillIds; // 0xB8
	public readonly List<uint> InvalidSkillLimitProfileIds; // 0xC0
	public bool IsHot; // 0xC8
	public string DefaultCSRound; // 0xD0
	public string DefaultCSInitEco; // 0xD8
	public string DefaultAirdropType; // 0xE0

	// Methods

	// RVA: 0x457C230 Offset: 0x457C230 VA: 0x457C230
	public void .ctor() { }
}
