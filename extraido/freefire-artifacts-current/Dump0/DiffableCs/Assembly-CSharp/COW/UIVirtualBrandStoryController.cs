// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIVirtualBrandStoryController : UINavigationController, IEasyList // TypeDefIndex: 24007
{

	// Fields
	private UIVirtualBrandStoryView m_View; // 0x128
	private UIStandardAdsController m_DraftCtrl; // 0x130
	private UIStandardAdsController m_BrandBgCtrl; // 0x138
	private UIModelVirtualBrand m_Model; // 0x140
	private const int DRAFT_SCROLLVIEW_DEPTH = -2;
	private const int BRAND_BG_DEPTH_SCROLLVIEW_DEPTH = -3;
	private const int DRAFT_DRAG_CONTENT_DEPTH = 1;
	private const int BRAND_BG_DRAG_CONTENT_DEPTH = 0;
	private const int BRAND_BG_DOT_POSX = 0;
	private const int BRAND_BG_DOT_POSY = -320;
	private const int BRAND_BG_DOT_CELL_WIDTH = 35;
	private const int BRAND_BG_DOT_CELL_HEIGHT = 20;
	private const int BRAND_BG_AUTO_SCROLL_TIME = 6;
	private const int DRAFT_WIDTH = 286;
	private const int DRAFT_HEIGHT = 390;
	private const int BRAND_BG_WIDTH = 1750;
	private const int BRAND_BG_HEIGHT = 1070;
	private const string BRAND_BG_ENABLE_SPRITE_NAME = "FF_UI_VirtualBrand_PagesBG_1";
	private const string BRAND_BG_DISABLE_SPRITE_NAME = "FF_UI_VirtualBrand_PagesBG_2";
	private const string LOCAL_SAVE_IS_DRAFT_LIKED = "VirtualBrandStoryIsGetLikeAward";
	private const string DRAFT_TIPS_KEY = "T_36_DY_VB_SKETCH_EX";
	private Vector3 m_DraftLikeIconPos; // 0x148
	private Vector3 m_DraftLikeBgPos; // 0x154
	private uint m_CurBrandId; // 0x160
	private int m_CurDraftIndex; // 0x164
	private bool m_SketchOn; // 0x168
	private uint m_GuideDelayCallTid; // 0x16C
	public const string VIRTUAL_BRAND_LIKE_GUIDE = "VIRTUAL_BRAND_LIKE_GUIDE_{0}_{1}";
	private const uint DELAY_TIME = 4;
	private List<GameObject> m_DraftLikeDefaultIconList; // 0x170
	private List<GameObject> m_DraftLikedIconList; // 0x178
	private readonly Dictionary<uint, ulong> m_VirtualBrandIDViewTimeDict; // 0x180
	private ulong m_TabStartShowTime; // 0x188
	private ulong m_TabEndShowTime; // 0x190
	private EventLogger.EventNaviTabViewTime m_EventTypeVirtualBrandViewTimeInfo; // 0x198

	// Methods

	// RVA: 0x422A594 Offset: 0x422A594 VA: 0x422A594
	public static ResourceID GetResourceID() { }

	// RVA: 0x422A640 Offset: 0x422A640 VA: 0x422A640 Slot: 78
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x422A6B0 Offset: 0x422A6B0 VA: 0x422A6B0 Slot: 77
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x422A790 Offset: 0x422A790 VA: 0x422A790 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x422BBE0 Offset: 0x422BBE0 VA: 0x422BBE0 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x422C188 Offset: 0x422C188 VA: 0x422C188 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x422C8AC Offset: 0x422C8AC VA: 0x422C8AC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x422C978 Offset: 0x422C978 VA: 0x422C978
	public void SetDraftUIData(int index) { }

	// RVA: 0x422AB9C Offset: 0x422AB9C VA: 0x422AB9C
	private void InitBrandList() { }

	// RVA: 0x422AFB0 Offset: 0x422AFB0 VA: 0x422AFB0
	public void SetViewData() { }

	// RVA: 0x422CE30 Offset: 0x422CE30 VA: 0x422CE30
	private void ShowDraftScrollBtns(bool isShow) { }

	// RVA: 0x422D28C Offset: 0x422D28C VA: 0x422D28C Slot: 72
	public override EFrontendBGMType GetBGMType() { }

	// RVA: 0x422CC94 Offset: 0x422CC94 VA: 0x422CC94
	private GameObject CreateDraftChildObject(GameObject obj, Transform parent, Vector3 pos) { }

	// RVA: 0x422D2EC Offset: 0x422D2EC VA: 0x422D2EC
	private void HideLikeBubble() { }

	// RVA: 0x422CF30 Offset: 0x422CF30 VA: 0x422CF30
	private void ShowLikeBubbleIfNeed() { }

	// RVA: 0x422A8C8 Offset: 0x422A8C8 VA: 0x422A8C8
	private void InitBrandViewTimeData() { }

	// RVA: 0x422BFA8 Offset: 0x422BFA8 VA: 0x422BFA8
	private void AddBrandViewTimeInfoToList(EventLogger.EventNaviTabViewTime viewTimeInfo, uint brandID, ulong viewTime) { }

	// RVA: 0x422BE40 Offset: 0x422BE40 VA: 0x422BE40
	private void UpdateSelectedBrandViewTime(uint lastSelectBrandId) { }

	// RVA: 0x422D594 Offset: 0x422D594 VA: 0x422D594
	private void OnStoryItemClicked(uint selectedBrandId) { }

	// RVA: 0x422D6E8 Offset: 0x422D6E8 VA: 0x422D6E8 Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x422D9F4 Offset: 0x422D9F4 VA: 0x422D9F4
	private void OnBtnDraftTipsClick() { }

	// RVA: 0x422DC34 Offset: 0x422DC34 VA: 0x422DC34
	private void OnBtnKnowMoreClick() { }

	// RVA: 0x422DE28 Offset: 0x422DE28 VA: 0x422DE28
	private void OnBtnLikeClick() { }

	// RVA: 0x422E210 Offset: 0x422E210 VA: 0x422E210
	private void OnBtnNextDraftClick() { }

	// RVA: 0x422E28C Offset: 0x422E28C VA: 0x422E28C
	private void OnBtnPreDraftClick() { }

	// RVA: 0x422E308 Offset: 0x422E308 VA: 0x422E308
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x422E45C Offset: 0x422E45C VA: 0x422E45C
	private bool <InitBrandList>b__43_0(uint id) { }

	// RVA: 0x422E46C Offset: 0x422E46C VA: 0x422E46C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x422E474 Offset: 0x422E474 VA: 0x422E474
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x422E47C Offset: 0x422E47C VA: 0x422E47C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x422E484 Offset: 0x422E484 VA: 0x422E484
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x422E48C Offset: 0x422E48C VA: 0x422E48C
	public EFrontendBGMType <>iFixBaseProxy_GetBGMType() { }

	// RVA: 0x422E494 Offset: 0x422E494 VA: 0x422E494
	public void <>iFixBaseProxy_OnHelpButtonClick() { }
}
