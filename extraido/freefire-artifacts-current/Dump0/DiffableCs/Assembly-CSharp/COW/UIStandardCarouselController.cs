// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIStandardCarouselController : UIBaseController // TypeDefIndex: 19217
{

	// Fields
	protected UIStandardAdsView m_View; // 0xB0
	protected UICenterOnChild m_wrapCenter; // 0xB8
	protected List<UILobbyDotController> m_DotCtrls; // 0xC0
	protected List<UIClanWarAwardBannerCarouselItemController> m_CarouselItem; // 0xC8
	protected int m_LastSelectedIndex; // 0xD0
	protected List<BaseItemInfo> m_CarouselInfoList; // 0xD8
	protected uint m_AutoScrollDelayCallID; // 0xE0
	protected UIDragScrollView m_Drag; // 0xE8
	protected UINavigationUtil.UINavigationFrom m_NavType; // 0xF0
	protected bool m_NeedGopos; // 0xF4
	protected Action<int> m_CenterOnCallBack; // 0xF8
	public uint TopAwardId; // 0x100
	protected const int DefaultDotWidth = 20;
	protected const int DefaultDotHeight = 5;
	protected const int DotsOnCdnPosY = -220;
	protected int m_DotsBelowCdnPosY; // 0x104
	protected int m_Width; // 0x108
	protected int m_Heidth; // 0x10C
	protected float m_ScrollTime; // 0x110
	protected bool m_IsAutoScrollView; // 0x114
	protected bool m_IsDragStopAutoScroll; // 0x115
	public uint m_TopAwardId; // 0x118
	protected AdsLogEventType m_AdsLogEventType; // 0x11C

	// Methods

	// RVA: 0x2AEF45C Offset: 0x2AEF45C VA: 0x2AEF45C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2AEF508 Offset: 0x2AEF508 VA: 0x2AEF508 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2AEF834 Offset: 0x2AEF834 VA: 0x2AEF834 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2AEF900 Offset: 0x2AEF900 VA: 0x2AEF900
	public void UpdatePanelDepth(int newDepth) { }

	// RVA: 0x2AEF9A0 Offset: 0x2AEF9A0 VA: 0x2AEF9A0
	public void UpdateDragContentDepth(int newDepth) { }

	// RVA: 0x2AEFAC0 Offset: 0x2AEFAC0 VA: 0x2AEFAC0
	public void SetAutoScroll(bool isAutoScroll, float scrollTime, bool IsDragStopAutoScroll = false) { }

	// RVA: 0x2AEFE30 Offset: 0x2AEFE30 VA: 0x2AEFE30
	public void OnDragStarted() { }

	// RVA: 0x2AEFEEC Offset: 0x2AEFEEC VA: 0x2AEFEEC
	public void OnDragFinished() { }

	// RVA: 0x2AF006C Offset: 0x2AF006C VA: 0x2AF006C
	public int GetLastSelectedIndex() { }

	// RVA: 0x2AF00CC Offset: 0x2AF00CC VA: 0x2AF00CC
	public void ScrollTo(int index) { }

	// RVA: 0x2AF01CC Offset: 0x2AF01CC VA: 0x2AF01CC
	public void InitSize(int width, int height, bool autoResizeBoxCollider = true) { }

	// RVA: 0x2AF034C Offset: 0x2AF034C VA: 0x2AF034C
	public void SetContentView(int width, int height, int posY, int dotPosY, int contentWidth, int contentHeight, int adsWidth, int adsHeight) { }

	// RVA: 0x2AF04FC Offset: 0x2AF04FC VA: 0x2AF04FC
	public void SetViewData(List<BaseItemInfo> itemInfoList, UINavigationUtil.UINavigationFrom newNavType, int dotWidth = 20, int dotHeight = 5, UIStandardCarouselController.EDotPosType dotPosType = 0, int dosOffsetPosY = 0, bool reuseItem = true, uint topId = 0) { }

	// RVA: 0x2AF0F48 Offset: 0x2AF0F48 VA: 0x2AF0F48
	public void SetGridValue(int cellWidth, int cellHeight, UIWidget.Pivot pivot = 4) { }

	// RVA: 0x2AF0FFC Offset: 0x2AF0FFC VA: 0x2AF0FFC
	protected void OnAutoScrollAdItem() { }

	// RVA: 0x2AF1140 Offset: 0x2AF1140 VA: 0x2AF1140
	public List<UIClanWarAwardBannerCarouselItemController> GetAdsItem() { }

	// RVA: 0x2AF11A0 Offset: 0x2AF11A0 VA: 0x2AF11A0
	public void SetCenterOnCallBack(Action<int> callback) { }

	// RVA: 0x2AF1210 Offset: 0x2AF1210 VA: 0x2AF1210
	private void GetCenterItem(GameObject centerGo) { }

	// RVA: 0x2AF1444 Offset: 0x2AF1444 VA: 0x2AF1444
	private void onAdsClicked() { }

	// RVA: 0x2AF14A0 Offset: 0x2AF14A0 VA: 0x2AF14A0
	public void SetDotSpriteType(UIBasicSprite.Type type) { }

	// RVA: 0x2AF1638 Offset: 0x2AF1638 VA: 0x2AF1638
	public void SetDotSprite(string enableName, string disableName, bool makePixelPerfect = true) { }

	// RVA: 0x2AF17F4 Offset: 0x2AF17F4 VA: 0x2AF17F4
	public void SetDotLocalPosition(Vector3 pos) { }

	// RVA: 0x2AF18AC Offset: 0x2AF18AC VA: 0x2AF18AC
	public void ShowDots(bool isShow) { }

	// RVA: 0x2AF1934 Offset: 0x2AF1934 VA: 0x2AF1934
	public void ShowDotEnableBG(bool isShow) { }

	// RVA: 0x2AF1AE4 Offset: 0x2AF1AE4 VA: 0x2AF1AE4
	public void SetDotColor(Color enableColor, Color disableColor) { }

	// RVA: 0x2AF1D0C Offset: 0x2AF1D0C VA: 0x2AF1D0C
	public void SetAdsLogEventType(AdsLogEventType type) { }

	// RVA: 0x2AF1D74 Offset: 0x2AF1D74 VA: 0x2AF1D74
	public void OpenAwardWindow() { }

	// RVA: 0x2AF1F6C Offset: 0x2AF1F6C VA: 0x2AF1F6C
	public void .ctor() { }

	// RVA: 0x2AF20E8 Offset: 0x2AF20E8 VA: 0x2AF20E8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2AF20F0 Offset: 0x2AF20F0 VA: 0x2AF20F0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EDotPosType // TypeDefIndex: 19216
{

	// Fields
	public int value__; // 0x0
	public const UIStandardCarouselController.EDotPosType OnCdn = 0;
	public const UIStandardCarouselController.EDotPosType BelowCdn = 1;
	public const UIStandardCarouselController.EDotPosType BelowCdnXY = 2;
}
