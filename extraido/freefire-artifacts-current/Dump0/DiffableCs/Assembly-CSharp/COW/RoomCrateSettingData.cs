// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RoomCrateSettingData : CSVBaseData // TypeDefIndex: 11843
{

	// Fields
	public uint ID; // 0x10
	public uint GameMode; // 0x14
	public uint Environment; // 0x18
	public uint UnlimitedAmmoSwitch; // 0x1C
	public uint UnlimitedThrowablesSwitch; // 0x20
	public uint FallDamage; // 0x24
	public uint LoadoutSwitch; // 0x28
	public uint AirDropSwitch; // 0x2C
	public uint CharacterSkill; // 0x30
	public uint CarDropSwitch; // 0x34
	public uint BanGunSkinAttr; // 0x38
	public uint UAV; // 0x3C
	public uint Airstrike; // 0x40
	public uint AirShipSwitch; // 0x44
	public uint HideEnemyFashion; // 0x48
	public uint HideHud; // 0x4C
	public uint FriendlyFire; // 0x50
	public uint PreciseAim; // 0x54
	public uint SaveZoneSpeed; // 0x58
	public uint SaveZoneDamage; // 0x5C
	public uint AutoRevival; // 0x60
	public uint GlobalMission; // 0x64
	public uint HotZoneSwitch; // 0x68
	public uint GameMission; // 0x6C
	public uint MovingSafeZone; // 0x70
	public uint AFKPunish; // 0x74
	public uint HeadShotOnly; // 0x78
	public uint SoloActiveSkill; // 0x7C
	public uint DoubleKillScore; // 0x80
	public uint BRWeaponBox; // 0x84
	public uint ItemGenerator; // 0x88
	public uint GameAffix; // 0x8C
	public uint BanPick; // 0x90

	// Methods

	// RVA: 0x4F391C0 Offset: 0x4F391C0 VA: 0x4F391C0 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F398CC Offset: 0x4F398CC VA: 0x4F398CC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F39928 Offset: 0x4F39928 VA: 0x4F39928
	public static bool IsHide(uint value) { }

	// RVA: 0x4F39984 Offset: 0x4F39984 VA: 0x4F39984
	public void .ctor() { }

	// RVA: 0x4F39A0C Offset: 0x4F39A0C VA: 0x4F39A0C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x4F39A14 Offset: 0x4F39A14 VA: 0x4F39A14
	public string <>iFixBaseProxy_GetPrimaryKey() { }
}
