// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WeaponEffectConfigData : CSVBaseData, IGetId // TypeDefIndex: 11360
{

	// Fields
	public uint quality; // 0x10
	public uint effectMyHand; // 0x14
	public uint effectMyBack; // 0x18
	public uint effectTeammateHand; // 0x1C
	public uint effectTeammateBack; // 0x20
	public uint effectEnemyHand; // 0x24
	public uint effectEnemyBack; // 0x28
	public uint effectMyFire; // 0x2C
	public uint effectTeammateFire; // 0x30
	public uint effectEnemyFire; // 0x34
	public uint effectMyHit; // 0x38
	public uint effectTeammateHit; // 0x3C
	public uint effectEnemyHit; // 0x40
	public uint effectMyKill; // 0x44
	public uint effectTeammateKill; // 0x48
	public uint effectEnemyKill; // 0x4C
	public uint effectMyAnnounce; // 0x50
	public uint effectTeammateAnnounce; // 0x54
	public uint effectEnemyAnnounce; // 0x58
	public bool ShowMyLastKillVFX; // 0x5C
	public bool ShowTeammateLastKillVFX; // 0x5D
	public bool ShowEnemyLastKillVFX; // 0x5E
	public bool ShowMyLastKillAnim; // 0x5F
	public bool ShowTeammateLastKillAnim; // 0x60
	public bool ShowEnemyLastKillAnim; // 0x61
	public bool ShowMyReloadEffect; // 0x62
	public bool ShowTeammateReloadEffect; // 0x63
	public bool ShowEnemyReloadEffect; // 0x64
	public bool ShowMyGunTraceEffect; // 0x65
	public bool ShowTeammateGunTraceEffect; // 0x66
	public bool ShowEnemyGunTraceEffect; // 0x67
	public bool PlayMyFireSound; // 0x68
	public bool PlayTeammateFireSound; // 0x69
	public bool PlayEnemyFireSound; // 0x6A
	public bool ShowMyKillCountOnEffectKill; // 0x6B
	public bool ShowTeammateKillCountOnEffectKill; // 0x6C
	public bool ShowEnemyKillCountOnEffectKill; // 0x6D
	public bool ShowMyExecution; // 0x6E
	public bool ShowTeamExecution; // 0x6F
	public bool ShowEnemyExecution; // 0x70
	public bool ShowObserverExecution; // 0x71
	public bool ShowMyChangeWeaponEffect; // 0x72
	public bool ShowTeamChangeWeaponEffect; // 0x73
	public bool ShowEnemyChangeWeaponEffect; // 0x74

	// Methods

	// RVA: 0x4636028 Offset: 0x4636028 VA: 0x4636028 Slot: 14
	public uint GetId() { }

	// RVA: 0x4636080 Offset: 0x4636080 VA: 0x4636080 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x46360DC Offset: 0x46360DC VA: 0x46360DC Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4636A88 Offset: 0x4636A88 VA: 0x4636A88
	internal bool IsExectutionEffectVisible(Player player) { }

	// RVA: 0x4636C00 Offset: 0x4636C00 VA: 0x4636C00
	internal bool IsChangeWeaponEffectVisible(Player player) { }

	// RVA: 0x4636D60 Offset: 0x4636D60 VA: 0x4636D60
	internal bool IsKillEffectVisible(Player killer) { }

	// RVA: 0x4636EC8 Offset: 0x4636EC8 VA: 0x4636EC8
	internal bool IsTeamLastKillVFXVisible(Player killer) { }

	// RVA: 0x4637090 Offset: 0x4637090 VA: 0x4637090
	internal bool IsMatchLastKillVFXVisible(Player killer) { }

	// RVA: 0x4637200 Offset: 0x4637200 VA: 0x4637200
	internal bool IsTeamLastKillAnimVisible(Player killer) { }

	// RVA: 0x46373C8 Offset: 0x46373C8 VA: 0x46373C8
	internal bool IsMatchLastKillAnimVisible(Player killer) { }

	// RVA: 0x4637538 Offset: 0x4637538 VA: 0x4637538
	internal bool IsKillCountOnKillEffectVisible(Player owner) { }

	// RVA: 0x4637698 Offset: 0x4637698 VA: 0x4637698
	public void .ctor() { }

	// RVA: 0x4637720 Offset: 0x4637720 VA: 0x4637720
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x463776C Offset: 0x463776C VA: 0x463776C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
