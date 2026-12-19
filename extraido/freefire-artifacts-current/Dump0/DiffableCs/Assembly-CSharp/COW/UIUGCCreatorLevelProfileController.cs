// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCCreatorLevelProfileController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23678
{

	// Fields
	private UIUGCCreatorLevelProfileView m_View; // 0xF0
	private UIModelCraftlandProfile m_ModelCraftlandProfile; // 0xF8
	private UIModelProfile m_ModelProfile; // 0x100
	private UIModelSceneEdit m_ModelSceneEdit; // 0x108
	private readonly List<UIUGCCreatorLevelProfileItemController> m_LevelItemList; // 0x110
	private readonly List<UIUGCCreatorLevelProfileAbilityItemController> m_AbilityItemList; // 0x118
	private readonly List<UIUGCCreatorLevelProfileAbilityItemController> m_PlatformItemList; // 0x120
	private uint m_CurrentLevel; // 0x128
	private uint m_SelectedLevel; // 0x12C
	private UIClickMask m_ClickMask; // 0x130
	private CraftlandCreatorStats m_DisplayCreatorStats; // 0x138
	private bool m_IsSelfCreatorData; // 0x140
	private bool m_IsWaitingCreatorDataByAccountId; // 0x141
	private ulong m_WaitingCreatorAccountId; // 0x148
	private UIUGCCreatorLevelIconController m_CreatorLevelIconCtrl; // 0x150
	private UIStandardItemMiniController m_ItemCtrl; // 0x158

	// Methods

	// RVA: 0x4084334 Offset: 0x4084334 VA: 0x4084334
	public static ResourceID GetResourceID() { }

	// RVA: 0x40843E8 Offset: 0x40843E8 VA: 0x40843E8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x40848FC Offset: 0x40848FC VA: 0x40848FC Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x4084B0C Offset: 0x4084B0C VA: 0x4084B0C
	private void RefreshBGCDN() { }

	// RVA: 0x4084D3C Offset: 0x4084D3C VA: 0x4084D3C
	private void OnBtnCloseClick() { }

	// RVA: 0x4084DA0 Offset: 0x4084DA0 VA: 0x4084DA0
	private void OnHelpBtnClick() { }

	// RVA: 0x4084FE4 Offset: 0x4084FE4 VA: 0x4084FE4
	private void OnExpHelpBtnClick() { }

	// RVA: 0x4085210 Offset: 0x4085210 VA: 0x4085210
	private void OnSettingClick() { }

	// RVA: 0x40855CC Offset: 0x40855CC VA: 0x40855CC
	private void OnSetNameOffClick() { }

	// RVA: 0x4085680 Offset: 0x4085680 VA: 0x4085680
	private void RefreshLevelTable(WorkShopCreatorLevel workShopCreatorLevel, bool refresh = false) { }

	// RVA: 0x40866D4 Offset: 0x40866D4 VA: 0x40866D4
	private void RefreshRewardRedPoints() { }

	// RVA: 0x4086104 Offset: 0x4086104 VA: 0x4086104
	private void RefreshRewardItem(WorkShopCreatorLevel workShopCreatorLevel) { }

	// RVA: 0x4086BBC Offset: 0x4086BBC VA: 0x4086BBC
	private void RefreshAbilityGrid() { }

	// RVA: 0x4087178 Offset: 0x4087178 VA: 0x4087178
	private void RefreshPlatformGrid() { }

	// RVA: 0x4087700 Offset: 0x4087700 VA: 0x4087700
	private void RefreshLevelState() { }

	// RVA: 0x4087AE8 Offset: 0x4087AE8 VA: 0x4087AE8
	private void RefreshLevelDisplay() { }

	// RVA: 0x4087D28 Offset: 0x4087D28 VA: 0x4087D28
	private void OnLevelItemClick(uint level) { }

	// RVA: 0x4085514 Offset: 0x4085514 VA: 0x4085514
	private void RefreshNameToggle() { }

	// RVA: 0x4084C60 Offset: 0x4084C60 VA: 0x4084C60
	private void SetDisplayCreatorData(CraftlandCreatorStats creatorStats, bool isSelfCreatorData) { }

	// RVA: 0x4087FA0 Offset: 0x4087FA0 VA: 0x4087FA0
	public void RequestAndShowCreatorDataByAccountId(ulong accountId) { }

	// RVA: 0x4087E60 Offset: 0x4087E60 VA: 0x4087E60
	private void ApplyDisplayIdentityState() { }

	// RVA: 0x4085448 Offset: 0x4085448 VA: 0x4085448
	private WorkShopCreatorLevel GetDisplayCurrentWorkshopCreatorInfo() { }

	// RVA: 0x4088250 Offset: 0x4088250 VA: 0x4088250
	private uint GetDisplayCurrentLevel() { }

	// RVA: 0x4086004 Offset: 0x4086004 VA: 0x4086004
	private bool IsDisplayLevelUnlock(uint level) { }

	// RVA: 0x4086084 Offset: 0x4086084 VA: 0x4086084
	private long GetDisplayLevelUnlockTime(uint level) { }

	// RVA: 0x4086990 Offset: 0x4086990 VA: 0x4086990
	private bool IsDisplayAwardedLevel(uint level) { }

	// RVA: 0x4086A54 Offset: 0x4086A54 VA: 0x4086A54
	private bool CanDisplayClaimAwardedLevel(uint level) { }

	// RVA: 0x40882C8 Offset: 0x40882C8 VA: 0x40882C8
	private int ComparePrivilegeWeight(WorkshopCreatorPrivilegeWarp a, WorkshopCreatorPrivilegeWarp b) { }

	// RVA: 0x40883A0 Offset: 0x40883A0 VA: 0x40883A0
	private void DisposeLevelItemCache() { }

	// RVA: 0x40886D8 Offset: 0x40886D8 VA: 0x40886D8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4088744 Offset: 0x4088744 VA: 0x4088744 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4088A70 Offset: 0x4088A70 VA: 0x4088A70 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4088B5C Offset: 0x4088B5C VA: 0x4088B5C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4088C68 Offset: 0x4088C68 VA: 0x4088C68
	private void <RefreshRewardItem>b__27_0() { }

	// RVA: 0x4088CEC Offset: 0x4088CEC VA: 0x4088CEC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4088CF4 Offset: 0x4088CF4 VA: 0x4088CF4
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x4088CFC Offset: 0x4088CFC VA: 0x4088CFC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23677
{

	// Fields
	public static readonly UIUGCCreatorLevelProfileController.<>c <>9; // 0x0
	public static Action <>9__21_0; // 0x8

	// Methods

	// RVA: 0x4088D04 Offset: 0x4088D04 VA: 0x4088D04
	private static void .cctor() { }

	// RVA: 0x4088D68 Offset: 0x4088D68 VA: 0x4088D68
	public void .ctor() { }

	// RVA: 0x4088D70 Offset: 0x4088D70 VA: 0x4088D70
	internal void <OnHelpBtnClick>b__21_0() { }
}
