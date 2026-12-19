// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBRMatchReviewEventItemController : UIBaseController // TypeDefIndex: 19906
{

	// Fields
	private UIBRMatchReviewEventItemView m_View; // 0xB0
	private EJOOBILOJIF m_EventData; // 0xB8
	private readonly List<UIWidget> m_AllWidgets; // 0xC0
	private readonly List<int> m_OriginalWidgetDepths; // 0xC8
	private const int MIN_WIDGET_DEPTH = 6;
	private const int PARACHUTE_ICON_SIZE = 38;
	private const float PARACHUTE_ICON_ALPHA = 0.6;
	private const float PARACHUTE_ICON_OFFSET_Y = 10;
	private int m_DefaultIconWidth; // 0xD0
	private int m_DefaultIconHeight; // 0xD4
	private Vector3 m_DefaultIconLocalPosition; // 0xD8
	private bool m_HasDefaultIconStyle; // 0xE4

	// Properties
	public MHMEKAFCFGB EventType { get; }

	// Methods

	// RVA: 0x2E28448 Offset: 0x2E28448 VA: 0x2E28448
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E284FC Offset: 0x2E284FC VA: 0x2E284FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E28A18 Offset: 0x2E28A18 VA: 0x2E28A18 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2E28A7C Offset: 0x2E28A7C VA: 0x2E28A7C
	public void SetData(EJOOBILOJIF evt, Color teamColor) { }

	// RVA: 0x2E28E58 Offset: 0x2E28E58 VA: 0x2E28E58
	private static void ApplyEventIcon(UISprite target, EJOOBILOJIF eventData) { }

	// RVA: 0x2E298AC Offset: 0x2E298AC VA: 0x2E298AC
	private static string GetEventSpriteName(EJOOBILOJIF eventData) { }

	// RVA: 0x2E29B6C Offset: 0x2E29B6C VA: 0x2E29B6C
	private static string GetSpecialEventSpriteName(FNPBLPHICIK subType) { }

	[IDTag(1)]
	// RVA: 0x2E292DC Offset: 0x2E292DC VA: 0x2E292DC
	private void RefreshMapEventName(bool playAnim) { }

	// RVA: 0x2E2A210 Offset: 0x2E2A210 VA: 0x2E2A210
	public void PlayMapEventName(string locKey) { }

	// RVA: 0x2E2A278 Offset: 0x2E2A278 VA: 0x2E2A278
	public void HideMapEventName() { }

	[IDTag(0)]
	// RVA: 0x2E29F00 Offset: 0x2E29F00 VA: 0x2E29F00
	private void RefreshMapEventName(string locKey, bool playAnim) { }

	// RVA: 0x2E2907C Offset: 0x2E2907C VA: 0x2E2907C
	public void SetKillMergeCount(int count) { }

	// RVA: 0x2E2A308 Offset: 0x2E2A308 VA: 0x2E2A308
	public void SetMapVisible(bool visible, bool playAnim) { }

	// RVA: 0x2E29D6C Offset: 0x2E29D6C VA: 0x2E29D6C
	private static string GetMapEventNameLocKey(EJOOBILOJIF evt) { }

	// RVA: 0x2E28FBC Offset: 0x2E28FBC VA: 0x2E28FBC
	private static int GetKillMergeCount(EJOOBILOJIF evt) { }

	// RVA: 0x2E2A3E4 Offset: 0x2E2A3E4 VA: 0x2E2A3E4
	private static string GetSpecialEventMapNameLocKey(FNPBLPHICIK subType) { }

	// RVA: 0x2E2A520 Offset: 0x2E2A520 VA: 0x2E2A520
	public void SetTransparent(bool transparent) { }

	// RVA: 0x2E2A594 Offset: 0x2E2A594 VA: 0x2E2A594
	public void SetAlpha(float alpha) { }

	// RVA: 0x2E2A7CC Offset: 0x2E2A7CC VA: 0x2E2A7CC
	public void SetLayerOrder(int order) { }

	// RVA: 0x2E2934C Offset: 0x2E2934C VA: 0x2E2934C
	private void RefreshIconOnlyMode(bool iconOnly) { }

	// RVA: 0x2E291D4 Offset: 0x2E291D4 VA: 0x2E291D4
	private static bool IsIconOnlyEvent(EJOOBILOJIF evt) { }

	// RVA: 0x2E29268 Offset: 0x2E29268 VA: 0x2E29268
	private static bool IsParachuteLandEvent(EJOOBILOJIF evt) { }

	// RVA: 0x2E2A998 Offset: 0x2E2A998 VA: 0x2E2A998
	public MHMEKAFCFGB get_EventType() { }

	// RVA: 0x2E287A0 Offset: 0x2E287A0 VA: 0x2E287A0
	private void CacheAllWidgets() { }

	// RVA: 0x2E28694 Offset: 0x2E28694 VA: 0x2E28694
	private void CacheDefaultIconStyle() { }

	// RVA: 0x2E2962C Offset: 0x2E2962C VA: 0x2E2962C
	private void RefreshParachuteIconStyle(bool isParachuteLand) { }

	// RVA: 0x2E2AA00 Offset: 0x2E2AA00 VA: 0x2E2AA00
	public void .ctor() { }

	// RVA: 0x2E2AB0C Offset: 0x2E2AB0C VA: 0x2E2AB0C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E2AB14 Offset: 0x2E2AB14 VA: 0x2E2AB14
	public void <>iFixBaseProxy_OnUIDestory() { }
}
