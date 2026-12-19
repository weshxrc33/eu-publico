// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudMinimapSafeZoneInfoController : UIBaseController // TypeDefIndex: 21696
{

	// Fields
	private const uint VISIBILITY_STATE_CABIN = 268435456;
	private const uint VISIBILITY_STATE_BOTTOM_INFO = 268435456;
	private const uint VISIBILITY_STATE_TUTORIAL_BR_WAITING = 134217728;
	private UIHudMinimapSafeZoneInfoView m_View; // 0xB0
	private const string SAFE_ZONE_ICON_SPRITE = "UI_Ingame_Hud_Shop_Subtab_LimitedTime";
	private const string WARNING_ICON_SPRITE = "UI_icon_Warning_01";
	private static readonly Color SAFE_ZONE_COLOR; // 0x0
	private static readonly Color OUTSIDE_SAFE_ZONE_COLOR; // 0x10
	private static readonly Color OUTSIDE_INNER_ZONE_COLOR; // 0x20
	private static readonly Color SAFE_ZONE_PROGRESS_COLOR; // 0x30
	private static readonly Color OUTSIDE_SAFE_ZONE_PROGRESS_COLOR; // 0x40
	private static readonly Color OUTSIDE_INNER_ZONE_PROGRESS_COLOR; // 0x50
	private static readonly Color SAFE_ZONE_PROGRESS_GRADIENT_COLOR; // 0x60
	private static readonly Color OUTSIDE_SAFE_ZONE_PROGRESS_GRADIENT_COLOR; // 0x70
	private static readonly Color OUTSIDE_INNER_ZONE_PROGRESS_GRADIENT_COLOR; // 0x80
	private uint m_IconUIFXHolder; // 0xB8
	private ResourceID m_CurrentIconUIFX; // 0xBC
	private uint m_ThumbUIFXHolder; // 0xC0
	private ResourceID m_CurrentThumbUIFX; // 0xC4
	private int m_ProgressGradientMaxWidth; // 0xC8
	private const int REFRESH_FRAME_INTERVAL = 5;
	private int m_FramesUntilRefresh; // 0xCC
	private int m_LastCountDown; // 0xD0
	private string m_LastInfoKey; // 0xD8
	private int m_LastDisplayRound; // 0xE0
	private string m_CachedInfoText; // 0xE8

	// Methods

	// RVA: 0x37149B8 Offset: 0x37149B8 VA: 0x37149B8
	private void OnEnable() { }

	// RVA: 0x3714A68 Offset: 0x3714A68 VA: 0x3714A68 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3714AD4 Offset: 0x3714AD4 VA: 0x3714AD4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3714B88 Offset: 0x3714B88 VA: 0x3714B88 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3714F38 Offset: 0x3714F38 VA: 0x3714F38
	private void RefreshTutorialBRWaitingVisibility() { }

	// RVA: 0x3715064 Offset: 0x3715064 VA: 0x3715064
	public void SetBottomInfoVisible(bool visible) { }

	// RVA: 0x37150D8 Offset: 0x37150D8 VA: 0x37150D8
	private void OnCabinPhaseEnd() { }

	// RVA: 0x3715144 Offset: 0x3715144 VA: 0x3715144
	private void Update() { }

	// RVA: 0x37151C8 Offset: 0x37151C8 VA: 0x37151C8
	private void RefreshInfo() { }

	// RVA: 0x37161CC Offset: 0x37161CC VA: 0x37161CC
	private string GetInfoText(string infoKey, int displayRound) { }

	// RVA: 0x37169E8 Offset: 0x37169E8 VA: 0x37169E8
	public bool ShowSafeZoneInfoTutorial() { }

	// RVA: 0x3716B6C Offset: 0x3716B6C VA: 0x3716B6C
	public bool TestShowSafeZoneInfoTutorial() { }

	// RVA: 0x3715DB4 Offset: 0x3715DB4 VA: 0x3715DB4
	private void SetProgressFillAmount(float fillAmount) { }

	// RVA: 0x3716098 Offset: 0x3716098 VA: 0x3716098
	private void SetProgressActive(bool active) { }

	// RVA: 0x37167B8 Offset: 0x37167B8 VA: 0x37167B8
	private void RefreshThumbUIFX(bool active, Color displayColor) { }

	// RVA: 0x3716CEC Offset: 0x3716CEC VA: 0x3716CEC
	private void ReleaseThumbUIFX() { }

	// RVA: 0x37163F8 Offset: 0x37163F8 VA: 0x37163F8
	private void RefreshIconUIFX(string iconSpriteName, Color displayColor) { }

	// RVA: 0x3716E1C Offset: 0x3716E1C VA: 0x3716E1C
	private void ReleaseIconUIFX() { }

	// RVA: 0x3716F4C Offset: 0x3716F4C VA: 0x3716F4C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3716FC0 Offset: 0x3716FC0 VA: 0x3716FC0
	public void .ctor() { }

	// RVA: 0x37170A8 Offset: 0x37170A8 VA: 0x37170A8
	private static void .cctor() { }

	// RVA: 0x3717140 Offset: 0x3717140 VA: 0x3717140
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3717148 Offset: 0x3717148 VA: 0x3717148
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3717150 Offset: 0x3717150 VA: 0x3717150
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
