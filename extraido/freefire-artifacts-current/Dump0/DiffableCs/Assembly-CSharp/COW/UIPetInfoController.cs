// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPetInfoController : UIPreviewNavigationController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 22966
{

	// Fields
	private UIPetView m_View; // 0x150
	private const string PET_RENAME_TAG = "PET_ITEM_NEW_TAG";
	private const string PET_ACTIVE_SKILL_GUIDE = "PET_ACTIVE_SKILL_GUIDE_{0}_{1}";
	private const string PET_SELECT_SKILL_TAG = "PET_SKILL_SELECT_TAG";
	private const string PET_FOOD_SUFFICIENT = "[FFB300FF]{0}[-]/{1}";
	private const string PET_FOOD_INSUFFICIENT = "[EF3030FF]{0}[-]/{1}";
	private const string PET_CARRY_GUIDE = "PET_CARRY_GUIDE";
	private const string PET_LEVELUP_GUIDE = "PET_LEVELUP_GUIDE";
	private const string PET_DISABLE_BEHAVIOUR_GUIDE = "PET_DISABLE_BEHAVIOUR_GUIDE";
	private const string m_IngameAutoHidePetToggleLogLabel = "IngameAutoHidePetToggle";
	private uint current_show_pet_id; // 0x158
	private uint current_show_skin_id; // 0x15C
	private UIModelPet m_PetModel; // 0x160
	private UIModelEvoPass m_ModelEvoPass; // 0x168
	private UIPetAvatar pet_avatar; // 0x170
	private Item current_use_food; // 0x178
	private int anim_start_level; // 0x180
	private int anim_start_exp; // 0x184
	private float anim_current_exp; // 0x188
	private int anim_end_exp; // 0x18C
	private int anim_current_level; // 0x190
	private bool anim_start_flag; // 0x194
	private float anim_speed; // 0x198
	private UIShowType Show_grid_flag; // 0x19C
	private uint max_feed_count; // 0x1A0
	private uint next_level_feed_count; // 0x1A4
	private UIPetNormalGridController m_normalGridController; // 0x1A8
	private UIPetSkillGridController m_skillGridController; // 0x1B0
	private UICommonGuideController m_PetLevelUpGuide; // 0x1B8
	private UICommonGuideController m_PetCarryGuide; // 0x1C0
	private UICommonGuideController m_PetDisableGuide; // 0x1C8
	private bool m_BuyPetFootWaitStoreRes; // 0x1D0
	private bool m_BuyPetWaitStoreRes; // 0x1D1
	private int m_GuideStep; // 0x1D4
	private UIModelLoadout m_ModelLoadout; // 0x1D8
	private uint PassInPetId; // 0x1E0
	private Coroutine m_ProgressBarCoroutine; // 0x1E8
	private UIUtils.ScreenshotType m_CurrentScreenshotType; // 0x1F0
	private float m_TimePhase; // 0x1F4
	private uint m_DelayCallID; // 0x1F8
	private bool m_ForbidEsc; // 0x1FC

	// Methods

	// RVA: 0x3D45B48 Offset: 0x3D45B48 VA: 0x3D45B48 Slot: 122
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D45C68 Offset: 0x3D45C68 VA: 0x3D45C68 Slot: 121
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D48CC8 Offset: 0x3D48CC8 VA: 0x3D48CC8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D48D74 Offset: 0x3D48D74 VA: 0x3D48D74 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D4A508 Offset: 0x3D4A508 VA: 0x3D4A508
	private void OnActionBtnClick() { }

	// RVA: 0x3D4A7F0 Offset: 0x3D4A7F0 VA: 0x3D4A7F0
	private void OnSkinBtnClick() { }

	// RVA: 0x3D4AA74 Offset: 0x3D4AA74 VA: 0x3D4AA74
	private void OnSkillBtnClick() { }

	// RVA: 0x3D49E9C Offset: 0x3D49E9C VA: 0x3D49E9C
	private void SetTitleBtnState(UIShowType type) { }

	// RVA: 0x3D4AC78 Offset: 0x3D4AC78 VA: 0x3D4AC78
	private void PlayAnimation(UipetActionPlayContext param) { }

	// RVA: 0x3D4B278 Offset: 0x3D4B278 VA: 0x3D4B278
	private void ChangeSkin(CSSharedItemData ctx) { }

	// RVA: 0x3D4B2F0 Offset: 0x3D4B2F0 VA: 0x3D4B2F0
	private void ChangeSelectSkill(CSSharedItemData ctx) { }

	// RVA: 0x3D4AE60 Offset: 0x3D4AE60 VA: 0x3D4AE60
	private void RefreshInfoContainer(CSSharedItemData inventoryItem) { }

	// RVA: 0x3D4B35C Offset: 0x3D4B35C VA: 0x3D4B35C
	private void SetPetNameInfoBg(uint rare) { }

	// RVA: 0x3D4B53C Offset: 0x3D4B53C VA: 0x3D4B53C
	private Color GetPetNameInfoBgColor(uint rare) { }

	// RVA: 0x3D4B658 Offset: 0x3D4B658 VA: 0x3D4B658
	private void RefreshPriviewUIShow(int index) { }

	// RVA: 0x3D4B6E4 Offset: 0x3D4B6E4 VA: 0x3D4B6E4
	protected void HighLightItem(int itemIndex, UIEasyList grid, bool needClick = false, bool showTips = false) { }

	// RVA: 0x3D4B918 Offset: 0x3D4B918 VA: 0x3D4B918
	private void UpdatePetPanelContainer() { }

	// RVA: 0x3D4BB00 Offset: 0x3D4BB00 VA: 0x3D4BB00 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3D4BB64 Offset: 0x3D4BB64 VA: 0x3D4BB64
	private void RefreshPetList() { }

	// RVA: 0x3D4BF10 Offset: 0x3D4BF10 VA: 0x3D4BF10
	private void OnBuyPetClick() { }

	// RVA: 0x3D48848 Offset: 0x3D48848 VA: 0x3D48848
	private void BuyPet() { }

	// RVA: 0x3D47B84 Offset: 0x3D47B84 VA: 0x3D47B84
	public void CheckNewTag(int id) { }

	// RVA: 0x3D4A77C Offset: 0x3D4A77C VA: 0x3D4A77C
	private void ResetItemInfoShow() { }

	// RVA: 0x3D4C0D8 Offset: 0x3D4C0D8 VA: 0x3D4C0D8
	private void GotoPet(int petId) { }

	// RVA: 0x3D4C3D0 Offset: 0x3D4C3D0 VA: 0x3D4C3D0
	private void RefreshDownLoadState(bool isReady) { }

	// RVA: 0x3D4ABFC Offset: 0x3D4ABFC VA: 0x3D4ABFC
	private void SetSelectBtnShow(bool isSelect) { }

	// RVA: 0x3D4C458 Offset: 0x3D4C458 VA: 0x3D4C458
	private void RecoverLevelUpBtnState() { }

	[IDTag(1)]
	// RVA: 0x3D4C4BC Offset: 0x3D4C4BC VA: 0x3D4C4BC
	private void RefreshPetInfoPanel(uint petId, uint skinId) { }

	[IDTag(0)]
	// RVA: 0x3D47D10 Offset: 0x3D47D10 VA: 0x3D47D10
	private void RefreshPetInfoPanel(object[] param) { }

	// RVA: 0x3D479E8 Offset: 0x3D479E8 VA: 0x3D479E8
	private void ShowGridInfoList(PetConfigInfo config, bool selectByInfoIfNeed = true) { }

	// RVA: 0x3D47660 Offset: 0x3D47660 VA: 0x3D47660
	private void RefreshPetExpLabel(PetLevelUpNtf data) { }

	// RVA: 0x3D4C72C Offset: 0x3D4C72C VA: 0x3D4C72C
	private void RefreshMyPetInfoComponent(bool showFlag) { }

	// RVA: 0x3D476F0 Offset: 0x3D476F0 VA: 0x3D476F0
	private void RefreshMyPetFoodComponent() { }

	// RVA: 0x3D4CA14 Offset: 0x3D4CA14 VA: 0x3D4CA14
	private void UpdateProgressBar(int exp_own, int exp_lvUp) { }

	// RVA: 0x3D4E49C Offset: 0x3D4E49C VA: 0x3D4E49C
	private void TryStopProgressBarCoroutine() { }

	// RVA: 0x3D4E144 Offset: 0x3D4E144 VA: 0x3D4E144
	private void UpdateProgressBarAnim(int exp_old, int exp_own, int start_lv, int end_lv) { }

	// RVA: 0x3D4C958 Offset: 0x3D4C958 VA: 0x3D4C958
	private void StopProgressBarAnim() { }

	[IteratorStateMachine]
	// RVA: 0x3D4E600 Offset: 0x3D4E600 VA: 0x3D4E600
	private IEnumerator ProgressBarAnimation() { }

	// RVA: 0x3D4E524 Offset: 0x3D4E524 VA: 0x3D4E524
	private void CheckMaxLevel(int newLevel) { }

	// RVA: 0x3D46CB4 Offset: 0x3D46CB4 VA: 0x3D46CB4
	private void UpdateSelectBtn() { }

	// RVA: 0x3D4CFFC Offset: 0x3D4CFFC VA: 0x3D4CFFC
	private void ShowActionList(List<PetActionData> dataList, bool selectByInfoIfNeed) { }

	// RVA: 0x3D4D468 Offset: 0x3D4D468 VA: 0x3D4D468
	private void ShowSkinList(List<PetSkinData> dataList, bool selectByInfoIfNeed) { }

	// RVA: 0x3D4DECC Offset: 0x3D4DECC VA: 0x3D4DECC
	private void ShowCurrentSkillInfo(PetInfo pet_info) { }

	// RVA: 0x3D4DA78 Offset: 0x3D4DA78 VA: 0x3D4DA78
	private void ShowSkillList() { }

	// RVA: 0x3D4E734 Offset: 0x3D4E734 VA: 0x3D4E734 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D4EDB8 Offset: 0x3D4EDB8 VA: 0x3D4EDB8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3D4EE1C Offset: 0x3D4EE1C VA: 0x3D4EE1C Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3D46818 Offset: 0x3D46818 VA: 0x3D46818
	private void OnShow() { }

	// RVA: 0x3D4EF70 Offset: 0x3D4EF70 VA: 0x3D4EF70 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x3D4F034 Offset: 0x3D4F034 VA: 0x3D4F034 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x3D4F0D8 Offset: 0x3D4F0D8 VA: 0x3D4F0D8
	private void StopBGM(object[] data) { }

	// RVA: 0x3D4F1F8 Offset: 0x3D4F1F8 VA: 0x3D4F1F8
	private uint GetEquipPetSkillID() { }

	// RVA: 0x3D4F2E4 Offset: 0x3D4F2E4 VA: 0x3D4F2E4
	private void OnCarryExpirePetClick() { }

	// RVA: 0x3D4F5A4 Offset: 0x3D4F5A4 VA: 0x3D4F5A4
	private void OnRestExpirePetClick() { }

	// RVA: 0x3D4F778 Offset: 0x3D4F778 VA: 0x3D4F778
	private void OnEvoPassGotoBtnClick() { }

	// RVA: 0x3D4F838 Offset: 0x3D4F838 VA: 0x3D4F838
	private void OnEvoPassTipClick() { }

	// RVA: 0x3D4F9CC Offset: 0x3D4F9CC VA: 0x3D4F9CC
	private void OnCarryStateClick() { }

	// RVA: 0x3D4FD80 Offset: 0x3D4FD80 VA: 0x3D4FD80
	private void OnRenameClick() { }

	// RVA: 0x3D4FEA0 Offset: 0x3D4FEA0 VA: 0x3D4FEA0
	private void OnFeedPetLevelUpClick() { }

	// RVA: 0x3D4796C Offset: 0x3D4796C VA: 0x3D4796C
	private void SetFeedButtonClickState(bool state) { }

	// RVA: 0x3D50300 Offset: 0x3D50300 VA: 0x3D50300
	private void OnBuyPetFoodClick() { }

	// RVA: 0x3D4847C Offset: 0x3D4847C VA: 0x3D4847C
	private void BuyPetFoot() { }

	// RVA: 0x3D4A160 Offset: 0x3D4A160 VA: 0x3D4A160
	private void RefreshIngameAutoHidePetToggleStatus() { }

	// RVA: 0x3D5040C Offset: 0x3D5040C VA: 0x3D5040C
	private void OnIngameAutoHidePetToggleClick() { }

	// RVA: 0x3D4E2C0 Offset: 0x3D4E2C0 VA: 0x3D4E2C0
	private uint CalPetLevelUpFeedCount() { }

	// RVA: 0x3D505A4 Offset: 0x3D505A4 VA: 0x3D505A4
	private bool IsPetMaxLevel() { }

	// RVA: 0x3D5063C Offset: 0x3D5063C VA: 0x3D5063C Slot: 119
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x3D5071C Offset: 0x3D5071C VA: 0x3D5071C Slot: 120
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x3D5078C Offset: 0x3D5078C VA: 0x3D5078C
	private void OnShareBtnClick() { }

	// RVA: 0x3D50958 Offset: 0x3D50958 VA: 0x3D50958 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x3D50AF8 Offset: 0x3D50AF8 VA: 0x3D50AF8 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x3D50CE8 Offset: 0x3D50CE8 VA: 0x3D50CE8
	private void OnShowPetClick() { }

	// RVA: 0x3D50E30 Offset: 0x3D50E30 VA: 0x3D50E30 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x3D50E98 Offset: 0x3D50E98 VA: 0x3D50E98 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x3D50EF8 Offset: 0x3D50EF8 VA: 0x3D50EF8 Slot: 99
	protected override FrontEndPreviewComponent GetFrontEndPreviewComponent() { }

	// RVA: 0x3D50F94 Offset: 0x3D50F94 VA: 0x3D50F94
	private void OnLoveNodeClick() { }

	// RVA: 0x3D4CAD4 Offset: 0x3D4CAD4 VA: 0x3D4CAD4
	private void RefreshLoveNode() { }

	// RVA: 0x3D4662C Offset: 0x3D4662C VA: 0x3D4662C
	private void OnLoveNodeChanged(uint petid) { }

	// RVA: 0x3D510EC Offset: 0x3D510EC VA: 0x3D510EC
	private uint GetSortScore(PetInfo target, PetInfo temp) { }

	// RVA: 0x3D51294 Offset: 0x3D51294 VA: 0x3D51294
	private int SortPetInfoList(PetInfo a, PetInfo b) { }

	// RVA: 0x3D4A22C Offset: 0x3D4A22C VA: 0x3D4A22C
	private void RefreshExpireTime() { }

	// RVA: 0x3D4C6A4 Offset: 0x3D4C6A4 VA: 0x3D4C6A4
	private void RefreshEvopassTip() { }

	// RVA: 0x3D5133C Offset: 0x3D5133C VA: 0x3D5133C Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x3D5139C Offset: 0x3D5139C VA: 0x3D5139C
	private bool IsPetEquipGuideNeeded() { }

	// RVA: 0x3D5147C Offset: 0x3D5147C VA: 0x3D5147C
	private void UpdatePetLoadoutGuideToNextStep(EGuidePetAndLoadout step) { }

	// RVA: 0x3D4CCD8 Offset: 0x3D4CCD8 VA: 0x3D4CCD8
	private void ShowPetEquipGuide(PetInfo info) { }

	// RVA: 0x3D4692C Offset: 0x3D4692C VA: 0x3D4692C
	private void TryShowActiveSkillGuide() { }

	// RVA: 0x3D51568 Offset: 0x3D51568 VA: 0x3D51568
	private bool IsNeededActiveSkillGuide() { }

	// RVA: 0x3D4A474 Offset: 0x3D4A474 VA: 0x3D4A474
	private void TryShowDisableBehaviourGuide() { }

	[IteratorStateMachine]
	// RVA: 0x3D5174C Offset: 0x3D5174C VA: 0x3D5174C
	private IEnumerator DisableBehaviourGuideCoroutine() { }

	// RVA: 0x3D51800 Offset: 0x3D51800 VA: 0x3D51800
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3D51820 Offset: 0x3D51820 VA: 0x3D51820
	private bool <OnDataChanged>b__38_0(PetInfo temp) { }

	[CompilerGenerated]
	// RVA: 0x3D51844 Offset: 0x3D51844 VA: 0x3D51844
	private bool <OnActionBtnClick>b__41_0(PetInfo temp) { }

	[CompilerGenerated]
	// RVA: 0x3D51868 Offset: 0x3D51868 VA: 0x3D51868
	private bool <OnSkinBtnClick>b__42_0(PetInfo temp) { }

	[CompilerGenerated]
	// RVA: 0x3D5188C Offset: 0x3D5188C VA: 0x3D5188C
	private bool <OnSkillBtnClick>b__43_0(PetInfo temp) { }

	[CompilerGenerated]
	// RVA: 0x3D518B0 Offset: 0x3D518B0 VA: 0x3D518B0
	private bool <UpdatePetPanelContainer>b__53_0(PetInfo temp) { }

	[CompilerGenerated]
	// RVA: 0x3D518D4 Offset: 0x3D518D4 VA: 0x3D518D4
	private bool <RefreshPetList>b__55_0(PetInfo temp) { }

	[CompilerGenerated]
	// RVA: 0x3D518F8 Offset: 0x3D518F8 VA: 0x3D518F8
	private bool <OnCarryExpirePetClick>b__89_0(PetInfo temp) { }

	[CompilerGenerated]
	// RVA: 0x3D5191C Offset: 0x3D5191C VA: 0x3D5191C
	private bool <OnRestExpirePetClick>b__90_0(PetInfo temp) { }

	[CompilerGenerated]
	// RVA: 0x3D51940 Offset: 0x3D51940 VA: 0x3D51940
	private bool <OnCarryStateClick>b__93_0(PetInfo temp) { }

	[CompilerGenerated]
	// RVA: 0x3D51964 Offset: 0x3D51964 VA: 0x3D51964
	private bool <OnFeedPetLevelUpClick>b__95_0(PetInfo temp) { }

	[CompilerGenerated]
	// RVA: 0x3D51988 Offset: 0x3D51988 VA: 0x3D51988
	private bool <OnLoveNodeClick>b__115_0(PetInfo item) { }

	[CompilerGenerated]
	// RVA: 0x3D519AC Offset: 0x3D519AC VA: 0x3D519AC
	private bool <RefreshLoveNode>b__116_0(PetInfo item) { }

	[CompilerGenerated]
	// RVA: 0x3D519D0 Offset: 0x3D519D0 VA: 0x3D519D0
	private void <OnLoveNodeChanged>b__117_0() { }

	[CompilerGenerated]
	// RVA: 0x3D519FC Offset: 0x3D519FC VA: 0x3D519FC
	private bool <RefreshExpireTime>b__121_0(PetInfo x) { }

	[CompilerGenerated]
	// RVA: 0x3D51A20 Offset: 0x3D51A20 VA: 0x3D51A20
	private void <ShowPetEquipGuide>b__127_0() { }

	// RVA: 0x3D51A28 Offset: 0x3D51A28 VA: 0x3D51A28
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D51A30 Offset: 0x3D51A30 VA: 0x3D51A30
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3D51A38 Offset: 0x3D51A38 VA: 0x3D51A38
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3D51A40 Offset: 0x3D51A40 VA: 0x3D51A40
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3D51A48 Offset: 0x3D51A48 VA: 0x3D51A48
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x3D51A50 Offset: 0x3D51A50 VA: 0x3D51A50
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x3D51A58 Offset: 0x3D51A58 VA: 0x3D51A58
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x3D51A60 Offset: 0x3D51A60 VA: 0x3D51A60
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x3D51A68 Offset: 0x3D51A68 VA: 0x3D51A68
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x3D51A70 Offset: 0x3D51A70 VA: 0x3D51A70
	public FrontEndPreviewComponent <>iFixBaseProxy_GetFrontEndPreviewComponent() { }

	// RVA: 0x3D51A78 Offset: 0x3D51A78 VA: 0x3D51A78
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum SortOrder // TypeDefIndex: 22955
{

	// Fields
	public int value__; // 0x0
	public const UIPetInfoController.SortOrder PetId = 0;
	public const UIPetInfoController.SortOrder OrderSource = 1;
	public const UIPetInfoController.SortOrder NotOwned = 2;
	public const UIPetInfoController.SortOrder Owned = 3;
	public const UIPetInfoController.SortOrder Star = 4;
	public const UIPetInfoController.SortOrder NewObtain = 5;
	public const UIPetInfoController.SortOrder Equip = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22956
{

	// Fields
	public static readonly UIPetInfoController.<>c <>9; // 0x0
	public static Action<string> <>9__57_0; // 0x8

	// Methods

	// RVA: 0x3D51A80 Offset: 0x3D51A80 VA: 0x3D51A80
	private static void .cctor() { }

	// RVA: 0x3D51AE4 Offset: 0x3D51AE4 VA: 0x3D51AE4
	public void .ctor() { }

	// RVA: 0x3D51AEC Offset: 0x3D51AEC VA: 0x3D51AEC
	internal void <BuyPet>b__57_0(string st) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass128_0 // TypeDefIndex: 22957
{

	// Fields
	public string targetString; // 0x10

	// Methods

	// RVA: 0x3D51B84 Offset: 0x3D51B84 VA: 0x3D51B84
	public void .ctor() { }

	// RVA: 0x3D51B8C Offset: 0x3D51B8C VA: 0x3D51B8C
	internal void <TryShowActiveSkillGuide>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass60_0 // TypeDefIndex: 22958
{

	// Fields
	public int petId; // 0x10

	// Methods

	// RVA: 0x3D51BFC Offset: 0x3D51BFC VA: 0x3D51BFC
	public void .ctor() { }

	// RVA: 0x3D51C04 Offset: 0x3D51C04 VA: 0x3D51C04
	internal bool <GotoPet>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass65_0 // TypeDefIndex: 22959
{

	// Fields
	public object[] param; // 0x10

	// Methods

	// RVA: 0x3D51C28 Offset: 0x3D51C28 VA: 0x3D51C28
	public void .ctor() { }

	// RVA: 0x3D51C30 Offset: 0x3D51C30 VA: 0x3D51C30
	internal bool <RefreshPetInfoPanel>b__0(PetInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass77_0 // TypeDefIndex: 22960
{

	// Fields
	public PetActionData data; // 0x10

	// Methods

	// RVA: 0x3D51CD4 Offset: 0x3D51CD4 VA: 0x3D51CD4
	public void .ctor() { }

	// RVA: 0x3D51CDC Offset: 0x3D51CDC VA: 0x3D51CDC
	internal bool <ShowActionList>b__0(PetActionInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass78_0 // TypeDefIndex: 22961
{

	// Fields
	public PetSkinData data; // 0x10

	// Methods

	// RVA: 0x3D51D0C Offset: 0x3D51D0C VA: 0x3D51D0C
	public void .ctor() { }

	// RVA: 0x3D51D14 Offset: 0x3D51D14 VA: 0x3D51D14
	internal bool <ShowSkinList>b__0(PetSkinInfo temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass78_1 // TypeDefIndex: 22962
{

	// Fields
	public PetInfo info; // 0x10

	// Methods

	// RVA: 0x3D51D44 Offset: 0x3D51D44 VA: 0x3D51D44
	public void .ctor() { }

	// RVA: 0x3D51D4C Offset: 0x3D51D4C VA: 0x3D51D4C
	internal bool <ShowSkinList>b__1(PetSkinData temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass78_2 // TypeDefIndex: 22963
{

	// Fields
	public PetData data; // 0x10

	// Methods

	// RVA: 0x3D51D7C Offset: 0x3D51D7C VA: 0x3D51D7C
	public void .ctor() { }

	// RVA: 0x3D51D84 Offset: 0x3D51D84 VA: 0x3D51D84
	internal bool <ShowSkinList>b__2(PetSkinData temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DisableBehaviourGuideCoroutine>d__131 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22964
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPetInfoController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D51E08 Offset: 0x3D51E08 VA: 0x3D51E08
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D51E34 Offset: 0x3D51E34 VA: 0x3D51E34 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D51E38 Offset: 0x3D51E38 VA: 0x3D51E38 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D51FD0 Offset: 0x3D51FD0 VA: 0x3D51FD0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D51FD8 Offset: 0x3D51FD8 VA: 0x3D51FD8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D52018 Offset: 0x3D52018 VA: 0x3D52018 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ProgressBarAnimation>d__74 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22965
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPetInfoController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D52020 Offset: 0x3D52020 VA: 0x3D52020
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D5204C Offset: 0x3D5204C VA: 0x3D5204C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D52050 Offset: 0x3D52050 VA: 0x3D52050 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D52340 Offset: 0x3D52340 VA: 0x3D52340 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D52348 Offset: 0x3D52348 VA: 0x3D52348 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D52388 Offset: 0x3D52388 VA: 0x3D52388 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
