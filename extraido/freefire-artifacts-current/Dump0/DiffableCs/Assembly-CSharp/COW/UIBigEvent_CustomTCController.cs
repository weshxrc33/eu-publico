// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomTCController : UINavigationController, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14884
{

	// Fields
	private UIBigEvent_CustomTCView m_View; // 0x128
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0x130
	private UIModelBigEvent_CustomTC m_UIModelCustomTC; // 0x138
	private List<UIBaseController> m_LeftBtnControllers; // 0x140
	private UIBigEvent_CustomTC_MainController m_CustomTCMainController; // 0x148
	private UIBigEvent_CustomTC_MissionBtnItemController m_CustomTCMissionBtnController; // 0x150
	private UIBigEvent_CustomTC_TutorialBtnItemController m_TutorialBtnCtrl; // 0x158
	private UICommonGuideController m_GuideController; // 0x160
	private bool m_NeedGuide; // 0x168
	private const string TC_VIEW_IN_ANIM = "UIFX_Jumpsuit23B_TCContent_01";
	private UIBigEvent_CustomTC_TokenItemController m_DrawTokenCtrl; // 0x170
	private int audio_track; // 0x178
	private bool m_hasInitTemplateUI; // 0x17C
	private bool m_hasLodaingPanelClose; // 0x17D
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x180

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x1786DAC Offset: 0x1786DAC VA: 0x1786DAC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1786E50 Offset: 0x1786E50 VA: 0x1786E50 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1787334 Offset: 0x1787334 VA: 0x1787334 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x17873F0 Offset: 0x17873F0 VA: 0x17873F0 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x17874A4 Offset: 0x17874A4 VA: 0x17874A4 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x17887A0 Offset: 0x17887A0 VA: 0x17887A0 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x1788F68 Offset: 0x1788F68 VA: 0x1788F68 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1789060 Offset: 0x1789060 VA: 0x1789060
	private void InitCoutomTCInfo() { }

	// RVA: 0x17892A0 Offset: 0x17892A0 VA: 0x17892A0
	protected void OnFirstComeinAnimationClose() { }

	// RVA: 0x1789300 Offset: 0x1789300 VA: 0x1789300
	protected void OnOpenAnimationClose() { }

	// RVA: 0x17890C0 Offset: 0x17890C0 VA: 0x17890C0
	private void ShowOpenPopWnd() { }

	// RVA: 0x1789358 Offset: 0x1789358 VA: 0x1789358
	private void PlayAnimationIn() { }

	// RVA: 0x1789518 Offset: 0x1789518 VA: 0x1789518
	private void PlayAnimationFirstIn() { }

	// RVA: 0x1789D20 Offset: 0x1789D20 VA: 0x1789D20 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1789DA4 Offset: 0x1789DA4 VA: 0x1789DA4
	private void OnRuleBtnClick() { }

	// RVA: 0x1789F08 Offset: 0x1789F08 VA: 0x1789F08
	private void OnCloseBtnClick() { }

	// RVA: 0x1789FC0 Offset: 0x1789FC0 VA: 0x1789FC0
	private void InitEffect() { }

	// RVA: 0x178A014 Offset: 0x178A014 VA: 0x178A014
	private void InitTokenOwnedShowState() { }

	// RVA: 0x178A238 Offset: 0x178A238 VA: 0x178A238
	private void InitCloseBtnShowState() { }

	// RVA: 0x178A43C Offset: 0x178A43C VA: 0x178A43C
	private void InitLeftTopTitleCDNAndOpenTime() { }

	// RVA: 0x1787D44 Offset: 0x1787D44 VA: 0x1787D44
	private void RefreshGridLeftBtns() { }

	// RVA: 0x178A6C4 Offset: 0x178A6C4 VA: 0x178A6C4
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x1788974 Offset: 0x1788974 VA: 0x1788974
	private void StartGuide() { }

	// RVA: 0x1788540 Offset: 0x1788540 VA: 0x1788540
	private void OnGotoNavigation(uint entranceType) { }

	// RVA: 0x178A7E0 Offset: 0x178A7E0 VA: 0x178A7E0 Slot: 82
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x178A838 Offset: 0x178A838 VA: 0x178A838 Slot: 79
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x178A840 Offset: 0x178A840 VA: 0x178A840
	public void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x17876AC Offset: 0x17876AC VA: 0x17876AC Slot: 81
	public void OnTemplateUIInit() { }

	// RVA: 0x178A848 Offset: 0x178A848 VA: 0x178A848
	public void .ctor() { }

	// RVA: 0x178A8D4 Offset: 0x178A8D4 VA: 0x178A8D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x178A8DC Offset: 0x178A8DC VA: 0x178A8DC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x178A8E4 Offset: 0x178A8E4 VA: 0x178A8E4
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x178A8EC Offset: 0x178A8EC VA: 0x178A8EC
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x178A8F4 Offset: 0x178A8F4 VA: 0x178A8F4
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }
}
