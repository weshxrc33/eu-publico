// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCDistanceVisibilityRuntime : MonoBehaviour // TypeDefIndex: 32985
{

	// Fields
	private const int DistanceSourcePlayerCamera = 0;
	private const int DistanceSourcePlayerCharacter = 1;
	private const int DistanceSourceCustomEntity = 2;
	private const int DistanceSpaceWorld3D = 0;
	private const int DistanceSpaceHorizontalXZ = 1;
	private const int DistanceSpaceScreen = 2;
	private const float UpdateInterval = 0.1;
	private string m_entityID; // 0x20
	private UIPanel m_panel; // 0x28
	private UIRoot m_uiRoot; // 0x30
	private Transform m_scaleRoot; // 0x38
	private UGCDistanceVisibilityRepItem m_repItem; // 0x40
	private UIWidget[] m_widgets; // 0x48
	private float m_panelBaseAlpha; // 0x50
	private Vector3 m_baseScale; // 0x54
	private bool m_hasBaseScale; // 0x60
	private bool m_hasAppliedVisual; // 0x61
	private bool m_externalAlphaDirty; // 0x62
	private bool m_externalScaleDirty; // 0x63
	private string m_registeredSourceEntity; // 0x68
	private Transform m_customSourceTransform; // 0x70
	private float m_nextUpdateTime; // 0x78
	private IUGCTweenCurve m_cachedFadeCurve; // 0x80
	private IUGCTweenCurve m_cachedScaleCurve; // 0x88

	// Methods

	// RVA: 0x57D5D3C Offset: 0x57D5D3C VA: 0x57D5D3C
	public static UGCDistanceVisibilityRuntime Attach(string entityID, GameObject target, UIPanel panel, Transform scaleRoot) { }

	// RVA: 0x57D5F98 Offset: 0x57D5F98 VA: 0x57D5F98
	private static bool HasDistanceVisibilityComponent(string entityID) { }

	// RVA: 0x57D620C Offset: 0x57D620C VA: 0x57D620C
	public void NotifyExternalAlphaChanged() { }

	// RVA: 0x57D6274 Offset: 0x57D6274 VA: 0x57D6274
	public void NotifyExternalScaleChanged() { }

	// RVA: 0x57D6128 Offset: 0x57D6128 VA: 0x57D6128
	public void Init(string entityID, UIPanel panel, Transform scaleRoot) { }

	// RVA: 0x57D6948 Offset: 0x57D6948 VA: 0x57D6948
	private void BindRepItem() { }

	// RVA: 0x57D7660 Offset: 0x57D7660 VA: 0x57D7660
	private void UnbindRepItem() { }

	// RVA: 0x57D66B0 Offset: 0x57D66B0 VA: 0x57D66B0
	private void CacheWidgets() { }

	// RVA: 0x57D6458 Offset: 0x57D6458 VA: 0x57D6458
	private void CacheUIRoot() { }

	// RVA: 0x57D6808 Offset: 0x57D6808 VA: 0x57D6808
	private void CacheScale() { }

	// RVA: 0x57D80B4 Offset: 0x57D80B4 VA: 0x57D80B4
	private void Update() { }

	// RVA: 0x57D7474 Offset: 0x57D7474 VA: 0x57D7474
	private void ApplyNow() { }

	// RVA: 0x57D8150 Offset: 0x57D8150 VA: 0x57D8150
	private bool TryGetSourcePosition(out Vector3 position, out Camera camera) { }

	// RVA: 0x57D85B8 Offset: 0x57D85B8 VA: 0x57D85B8
	private float CalculateDistance(Vector3 sourcePos, Camera camera) { }

	// RVA: 0x57D8880 Offset: 0x57D8880 VA: 0x57D8880
	private static float NormalizeDistance(float distance, float start, float end) { }

	// RVA: 0x57D7E70 Offset: 0x57D7E70 VA: 0x57D7E70
	private static IUGCTweenCurve BuildCurve(List<object> curveData) { }

	// RVA: 0x57D89AC Offset: 0x57D89AC VA: 0x57D89AC
	private static float SampleCachedCurve(IUGCTweenCurve curve, float t, float defaultValue) { }

	// RVA: 0x57D8D84 Offset: 0x57D8D84 VA: 0x57D8D84
	private static float ToFloat(object value, float defaultValue) { }

	// RVA: 0x57D8AD8 Offset: 0x57D8AD8 VA: 0x57D8AD8
	private float ApplyScreenSizeClamp(float scale, Camera camera) { }

	// RVA: 0x57D8ECC Offset: 0x57D8ECC VA: 0x57D8ECC
	private Vector2 EstimateScreenSize(float scale, Camera camera) { }

	// RVA: 0x57D9210 Offset: 0x57D9210 VA: 0x57D9210
	private float GetScreenToUGCUIRatio() { }

	// RVA: 0x57D8448 Offset: 0x57D8448 VA: 0x57D8448
	private void ApplyVisual(float alpha, float scale) { }

	// RVA: 0x57D92EC Offset: 0x57D92EC VA: 0x57D92EC
	private void CaptureRealVisual() { }

	// RVA: 0x57D62DC Offset: 0x57D62DC VA: 0x57D62DC
	private void RestoreVisual() { }

	// RVA: 0x57D8C18 Offset: 0x57D8C18 VA: 0x57D8C18
	private Camera GetGameCamera() { }

	// RVA: 0x57D9388 Offset: 0x57D9388 VA: 0x57D9388
	private void OnDistanceSourceChanged(int value) { }

	// RVA: 0x57D93F8 Offset: 0x57D93F8 VA: 0x57D93F8
	private void OnCustomSourceEntityChanged(string value) { }

	// RVA: 0x57D9468 Offset: 0x57D9468 VA: 0x57D9468
	private void OnDirtyInt(int value) { }

	// RVA: 0x57D94D0 Offset: 0x57D94D0 VA: 0x57D94D0
	private void OnDirtyFloat(float value) { }

	// RVA: 0x57D9544 Offset: 0x57D9544 VA: 0x57D9544
	private void OnDirtyBool(bool value) { }

	// RVA: 0x57D95AC Offset: 0x57D95AC VA: 0x57D95AC
	private void OnDirtyVector2(Vector2 value) { }

	// RVA: 0x57D9628 Offset: 0x57D9628 VA: 0x57D9628
	private void OnFadeCurveChanged(List<object> value) { }

	// RVA: 0x57D96A8 Offset: 0x57D96A8 VA: 0x57D96A8
	private void OnScaleCurveChanged(List<object> value) { }

	// RVA: 0x57D71C4 Offset: 0x57D71C4 VA: 0x57D71C4
	private void RefreshCustomSource() { }

	// RVA: 0x57D9728 Offset: 0x57D9728 VA: 0x57D9728
	private void UnregisterCustomSource() { }

	// RVA: 0x57D9A4C Offset: 0x57D9A4C VA: 0x57D9A4C
	private void OnCustomSourceGameObjectAdded(GameObject obj) { }

	// RVA: 0x57D9B50 Offset: 0x57D9B50 VA: 0x57D9B50
	private void OnCustomSourceGameObjectRemoved(GameObject obj) { }

	// RVA: 0x57D9BC8 Offset: 0x57D9BC8 VA: 0x57D9BC8
	private void OnDestroy() { }

	// RVA: 0x57D9C60 Offset: 0x57D9C60 VA: 0x57D9C60
	public void .ctor() { }
}
