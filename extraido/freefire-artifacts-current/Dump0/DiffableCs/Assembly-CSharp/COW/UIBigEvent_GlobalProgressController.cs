// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_GlobalProgressController : UINavigationController, IUIModelDataChangeObserver, IBigEventTemplateIdentifier // TypeDefIndex: 14785
{

	// Fields
	private UIBigEvent_GlobalProgressView m_View; // 0x128
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0x130
	private UIModelBigEvent_GlobalProgress m_UIModelBigEvent_GlobalProgress; // 0x138
	private List<UIBigEvent_GlobalProgress_BtnItemController> m_LeftBtnControllers; // 0x140
	private List<UIBigEvent_GlobalProgress_BarItemController> m_BarRewardItemControllers; // 0x148
	private UIStandardAdsController m_AdsCtrl; // 0x150
	private UIBigEvent_GlobalProgress_TokenItemController m_TokenCtrl; // 0x158
	private const int AdsDotWidth = 33;
	private const int AdsDotHeight = 5;
	private const int AdsGridCellWidth = 38;
	private const int m_AdsContentColliderWidth = 580;
	private const int m_AdsContentColliderHeight = 420;
	private const int m_ContentWidth = 580;
	private const int m_ContentHeight = 420;
	private const int AdsTextureWidth = 580;
	private const int AdsTextureHeight = 420;
	private bool m_HasInitTemplateUI; // 0x160
	private UIMechadrakeB_FirstInAnimController m_FirstAnimController; // 0x168
	private uint m_FirstInAnimDelayCall; // 0x170
	private uint m_PlayEnterAnimDelayCall; // 0x174
	private uint m_EntryAnimDelayCall; // 0x178
	private ResourceID m_GPMainBgVFXResID; // 0x17C
	private GameObject m_GPMainBgVFXGO; // 0x180
	private ResourceID m_GPTextureTitleVFXResID; // 0x188
	private GameObject m_GPTextureTitleVFXGO; // 0x190
	private uint m_GPTextureTitleDelayCallID; // 0x198
	private ResourceID m_GPProgressBGVFXResID; // 0x19C
	private GameObject m_GPProgressBGVFXGO; // 0x1A0
	private ResourceID m_GPExchangeStoreVFXResID; // 0x1A8
	private GameObject m_GPExchangeStoreVFXGO; // 0x1B0
	private ResourceID m_GPProgressBarVFXResID; // 0x1B8
	private GameObject m_GPProgressBarVFXGO; // 0x1C0
	private UIModelBigEvent_GlobalProgress.EntranceSpineGo m_EntranceSpineGo; // 0x1C8
	private uint m_ShareStatus; // 0x1D0
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x1D4
	[CompilerGenerated]
	private EBigEventTemplateType <TemplateType>k__BackingField; // 0x1D8

	// Properties
	public EBigEventTemplateUseType TemplateUseType { get; set; }
	public EBigEventTemplateType TemplateType { get; set; }

	// Methods

	// RVA: 0x172093C Offset: 0x172093C VA: 0x172093C
	public static ResourceID GetResourceID() { }

	// RVA: 0x17209E0 Offset: 0x17209E0 VA: 0x17209E0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x17213D4 Offset: 0x17213D4 VA: 0x17213D4
	protected void OnLoadingMaskWndCloseCallback() { }

	// RVA: 0x1721744 Offset: 0x1721744 VA: 0x1721744
	private bool IsNeedPlayFirstInAnim() { }

	// RVA: 0x17214AC Offset: 0x17214AC VA: 0x17214AC
	private void TryPlayFirstInAnim() { }

	// RVA: 0x17216B8 Offset: 0x17216B8 VA: 0x17216B8
	private void PlayEnterAnim() { }

	// RVA: 0x17218C0 Offset: 0x17218C0 VA: 0x17218C0
	private void TweenOutMainView() { }

	// RVA: 0x172119C Offset: 0x172119C VA: 0x172119C
	private void CreateSpine() { }

	// RVA: 0x1721834 Offset: 0x1721834 VA: 0x1721834
	public void PlaySpineAnimation() { }

	// RVA: 0x1721994 Offset: 0x1721994 VA: 0x1721994
	private bool LoadGPMainBGVFX() { }

	// RVA: 0x1721CCC Offset: 0x1721CCC VA: 0x1721CCC
	private bool LoadGPTextureTitleVFX() { }

	// RVA: 0x1722020 Offset: 0x1722020 VA: 0x1722020
	private bool LoadGPProgressBGVFX() { }

	// RVA: 0x1722374 Offset: 0x1722374 VA: 0x1722374
	private bool LoadGPExchangeStoreVFX() { }

	// RVA: 0x17226C8 Offset: 0x17226C8 VA: 0x17226C8
	private bool LoadGPProgressBarVFX() { }

	// RVA: 0x1722A1C Offset: 0x1722A1C VA: 0x1722A1C
	private void ExecuteGotoNavigation() { }

	// RVA: 0x172336C Offset: 0x172336C VA: 0x172336C
	private void ShowPeakDayPopWnd() { }

	// RVA: 0x17234D0 Offset: 0x17234D0 VA: 0x17234D0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1723B9C Offset: 0x1723B9C VA: 0x1723B9C Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x1726C4C Offset: 0x1726C4C VA: 0x1726C4C Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x1726CB0 Offset: 0x1726CB0 VA: 0x1726CB0
	private void ClearAnimDelayKey() { }

	// RVA: 0x1726D68 Offset: 0x1726D68 VA: 0x1726D68 Slot: 50
	public override void OnShare(bool success, int platform) { }

	// RVA: 0x1726F5C Offset: 0x1726F5C VA: 0x1726F5C Slot: 52
	public override void OnCopyShareLink(bool success) { }

	// RVA: 0x1726FCC Offset: 0x1726FCC VA: 0x1726FCC Slot: 51
	public override void OnSaveSharePhoto(bool success) { }

	// RVA: 0x1726DF0 Offset: 0x1726DF0 VA: 0x1726DF0
	private void SubmitShareActivity() { }

	// RVA: 0x172703C Offset: 0x172703C VA: 0x172703C Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x1727350 Offset: 0x1727350 VA: 0x1727350 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x17273B8 Offset: 0x17273B8 VA: 0x17273B8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x17274F8 Offset: 0x17274F8 VA: 0x17274F8 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1727A3C Offset: 0x1727A3C VA: 0x1727A3C Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1727484 Offset: 0x1727484 VA: 0x1727484
	private void RefreshRedDots() { }

	// RVA: 0x1727C24 Offset: 0x1727C24 VA: 0x1727C24 Slot: 82
	protected virtual void RefreshMissionRedPoint() { }

	// RVA: 0x1727B50 Offset: 0x1727B50 VA: 0x1727B50
	private void RefreshExchangeStoreRedPoint() { }

	// RVA: 0x17278AC Offset: 0x17278AC VA: 0x17278AC
	private void RefreshView() { }

	// RVA: 0x1725BE8 Offset: 0x1725BE8 VA: 0x1725BE8
	private void RefreshProgressBar() { }

	// RVA: 0x17264B4 Offset: 0x17264B4 VA: 0x17264B4
	private void RefreshGridLeftBtns() { }

	// RVA: 0x1727CE4 Offset: 0x1727CE4 VA: 0x1727CE4
	private void RefreshTokenView() { }

	// RVA: 0x17280B4 Offset: 0x17280B4 VA: 0x17280B4
	private void OnClickBtnRule() { }

	// RVA: 0x1728218 Offset: 0x1728218 VA: 0x1728218
	private void OnClickBtnClose() { }

	// RVA: 0x17282D0 Offset: 0x17282D0 VA: 0x17282D0
	private void OnFirstInAnimationStoped() { }

	// RVA: 0x17283B0 Offset: 0x17283B0 VA: 0x17283B0
	private void OnClickStandardAds(UiStandardAdsClickContext ctx) { }

	// RVA: 0x1721288 Offset: 0x1721288 VA: 0x1721288
	private void RefreshShareRed() { }

	// RVA: 0x1728684 Offset: 0x1728684 VA: 0x1728684
	private void OnClickBtnShare() { }

	// RVA: 0x1728908 Offset: 0x1728908 VA: 0x1728908
	private void DoShare(ClientActivityDesc clientActivityDesc) { }

	// RVA: 0x1728B84 Offset: 0x1728B84 VA: 0x1728B84
	private void OnShareClose() { }

	// RVA: 0x1728D34 Offset: 0x1728D34 VA: 0x1728D34
	private void OnClickBtnMission() { }

	// RVA: 0x1728F28 Offset: 0x1728F28 VA: 0x1728F28
	private void OnClickBtnExchange() { }

	// RVA: 0x17270A4 Offset: 0x17270A4 VA: 0x17270A4
	private void SetShareBgView(bool show) { }

	// RVA: 0x1722B1C Offset: 0x1722B1C VA: 0x1722B1C
	private void OnGotoNavigation(uint entranceType) { }

	// RVA: 0x1729100 Offset: 0x1729100 VA: 0x1729100 Slot: 83
	public virtual EBigEventTemplateType GetTemplateType() { }

	[CompilerGenerated]
	// RVA: 0x1729158 Offset: 0x1729158 VA: 0x1729158 Slot: 79
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x1729160 Offset: 0x1729160 VA: 0x1729160
	public void set_TemplateUseType(EBigEventTemplateUseType value) { }

	[CompilerGenerated]
	// RVA: 0x1729168 Offset: 0x1729168 VA: 0x1729168
	public EBigEventTemplateType get_TemplateType() { }

	[CompilerGenerated]
	// RVA: 0x1729170 Offset: 0x1729170 VA: 0x1729170
	public void set_TemplateType(EBigEventTemplateType value) { }

	// RVA: 0x1723E58 Offset: 0x1723E58 VA: 0x1723E58 Slot: 81
	public void OnTemplateUIInit() { }

	// RVA: 0x1727E70 Offset: 0x1727E70 VA: 0x1727E70
	private void RefreshUGCStyle() { }

	// RVA: 0x1729178 Offset: 0x1729178 VA: 0x1729178
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1729240 Offset: 0x1729240 VA: 0x1729240
	private void <TryPlayFirstInAnim>b__37_0() { }

	[CompilerGenerated]
	// RVA: 0x1729248 Offset: 0x1729248 VA: 0x1729248
	private void <OnTemplateUIInit>b__92_0() { }

	[CompilerGenerated]
	// RVA: 0x17292F8 Offset: 0x17292F8 VA: 0x17292F8
	private void <OnTemplateUIInit>b__92_1() { }

	// RVA: 0x1729378 Offset: 0x1729378 VA: 0x1729378
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1729380 Offset: 0x1729380 VA: 0x1729380
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x1729388 Offset: 0x1729388 VA: 0x1729388
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1729390 Offset: 0x1729390 VA: 0x1729390
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x1729398 Offset: 0x1729398 VA: 0x1729398
	public void <>iFixBaseProxy_OnShare(bool P0, int P1) { }

	// RVA: 0x17293A0 Offset: 0x17293A0 VA: 0x17293A0
	public void <>iFixBaseProxy_OnCopyShareLink(bool P0) { }

	// RVA: 0x17293A8 Offset: 0x17293A8 VA: 0x17293A8
	public void <>iFixBaseProxy_OnSaveSharePhoto(bool P0) { }

	// RVA: 0x17293B0 Offset: 0x17293B0 VA: 0x17293B0
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x17293B8 Offset: 0x17293B8 VA: 0x17293B8
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x17293C0 Offset: 0x17293C0 VA: 0x17293C0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ShareStatus // TypeDefIndex: 14784
{

	// Fields
	public int value__; // 0x0
	public const UIBigEvent_GlobalProgressController.ShareStatus Sharing = 1;
	public const UIBigEvent_GlobalProgressController.ShareStatus Submit = 2;
	public const UIBigEvent_GlobalProgressController.ShareStatus Receive = 4;
}
