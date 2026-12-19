// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelWeaponProficiency : UIBaseModel // TypeDefIndex: 27466
{

	// Fields
	private Dictionary<Vector3, List<WeaponExpSwitch>> m_DictWeaponSwitch; // 0x20
	private Dictionary<uint, List<WeaponExpAwardDesc>> m_DictWeaponAward; // 0x28
	private Dictionary<uint, WeaponExpInfo> m_DictWeaponExpInfo; // 0x30
	private Dictionary<uint, List<uint>> m_DictWeaponAwardInfo; // 0x38
	private List<uint> m_PinnedWeapons; // 0x40
	private List<uint> m_ListWeaponUpgraded; // 0x48
	private Dictionary<uint, uint> m_DictWeaponExpRank; // 0x50
	private List<WeaponExpRankConfig> m_DictWeaponExpRankConfig; // 0x58
	private uint m_V1MaxLevelExpUpperBound; // 0x60
	private Dictionary<uint, ResourceID> m_DictResIdLevelIcon; // 0x68
	private ResourceID m_WeaponV2ResId; // 0x70
	public const int PropID_ProcessedSettingDesc = 2;
	public const int PropID_ProcessedInfo = 4;
	public const int PropID_ClaimedAward = 8;
	public const int PropID_PinChanged = 16;
	public const uint POPMENU_TYPE_ALL = 0;
	private bool m_SettingDescFetched; // 0x74
	private bool m_InfoFetched; // 0x75
	private bool m_RewardRequesting; // 0x76
	private bool m_PinDirty; // 0x77
	private List<WeaponExpLevelDesc> m_SortedLevelDesc; // 0x78
	private List<WeaponExpUpdateInfo> m_UpdateInfo; // 0x80

	// Properties
	public ResourceID WeaponV2ResId { get; }

	// Methods

	// RVA: 0x4E0C9BC Offset: 0x4E0C9BC VA: 0x4E0C9BC
	public ResourceID get_WeaponV2ResId() { }

	// RVA: 0x4E0CA14 Offset: 0x4E0CA14 VA: 0x4E0CA14 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4E0CA74 Offset: 0x4E0CA74 VA: 0x4E0CA74 Slot: 4
	public override void Init() { }

	// RVA: 0x4E0CD08 Offset: 0x4E0CD08 VA: 0x4E0CD08 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4E0CEA8 Offset: 0x4E0CEA8 VA: 0x4E0CEA8
	public List<uint> GetAllWeaponIds() { }

	// RVA: 0x4E0D344 Offset: 0x4E0D344 VA: 0x4E0D344
	public List<uint> GetWeaponIdsByPopMenuType(uint popMenuType) { }

	// RVA: 0x4E0D70C Offset: 0x4E0D70C VA: 0x4E0D70C
	public List<uint> GetPopMenuTypes() { }

	// RVA: 0x4E0D798 Offset: 0x4E0D798 VA: 0x4E0D798
	public string GetWeaponTypeNameByPopType(uint popType) { }

	// RVA: 0x4E0D86C Offset: 0x4E0D86C VA: 0x4E0D86C
	public uint GetPopMenuTypeByWeaponType(uint weaponType, uint subtype, uint subsubtype) { }

	[IDTag(1)]
	// RVA: 0x4E0D940 Offset: 0x4E0D940 VA: 0x4E0D940
	public uint GetLevelByWeapon(uint weaponId) { }

	[IDTag(0)]
	// RVA: 0x4E0DC60 Offset: 0x4E0DC60 VA: 0x4E0DC60
	public uint GetLevelByWeapon(uint weaponId, out float progress) { }

	// RVA: 0x4E0DDE8 Offset: 0x4E0DDE8 VA: 0x4E0DDE8
	public float GetProgressOfLevel(uint level, uint exp) { }

	// RVA: 0x4E0DFDC Offset: 0x4E0DFDC VA: 0x4E0DFDC
	public ResourceID GetResIdLevelIcon(uint level) { }

	// RVA: 0x4E0E144 Offset: 0x4E0E144 VA: 0x4E0E144
	public bool IsWeaponFullProgress(uint weaponId) { }

	// RVA: 0x4E0E384 Offset: 0x4E0E384 VA: 0x4E0E384
	public int GetFullProgressWeaponCount() { }

	// RVA: 0x4E0E6C0 Offset: 0x4E0E6C0 VA: 0x4E0E6C0
	public ResourceID GetResIdLevelIconByWeaponId(uint weaponId) { }

	// RVA: 0x4E0E91C Offset: 0x4E0E91C VA: 0x4E0E91C
	public WeaponExpAwardDesc GetAward(uint weaponId, uint level) { }

	// RVA: 0x4E0EAA0 Offset: 0x4E0EAA0 VA: 0x4E0EAA0
	public uint GetWeaponKill(uint weaponId) { }

	// RVA: 0x4E0EBD4 Offset: 0x4E0EBD4 VA: 0x4E0EBD4
	public uint GetWeaponDamage(uint weaponId) { }

	// RVA: 0x4E0EC44 Offset: 0x4E0EC44 VA: 0x4E0EC44
	public uint GetWeaponHeadShot(uint weaponId) { }

	// RVA: 0x4E0ECB4 Offset: 0x4E0ECB4 VA: 0x4E0ECB4
	public uint GetWeaponCure(uint weaponId) { }

	// RVA: 0x4E0ED24 Offset: 0x4E0ED24 VA: 0x4E0ED24
	public List<int> GetWeaponShow(uint weaponId) { }

	// RVA: 0x4E0F0C0 Offset: 0x4E0F0C0 VA: 0x4E0F0C0
	public void ChangeWeaponPinState(uint weaponId) { }

	// RVA: 0x4E0F278 Offset: 0x4E0F278 VA: 0x4E0F278
	public bool IsPinnedWeapon(uint weaponId) { }

	// RVA: 0x4E0F328 Offset: 0x4E0F328 VA: 0x4E0F328
	public int GetLevelCount() { }

	// RVA: 0x4E0E1E0 Offset: 0x4E0E1E0 VA: 0x4E0E1E0
	public uint GetMaxLevel() { }

	// RVA: 0x4E0DA14 Offset: 0x4E0DA14 VA: 0x4E0DA14
	public uint GetWeaponExp(uint weaponId) { }

	// RVA: 0x4E0DEB0 Offset: 0x4E0DEB0 VA: 0x4E0DEB0
	public WeaponExpLevelDesc GetLevelDesc(uint level) { }

	// RVA: 0x4E0F4E4 Offset: 0x4E0F4E4 VA: 0x4E0F4E4
	public List<uint> GetAwardInfo(uint weaponId) { }

	// RVA: 0x4E0F5A8 Offset: 0x4E0F5A8 VA: 0x4E0F5A8
	public bool HaveClaimAward(uint weaponId, uint level) { }

	// RVA: 0x4E0F680 Offset: 0x4E0F680 VA: 0x4E0F680
	public void SetInfoDirty() { }

	[IDTag(1)]
	// RVA: 0x4E0F6D8 Offset: 0x4E0F6D8 VA: 0x4E0F6D8
	public bool HaveCanClaimAward() { }

	// RVA: 0x4E0FB58 Offset: 0x4E0FB58 VA: 0x4E0FB58
	public int GetCanClaimAwardCount() { }

	[IDTag(0)]
	// RVA: 0x4E0F9AC Offset: 0x4E0F9AC VA: 0x4E0F9AC
	public bool HaveCanClaimAward(uint weaponId) { }

	// RVA: 0x4E0FE18 Offset: 0x4E0FE18 VA: 0x4E0FE18
	public bool IsWeaponProficiencyEnable(uint weaponId) { }

	// RVA: 0x4E0FE90 Offset: 0x4E0FE90 VA: 0x4E0FE90
	public void AddUpgradedWeapon(uint weaponId) { }

	// RVA: 0x4E0FFC0 Offset: 0x4E0FFC0 VA: 0x4E0FFC0
	public bool IsUpgradedWeapon(uint weaponId) { }

	// RVA: 0x4E10070 Offset: 0x4E10070 VA: 0x4E10070
	public void RemoveUpgradedWeapon(uint weaponId) { }

	// RVA: 0x4E10120 Offset: 0x4E10120 VA: 0x4E10120
	public uint GetOwnedWeaponMaxLevel() { }

	// RVA: 0x4E10434 Offset: 0x4E10434 VA: 0x4E10434
	public void CacheLevelDesc(List<WeaponExpLevelDesc> levelDesc) { }

	// RVA: 0x4E105B0 Offset: 0x4E105B0 VA: 0x4E105B0
	public void UpdateWeaponProficiencyEntranceTipsNums() { }

	// RVA: 0x4E106C8 Offset: 0x4E106C8 VA: 0x4E106C8
	public uint GetWeaponProficiencyMaxItemID() { }

	// RVA: 0x4E0E79C Offset: 0x4E0E79C VA: 0x4E0E79C
	public bool IsWeaponV2(uint weaponId) { }

	// RVA: 0x4E10A00 Offset: 0x4E10A00 VA: 0x4E10A00
	public bool IsNeedShowLevelUpButton(uint weaponId) { }

	// RVA: 0x4E10B80 Offset: 0x4E10B80 VA: 0x4E10B80
	public uint GetWeaponLevelV2(uint weaponId) { }

	// RVA: 0x4E10D9C Offset: 0x4E10D9C VA: 0x4E10D9C
	public uint GetWeaponLevelV2ByExp(uint exp) { }

	// RVA: 0x4E10E48 Offset: 0x4E10E48 VA: 0x4E10E48
	public float GetWeaponLevelV2Process(uint weaponId) { }

	// RVA: 0x4E10F50 Offset: 0x4E10F50 VA: 0x4E10F50
	public float GetWeaponLevelV2ProcessByExp(uint exp) { }

	// RVA: 0x4E108BC Offset: 0x4E108BC VA: 0x4E108BC
	public uint GetWeaponV1MaxLevelExpUpperBound() { }

	// RVA: 0x4E10C80 Offset: 0x4E10C80 VA: 0x4E10C80
	public uint GetCycleExpSetting() { }

	// RVA: 0x4E1100C Offset: 0x4E1100C VA: 0x4E1100C
	public uint GetWeaponRank(uint weaponId) { }

	// RVA: 0x4E110D0 Offset: 0x4E110D0 VA: 0x4E110D0
	public List<uint> GetAllUnClaimedRewards(uint weaponId) { }

	// RVA: 0x4E11508 Offset: 0x4E11508 VA: 0x4E11508
	public uint GetMaxLevelAwardItemID(uint weaponId) { }

	// RVA: 0x4E11594 Offset: 0x4E11594 VA: 0x4E11594
	private void SetAwardClaimed(uint weaponId, List<uint> levelList) { }

	// RVA: 0x4E0EEF4 Offset: 0x4E0EEF4 VA: 0x4E0EEF4
	private WeaponExpSwitch GetWeaponSwitchById(uint weaponId) { }

	// RVA: 0x4E0DA84 Offset: 0x4E0DA84 VA: 0x4E0DA84
	public uint GetLevelByExp(uint exp) { }

	// RVA: 0x4E0EB10 Offset: 0x4E0EB10 VA: 0x4E0EB10
	private WeaponExpInfo GetWeaponExpInfo(uint weaponId) { }

	// RVA: 0x4E119F8 Offset: 0x4E119F8 VA: 0x4E119F8
	private void CacheDictWeaponSwitch(List<WeaponExpSwitch> listWeaponSwitch) { }

	// RVA: 0x4E11F2C Offset: 0x4E11F2C VA: 0x4E11F2C
	private void CacheUpgradedWeapon() { }

	// RVA: 0x4E12394 Offset: 0x4E12394 VA: 0x4E12394
	public void RequestWeaponExpSetting(bool forceReq = false) { }

	// RVA: 0x4E125DC Offset: 0x4E125DC VA: 0x4E125DC
	public void RequestWeaponExpInfo(bool forceReq = false, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x4E12834 Offset: 0x4E12834 VA: 0x4E12834
	public void RequestClaimWeaponExpAward(uint weaponId, List<uint> level, bool IsLevelUp = false) { }

	// RVA: 0x4E12ADC Offset: 0x4E12ADC VA: 0x4E12ADC
	public void RequestUpdatePinnedWeapons() { }

	// RVA: 0x4E12D24 Offset: 0x4E12D24 VA: 0x4E12D24
	public void OnWeaponExpUpdateNotification(WeaponExpUpdateNtf weaponExpUpdate) { }

	// RVA: 0x4E12F9C Offset: 0x4E12F9C VA: 0x4E12F9C
	public List<WeaponExpUpdateInfo> GetWeaponExpUpdateList() { }

	// RVA: 0x4E12FFC Offset: 0x4E12FFC VA: 0x4E12FFC
	public WeaponExpLevelDesc GetWeaponExpLevelDesc(uint exp) { }

	// RVA: 0x4E13074 Offset: 0x4E13074 VA: 0x4E13074
	public bool IsShowMatchResultWnd() { }

	// RVA: 0x4E130FC Offset: 0x4E130FC VA: 0x4E130FC
	public void OnStartMatch() { }

	// RVA: 0x4E131A4 Offset: 0x4E131A4 VA: 0x4E131A4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4E13528 Offset: 0x4E13528 VA: 0x4E13528
	private void <RequestWeaponExpSetting>b__82_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4E1395C Offset: 0x4E1395C VA: 0x4E1395C
	private void <RequestWeaponExpInfo>b__83_0(HttpErrorCode errorCode, object res) { }

	[CompilerGenerated]
	// RVA: 0x4E13FCC Offset: 0x4E13FCC VA: 0x4E13FCC
	private void <RequestUpdatePinnedWeapons>b__85_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4E13FDC Offset: 0x4E13FDC VA: 0x4E13FDC
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4E13FE4 Offset: 0x4E13FE4 VA: 0x4E13FE4
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 27461
{

	// Fields
	public static readonly UIModelWeaponProficiency.<>c <>9; // 0x0
	public static Converter<WeaponExpSwitch, uint> <>9__28_0; // 0x8
	public static Converter<string, int> <>9__44_0; // 0x10
	public static Comparison<WeaponExpLevelDesc> <>9__62_0; // 0x18
	public static Comparison<WeaponExpInfo> <>9__64_0; // 0x20
	public static Comparison<WeaponExpSwitch> <>9__80_0; // 0x28
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__84_2; // 0x30
	public static Converter<BaseItemInfo, CommonRewardItemInfo> <>9__84_3; // 0x38
	public static Comparison<WeaponExpUpdateInfo> <>9__86_0; // 0x40

	// Methods

	// RVA: 0x4E13FEC Offset: 0x4E13FEC VA: 0x4E13FEC
	private static void .cctor() { }

	// RVA: 0x4E14050 Offset: 0x4E14050 VA: 0x4E14050
	public void .ctor() { }

	// RVA: 0x4E14058 Offset: 0x4E14058 VA: 0x4E14058
	internal uint <GetWeaponIdsByPopMenuType>b__28_0(WeaponExpSwitch x) { }

	// RVA: 0x4E14070 Offset: 0x4E14070 VA: 0x4E14070
	internal int <GetWeaponShow>b__44_0(string x) { }

	// RVA: 0x4E1407C Offset: 0x4E1407C VA: 0x4E1407C
	internal int <CacheLevelDesc>b__62_0(WeaponExpLevelDesc x, WeaponExpLevelDesc y) { }

	// RVA: 0x4E140A8 Offset: 0x4E140A8 VA: 0x4E140A8
	internal int <GetWeaponProficiencyMaxItemID>b__64_0(WeaponExpInfo x, WeaponExpInfo y) { }

	// RVA: 0x4E140D0 Offset: 0x4E140D0 VA: 0x4E140D0
	internal int <CacheDictWeaponSwitch>b__80_0(WeaponExpSwitch x, WeaponExpSwitch y) { }

	// RVA: 0x4E140FC Offset: 0x4E140FC VA: 0x4E140FC
	internal CommonRewardItemInfo <RequestClaimWeaponExpAward>b__84_2(BaseItemInfo item) { }

	// RVA: 0x4E14108 Offset: 0x4E14108 VA: 0x4E14108
	internal CommonRewardItemInfo <RequestClaimWeaponExpAward>b__84_3(BaseItemInfo item) { }

	// RVA: 0x4E14114 Offset: 0x4E14114 VA: 0x4E14114
	internal int <OnWeaponExpUpdateNotification>b__86_0(WeaponExpUpdateInfo x, WeaponExpUpdateInfo y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass39_0 // TypeDefIndex: 27462
{

	// Fields
	public uint level; // 0x10

	// Methods

	// RVA: 0x4E0EA98 Offset: 0x4E0EA98 VA: 0x4E0EA98
	public void .ctor() { }

	// RVA: 0x4E14184 Offset: 0x4E14184 VA: 0x4E14184
	internal bool <GetAward>b__0(WeaponExpAwardDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass50_0 // TypeDefIndex: 27463
{

	// Fields
	public uint level; // 0x10

	// Methods

	// RVA: 0x4E0F4DC Offset: 0x4E0F4DC VA: 0x4E0F4DC
	public void .ctor() { }

	// RVA: 0x4E141A4 Offset: 0x4E141A4 VA: 0x4E141A4
	internal bool <GetLevelDesc>b__0(WeaponExpLevelDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass77_0 // TypeDefIndex: 27464
{

	// Fields
	public uint weaponId; // 0x10

	// Methods

	// RVA: 0x4E119F0 Offset: 0x4E119F0 VA: 0x4E119F0
	public void .ctor() { }

	// RVA: 0x4E141C4 Offset: 0x4E141C4 VA: 0x4E141C4
	internal bool <GetWeaponSwitchById>b__0(WeaponExpSwitch x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass84_0 // TypeDefIndex: 27465
{

	// Fields
	public UIModelWeaponProficiency <>4__this; // 0x10
	public uint weaponId; // 0x18
	public List<uint> level; // 0x20
	public bool IsLevelUp; // 0x28
	public Action <>9__1; // 0x30

	// Methods

	// RVA: 0x4E12AD4 Offset: 0x4E12AD4 VA: 0x4E12AD4
	public void .ctor() { }

	// RVA: 0x4E141E4 Offset: 0x4E141E4 VA: 0x4E141E4
	internal void <RequestClaimWeaponExpAward>b__0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x4E14704 Offset: 0x4E14704 VA: 0x4E14704
	internal void <RequestClaimWeaponExpAward>b__1() { }
}
