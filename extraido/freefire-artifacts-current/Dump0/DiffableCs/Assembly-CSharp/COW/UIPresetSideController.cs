// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPresetSideController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23021
{

	// Fields
	private UIPresetSideView m_View; // 0xF0
	private Transform[] m_SlotCommonList; // 0xF8
	private UIWidget[] m_SlotNewPlayerGuideList; // 0x100
	private List<UIAvatarSkillSlotController> m_SlotCommonCtrlList; // 0x108
	private List<UICountDownLabel> m_SkillCountDownLabel; // 0x110
	private List<UIPresetSidePlanItemController> m_LoadoutPlanItemList; // 0x118
	private List<UISprite> m_AvatarIconList; // 0x120
	private List<GameObject> m_DefaultAvatarIconList; // 0x128
	private List<GameObject> m_HighLightList; // 0x130
	private List<UIButton> m_AvatarSkillBtnList; // 0x138
	private List<GameObject> m_SkillBannedList; // 0x140
	private UIModelLoadout m_ModelLoadout; // 0x148
	private UIModelGroup m_ModelGroup; // 0x150
	private UIModelPet m_ModelPet; // 0x158
	private UIModelMapOpeningInfo m_ModelMap; // 0x160
	private UIModelUser m_ModelUser; // 0x168
	private UIModelCustomRoom m_ModelCustomRoom; // 0x170
	private UIModelAvatarProfile m_AvatarProfileModel; // 0x178
	private UIModelInventory m_ModelInventory; // 0x180
	private UIModelVeteran m_ModelVeteran; // 0x188
	private UICommonGuideController m_LoadoutSideGuide; // 0x190
	private UICommonGuideController m_SkillGuideCtrl; // 0x198
	private UICommonGuideController m_EmptySlotGuide; // 0x1A0
	private UILimitedCardPrivilegeWndController m_LimitedPrivilegeWndCtrl; // 0x1A8
	private UIPresetSideLoadoutItemController m_LoadoutItemCtrl; // 0x1B0
	private UILockController m_LockCtrl; // 0x1B8
	private BuildCtrlComponent m_BuildCtrlComponent; // 0x1C0
	private AvatarProfile m_MainAvatarProfile; // 0x1C8
	private MapModeData m_SelectedMapData; // 0x1D0
	private UITipsNormalController m_TipsCtrl; // 0x1D8
	private const uint DefaultPlanId = 0;
	private const int PetHighLightIndex = 4;
	private const int LoadoutHighLightIndex = 5;
	private const int m_PlanItemSize = 64;
	private const int HeightFix = 6;
	private uint m_CurrentShowAvatarID; // 0x1E0
	private int m_CurrentPlanIndex; // 0x1E4
	private bool m_HasOpenCopyWindows; // 0x1E8
	private bool m_ShouldShowEmptySlotGuide; // 0x1E9
	private uint m_DelayShowGuideId; // 0x1EC
	private float m_DelayShowGuideTime; // 0x1F0

	// Properties
	public MapModeData SelectedMapData { set; }

	// Methods

	// RVA: 0x3D782A8 Offset: 0x3D782A8 VA: 0x3D782A8
	public void set_SelectedMapData(MapModeData value) { }

	// RVA: 0x3D783B4 Offset: 0x3D783B4 VA: 0x3D783B4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D78460 Offset: 0x3D78460 VA: 0x3D78460 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D7A824 Offset: 0x3D7A824 VA: 0x3D7A824 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3D7AFD0 Offset: 0x3D7AFD0 VA: 0x3D7AFD0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3D7B0BC Offset: 0x3D7B0BC VA: 0x3D7B0BC Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x3D7B11C Offset: 0x3D7B11C VA: 0x3D7B11C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3D7B4EC Offset: 0x3D7B4EC VA: 0x3D7B4EC
	private void OnMaskClick() { }

	// RVA: 0x3D7BA4C Offset: 0x3D7BA4C VA: 0x3D7BA4C
	private void OnBtnCloseClick() { }

	// RVA: 0x3D7BAC4 Offset: 0x3D7BAC4 VA: 0x3D7BAC4
	private void RefreshPlan() { }

	// RVA: 0x3D7B2A4 Offset: 0x3D7B2A4 VA: 0x3D7B2A4
	private void ApplyPlan(bool needBlock = false, bool forceApply = false, bool needTips = false) { }

	// RVA: 0x3D7C95C Offset: 0x3D7C95C VA: 0x3D7C95C
	private void RefreshPlanCount() { }

	[IDTag(1)]
	// RVA: 0x3D7CE28 Offset: 0x3D7CE28 VA: 0x3D7CE28
	private void OnPlanBtnClick(int planIndex) { }

	[IDTag(0)]
	// RVA: 0x3D7CF54 Offset: 0x3D7CF54 VA: 0x3D7CF54
	private void OnPlanBtnClick(object[] data) { }

	// RVA: 0x3D7D220 Offset: 0x3D7D220 VA: 0x3D7D220
	private void RefreshPlanName(int planIndex) { }

	// RVA: 0x3D7D458 Offset: 0x3D7D458 VA: 0x3D7D458
	private void OnRecommendBtnCLick() { }

	// RVA: 0x3D7D644 Offset: 0x3D7D644 VA: 0x3D7D644
	private void OnStrategyBtnClick() { }

	// RVA: 0x3D7C520 Offset: 0x3D7C520 VA: 0x3D7C520
	private void RefreshPetSkill() { }

	// RVA: 0x3D7D85C Offset: 0x3D7D85C VA: 0x3D7D85C
	private void OnBtnPetClick() { }

	// RVA: 0x3D7D9A0 Offset: 0x3D7D9A0 VA: 0x3D7D9A0
	private void OnPetBtnClick() { }

	// RVA: 0x3D7D790 Offset: 0x3D7D790 VA: 0x3D7D790
	private void SetPetSkillState(bool state) { }

	// RVA: 0x3D79200 Offset: 0x3D79200 VA: 0x3D79200
	private void InitSkillContent() { }

	// RVA: 0x3D7BC6C Offset: 0x3D7BC6C VA: 0x3D7BC6C
	private void RefreshSkillData() { }

	// RVA: 0x3D7DC40 Offset: 0x3D7DC40 VA: 0x3D7DC40
	private void CloseCountDownLabel(int index) { }

	// RVA: 0x3D7DDE8 Offset: 0x3D7DDE8 VA: 0x3D7DDE8
	private void OnOpenSkillList(int slot) { }

	// RVA: 0x3D7E1A0 Offset: 0x3D7E1A0 VA: 0x3D7E1A0
	private void OnEquipSkill(UiAvatarprofileEquipskillContext ctx) { }

	// RVA: 0x3D7E60C Offset: 0x3D7E60C VA: 0x3D7E60C
	private void OnPlanApply() { }

	// RVA: 0x3D7DFE0 Offset: 0x3D7DFE0 VA: 0x3D7DFE0
	private void GotoAvatarProfile() { }

	// RVA: 0x3D7DAAC Offset: 0x3D7DAAC VA: 0x3D7DAAC
	private void RefreshCharacterSprite() { }

	// RVA: 0x3D7A79C Offset: 0x3D7A79C VA: 0x3D7A79C
	private void RefreshPasteBtn(bool forceRefresh = false) { }

	// RVA: 0x3D7E698 Offset: 0x3D7E698 VA: 0x3D7E698
	private void SetCopyCode() { }

	// RVA: 0x3D7E6FC Offset: 0x3D7E6FC VA: 0x3D7E6FC
	private void OnLoadoutInfoBtnClick() { }

	// RVA: 0x3D78354 Offset: 0x3D78354 VA: 0x3D78354
	private void UpdateLoadoutAndPetStatus() { }

	// RVA: 0x3D7EB4C Offset: 0x3D7EB4C VA: 0x3D7EB4C
	private void SetLoadoutBannedStatus(bool isShow) { }

	// RVA: 0x3D7E9C0 Offset: 0x3D7E9C0 VA: 0x3D7E9C0
	private void RefreshLoadoutBannedStatus() { }

	// RVA: 0x3D7E834 Offset: 0x3D7E834 VA: 0x3D7E834
	private void RefreshPetBannedStatus() { }

	// RVA: 0x3D7EC38 Offset: 0x3D7EC38 VA: 0x3D7EC38
	private bool IsLoadoutEnable(uint gameMode) { }

	// RVA: 0x3D7ED34 Offset: 0x3D7ED34 VA: 0x3D7ED34 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D7CC88 Offset: 0x3D7CC88 VA: 0x3D7CC88
	private void SwitchCurIndex(bool closeSide = true) { }

	// RVA: 0x3D7F290 Offset: 0x3D7F290 VA: 0x3D7F290 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D7C308 Offset: 0x3D7C308 VA: 0x3D7C308
	private void RefreshLoadout() { }

	// RVA: 0x3D7F46C Offset: 0x3D7F46C VA: 0x3D7F46C
	private void OnLimitedPrivilegeBtnClick() { }

	// RVA: 0x3D7F698 Offset: 0x3D7F698 VA: 0x3D7F698
	private void OnPetMaskBtnClick() { }

	// RVA: 0x3D7A5C0 Offset: 0x3D7A5C0 VA: 0x3D7A5C0
	private void RefreshLimitedCardBtn() { }

	// RVA: 0x3D7B578 Offset: 0x3D7B578 VA: 0x3D7B578
	private void OnCloseHighLight() { }

	// RVA: 0x3D7F748 Offset: 0x3D7F748 VA: 0x3D7F748
	private void OnQuicMessageBtnClick() { }

	// RVA: 0x3D7A6BC Offset: 0x3D7A6BC VA: 0x3D7A6BC
	private void RefreshMsgSettingEntryRedTips(uint groupId) { }

	// RVA: 0x3D7A898 Offset: 0x3D7A898 VA: 0x3D7A898
	private void ShowNewPlayerEmptySkillGuide() { }

	// RVA: 0x3D7F8E8 Offset: 0x3D7F8E8 VA: 0x3D7F8E8
	private void ShowAvatarAppearanceGuide() { }

	// RVA: 0x3D7FC24 Offset: 0x3D7FC24 VA: 0x3D7FC24
	private void TryShowLoadout3TutorialsStep2() { }

	// RVA: 0x3D7FF84 Offset: 0x3D7FF84 VA: 0x3D7FF84
	private void OnPlanAvatarAppearanceGuideBtnClick() { }

	// RVA: 0x3D7AE00 Offset: 0x3D7AE00 VA: 0x3D7AE00
	private void DelayShowNewbieGuide() { }

	// RVA: 0x3D7B6FC Offset: 0x3D7B6FC VA: 0x3D7B6FC
	private void OpenSecondConfirmBeforeClose() { }

	// RVA: 0x3D80048 Offset: 0x3D80048 VA: 0x3D80048
	public void CheckAndShowPresetEmptySlotGuide() { }

	// RVA: 0x3D807D0 Offset: 0x3D807D0 VA: 0x3D807D0
	public void EnableEmptySlotGuide() { }

	// RVA: 0x3D8082C Offset: 0x3D8082C VA: 0x3D8082C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3D809A8 Offset: 0x3D809A8 VA: 0x3D809A8
	private void <OnUIInit>b__42_0() { }

	[CompilerGenerated]
	// RVA: 0x3D809B0 Offset: 0x3D809B0 VA: 0x3D809B0
	private void <RefreshLoadout>b__80_0() { }

	[CompilerGenerated]
	// RVA: 0x3D80ABC Offset: 0x3D80ABC VA: 0x3D80ABC
	private void <ShowAvatarAppearanceGuide>b__88_0() { }

	[CompilerGenerated]
	// RVA: 0x3D80B3C Offset: 0x3D80B3C VA: 0x3D80B3C
	private void <DelayShowNewbieGuide>b__93_0() { }

	// RVA: 0x3D80C84 Offset: 0x3D80C84 VA: 0x3D80C84
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D80C8C Offset: 0x3D80C8C VA: 0x3D80C8C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3D80C94 Offset: 0x3D80C94 VA: 0x3D80C94
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3D80C9C Offset: 0x3D80C9C VA: 0x3D80C9C
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x3D80CA4 Offset: 0x3D80CA4 VA: 0x3D80CA4
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass62_0 // TypeDefIndex: 23019
{

	// Fields
	public int indexId; // 0x10
	public UIPresetSideController <>4__this; // 0x18

	// Methods

	// RVA: 0x3D80CAC Offset: 0x3D80CAC VA: 0x3D80CAC
	public void .ctor() { }

	// RVA: 0x3D80CB4 Offset: 0x3D80CB4 VA: 0x3D80CB4
	internal void <RefreshSkillData>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass94_0 // TypeDefIndex: 23020
{

	// Fields
	public UIPresetSideController <>4__this; // 0x10
	public List<uint> filledSkills; // 0x18

	// Methods

	// RVA: 0x3D80CD8 Offset: 0x3D80CD8 VA: 0x3D80CD8
	public void .ctor() { }

	// RVA: 0x3D80CE0 Offset: 0x3D80CE0 VA: 0x3D80CE0
	internal void <OpenSecondConfirmBeforeClose>b__0() { }

	// RVA: 0x3D80DC0 Offset: 0x3D80DC0 VA: 0x3D80DC0
	internal void <OpenSecondConfirmBeforeClose>b__1() { }
}
