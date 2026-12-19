// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LevelEntranceDataManager : SingletonModule<LevelEntranceDataManager> // TypeDefIndex: 11625
{

	// Fields
	public List<LevelEntranceData> m_EntranceDataList; // 0x18
	public Dictionary<uint, List<LevelEntranceData>> m_GoPosV1EntranceDataDict; // 0x20
	public Dictionary<uint, List<LevelEntranceData>> m_GoPosV2EntranceDataDict; // 0x28

	// Methods

	// RVA: 0x4CABE08 Offset: 0x4CABE08 VA: 0x4CABE08 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4CABE5C Offset: 0x4CABE5C VA: 0x4CABE5C Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4CABF40 Offset: 0x4CABF40 VA: 0x4CABF40
	public void LoadWithRegion() { }

	// RVA: 0x4CAC628 Offset: 0x4CAC628 VA: 0x4CAC628
	public uint GetLockStatusByEntranceId(uint entranceId, uint curLevel) { }

	// RVA: 0x4CAC70C Offset: 0x4CAC70C VA: 0x4CAC70C
	public LevelEntranceData GetEntranceDataByEntranceId(uint entranceId) { }

	// RVA: 0x4CAC994 Offset: 0x4CAC994 VA: 0x4CAC994
	public uint GetEntranceDataUnLockLevelByEntranceId(uint entranceId) { }

	// RVA: 0x4CACA24 Offset: 0x4CACA24 VA: 0x4CACA24
	public List<LevelEntranceData> GetEntranceDataByUnlockLevel(uint unlockLevel) { }

	// RVA: 0x4CACE60 Offset: 0x4CACE60 VA: 0x4CACE60
	public List<LevelEntranceData> GetEntranceDataByAnnounceLevel(uint announceLevel) { }

	// RVA: 0x4CAD20C Offset: 0x4CAD20C VA: 0x4CAD20C
	public List<LevelEntranceData> GetLevelEntranceListSortByUnLockNum() { }

	// RVA: 0x4CAD58C Offset: 0x4CAD58C VA: 0x4CAD58C
	public List<LevelEntranceData> GetLobbyShowLevelEntranceListByUnlockLevel(uint unlockLevel, bool isfps) { }

	// RVA: 0x4CAC8E4 Offset: 0x4CAC8E4 VA: 0x4CAC8E4
	public bool IsGuest() { }

	// RVA: 0x4CAC048 Offset: 0x4CAC048 VA: 0x4CAC048
	private void CreateGoposDict() { }

	// RVA: 0x4CAD8D4 Offset: 0x4CAD8D4 VA: 0x4CAD8D4
	public List<LevelEntranceData> GetLevelEntranceListByGoPos(uint gopos, bool IsV2 = true) { }

	// RVA: 0x4CAD9B0 Offset: 0x4CAD9B0 VA: 0x4CAD9B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EntranceIdType // TypeDefIndex: 11620
{

	// Fields
	public int value__; // 0x0
	public const LevelEntranceDataManager.EntranceIdType NewPlayerSignin = 1;
	public const LevelEntranceDataManager.EntranceIdType Avatar = 2;
	public const LevelEntranceDataManager.EntranceIdType LowLoadOut = 3;
	public const LevelEntranceDataManager.EntranceIdType EPContainer = 4;
	public const LevelEntranceDataManager.EntranceIdType Manual = 5;
	public const LevelEntranceDataManager.EntranceIdType Collection = 6;
	public const LevelEntranceDataManager.EntranceIdType HighLoadOut = 7;
	public const LevelEntranceDataManager.EntranceIdType Gacha = 8;
	public const LevelEntranceDataManager.EntranceIdType Pet = 9;
	public const LevelEntranceDataManager.EntranceIdType Championship = 10;
	public const LevelEntranceDataManager.EntranceIdType LobbyClan = 11;
	public const LevelEntranceDataManager.EntranceIdType RankMatch = 12;
	public const LevelEntranceDataManager.EntranceIdType NormalSignIn = 13;
	public const LevelEntranceDataManager.EntranceIdType BindAccount = 14;
	public const LevelEntranceDataManager.EntranceIdType RankLadder = 15;
	public const LevelEntranceDataManager.EntranceIdType Mission = 16;
	public const LevelEntranceDataManager.EntranceIdType Store = 17;
	public const LevelEntranceDataManager.EntranceIdType BuildSystem = 19;
	public const LevelEntranceDataManager.EntranceIdType Event = 20;
	public const LevelEntranceDataManager.EntranceIdType Lab = 21;
	public const LevelEntranceDataManager.EntranceIdType Weapon = 22;
	public const LevelEntranceDataManager.EntranceIdType BigEvent = 23;
	public const LevelEntranceDataManager.EntranceIdType HideOutAndIAP = 24;
	public const LevelEntranceDataManager.EntranceIdType SubSystem = 25;
	public const LevelEntranceDataManager.EntranceIdType Achievement = 26;
	public const LevelEntranceDataManager.EntranceIdType ESports = 27;
	public const LevelEntranceDataManager.EntranceIdType EVOGun = 28;
	public const LevelEntranceDataManager.EntranceIdType WeaponProficiency = 29;
	public const LevelEntranceDataManager.EntranceIdType CustomSkin = 30;
	public const LevelEntranceDataManager.EntranceIdType MySteryShop = 31;
	public const LevelEntranceDataManager.EntranceIdType KeyGacha = 32;
	public const LevelEntranceDataManager.EntranceIdType FlashStore = 33;
	public const LevelEntranceDataManager.EntranceIdType LuckyWheel = 34;
	public const LevelEntranceDataManager.EntranceIdType AntiHack = 35;
	public const LevelEntranceDataManager.EntranceIdType Ladder = 36;
	public const LevelEntranceDataManager.EntranceIdType LocalActivity = 37;
	public const LevelEntranceDataManager.EntranceIdType SpecialEntrance = 38;
	public const LevelEntranceDataManager.EntranceIdType LobbyCraftlandEntrance = 39;
	public const LevelEntranceDataManager.EntranceIdType ModeSelectionPageCraftLandTab = 40;
	public const LevelEntranceDataManager.EntranceIdType CustomRoomUGCEntrance = 42;
	public const LevelEntranceDataManager.EntranceIdType RelayMart = 43;
	public const LevelEntranceDataManager.EntranceIdType DrawShop = 44;
	public const LevelEntranceDataManager.EntranceIdType TrainingCenter = 45;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EntranceUnlockType // TypeDefIndex: 11621
{

	// Fields
	public int value__; // 0x0
	public const LevelEntranceDataManager.EntranceUnlockType Level = 1;
	public const LevelEntranceDataManager.EntranceUnlockType Day = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum LockStatusType // TypeDefIndex: 11622
{

	// Fields
	public int value__; // 0x0
	public const LevelEntranceDataManager.LockStatusType NoLock = 0;
	public const LevelEntranceDataManager.LockStatusType Locked = 1;
	public const LevelEntranceDataManager.LockStatusType Hided = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 11623
{

	// Fields
	public static readonly LevelEntranceDataManager.<>c <>9; // 0x0
	public static Comparison<LevelEntranceData> <>9__12_0; // 0x8
	public static Comparison<LevelEntranceData> <>9__13_0; // 0x10
	public static Comparison<LevelEntranceData> <>9__14_0; // 0x18

	// Methods

	// RVA: 0x4CADA7C Offset: 0x4CADA7C VA: 0x4CADA7C
	private static void .cctor() { }

	// RVA: 0x4CADAE0 Offset: 0x4CADAE0 VA: 0x4CADAE0
	public void .ctor() { }

	// RVA: 0x4CADAE8 Offset: 0x4CADAE8 VA: 0x4CADAE8
	internal int <GetEntranceDataByUnlockLevel>b__12_0(LevelEntranceData x, LevelEntranceData y) { }

	// RVA: 0x4CADB50 Offset: 0x4CADB50 VA: 0x4CADB50
	internal int <GetEntranceDataByAnnounceLevel>b__13_0(LevelEntranceData x, LevelEntranceData y) { }

	// RVA: 0x4CADBB8 Offset: 0x4CADBB8 VA: 0x4CADBB8
	internal int <GetLevelEntranceListSortByUnLockNum>b__14_0(LevelEntranceData x, LevelEntranceData y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 11624
{

	// Fields
	public uint entranceId; // 0x10

	// Methods

	// RVA: 0x4CAC98C Offset: 0x4CAC98C VA: 0x4CAC98C
	public void .ctor() { }

	// RVA: 0x4CADC20 Offset: 0x4CADC20 VA: 0x4CADC20
	internal bool <GetEntranceDataByEntranceId>b__0(LevelEntranceData x) { }
}
