// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
internal class Airdrop : AttackableEntity // TypeDefIndex: 34099
{

	// Fields
	public static CCMFPHEDIPL AirDropMapIconEvent; // 0x0
	protected LevelAirdrop OOECCOPCFAK; // 0x88
	public Animator m_AirdropAnim; // 0x90
	protected Vector3 ABNIPNDCOBP; // 0x98
	public bool IsLanding; // 0xA4
	public GameObject BoxModel; // 0xA8
	protected uint FKNJNHNACPN; // 0xB0
	private bool MLPDBCCIFOE; // 0xB4
	private bool ANFNHOCDKCJ; // 0xB5

	// Properties
	public Vector3 HHCMCHOGAEA { set; }
	public uint KGBNHMAJOHH { set; }

	// Methods

	// RVA: 0x5D2A078 Offset: 0x5D2A078 VA: 0x5D2A078 Slot: 79
	public virtual void SetLevelObjectAirdrop(LevelAirdrop GDDOBFLLJGO) { }

	// RVA: 0x5D2A0E0 Offset: 0x5D2A0E0 VA: 0x5D2A0E0
	public void set_LastValidVelocity(Vector3 JMBIHKHIHFF) { }

	// RVA: 0x5D2A16C Offset: 0x5D2A16C VA: 0x5D2A16C
	public void set_ObjectID(uint JMBIHKHIHFF) { }

	// RVA: 0x5D2A1CC Offset: 0x5D2A1CC VA: 0x5D2A1CC Slot: 19
	protected override void OnAwake() { }

	// RVA: 0x5D2A238 Offset: 0x5D2A238 VA: 0x5D2A238 Slot: 36
	protected override int GetMaxRepDataCount() { }

	// RVA: 0x5D2A294 Offset: 0x5D2A294 VA: 0x5D2A294
	public void PlayAnimInWater() { }

	// RVA: 0x5D2A39C Offset: 0x5D2A39C VA: 0x5D2A39C
	public void PlayAnimStable() { }

	// RVA: 0x5D2A4A4 Offset: 0x5D2A4A4 VA: 0x5D2A4A4 Slot: 80
	public virtual void OnStable() { }

	// RVA: 0x5D2A4F8 Offset: 0x5D2A4F8 VA: 0x5D2A4F8 Slot: 81
	public virtual void SyncReEnter() { }

	// RVA: 0x5D2A54C Offset: 0x5D2A54C VA: 0x5D2A54C Slot: 82
	public virtual void OnPoolRecycle() { }

	// RVA: 0x5D2A5A8 Offset: 0x5D2A5A8 VA: 0x5D2A5A8 Slot: 83
	public virtual Airdrop.ILIBKLMJOJJ GetAiropDropType() { }

	// RVA: 0x5D2A604 Offset: 0x5D2A604 VA: 0x5D2A604 Slot: 84
	public virtual void InitAirdropSpawnPostion(Vector3 CJHOIEMHEFN) { }

	// RVA: 0x5D2A688 Offset: 0x5D2A688 VA: 0x5D2A688 Slot: 85
	public virtual void InitAirdropSpawnTime(float JHPOFPIBNBE) { }

	// RVA: 0x5D2A6F0 Offset: 0x5D2A6F0 VA: 0x5D2A6F0 Slot: 86
	public virtual void SyncServerLanded() { }

	// RVA: 0x5D2A74C Offset: 0x5D2A74C VA: 0x5D2A74C
	public void .ctor() { }

	// RVA: 0x5D2A7C4 Offset: 0x5D2A7C4 VA: 0x5D2A7C4
	private static void .cctor() { }

	// RVA: 0x5D2A844 Offset: 0x5D2A844 VA: 0x5D2A844
	public void <>iFixBaseProxy_OnAwake() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ILIBKLMJOJJ // TypeDefIndex: 34098
{

	// Fields
	public int value__; // 0x0
	public const Airdrop.ILIBKLMJOJJ AIRDROPNORMAL = 0;
	public const Airdrop.ILIBKLMJOJJ AIRDROPPACKAGE = 1;
	public const Airdrop.ILIBKLMJOJJ AIRDROPLOCK = 2;
	public const Airdrop.ILIBKLMJOJJ AIRDROPTECH = 3;
	public const Airdrop.ILIBKLMJOJJ AIRDROPDRAGON = 4;
	public const Airdrop.ILIBKLMJOJJ AIRDROPTYPEICEDESTRUCTIBLE = 5;
	public const Airdrop.ILIBKLMJOJJ AIRDROPTYPEINFINITE = 6;
	public const Airdrop.ILIBKLMJOJJ AIRDROPTYPEMETEORITE = 7;
	public const Airdrop.ILIBKLMJOJJ AIRDROPTYPEBLOODMOON = 8;
	public const Airdrop.ILIBKLMJOJJ AIRDROPLOTUSLAMP = 9;
	public const Airdrop.ILIBKLMJOJJ AIRDROPBUBBLE = 10;
	public const Airdrop.ILIBKLMJOJJ AIRDROPTYPEPLAYERMETEORITE = 12;
}
