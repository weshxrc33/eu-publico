// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudFocusMapController : UIBaseController // TypeDefIndex: 21388
{

	// Fields
	private UIHudFocusMapView m_View; // 0xB0
	private Nullable<Vector3> m_WorldPos; // 0xB8
	private Vector3 m_Center; // 0xC8
	private float OFFSET_SCALE_RATIO_X; // 0xD4
	private float m_MapLocalScale; // 0xD8
	private ResourceID m_UIFXResId; // 0xDC
	private VisualInstanceHolder m_UIFXHolder; // 0xE0
	private UIHudFocusMapController.EFocusMapUIType m_UIType; // 0xE8
	public static readonly float FOCUS_MAP_DRAG_BOUNDS_OFFSET; // 0x0
	private const int VIEWPORT_SIZE = 128;
	private RenderTexture m_FocusMapRT; // 0xF0
	private Camera m_FocusMapCamera; // 0xF8
	private UIWidget m_ViewportWidget; // 0x100
	private Camera m_ViewportReferenceCamera; // 0x108

	// Methods

	// RVA: 0x351A774 Offset: 0x351A774 VA: 0x351A774
	public static ResourceID GetResourceID() { }

	// RVA: 0x351A828 Offset: 0x351A828 VA: 0x351A828 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x351ADAC Offset: 0x351ADAC VA: 0x351ADAC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x351AF34 Offset: 0x351AF34 VA: 0x351AF34 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x351B230 Offset: 0x351B230 VA: 0x351B230
	private void TryReleaseHolder() { }

	// RVA: 0x351B2B4 Offset: 0x351B2B4 VA: 0x351B2B4
	private void InitUIParams(UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x351B36C Offset: 0x351B36C VA: 0x351B36C
	public void InitByMapOffsetContext(UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x351B3D8 Offset: 0x351B3D8 VA: 0x351B3D8
	public void UpdateMapPosition(Vector3 worldPos) { }

	// RVA: 0x351B84C Offset: 0x351B84C VA: 0x351B84C
	public void RefreshView(UIWidget viewportWidget, ResourceID UIFXResId, float mapLocalScale, UIHudFocusMapController.EFocusMapUIType uiType = 0) { }

	// RVA: 0x351A9B8 Offset: 0x351A9B8 VA: 0x351A9B8
	private void InitFocusMapCamera() { }

	// RVA: 0x351BB40 Offset: 0x351BB40 VA: 0x351BB40
	public void SetViewportWidget(UIWidget widget, Camera referenceCamera) { }

	// RVA: 0x351B4C4 Offset: 0x351B4C4 VA: 0x351B4C4
	private void UpdateViewportFromWidget() { }

	// RVA: 0x351AE38 Offset: 0x351AE38 VA: 0x351AE38
	private void SetActiveFocusMapCamera(bool active) { }

	// RVA: 0x351BBD4 Offset: 0x351BBD4 VA: 0x351BBD4
	public void .ctor() { }

	// RVA: 0x351BCA4 Offset: 0x351BCA4 VA: 0x351BCA4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x351BCAC Offset: 0x351BCAC VA: 0x351BCAC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x351BCB4 Offset: 0x351BCB4 VA: 0x351BCB4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EFocusMapUIType // TypeDefIndex: 21387
{

	// Fields
	public int value__; // 0x0
	public const UIHudFocusMapController.EFocusMapUIType ThrowerSelect = 0;
	public const UIHudFocusMapController.EFocusMapUIType AstrolGate = 1;
}
