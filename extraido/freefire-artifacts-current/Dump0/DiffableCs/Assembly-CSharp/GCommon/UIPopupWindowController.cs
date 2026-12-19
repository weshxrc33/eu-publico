// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[AddComponentMenu("")]
public class UIPopupWindowController : UIBaseController // TypeDefIndex: 39398
{

	// Fields
	protected UIBaseNavigationController m_NavigationController; // 0xB0
	protected List<UITweener> m_PopupTweener; // 0xB8
	protected UIPanel m_MainPanel; // 0xC0
	protected UIPanel[] m_ChildPanels; // 0xC8
	public UIPopWindowFrameStyle m_frameStyle; // 0xD0
	protected UIPopupGlassBG m_Glass; // 0xD8
	public UIGlassBGController GlassCtrl; // 0xE0
	protected bool m_IsCoverSparkPet; // 0xE8
	protected bool m_IsCoverPrePopWnd; // 0xE9
	protected bool m_IsCoverFullscreen; // 0xEA
	private bool m_IsIndependentDepth; // 0xEB
	protected int m_TargetDepth; // 0xEC

	// Properties
	public virtual bool NeedInGamePopupListChangeNotify { get; }

	// Methods

	// RVA: 0x72F4E8C Offset: 0x72F4E8C VA: 0x72F4E8C Slot: 56
	public virtual string Rule() { }

	// RVA: 0x72F4ED8 Offset: 0x72F4ED8 VA: 0x72F4ED8 Slot: 57
	public virtual bool OverrideRuleBtnClick() { }

	// RVA: 0x72F4EE0 Offset: 0x72F4EE0 VA: 0x72F4EE0 Slot: 58
	public virtual string CustomTitle() { }

	// RVA: 0x72F4F2C Offset: 0x72F4F2C VA: 0x72F4F2C Slot: 59
	public virtual int GlassDelay() { }

	// RVA: 0x72F4F34 Offset: 0x72F4F34 VA: 0x72F4F34 Slot: 60
	public virtual int MinGroupDepth() { }

	// RVA: 0x72F4F3C Offset: 0x72F4F3C VA: 0x72F4F3C Slot: 61
	public virtual bool EnablePlayTweenAminAgain() { }

	// RVA: 0x72F4F44 Offset: 0x72F4F44 VA: 0x72F4F44 Slot: 62
	protected virtual string AnimationConfogPath() { }

	// RVA: 0x72F4F88 Offset: 0x72F4F88 VA: 0x72F4F88 Slot: 63
	protected virtual void OnTweenAnimationFinish() { }

	// RVA: 0x72F4F8C Offset: 0x72F4F8C VA: 0x72F4F8C Slot: 64
	protected virtual bool UseCustomizedAnimation() { }

	// RVA: 0x72F4F94 Offset: 0x72F4F94 VA: 0x72F4F94 Slot: 65
	public virtual void BeforeForceClose() { }

	// RVA: 0x72F4F98 Offset: 0x72F4F98 VA: 0x72F4F98
	public UIPopupWindowTopBtnController ShowCloseBtn(EventDelegate.Callback action) { }

	// RVA: 0x72F5134 Offset: 0x72F5134 VA: 0x72F5134 Slot: 14
	protected override void Awake() { }

	// RVA: 0x72F5E68 Offset: 0x72F5E68 VA: 0x72F5E68 Slot: 66
	protected virtual ResourceID GetFrameResourceId() { }

	// RVA: 0x72F5E88 Offset: 0x72F5E88 VA: 0x72F5E88 Slot: 67
	public virtual bool NeedSetLobbyObjectVisibleState() { }

	// RVA: 0x72F5E90 Offset: 0x72F5E90 VA: 0x72F5E90 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x72F5E98 Offset: 0x72F5E98 VA: 0x72F5E98
	public void InitDepth(int startDepth) { }

	// RVA: 0x72F6070 Offset: 0x72F6070 VA: 0x72F6070 Slot: 68
	protected virtual void OnInitDepth() { }

	// RVA: 0x72F6074 Offset: 0x72F6074 VA: 0x72F6074
	public void SetTitleKey(string key) { }

	// RVA: 0x72F6134 Offset: 0x72F6134 VA: 0x72F6134
	public void SetNavigationController(UIBaseNavigationController navigationController) { }

