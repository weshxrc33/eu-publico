// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMapThrowerUseBtnController : UIBaseController // TypeDefIndex: 17397
{

	// Fields
	public static float MapThrowerMaxDragDis; // 0x0
	private static float MapThrowerMaxDragDisSquare; // 0x4
	private static float MapThrowerQuickDragDis; // 0x8
	private static float MapThrowerQuickDragDisSquare; // 0xC
	private static float MapThrowerCancelRadius; // 0x10
	private static float MapThrowerCancelRadiusSquare; // 0x14
	private UIHudMapThrowerUseBtnView m_View; // 0xB0
	private EMapThrowerInteracteType m_InteracteType; // 0xB8
	private CEPHHKLOMAI m_LastPhase; // 0xBC
	private VisualInstanceHolder m_UIFXHolder; // 0xC0
	private float m_OfffsetX; // 0xC8
	private bool m_IsPressed; // 0xCC
	private float m_PressTime; // 0xD0
	private Vector3 m_MapThrowerBtnOriginalPos; // 0xD4
	private Vector3 m_MapThrowerBtnStartPos; // 0xE0
	private Vector3 m_MapThrowerBtnPressPos; // 0xEC
	private Vector3 m_CurDirection; // 0xF8
	private Camera m_Camera; // 0x108
	private bool m_GlobalTouchEnd; // 0x110
	private List<GameObject> m_CircleList; // 0x118
	private List<UISprite> m_ItemSpriteList; // 0x120
	private Dictionary<uint, int> m_ItemIdToIndex; // 0x128
	private int m_SelectedCircleIndex; // 0x130
	private uint m_QuickUseMapThrowerItemId; // 0x134
	private GEventMapThrowerRouletteCtrl m_GEventMapThrowerRouletteCtrl; // 0x138
	private bool m_CanShowByJoinEmoteFlag; // 0x140
	private bool m_CanShowByActionBtnFlag; // 0x141
	private bool m_CanShowByCSShopBtnFlag; // 0x142

	// Methods

	// RVA: 0x2235D50 Offset: 0x2235D50 VA: 0x2235D50
	public static ResourceID GetResourceID() { }

	// RVA: 0x2235E04 Offset: 0x2235E04 VA: 0x2235E04 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x22370E8 Offset: 0x22370E8 VA: 0x22370E8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2237354 Offset: 0x2237354 VA: 0x2237354
	private void Update() { }

	// RVA: 0x2237B2C Offset: 0x2237B2C VA: 0x2237B2C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2236E64 Offset: 0x2236E64 VA: 0x2236E64
	private void UpdateAxisTouchingThroughArea() { }

	// RVA: 0x2237CDC Offset: 0x2237CDC VA: 0x2237CDC
	private void RefreshTouchThroughAreaEnable() { }

	// RVA: 0x2237E54 Offset: 0x2237E54 VA: 0x2237E54
	private void OnRouletteGlobalTouchEnd(int value) { }

	// RVA: 0x22373B4 Offset: 0x22373B4 VA: 0x22373B4
	private void UpdateMapThrowerRoulette() { }

	// RVA: 0x22380D0 Offset: 0x22380D0 VA: 0x22380D0
	private int GetSectorIndexFromDirection(Vector3 direction) { }

	// RVA: 0x223838C Offset: 0x223838C VA: 0x223838C
	private void UpdateCircleHighlight(int index) { }

	// RVA: 0x2236D58 Offset: 0x2236D58 VA: 0x2236D58
	private void InitQuickUseMapThrowerItemId() { }

	// RVA: 0x22384CC Offset: 0x22384CC VA: 0x22384CC
	private void OnMapThrowerChoose(uint itemId) { }

	// RVA: 0x2237EC8 Offset: 0x2237EC8 VA: 0x2237EC8
	private void RefreshSelectedCircleIndex() { }

	// RVA: 0x2238554 Offset: 0x2238554 VA: 0x2238554
	private void OnMapThrowerBtnClick() { }

	// RVA: 0x22386F4 Offset: 0x22386F4 VA: 0x22386F4
	private void OnQuickUseMapThrower() { }

	// RVA: 0x223893C Offset: 0x223893C VA: 0x223893C
	private void OnNewPhaseStarted(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x2236988 Offset: 0x2236988 VA: 0x2236988
	private void RefreshBtnType() { }

	// RVA: 0x2238A10 Offset: 0x2238A10 VA: 0x2238A10
	private void RefreshVisibility() { }

	// RVA: 0x2238E64 Offset: 0x2238E64 VA: 0x2238E64
	private void OnTogetherCsShopConflictShow(bool canShow) { }

	// RVA: 0x2238FA4 Offset: 0x2238FA4 VA: 0x2238FA4
	private void OnActionBtnVisibleChange(bool visible) { }

	// RVA: 0x223900C Offset: 0x223900C VA: 0x223900C
	private void OnCSShopBtnVisibleChange(bool flag) { }

	// RVA: 0x2238DF0 Offset: 0x2238DF0 VA: 0x2238DF0
	private void SetJoinEmoteFlagVisibility(bool v) { }

	// RVA: 0x2238D7C Offset: 0x2238D7C VA: 0x2238D7C
	private void SetActionBtnFlagVisibility(bool v) { }

	// RVA: 0x22390E8 Offset: 0x22390E8 VA: 0x22390E8
	public void .ctor() { }

	// RVA: 0x2239304 Offset: 0x2239304 VA: 0x2239304
	private static void .cctor() { }

	// RVA: 0x2239364 Offset: 0x2239364 VA: 0x2239364
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x223936C Offset: 0x223936C VA: 0x223936C
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2239374 Offset: 0x2239374 VA: 0x2239374
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
