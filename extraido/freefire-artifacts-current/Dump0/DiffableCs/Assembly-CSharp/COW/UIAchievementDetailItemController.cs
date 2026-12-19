// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIAchievementDetailItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 14721
{

	// Fields
	private const uint NEW_PLAYER_EXPLORE_ACHIEVEMENT_ID = 32013;
	private UIAchievementDetailItemView m_View; // 0xB0
	private List<UIStandardItemMiniController> m_AwardItemCtrlList; // 0xB8
	private const int MAX_AWARD_ITEMS_COUNT = 3;
	private AchievementEntryDesc m_EntryDesc; // 0xC0
	private UIModelAchievement m_Model; // 0xC8
	private bool m_IsFinal; // 0xD0
	private bool m_IsCurLevel; // 0xD1
	private bool m_IsNewCompletedAchievement; // 0xD2
	private GameObject m_GlowEffect; // 0xD8
	private uint m_UIFXType; // 0xE0

	// Methods

	// RVA: 0x16E8370 Offset: 0x16E8370 VA: 0x16E8370
	public static ResourceID GetResourceID() { }

	// RVA: 0x16E8414 Offset: 0x16E8414 VA: 0x16E8414 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x16E87A0 Offset: 0x16E87A0 VA: 0x16E87A0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x16E630C Offset: 0x16E630C VA: 0x16E630C
	public void SetViewData(AchievementEntryDesc entryDesc, AchievementEntryInfo entryInfo, bool isFinal, uint curLevel) { }

	// RVA: 0x16E88B4 Offset: 0x16E88B4 VA: 0x16E88B4
	private void RefreshUnlockRank(AchievementEntryDesc entryDesc, AchievementEntryInfo entryInfo, bool isCompleted) { }

	// RVA: 0x16E8C14 Offset: 0x16E8C14 VA: 0x16E8C14
	private void RefreshNewPlayerExploreAchievementRewardItem() { }

	// RVA: 0x16E91D0 Offset: 0x16E91D0 VA: 0x16E91D0
	private void OnBtnDescClick() { }

	// RVA: 0x16E92D8 Offset: 0x16E92D8 VA: 0x16E92D8
	private void OnBtnAwardClick() { }

	// RVA: 0x16E8164 Offset: 0x16E8164 VA: 0x16E8164
	public void PlayAnim() { }

	// RVA: 0x16E80D0 Offset: 0x16E80D0 VA: 0x16E80D0
	public void ShowArrow() { }

	// RVA: 0x16E93D8 Offset: 0x16E93D8 VA: 0x16E93D8
	private void SetScreenshotObjActive(bool isBefore) { }

	// RVA: 0x16E95A0 Offset: 0x16E95A0 VA: 0x16E95A0 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x16E98E4 Offset: 0x16E98E4 VA: 0x16E98E4 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x16E9998 Offset: 0x16E9998 VA: 0x16E9998
	public void .ctor() { }

	// RVA: 0x16E9A50 Offset: 0x16E9A50 VA: 0x16E9A50
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x16E9A58 Offset: 0x16E9A58 VA: 0x16E9A58
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 14719
{

	// Fields
	public AchievementEntryDesc entryDesc; // 0x10

	// Methods

	// RVA: 0x16E88AC Offset: 0x16E88AC VA: 0x16E88AC
	public void .ctor() { }

	// RVA: 0x16E9A60 Offset: 0x16E9A60 VA: 0x16E9A60
	internal bool <SetViewData>b__0(AchievementLevelInfo levelInfo) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 14720
{

	// Fields
	public AchievementEntryDesc entryDesc; // 0x10

	// Methods

	// RVA: 0x16E91C8 Offset: 0x16E91C8 VA: 0x16E91C8
	public void .ctor() { }

	// RVA: 0x16E9A90 Offset: 0x16E9A90 VA: 0x16E9A90
	internal bool <RefreshUnlockRank>b__0(AchievementLevelInfo info) { }
}