	// RVA: 0x72F6170 Offset: 0x72F6170 VA: 0x72F6170 Slot: 69
	protected virtual void OnSetNavigationController() { }

	// RVA: 0x72F57E8 Offset: 0x72F57E8 VA: 0x72F57E8
	public void AddTweenByConfig(UIPanel mainPanel) { }

	// RVA: 0x72F6174 Offset: 0x72F6174 VA: 0x72F6174
	public void DisableTween() { }

	// RVA: 0x72F62D0 Offset: 0x72F62D0 VA: 0x72F62D0
	public void EnableTweenAnimAgian() { }

	// RVA: 0x72F6470 Offset: 0x72F6470 VA: 0x72F6470
	public int GetMainPanelDepth() { }

	// RVA: 0x72F648C Offset: 0x72F648C VA: 0x72F648C
	public int GetMaxPanelDepth() { }

	// RVA: 0x72F6738 Offset: 0x72F6738 VA: 0x72F6738
	public void IncreasePanelDepth(uint incrementDepth) { }

	// RVA: 0x72F67E4 Offset: 0x72F67E4 VA: 0x72F67E4
	public void SetIndependentDepth() { }

	// RVA: 0x72F68C4 Offset: 0x72F68C4 VA: 0x72F68C4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: -1 Offset: -1 Slot: 23
	protected override T OpenChildController<T>(Transform parent, Vector3 localPosition, EUIAnchor anchor = 0, bool noCache = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E775C Offset: 0x79E775C VA: 0x79E775C
	|-UIPopupWindowController.OpenChildController<object>
	*/

	// RVA: 0x72F6AEC Offset: 0x72F6AEC VA: 0x72F6AEC Slot: 25
	protected override void OnChildControllerOpenChildController() { }

	// RVA: 0x72F6C40 Offset: 0x72F6C40 VA: 0x72F6C40 Slot: 70
	public virtual bool ClosedByEsc() { }

	// RVA: 0x72F6C48 Offset: 0x72F6C48 VA: 0x72F6C48 Slot: 71
	public virtual bool IgnoreEsc() { }

	// RVA: 0x72F6C50 Offset: 0x72F6C50 VA: 0x72F6C50 Slot: 72
	public virtual void EnterByReturn() { }

	// RVA: 0x72F6C54 Offset: 0x72F6C54 VA: 0x72F6C54
	public void SetColliderMaskAlpha(UISprite mask, float alpha = 0) { }

	// RVA: 0x72F3C30 Offset: 0x72F3C30 VA: 0x72F3C30
	public bool HasGlassEnabledInPopupWindowList() { }

	// RVA: 0x72F6D38 Offset: 0x72F6D38 VA: 0x72F6D38 Slot: 73
	public virtual void OnPopupWindowListChange() { }

	// RVA: 0x72F6D3C Offset: 0x72F6D3C VA: 0x72F6D3C Slot: 74
	public virtual bool get_NeedInGamePopupListChangeNotify() { }

	// RVA: 0x72F6D44 Offset: 0x72F6D44 VA: 0x72F6D44
	public bool IsCoverPrePopupWnd() { }

	// RVA: 0x72F6D90 Offset: 0x72F6D90 VA: 0x72F6D90
	public bool IsCoverSparkPet() { }

	// RVA: 0x72F6D98 Offset: 0x72F6D98 VA: 0x72F6D98
	public bool IsCoveredByPopupWnd() { }

	// RVA: 0x72F6FA4 Offset: 0x72F6FA4 VA: 0x72F6FA4
	public bool IsCoverFullscreen() { }

	// RVA: 0x72F6FF0 Offset: 0x72F6FF0 VA: 0x72F6FF0 Slot: 75
	public virtual void OnNavigationBack() { }

	// RVA: 0x72F6FF4 Offset: 0x72F6FF4 VA: 0x72F6FF4 Slot: 76
	public virtual void OnNavigationClosed() { }

	// RVA: 0x72F6FF8 Offset: 0x72F6FF8 VA: 0x72F6FF8 Slot: 77
	public virtual void AfterPopupGlassBgReady() { }

	// RVA: 0x72F6FFC Offset: 0x72F6FFC VA: 0x72F6FFC
	public void HideFrame() { }

	// RVA: 0x72F2C50 Offset: 0x72F2C50 VA: 0x72F2C50
	public void .ctor() { }
}
