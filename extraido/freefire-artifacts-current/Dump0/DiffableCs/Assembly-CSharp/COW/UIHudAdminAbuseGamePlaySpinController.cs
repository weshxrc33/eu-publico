// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudAdminAbuseGamePlaySpinController : UIHudAdminAbuseGamePlaySubPanelBase, IUIModelDataChangeObserver // TypeDefIndex: 15763
{

	// Fields
	private const string LOC_TIME_PERMANENT = "T_55_D_ADMINABUSE_COMMON_TEXT9";
	private const string WANTED_LAST_TIME_CONFIG_KEY = "WantedLastTime";
	private const string COMMON_ENEMY_LAST_TIME_CONFIG_KEY = "CommonEnemyLastTime";
	private const string FALLBACK_WANTED_LAST_TIME = "300;600;0";
	private const string SPIN_MAX_TIME_CONFIG_KEY = "SpinMaxTime";
	private const int FALLBACK_SPIN_MAX_TIME = 30;
	private const int MaxPickUpCount = 3;
	private UIHudAdminAbuseGamePlaySpinView m_View; // 0xB0
	private bool m_EntryAnimationPending; // 0xB8
	private bool m_IsSpinning; // 0xB9
	private float m_SpinEndTime; // 0xBC
	private GAJABOPEOGC m_SelectedSkillInfo; // 0xC0
	private POJCIMBAGHL m_SelectedBuff; // 0xC8
	private GEEPPNFKBFO m_SelectedReward; // 0xD0
	private JBLCLFCNFAK m_SelectedParamPreset; // 0xD8
	private int m_SelectedDuration; // 0xE0
	private Nullable<int> m_SelectedRewardDuration; // 0xE4
	private KCJACPDJNPE m_SelectedTarget; // 0xEC
	private ResourceID m_SelectedSkillIcon; // 0xF0
	private GameObject[] m_PickUpSlots; // 0xF8
	private readonly List<GEEPPNFKBFO> m_ShowRewardConfigs; // 0x100
	private readonly List<PIGKOBJBJMP> m_ShowPickUpConfigs; // 0x108
	private readonly List<UIStandardItemMiniController> m_RewardItems; // 0x110
	private readonly List<UIHudAdminAbuseGamePlayPickupItemController> m_GridPickUpItems; // 0x118
	private readonly List<UIHudAdminAbuseGamePlayPickupItemController> m_SlotPickUpItems; // 0x120

	// Methods

	// RVA: 0x1AAA8B4 Offset: 0x1AAA8B4 VA: 0x1AAA8B4
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AAA960 Offset: 0x1AAA960 VA: 0x1AAA960 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1AAAED0 Offset: 0x1AAAED0 VA: 0x1AAAED0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1AAB5CC Offset: 0x1AAB5CC VA: 0x1AAB5CC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1AAB69C Offset: 0x1AAB69C VA: 0x1AAB69C Slot: 62
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1AAC278 Offset: 0x1AAC278 VA: 0x1AAC278 Slot: 63
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1AAC2D8 Offset: 0x1AAC2D8 VA: 0x1AAC2D8 Slot: 56
	protected override void OnPanelShow() { }

	// RVA: 0x1AAC434 Offset: 0x1AAC434 VA: 0x1AAC434
	private void LateUpdate() { }

	// RVA: 0x1AAC630 Offset: 0x1AAC630 VA: 0x1AAC630 Slot: 57
	protected override void OnPanelHide() { }

	// RVA: 0x1AAC76C Offset: 0x1AAC76C VA: 0x1AAC76C
	private void OnDetailRefreshBtnClick() { }

	// RVA: 0x1AAC884 Offset: 0x1AAC884 VA: 0x1AAC884
	private void OnTargetRefreshBtnClick() { }

	// RVA: 0x1AAC99C Offset: 0x1AAC99C VA: 0x1AAC99C
	private void OnSpinAllBtnClick() { }

	// RVA: 0x1AACC24 Offset: 0x1AACC24 VA: 0x1AACC24
	private void OnStopBtnClick() { }

	// RVA: 0x1AAC5C0 Offset: 0x1AAC5C0 VA: 0x1AAC5C0
	private void StopSpin(bool playAnimation) { }

	// RVA: 0x1AAB0DC Offset: 0x1AAB0DC VA: 0x1AAB0DC
	private void RefreshSpinBtnState() { }

	// RVA: 0x1AABF1C Offset: 0x1AABF1C VA: 0x1AABF1C
	private bool PlayRefreshAllAnimation(bool playAnimation) { }

	// RVA: 0x1AAB2EC Offset: 0x1AAB2EC VA: 0x1AAB2EC
	private void RefreshAll() { }

	// RVA: 0x1AABD68 Offset: 0x1AABD68 VA: 0x1AABD68
	private void SaveSpinState() { }

	// RVA: 0x1AACCDC Offset: 0x1AACCDC VA: 0x1AACCDC
	private bool IsSelectedSkillCurrent(AFDNBPBJHOH manager) { }

	// RVA: 0x1AACEF0 Offset: 0x1AACEF0 VA: 0x1AACEF0
	private void OnExecuteBtnClick() { }

	// RVA: 0x1AADB38 Offset: 0x1AADB38 VA: 0x1AADB38
	private static bool RequiresPayload(IGODHBIMNNH skillType) { }

	// RVA: 0x1AAD580 Offset: 0x1AAD580 VA: 0x1AAD580
	private object BuildPayload(IGODHBIMNNH skillType) { }

	// RVA: 0x1AACD90 Offset: 0x1AACD90 VA: 0x1AACD90
	private void RefreshEvent() { }

	// RVA: 0x1AAB880 Offset: 0x1AAB880 VA: 0x1AAB880
	private void RefreshDetail() { }

	// RVA: 0x1AAB364 Offset: 0x1AAB364 VA: 0x1AAB364
	private void RefreshDetailResult() { }

	// RVA: 0x1AAE7F4 Offset: 0x1AAE7F4 VA: 0x1AAE7F4
	private bool RefreshPickUps() { }

	// RVA: 0x1AAEEE4 Offset: 0x1AAEEE4 VA: 0x1AAEEE4
	private bool RefreshRewards() { }

	// RVA: 0x1AAF3B4 Offset: 0x1AAF3B4 VA: 0x1AAF3B4
	private UIStandardItemMiniController GetRewardItem(int index) { }

	// RVA: 0x1AADF58 Offset: 0x1AADF58 VA: 0x1AADF58
	private void ApplyBuffDetail(AFDNBPBJHOH manager, POJCIMBAGHL buffConfig, bool isChangeShape, POJCIMBAGHL previousBuff, int previousDuration) { }

	// RVA: 0x1AAE43C Offset: 0x1AAE43C VA: 0x1AAE43C
	private void RefreshRewardDetail(AFDNBPBJHOH manager, GEEPPNFKBFO previousReward) { }

	// RVA: 0x1AAE69C Offset: 0x1AAE69C VA: 0x1AAE69C
	private void RefreshEventRewardDetail(AFDNBPBJHOH manager, string durationConfigKey, string fallbackDurations, GEEPPNFKBFO previousReward, Nullable<int> previousRewardDuration) { }

	// RVA: 0x1AAE4F4 Offset: 0x1AAE4F4 VA: 0x1AAE4F4
	private void RefreshPresetParamDetail(AFDNBPBJHOH manager, IGODHBIMNNH skillType, JBLCLFCNFAK previousPreset) { }

	// RVA: 0x1AAFC20 Offset: 0x1AAFC20 VA: 0x1AAFC20
	private static JBLCLFCNFAK RandomPresetBySkillType(AFDNBPBJHOH manager, IGODHBIMNNH skillType, JBLCLFCNFAK previousPreset) { }

	// RVA: 0x1AAFE38 Offset: 0x1AAFE38 VA: 0x1AAFE38
	private static bool HasSamePresetDetail(JBLCLFCNFAK config, JBLCLFCNFAK previousPreset) { }

	// RVA: 0x1AAF9A0 Offset: 0x1AAF9A0 VA: 0x1AAF9A0
	private static Nullable<int> RandomEventDuration(AFDNBPBJHOH manager, string configKey, string fallbackDurations, Nullable<int> previousDuration) { }

	// RVA: 0x1AB0014 Offset: 0x1AB0014 VA: 0x1AB0014
	private static void ParseDurations(string raw, List<int> result) { }

	// RVA: 0x1AAF5B0 Offset: 0x1AAF5B0 VA: 0x1AAF5B0
	private void ApplyDurationDisplay(int durationSec, bool zeroIsPermanent) { }

	// RVA: 0x1AAF810 Offset: 0x1AAF810 VA: 0x1AAF810
	private static string BuildRewardDescription(GEEPPNFKBFO rewardConfig) { }

	// RVA: 0x1AADE44 Offset: 0x1AADE44 VA: 0x1AADE44
	private static string BuildBombDescription(NLFBGKKJJOD paramData) { }

	// RVA: 0x1AADBD8 Offset: 0x1AADBD8 VA: 0x1AADBD8
	private static string BuildPickUpDescription(NLFBGKKJJOD paramData) { }

	// RVA: 0x1AB01C8 Offset: 0x1AB01C8 VA: 0x1AB01C8
	private static string GetItemName(int itemId) { }

	// RVA: 0x1AABC58 Offset: 0x1AABC58 VA: 0x1AABC58
	private void RefreshTarget() { }

	// RVA: 0x1AAB4DC Offset: 0x1AAB4DC VA: 0x1AAB4DC
	private void ApplyTargetDisplay() { }

	// RVA: 0x1AB02D4 Offset: 0x1AB02D4 VA: 0x1AB02D4
	public void .ctor() { }

	// RVA: 0x1AB0540 Offset: 0x1AB0540 VA: 0x1AB0540
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1AB0548 Offset: 0x1AB0548 VA: 0x1AB0548
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1AB0550 Offset: 0x1AB0550 VA: 0x1AB0550
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1AB0558 Offset: 0x1AB0558 VA: 0x1AB0558
	public void <>iFixBaseProxy_OnPanelShow() { }

	// RVA: 0x1AB05AC Offset: 0x1AB05AC VA: 0x1AB05AC
	public void <>iFixBaseProxy_OnPanelHide() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass44_0 // TypeDefIndex: 15759
{

	// Fields
	public UIHudAdminAbuseGamePlaySpinController <>4__this; // 0x10
	public NJNJIKMMBGK executionConfig; // 0x18
	public string targetText; // 0x20
	public string executionDetail; // 0x28
	public FNOPAFHGCEC ctx; // 0x30

	// Methods

	// RVA: 0x1AAD578 Offset: 0x1AAD578 VA: 0x1AAD578
	public void .ctor() { }

	// RVA: 0x1AB0600 Offset: 0x1AB0600 VA: 0x1AB0600
	internal void <OnExecuteBtnClick>b__0(GDCEBPEOFIK result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass51_0 // TypeDefIndex: 15760
{

	// Fields
	public BaseItemInfo itemInfo; // 0x10
	public UIStandardItemMiniController rewardItem; // 0x18

	// Methods

	// RVA: 0x1AAF3AC Offset: 0x1AAF3AC VA: 0x1AAF3AC
	public void .ctor() { }

	// RVA: 0x1AB0810 Offset: 0x1AB0810 VA: 0x1AB0810
	internal void <RefreshRewards>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass57_0 // TypeDefIndex: 15761
{

	// Fields
	public IGODHBIMNNH skillType; // 0x10
	public JBLCLFCNFAK previousPreset; // 0x18

	// Methods

	// RVA: 0x1AAFE30 Offset: 0x1AAFE30 VA: 0x1AAFE30
	public void .ctor() { }

	// RVA: 0x1AB08CC Offset: 0x1AB08CC VA: 0x1AB08CC
	internal bool <RandomPresetBySkillType>b__0(JBLCLFCNFAK config) { }

	// RVA: 0x1AB08F8 Offset: 0x1AB08F8 VA: 0x1AB08F8
	internal bool <RandomPresetBySkillType>b__1(JBLCLFCNFAK config) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass59_0 // TypeDefIndex: 15762
{

	// Fields
	public Nullable<int> previousDuration; // 0x10

	// Methods

	// RVA: 0x1AB000C Offset: 0x1AB000C VA: 0x1AB000C
	public void .ctor() { }

	// RVA: 0x1AB091C Offset: 0x1AB091C VA: 0x1AB091C
	internal bool <RandomEventDuration>b__0(int duration) { }
}
