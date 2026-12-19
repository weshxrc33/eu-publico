// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIMilestone_MainController : UINavigationController, IUIModelDataChangeObserver, IBigEventTemplateIdentifier, UIModelBigEvent_Milestone.IProgressAnimation // TypeDefIndex: 14991
{

	// Fields
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x124
	private UIMilestone_MainView m_View; // 0x128
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0x130
	private UIModelBigEvent_Milestone m_UIModelMilestone; // 0x138
	private UIMilestone_TokeBtnController m_TokenCtrl; // 0x140
	private List<UIBaseController> m_LeftBtnControllers; // 0x148
	private List<MilestoneProgressView> m_ProgressViews; // 0x150
	private UIMilestone_BaseCorePlayController m_CorePlayController; // 0x158
	private bool m_hasInitTemplateUI; // 0x160
	[CompilerGenerated]
	private bool <isPlaying>k__BackingField; // 0x161
	private UIMilestone_MainController.EViewStatus m_ViewStatus; // 0x164
	private UIRamadan24BFirstInAnimController m_FirstInAnimCtrl; // 0x168
	private uint m_FirstInAnimDelayCall; // 0x170
	private uint m_PlayEnterAnimDelayCall; // 0x174
	private uint m_FirstInAnimDelayCall2; // 0x178
	private bool m_LoadingMaskStatus; // 0x17C
	private UIMilestone_MainController.EStageStatus m_StageStatus; // 0x180
	private GameObject m_TitleEnterVFXGo; // 0x188
	private GameObject m_AccBtnEnterVFXGo; // 0x190
	private GameObject m_AccBtnClaimableVFXGo; // 0x198
	private GameObject m_RightProgressMaskEnterVFXGo; // 0x1A0
	private GameObject m_AddMileageVFXGo; // 0x1A8
	protected const float PROMPT_EFFECT_START_TIME = 5;
	private int m_OldIndex; // 0x1B0
	private int m_NewIndex; // 0x1B4
	private int m_CurIndex; // 0x1B8
	private uint m_AddMileage; // 0x1BC
	private uint m_MileageAnimKey; // 0x1C0
	private uint m_MileageAnimKey1; // 0x1C4
	private ResourceID m_FlyEffectVFXResID; // 0x1C8
	private GameObject m_FlyEffectVFXGO; // 0x1D0

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }
	public bool isPlaying { get; set; }
	private bool isVaild { get; }

	// Methods

	// RVA: 0x17FB7B0 Offset: 0x17FB7B0 VA: 0x17FB7B0 Slot: 84
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x17FB808 Offset: 0x17FB808 VA: 0x17FB808 Slot: 79
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x17FB810 Offset: 0x17FB810 VA: 0x17FB810
	public void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x17FB818 Offset: 0x17FB818 VA: 0x17FB818 Slot: 81
	public void OnTemplateUIInit() { }

	// RVA: 0x17FC5C4 Offset: 0x17FC5C4 VA: 0x17FC5C4
	public static ResourceID GetResourceID() { }

	[CompilerGenerated]
	// RVA: 0x17FC670 Offset: 0x17FC670 VA: 0x17FC670 Slot: 82
	public bool get_isPlaying() { }

	[CompilerGenerated]
	// RVA: 0x17FC678 Offset: 0x17FC678 VA: 0x17FC678
	private void set_isPlaying(bool value) { }

	// RVA: 0x17FC680 Offset: 0x17FC680 VA: 0x17FC680
	private bool get_isVaild() { }

	// RVA: 0x17FC704 Offset: 0x17FC704 VA: 0x17FC704 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17FCFC0 Offset: 0x17FCFC0 VA: 0x17FCFC0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x17FD5E4 Offset: 0x17FD5E4 VA: 0x17FD5E4 Slot: 43
	public override bool IsVisible() { }

	// RVA: 0x17FD71C Offset: 0x17FD71C VA: 0x17FD71C Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x17FE1A0 Offset: 0x17FE1A0 VA: 0x17FE1A0 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x17FD2C8 Offset: 0x17FD2C8 VA: 0x17FD2C8
	private void ClearAnimDelayKey() { }

	// RVA: 0x17FE238 Offset: 0x17FE238 VA: 0x17FE238 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x17FE2D8 Offset: 0x17FE2D8 VA: 0x17FE2D8
	private void ExecuteGotoNavigation() { }

	// RVA: 0x17FB8CC Offset: 0x17FB8CC VA: 0x17FB8CC
	private void InitTokenOwnedShowState() { }

	// RVA: 0x17FBF48 Offset: 0x17FBF48 VA: 0x17FBF48
	private void InitCloseBtnShowState() { }

	// RVA: 0x17FBBD0 Offset: 0x17FBBD0 VA: 0x17FBBD0
	private void InitLeftTopTitleCDNAndOpenTime() { }

	// RVA: 0x17FC108 Offset: 0x17FC108 VA: 0x17FC108
	private void InitCdn() { }

	// RVA: 0x17FEE1C Offset: 0x17FEE1C VA: 0x17FEE1C
	private void InitCorePlaySetting() { }

	// RVA: 0x17FF038 Offset: 0x17FF038 VA: 0x17FF038
	private void InitCorePlayInfo() { }

	// RVA: 0x17FF188 Offset: 0x17FF188 VA: 0x17FF188
	private void RefershMileagePrompt() { }

	// RVA: 0x17FD958 Offset: 0x17FD958 VA: 0x17FD958
	private void RefreshGridLeftBtns() { }

	// RVA: 0x17FE8E0 Offset: 0x17FE8E0 VA: 0x17FE8E0
	private void RefershMileageToken() { }

	// RVA: 0x17FE644 Offset: 0x17FE644 VA: 0x17FE644
	private void ShowPeakDayPopWnd() { }

	// RVA: 0x17FF5F0 Offset: 0x17FF5F0 VA: 0x17FF5F0
	private void OnRuleBtnClick() { }

	// RVA: 0x17FF81C Offset: 0x17FF81C VA: 0x17FF81C
	private void OnCloseBtnClick() { }

	// RVA: 0x17FF8D4 Offset: 0x17FF8D4 VA: 0x17FF8D4
	private void OnTutorialBtnClick() { }

	// RVA: 0x17FFEAC Offset: 0x17FFEAC VA: 0x17FFEAC
	private void OnClickMileageAccBtn() { }

	// RVA: 0x18001C4 Offset: 0x18001C4 VA: 0x18001C4
	private void OnClickSkipAnimBtn() { }

	// RVA: 0x180079C Offset: 0x180079C VA: 0x180079C
	protected void OnLoadingMaskWndCloseCallback() { }

	// RVA: 0x1800C78 Offset: 0x1800C78 VA: 0x1800C78
	private MilestoneProgressView GetProgressView(int index) { }

	// RVA: 0x1800D48 Offset: 0x1800D48 VA: 0x1800D48
	private int GetProgressViewIndex(uint stage_id) { }

	// RVA: 0x1800E2C Offset: 0x1800E2C VA: 0x1800E2C Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1800EE0 Offset: 0x1800EE0 VA: 0x1800EE0 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x17FE3E8 Offset: 0x17FE3E8 VA: 0x17FE3E8
	private void OnGotoNavigation(uint entranceType) { }

	// RVA: 0x18016E4 Offset: 0x18016E4 VA: 0x18016E4
	private bool IsNeedPlayFirstInAnim() { }

	// RVA: 0x18017AC Offset: 0x18017AC VA: 0x18017AC
	private bool PlayAnim(Animation anim, string strAnim, out float length) { }

	// RVA: 0x1801254 Offset: 0x1801254 VA: 0x1801254 Slot: 83
	public void PlayAnimation(uint old_stage_id, uint cur_stage_id, uint add_mileage) { }

	// RVA: 0x1800320 Offset: 0x1800320 VA: 0x1800320
	private void OnCorePlayAnimCallback() { }

	// RVA: 0x17FF45C Offset: 0x17FF45C VA: 0x17FF45C
	private void PlayPromptEffect() { }

	// RVA: 0x18019A8 Offset: 0x18019A8 VA: 0x18019A8
	private float PlayMileageAddEffect(out float event_time) { }

	// RVA: 0x1801C30 Offset: 0x1801C30 VA: 0x1801C30
	private void OnAddMileagePromptAnimCallback() { }

	// RVA: 0x1801EE8 Offset: 0x1801EE8 VA: 0x1801EE8
	private bool CreateFlyEffect(Vector3 position) { }

	// RVA: 0x180247C Offset: 0x180247C VA: 0x180247C
	private void OnFlyEffectTweenFinished() { }

	// RVA: 0x18021E4 Offset: 0x18021E4 VA: 0x18021E4
	private void OnFlyEffectCompleteCallback() { }

	// RVA: 0x180268C Offset: 0x180268C VA: 0x180268C
	private void OnStageProgressAnimCallback(uint stage_id) { }

	// RVA: 0x18028A0 Offset: 0x18028A0 VA: 0x18028A0
	private void OnRepeatedPlayStageProgressAnim() { }

	// RVA: 0x18025F0 Offset: 0x18025F0 VA: 0x18025F0
	private void OnPlayStageProgressFinish() { }

	// RVA: 0x18007F8 Offset: 0x18007F8 VA: 0x18007F8
	private void TryPlayFirstInAnim() { }

	// RVA: 0x1802B6C Offset: 0x1802B6C VA: 0x1802B6C
	private void PlayEnterAnim() { }

	// RVA: 0x17FE7A8 Offset: 0x17FE7A8 VA: 0x17FE7A8
	private void PlayStageUnlockEffect() { }

	// RVA: 0x18030B0 Offset: 0x18030B0 VA: 0x18030B0
	private void OnProgressStageEnterAnimationCallback(uint id) { }

	// RVA: 0x1803200 Offset: 0x1803200 VA: 0x1803200
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1803308 Offset: 0x1803308 VA: 0x1803308
	private void <OnDataChanged>b__63_0() { }

	[CompilerGenerated]
	// RVA: 0x18033D8 Offset: 0x18033D8 VA: 0x18033D8
	private void <OnCorePlayAnimCallback>b__76_0() { }

	[CompilerGenerated]
	// RVA: 0x18033E0 Offset: 0x18033E0 VA: 0x18033E0
	private void <OnCorePlayAnimCallback>b__76_1() { }

	[CompilerGenerated]
	// RVA: 0x1803454 Offset: 0x1803454 VA: 0x1803454
	private void <OnFlyEffectTweenFinished>b__81_0() { }

	[CompilerGenerated]
	// RVA: 0x180345C Offset: 0x180345C VA: 0x180345C
	private void <TryPlayFirstInAnim>b__86_0() { }

	[CompilerGenerated]
	// RVA: 0x1803520 Offset: 0x1803520 VA: 0x1803520
	private void <TryPlayFirstInAnim>b__86_1() { }

	[CompilerGenerated]
	// RVA: 0x1803538 Offset: 0x1803538 VA: 0x1803538
	private void <TryPlayFirstInAnim>b__86_2() { }

	[CompilerGenerated]
	// RVA: 0x1803574 Offset: 0x1803574 VA: 0x1803574
	private void <PlayEnterAnim>b__87_0() { }

	// RVA: 0x1803584 Offset: 0x1803584 VA: 0x1803584
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x180358C Offset: 0x180358C VA: 0x180358C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x1803594 Offset: 0x1803594 VA: 0x1803594
	public bool <>iFixBaseProxy_IsVisible() { }

	// RVA: 0x180359C Offset: 0x180359C VA: 0x180359C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x18035A4 Offset: 0x18035A4 VA: 0x18035A4
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x18035AC Offset: 0x18035AC VA: 0x18035AC
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EViewStatus // TypeDefIndex: 14989
{

	// Fields
	public int value__; // 0x0
	public const UIMilestone_MainController.EViewStatus Null = 0;
	public const UIMilestone_MainController.EViewStatus FirstInAnim = 1;
	public const UIMilestone_MainController.EViewStatus Enter = 2;
	public const UIMilestone_MainController.EViewStatus Normal = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EStageStatus // TypeDefIndex: 14990
{

	// Fields
	public int value__; // 0x0
	public const UIMilestone_MainController.EStageStatus Null = 0;
	public const UIMilestone_MainController.EStageStatus Info = 1;
	public const UIMilestone_MainController.EStageStatus Animation = 2;
	public const UIMilestone_MainController.EStageStatus Finish = 3;
}
