// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIAchievementMainItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 14733
{

	// Fields
	private uint m_AchievementId; // 0xC8
	private UIAchievementMainItemView m_View; // 0xD0
	private UIModelAchievement m_Model; // 0xD8
	private bool m_IsNewCompletedAchievement; // 0xE0
	private bool m_IsSpecialPageEgg; // 0xE1
	private GameObject m_GlowEffect; // 0xE8
	private Animation m_NewGainAnim; // 0xF0
	private uint m_UIFXType; // 0xF8
	private const uint NEW_PLAYER_EXPLORE_ACHIEVEMENT_ID = 32013;

	// Methods

	// RVA: 0x16FA1F0 Offset: 0x16FA1F0 VA: 0x16FA1F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x16FA294 Offset: 0x16FA294 VA: 0x16FA294 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x16FA5BC Offset: 0x16FA5BC VA: 0x16FA5BC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x16FA6C8 Offset: 0x16FA6C8 VA: 0x16FA6C8 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x16FB880 Offset: 0x16FB880 VA: 0x16FB880
	private void RefreshNewPlayerExploreAchievementIcon() { }

	// RVA: 0x16FBA08 Offset: 0x16FBA08 VA: 0x16FBA08
	public void SkipAnim() { }

	// RVA: 0x16FA028 Offset: 0x16FA028 VA: 0x16FA028
	public void ResetAnim() { }

	// RVA: 0x16FA0F8 Offset: 0x16FA0F8 VA: 0x16FA0F8
	public void PlayAnim() { }

	// RVA: 0x16FB770 Offset: 0x16FB770 VA: 0x16FB770
	private void PlayNewCompletedAnim() { }

	// RVA: 0x16FBABC Offset: 0x16FBABC VA: 0x16FBABC Slot: 57
	public override void OnItemBtnClick() { }

	// RVA: 0x16FBEA4 Offset: 0x16FBEA4 VA: 0x16FBEA4
	private void OnEggAchievementBtnClick() { }

	// RVA: 0x16FB608 Offset: 0x16FB608 VA: 0x16FB608
	private bool IsSpecialPageEggOpen() { }

	// RVA: 0x16FB688 Offset: 0x16FB688 VA: 0x16FB688
	private bool IsCurrentSeasonYearAchievement() { }

	// RVA: 0x16FBCC8 Offset: 0x16FBCC8 VA: 0x16FBCC8
	private bool ShowNotOpenSpecialPageEggTips() { }

	// RVA: 0x16FBF9C Offset: 0x16FBF9C VA: 0x16FBF9C
	private string GetOpenedUncompletedEggTipKey() { }

	// RVA: 0x16FC078 Offset: 0x16FC078 VA: 0x16FC078 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x16FC280 Offset: 0x16FC280 VA: 0x16FC280 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x16FC334 Offset: 0x16FC334 VA: 0x16FC334
	public void .ctor() { }

	// RVA: 0x16FC33C Offset: 0x16FC33C VA: 0x16FC33C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x16FC344 Offset: 0x16FC344 VA: 0x16FC344
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x16FC34C Offset: 0x16FC34C VA: 0x16FC34C
	public void <>iFixBaseProxy_OnItemBtnClick() { }
}
