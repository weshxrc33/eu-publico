// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIStandardAdsController : UIBaseController // TypeDefIndex: 19213
{

	// Fields
	protected UIStandardAdsView m_View; // 0xB0
	protected UICenterOnChild m_wrapCenter; // 0xB8
	protected List<UILobbyDotController> m_DotCtrls; // 0xC0
	protected List<UIStandardAdsItemController> m_AdItems; // 0xC8
	protected int m_LastSelectedIndex; // 0xD0
	protected List<UIModelLobbyAds.AdInfo> m_AdInfoList; // 0xD8
	protected uint m_AutoScrollDelayCallID; // 0xE0
	protected UIDragScrollView m_Drag; // 0xE8
	protected UINavigationUtil.UINavigationFrom m_NavType; // 0xF0
	protected bool m_NeedGopos; // 0xF4
	protected Action<int> m_CenterOnCallBack; // 0xF8
	protected const int DefaultDotWidth = 20;
	protected const int DefaultDotHeight = 5;
	protected const int DotsOnCdnPosY = -220;
	protected int m_DotsBelowCdnPosY; // 0x100
	protected int m_Width; // 0x104
	protected int m_Heidth; // 0x108
	protected float m_ScrollTime; // 0x10C
	protected bool m_IsAutoScrollView; // 0x110
	protected bool m_IsDragStopAutoScroll; // 0x111
	protected AdsLogEventType m_AdsLogEventType; // 0x114

	// Methods

	// RVA: 0x2AEB8CC Offset: 0x2AEB8CC VA: 0x2AEB8CC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2AEB978 Offset: 0x2AEB978 VA: 0x2AEB978 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2AEBCA4 Offset: 0x2AEBCA4 VA: 0x2AEBCA4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2AEBD70 Offset: 0x2AEBD70 VA: 0x2AEBD70
	public void UpdatePanelDepth(int newDepth) { }

	// RVA: 0x2AEBE10 Offset: 0x2AEBE10 VA: 0x2AEBE10
	public void UpdateDragContentDepth(int newDepth) { }

	// RVA: 0x2AEBF30 Offset: 0x2AEBF30 VA: 0x2AEBF30
	public void SetAutoScroll(bool isAutoScroll, float scrollTime, bool IsDragStopAutoScroll = false) { }

	// RVA: 0x2AEC298 Offset: 0x2AEC298 VA: 0x2AEC298
	public void OnDragStarted() { }

	// RVA: 0x2AEC34C Offset: 0x2AEC34C VA: 0x2AEC34C
	public void OnDragFinished() { }

	// RVA: 0x2AEC4C4 Offset: 0x2AEC4C4 VA: 0x2AEC4C4
	public int GetLastSelectedIndex() { }

	// RVA: 0x2AEC524 Offset: 0x2AEC524 VA: 0x2AEC524
	public void ScrollTo(int index) { }

	// RVA: 0x2AEC61C Offset: 0x2AEC61C VA: 0x2AEC61C
	public void ResetToFirstPage() { }

	// RVA: 0x2AEC750 Offset: 0x2AEC750 VA: 0x2AEC750
	public void InitSize(int width, int height, bool autoResizeBoxCollider = true) { }

	// RVA: 0x2AEC8C8 Offset: 0x2AEC8C8 VA: 0x2AEC8C8
	public void SetContentView(int width, int height, int posY, int dotPosY, int contentWidth, int contentHeight, int adsWidth, int adsHeight) { }

	// RVA: 0x2AECA70 Offset: 0x2AECA70 VA: 0x2AECA70
	public void SetViewData(List<UIModelLobbyAds.AdInfo> adInfoList, UINavigationUtil.UINavigationFrom newNavType, int dotWidth = 20, int dotHeight = 5, UIStandardAdsController.EDotPosType dotPosType = 0, int dosOffsetPosY = 0, bool reuseItem = true, StandaddAdsItemType type = 0, bool usePrefabDotsPosition = false) { }

	// RVA: 0x2AED664 Offset: 0x2AED664 VA: 0x2AED664
	public void SetGridValue(int cellWidth, int cellHeight, UIWidget.Pivot pivot = 4) { }

	// RVA: 0x2AED710 Offset: 0x2AED710 VA: 0x2AED710
	protected void OnAutoScrollAdItem() { }

	// RVA: 0x2AED84C Offset: 0x2AED84C VA: 0x2AED84C
	public List<UIStandardAdsItemController> GetAdsItem() { }

	// RVA: 0x2AED8AC Offset: 0x2AED8AC VA: 0x2AED8AC
	public void SetCenterOnCallBack(Action<int> callback) { }

	// RVA: 0x2AED91C Offset: 0x2AED91C VA: 0x2AED91C
	private void GetCenterItem(GameObject centerGo) { }

	// RVA: 0x2AEDB50 Offset: 0x2AEDB50 VA: 0x2AEDB50
	private void onAdsClicked() { }

	// RVA: 0x2AEE0D0 Offset: 0x2AEE0D0 VA: 0x2AEE0D0
	public void SetDotSpriteType(UIBasicSprite.Type type) { }

	// RVA: 0x2AEE2A0 Offset: 0x2AEE2A0 VA: 0x2AEE2A0
	public void SetDotSprite(string enableName, string disableName, bool makePixelPerfect = true) { }

	// RVA: 0x2AEE454 Offset: 0x2AEE454 VA: 0x2AEE454
	public void SetDotLocalPosition(Vector3 pos) { }

	// RVA: 0x2AEE504 Offset: 0x2AEE504 VA: 0x2AEE504
	public void ShowDots(bool isShow) { }

	// RVA: 0x2AEE584 Offset: 0x2AEE584 VA: 0x2AEE584
	public void ShowDotEnableBG(bool isShow) { }

	// RVA: 0x2AEE72C Offset: 0x2AEE72C VA: 0x2AEE72C
	public void SetDotColor(Color enableColor, Color disableColor) { }

	// RVA: 0x2AEE94C Offset: 0x2AEE94C VA: 0x2AEE94C
	public void SetAdsLogEventType(AdsLogEventType type) { }

	// RVA: 0x2AEE9B4 Offset: 0x2AEE9B4 VA: 0x2AEE9B4
	public void .ctor() { }

	// RVA: 0x2AEEB30 Offset: 0x2AEEB30 VA: 0x2AEEB30
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2AEEB38 Offset: 0x2AEEB38 VA: 0x2AEEB38
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDotPosType // TypeDefIndex: 19212
{

	// Fields
	public int value__; // 0x0
	public const UIStandardAdsController.EDotPosType OnCdn = 0;
	public const UIStandardAdsController.EDotPosType BelowCdn = 1;
	public const UIStandardAdsController.EDotPosType BelowCdnXY = 2;
}
