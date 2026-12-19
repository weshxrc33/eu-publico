// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBuildNavigationController : UIPreviewNavigationController, IUIModelDataChangeObserver // TypeDefIndex: 19949
{

	// Fields
	private int m_CurrentPlanIndex; // 0x14C
	private uint m_CurrentAutoMode; // 0x150
	private uint m_CurrentShowAvatarID; // 0x154
	private bool m_HasOpenChooseSide; // 0x158
	private bool m_HasOpenCopyWindows; // 0x159
	private static readonly Vector3 PetModelPos; // 0x0
	private static readonly int PopMenuWidth; // 0xC
	private List<UIBuildAvatarSkillItemController> m_AvatarSkillItemList; // 0x160
	private List<UIBuildItemController> m_BuildItemList; // 0x168
	private UIBuildNavigationView m_View; // 0x170
	private UIModelLoadout m_ModelLoadout; // 0x178
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0x180
	private UIModelPet m_ModelPet; // 0x188
	private UIModelUser m_ModelUser; // 0x190
	private UIModelCollectionCustom m_ModelCollectionCustom; // 0x198
	private UIPetAvatar m_PetPreview; // 0x1A0
	private UIPopMenuSmallControler m_PickModePopMenu; // 0x1A8
	private UIBuildPetSkillItemController m_PetSkillCtrl; // 0x1B0
	private UIBuildLoadoutController m_LoadoutCtrl; // 0x1B8
	private BuildCtrlComponent m_BuildCtrlComponent; // 0x1C0
	private List<PopMenuData> m_PopMenuDataList; // 0x1C8
	private UINewDownloadInfoController m_DownloadCtrl; // 0x1D0
	private UILockController m_LockCtrl; // 0x1D8
	private UILimitedCardPrivilegeWndController m_LimitedPrivilegeWndCtrl; // 0x1E0
	private bool m_FirstInit; // 0x1E8
	private const uint AVATAR_UPDATE_GOPOS_ID = 1010;
	private bool m_IsInitDelayDone; // 0x1E9
	private bool m_NeedSwitchToApplyPlan; // 0x1EA
	private uint m_AsyncLoadPetTicket; // 0x1EC
	private int m_NextGuideStep; // 0x1F0
	private bool m_TopNaviState; // 0x1F4
	private UIPresetAgentController m_PresetAgentCtrl; // 0x1F8
	private const int COMMON_PRESET_AGENT_DEPTH = 21;
	private const int SPECIAL_PRESET_AGENT_DEPTH_OFFSET = 3;
	private HashSet<Type> m_SpecialDepthControllers; // 0x200
	private UITipsNormalController m_NewbiePresetGiftTipsCtrl; // 0x208
	private UIWidget m_GuideWidget; // 0x210
	private UIButton m_GuideButton; // 0x218
	private UICommonGuideController m_GuideCtrl; // 0x220
	private uint m_DelayShowGuideId; // 0x228
	private float m_DelayShowGuideTime; // 0x22C
	private bool m_ShowGuide; // 0x230
	private bool m_ForbidEsc; // 0x231
	private const string AVATAR_ENTRANCE_CLICK = "AVATAR_ENTRANCE_CLICK";
	private const string PET_ENTRANCE_CLICK = "PET_ENTRANCE_CLICK";
	private bool m_ShowAvatarTips; // 0x232
	private bool m_ShowPetTips; // 0x233
	private bool m_BuildGuideDelayProtect; // 0x234
	private const int NewbieSkillCount = 4;
	private uint m_CheckPresetAgentAutoPromptDelayCall; // 0x238

	// Properties
	public bool ForbidEsc { get; set; }

	// Methods

	// RVA: 0x2E5D2D8 Offset: 0x2E5D2D8 VA: 0x2E5D2D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E5F34C Offset: 0x2E5F34C VA: 0x2E5F34C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2E5F460 Offset: 0x2E5F460 VA: 0x2E5F460
	private void OnPatchChangeBtnClick() { }

	// RVA: 0x2E5F598 Offset: 0x2E5F598 VA: 0x2E5F598 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x2E5FA3C Offset: 0x2E5FA3C VA: 0x2E5FA3C Slot: 60
	protected override void OnPopupWindowListChange() { }

	[IteratorStateMachine]
	// RVA: 0x2E5F6A4 Offset: 0x2E5F6A4 VA: 0x2E5F6A4
	private IEnumerator InitDelay(bool firstInit) { }

	// RVA: 0x2E5FBE8 Offset: 0x2E5FBE8 VA: 0x2E5FBE8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2E5FEAC Offset: 0x2E5FEAC VA: 0x2E5FEAC Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x2E5FF5C Offset: 0x2E5FF5C VA: 0x2E5FF5C
	private void OnCloseAction() { }

	// RVA: 0x2E60388 Offset: 0x2E60388 VA: 0x2E60388 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2E6087C Offset: 0x2E6087C VA: 0x2E6087C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E60928 Offset: 0x2E60928 VA: 0x2E60928 Slot: 92
	protected override UIWidget GetFrontEndPreviewBorder() { }

	// RVA: 0x2E60990 Offset: 0x2E60990 VA: 0x2E60990 Slot: 93
	protected override FrontendPreviewType GetPreviewUIType() { }

	// RVA: 0x2E609F0 Offset: 0x2E609F0 VA: 0x2E609F0 Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x2E60BA0 Offset: 0x2E60BA0 VA: 0x2E60BA0
	private void OnBtnPetClick() { }

	// RVA: 0x2E60E30 Offset: 0x2E60E30 VA: 0x2E60E30
	private void OnBtnAvatarClick() { }

	// RVA: 0x2E61130 Offset: 0x2E61130 VA: 0x2E61130
	private void OnPowerSkillNavigationClick() { }

	// RVA: 0x2E612D0 Offset: 0x2E612D0 VA: 0x2E612D0
	private void RefreshPowerSkillNavigation() { }

	// RVA: 0x2E61360 Offset: 0x2E61360 VA: 0x2E61360
	private bool IsSkillMightyPowerTagOpen() { }

	[IDTag(1)]
	// RVA: 0x2E61428 Offset: 0x2E61428 VA: 0x2E61428
	private void OnClickLeftItem(int index) { }

	[IDTag(0)]
	// RVA: 0x2E61554 Offset: 0x2E61554 VA: 0x2E61554
	private void OnClickLeftItem(object[] data) { }

	// RVA: 0x2E61AD0 Offset: 0x2E61AD0 VA: 0x2E61AD0
	private void OnAvatarEquipSkill(UiAvatarprofileEquipskillContext ctx) { }

	// RVA: 0x2E61F38 Offset: 0x2E61F38 VA: 0x2E61F38
	private void OnOpenChoosePetSkillSide() { }

	// RVA: 0x2E6255C Offset: 0x2E6255C VA: 0x2E6255C
	private void OnOpenChooseLoadoutSide() { }

	// RVA: 0x2E620B4 Offset: 0x2E620B4 VA: 0x2E620B4
	private void OnCloseChooseSideByEvent() { }

	// RVA: 0x2E62324 Offset: 0x2E62324 VA: 0x2E62324
	private void OnOpenChooseSide() { }

	// RVA: 0x2E636A4 Offset: 0x2E636A4 VA: 0x2E636A4
	public void SetCopyCode() { }

	// RVA: 0x2E626B4 Offset: 0x2E626B4 VA: 0x2E626B4
	private void OnCloseHighLight() { }

	// RVA: 0x2E63748 Offset: 0x2E63748 VA: 0x2E63748
	private void OnBgCloseBtnClick() { }

	// RVA: 0x2E637B4 Offset: 0x2E637B4 VA: 0x2E637B4
	private void OnLimitedPrivilegeBtnClick() { }

	// RVA: 0x2E63A3C Offset: 0x2E63A3C VA: 0x2E63A3C
	private bool OpenSecondConfirmBeforeClose() { }

	// RVA: 0x2E63D88 Offset: 0x2E63D88 VA: 0x2E63D88
	private void CloseNavigation() { }

	// RVA: 0x2E600F8 Offset: 0x2E600F8 VA: 0x2E600F8
	private void ApplyPlan(bool needBlock = false, bool forceApply = false, bool needTips = false) { }

	// RVA: 0x2E63E44 Offset: 0x2E63E44 VA: 0x2E63E44
	private void OnRecommendBtnCLick() { }

	// RVA: 0x2E64068 Offset: 0x2E64068 VA: 0x2E64068
	private void OnNewbieRecommendBtnClick() { }

	// RVA: 0x2E5F9A8 Offset: 0x2E5F9A8 VA: 0x2E5F9A8
	private void RefreshNewbieRecommendBtnVisibility() { }

	// RVA: 0x2E64394 Offset: 0x2E64394 VA: 0x2E64394
	private void RefreshLeftItem(bool refreshAllModel = true) { }

	// RVA: 0x2E647C8 Offset: 0x2E647C8 VA: 0x2E647C8
	private void InitPopMenuDataList() { }

	// RVA: 0x2E64BE0 Offset: 0x2E64BE0 VA: 0x2E64BE0
	private void RefreshPopMenuSelect() { }

	// RVA: 0x2E64DD0 Offset: 0x2E64DD0 VA: 0x2E64DD0
	private void InitPopMenu() { }

	// RVA: 0x2E650B0 Offset: 0x2E650B0 VA: 0x2E650B0
	private void GenerateGameModeMenuData() { }

	// RVA: 0x2E618D8 Offset: 0x2E618D8 VA: 0x2E618D8
	private void RefreshTypePopMenu() { }

	// RVA: 0x2E651B8 Offset: 0x2E651B8 VA: 0x2E651B8
	private void OnTypeSelected(uint popMenuType) { }

	// RVA: 0x2E653D0 Offset: 0x2E653D0 VA: 0x2E653D0
	private void RefreshPlanName(int index) { }

	// RVA: 0x2E64628 Offset: 0x2E64628 VA: 0x2E64628
	private void SwitchCurIndex(bool refreshAllModel) { }

	// RVA: 0x2E65574 Offset: 0x2E65574 VA: 0x2E65574
	private void OnOpenChooseAvatarSkillSide(int slot) { }

	// RVA: 0x2E5EC68 Offset: 0x2E5EC68 VA: 0x2E5EC68
	private void RefreshTopLeftContent() { }

	// RVA: 0x2E60564 Offset: 0x2E60564 VA: 0x2E60564
	private void RefreshAllModel(bool force = false) { }

	// RVA: 0x2E62AEC Offset: 0x2E62AEC VA: 0x2E62AEC
	private void RefreshAvatarModel(bool force = false) { }

	// RVA: 0x2E5F770 Offset: 0x2E5F770 VA: 0x2E5F770
	private void RefreshAvatarTips() { }

	// RVA: 0x2E5F898 Offset: 0x2E5F898 VA: 0x2E5F898
	private void RefreshPetTips() { }

	// RVA: 0x2E5F178 Offset: 0x2E5F178 VA: 0x2E5F178
	private void RefreshNewbiePresetGiftTips() { }

	// RVA: 0x2E5F3B8 Offset: 0x2E5F3B8 VA: 0x2E5F3B8
	private void ShowNewbiePresetRecommendWindowAuto() { }

	// RVA: 0x2E641C0 Offset: 0x2E641C0 VA: 0x2E641C0
	private bool TryShowNewbiePresetRecommendWindow() { }

	// RVA: 0x2E63084 Offset: 0x2E63084 VA: 0x2E63084
	private void RefreshPetModel(bool force = false) { }

	// RVA: 0x2E5FE04 Offset: 0x2E5FE04 VA: 0x2E5FE04
	private void CancelLoadPetRes() { }

	// RVA: 0x2E65CC8 Offset: 0x2E65CC8 VA: 0x2E65CC8
	private void OnPetAvatarCreated(uint ticket, UIPetAvatar petAvatar) { }

	// RVA: 0x2E62968 Offset: 0x2E62968 VA: 0x2E62968
	private void RefreshAvatarModelState() { }

	// RVA: 0x2E61860 Offset: 0x2E61860 VA: 0x2E61860
	private void RefreshRightContent() { }

	// RVA: 0x2E65F38 Offset: 0x2E65F38 VA: 0x2E65F38
	private void RefreshPetSkillData() { }

	// RVA: 0x2E66014 Offset: 0x2E66014 VA: 0x2E66014
	private void RefreshLoadoutData() { }

	// RVA: 0x2E65DDC Offset: 0x2E65DDC VA: 0x2E65DDC
	private void RefreshAvatarSkillData() { }

	// RVA: 0x2E602E8 Offset: 0x2E602E8 VA: 0x2E602E8
	private void SetTopNavi(bool state) { }

	// RVA: 0x2E6576C Offset: 0x2E6576C VA: 0x2E6576C
	private void RefreshDownLoadInfo() { }

	// RVA: 0x2E65258 Offset: 0x2E65258 VA: 0x2E65258
	private void RefreshShowLeftItemData() { }

	// RVA: 0x2E605DC Offset: 0x2E605DC VA: 0x2E605DC
	private void RefreshAllLeftItemData() { }

	// RVA: 0x2E5E240 Offset: 0x2E5E240 VA: 0x2E5E240
	private void RefreshPasteBtn(bool forceRefresh = false) { }

	// RVA: 0x2E6610C Offset: 0x2E6610C VA: 0x2E6610C Slot: 119
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2E66B80 Offset: 0x2E66B80 VA: 0x2E66B80 Slot: 120
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2E66DBC Offset: 0x2E66DBC VA: 0x2E66DBC
	public void StartNewbieGuideV2() { }

	// RVA: 0x2E67770 Offset: 0x2E67770 VA: 0x2E67770
	public void StartNewSkillGuideV2() { }

	// RVA: 0x2E674E0 Offset: 0x2E674E0 VA: 0x2E674E0
	private void CloseGuideV2Btn() { }

	// RVA: 0x2E67C40 Offset: 0x2E67C40 VA: 0x2E67C40
	public void StartAvatarEntrenceGuide() { }

	// RVA: 0x2E6808C Offset: 0x2E6808C VA: 0x2E6808C
	private void StartPetLoadoutGuide() { }

	// RVA: 0x2E684EC Offset: 0x2E684EC VA: 0x2E684EC
	private void DelayShowNewbieGuideV2() { }

	// RVA: 0x2E686F4 Offset: 0x2E686F4 VA: 0x2E686F4
	private void DelayShowNewSkillGuide() { }

	// RVA: 0x2E688C4 Offset: 0x2E688C4 VA: 0x2E688C4
	private void ShowGuide() { }

	// RVA: 0x2E68E00 Offset: 0x2E68E00 VA: 0x2E68E00
	private bool CheckHasNewSkill() { }

	// RVA: 0x2E5E4E0 Offset: 0x2E5E4E0 VA: 0x2E5E4E0
	private void InitGuide() { }

	// RVA: 0x2E6968C Offset: 0x2E6968C VA: 0x2E6968C Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x2E69704 Offset: 0x2E69704 VA: 0x2E69704
	public bool get_ForbidEsc() { }

	// RVA: 0x2E69764 Offset: 0x2E69764 VA: 0x2E69764
	public void set_ForbidEsc(bool value) { }

	// RVA: 0x2E67600 Offset: 0x2E67600 VA: 0x2E67600
	private void ChangeForbidEscState(bool isForbid) { }

	// RVA: 0x2E697CC Offset: 0x2E697CC VA: 0x2E697CC
	private void OnGuideBtnMainSkillClick() { }

	// RVA: 0x2E69968 Offset: 0x2E69968 VA: 0x2E69968
	private void OnGuideBtnGuideAllSkillClick() { }

	// RVA: 0x2E69AB0 Offset: 0x2E69AB0 VA: 0x2E69AB0
	private void OnBuildGuideChooseWndClose() { }

	// RVA: 0x2E698FC Offset: 0x2E698FC VA: 0x2E698FC
	private void MoveToNextStep() { }

	// RVA: 0x2E69BB8 Offset: 0x2E69BB8 VA: 0x2E69BB8
	private void OnGuideBtnCloseClick() { }

	// RVA: 0x2E692EC Offset: 0x2E692EC VA: 0x2E692EC
	private void DelayShowPresetSystemGuide() { }

	// RVA: 0x2E694BC Offset: 0x2E694BC VA: 0x2E694BC
	private void DelayShowPresetAgentGuide() { }

	// RVA: 0x2E69D38 Offset: 0x2E69D38 VA: 0x2E69D38
	private void StartPresetSystemGuide() { }

	// RVA: 0x2E6A1FC Offset: 0x2E6A1FC VA: 0x2E6A1FC
	private void OnGuideBtnSkillAreaClick() { }

	// RVA: 0x2E6A2C8 Offset: 0x2E6A2C8 VA: 0x2E6A2C8
	private void OnGuideBtnAppearanceClick() { }

	// RVA: 0x2E6A38C Offset: 0x2E6A38C VA: 0x2E6A38C
	private void ShowLoadoutTutorialStep1() { }

	// RVA: 0x2E61A00 Offset: 0x2E61A00 VA: 0x2E61A00
	private void CheckAndTriggerNewbiePresetEntranceEffect() { }

	// RVA: 0x2E6A644 Offset: 0x2E6A644 VA: 0x2E6A644
	public void PlayNewbiePresetEquipEffect(int targetPlanIndex) { }

	// RVA: 0x2E6A7FC Offset: 0x2E6A7FC VA: 0x2E6A7FC
	public void PlayTrailEffectToEntrance() { }

	// RVA: 0x2E6AA24 Offset: 0x2E6AA24 VA: 0x2E6AA24
	private void OnTrailEffectFinished() { }

	// RVA: 0x2E5E350 Offset: 0x2E5E350 VA: 0x2E5E350
	private void RefreshPresetAgent() { }

	// RVA: 0x2E5EF74 Offset: 0x2E5EF74 VA: 0x2E5EF74
	private void CheckPresetAgentAutoPrompt() { }

	// RVA: 0x2E6AA98 Offset: 0x2E6AA98 VA: 0x2E6AA98
	public void .ctor() { }

	// RVA: 0x2E6AD30 Offset: 0x2E6AD30 VA: 0x2E6AD30
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x2E6AD94 Offset: 0x2E6AD94 VA: 0x2E6AD94
	private void <InitPopMenuDataList>b__73_0(object obj) { }

	[CompilerGenerated]
	// RVA: 0x2E6AE18 Offset: 0x2E6AE18 VA: 0x2E6AE18
	private bool <RefreshTypePopMenu>b__77_0(PopMenuData x) { }

	[CompilerGenerated]
	// RVA: 0x2E6AEA8 Offset: 0x2E6AEA8 VA: 0x2E6AEA8
	private bool <RefreshShowLeftItemData>b__100_0(UIBuildItemController x) { }

	[CompilerGenerated]
	// RVA: 0x2E6AF44 Offset: 0x2E6AF44 VA: 0x2E6AF44
	private void <StartNewbieGuideV2>b__117_0() { }

	[CompilerGenerated]
	// RVA: 0x2E6AF4C Offset: 0x2E6AF4C VA: 0x2E6AF4C
	private void <StartPetLoadoutGuide>b__121_0() { }

	[CompilerGenerated]
	// RVA: 0x2E6AF54 Offset: 0x2E6AF54 VA: 0x2E6AF54
	private void <DelayShowNewbieGuideV2>b__122_0() { }

	[CompilerGenerated]
	// RVA: 0x2E6AFD8 Offset: 0x2E6AFD8 VA: 0x2E6AFD8
	private void <DelayShowNewSkillGuide>b__123_0() { }

	[CompilerGenerated]
	// RVA: 0x2E6AFDC Offset: 0x2E6AFDC VA: 0x2E6AFDC
	private void <DelayShowPresetSystemGuide>b__138_0() { }

	[CompilerGenerated]
	// RVA: 0x2E6AFE0 Offset: 0x2E6AFE0 VA: 0x2E6AFE0
	private void <DelayShowPresetAgentGuide>b__139_0() { }

	[CompilerGenerated]
	// RVA: 0x2E6B084 Offset: 0x2E6B084 VA: 0x2E6B084
	private void <CheckPresetAgentAutoPrompt>b__150_0() { }

	// RVA: 0x2E6B110 Offset: 0x2E6B110 VA: 0x2E6B110
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E6B118 Offset: 0x2E6B118 VA: 0x2E6B118
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2E6B120 Offset: 0x2E6B120 VA: 0x2E6B120
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x2E6B128 Offset: 0x2E6B128 VA: 0x2E6B128
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x2E6B130 Offset: 0x2E6B130 VA: 0x2E6B130
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2E6B138 Offset: 0x2E6B138 VA: 0x2E6B138
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x2E6B140 Offset: 0x2E6B140 VA: 0x2E6B140
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2E6B148 Offset: 0x2E6B148 VA: 0x2E6B148
	public void <>iFixBaseProxy_OnHelpButtonClick() { }

	// RVA: 0x2E6B150 Offset: 0x2E6B150 VA: 0x2E6B150
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19943
{

	// Fields
	public static readonly UIBuildNavigationController.<>c <>9; // 0x0
	public static Predicate<AvatarSuit> <>9__84_0; // 0x8

	// Methods

	// RVA: 0x2E6B158 Offset: 0x2E6B158 VA: 0x2E6B158
	private static void .cctor() { }

	// RVA: 0x2E6B1BC Offset: 0x2E6B1BC VA: 0x2E6B1BC
	public void .ctor() { }

	// RVA: 0x2E6B1C4 Offset: 0x2E6B1C4 VA: 0x2E6B1C4
	internal bool <RefreshAvatarModel>b__84_0(AvatarSuit x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass145_0 // TypeDefIndex: 19944
{

	// Fields
	public int targetPlanIndex; // 0x10

	// Methods

	// RVA: 0x2E6B1DC Offset: 0x2E6B1DC VA: 0x2E6B1DC
	public void .ctor() { }

	// RVA: 0x2E6B1E4 Offset: 0x2E6B1E4 VA: 0x2E6B1E4
	internal bool <PlayNewbiePresetEquipEffect>b__0(UIBuildItemController x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass66_0 // TypeDefIndex: 19945
{

	// Fields
	public UIBuildNavigationController <>4__this; // 0x10
	public List<uint> filledSkills; // 0x18

	// Methods

	// RVA: 0x2E6B220 Offset: 0x2E6B220 VA: 0x2E6B220
	public void .ctor() { }

	// RVA: 0x2E6B228 Offset: 0x2E6B228 VA: 0x2E6B228
	internal void <OpenSecondConfirmBeforeClose>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass79_0 // TypeDefIndex: 19946
{

	// Fields
	public int index; // 0x10

	// Methods

	// RVA: 0x2E6B308 Offset: 0x2E6B308 VA: 0x2E6B308
	public void .ctor() { }

	// RVA: 0x2E6B310 Offset: 0x2E6B310 VA: 0x2E6B310
	internal bool <RefreshPlanName>b__0(UIBuildItemController x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass99_0 // TypeDefIndex: 19947
{

	// Fields
	public UIBuildNavigationController <>4__this; // 0x10
	public CSSharedItemData item_data; // 0x18
	public List<ResourceID> res_list; // 0x20

	// Methods

	// RVA: 0x2E6B34C Offset: 0x2E6B34C VA: 0x2E6B34C
	public void .ctor() { }

	// RVA: 0x2E6B354 Offset: 0x2E6B354 VA: 0x2E6B354
	internal void <RefreshDownLoadInfo>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitDelay>d__41 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19948
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public bool firstInit; // 0x20
	public UIBuildNavigationController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2E6B6CC Offset: 0x2E6B6CC VA: 0x2E6B6CC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2E6B6F8 Offset: 0x2E6B6F8 VA: 0x2E6B6F8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2E6B6FC Offset: 0x2E6B6FC VA: 0x2E6B6FC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2E6BFB4 Offset: 0x2E6BFB4 VA: 0x2E6BFB4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2E6BFBC Offset: 0x2E6BFBC VA: 0x2E6BFBC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2E6BFFC Offset: 0x2E6BFFC VA: 0x2E6BFFC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
