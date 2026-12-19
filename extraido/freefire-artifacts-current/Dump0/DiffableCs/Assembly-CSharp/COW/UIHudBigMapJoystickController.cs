// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBigMapJoystickController : UIBaseController // TypeDefIndex: 21149
{

	// Fields
	private const int MAX_CURVE_STEP_NUM = 24;
	private UIHudBigMapJoystickView m_View; // 0xB0
	private Action<Vector2, bool> m_OnMove; // 0xB8
	private Action m_OnRelease; // 0xC0
	private Action m_OnCancel; // 0xC8
	private Vector2 m_StartScreenPos; // 0xD0
	private bool m_IsPressing; // 0xD8
	private bool m_HasDragged; // 0xD9
	private bool m_IsInCancelZone; // 0xDA
	private Vector3 m_RunningTagLocalOffset; // 0xDC
	private bool m_HasRunningTagOffset; // 0xE8
	private float m_CancelZoneTagDist; // 0xEC
	private float m_CancelZoneDirAngle; // 0xF0
	private Vector2 m_LastMoveAxis; // 0xF4
	private bool m_LastMoveValid; // 0xFC
	private bool m_HasLastMove; // 0xFD

	// Methods

	// RVA: 0x340F0DC Offset: 0x340F0DC VA: 0x340F0DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x340F190 Offset: 0x340F190 VA: 0x340F190 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x340F7C4 Offset: 0x340F7C4 VA: 0x340F7C4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x340F8B8 Offset: 0x340F8B8 VA: 0x340F8B8 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x340F930 Offset: 0x340F930 VA: 0x340F930 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x340FB50 Offset: 0x340FB50 VA: 0x340FB50
	public void SetData(Action<Vector2, bool> onMove, Action onRelease, Action onCancel) { }

	// RVA: 0x340F618 Offset: 0x340F618 VA: 0x340F618
	public void ResetJoystick() { }

	// RVA: 0x340F83C Offset: 0x340F83C VA: 0x340F83C
	private void SetGuideVfxActive(bool active) { }

	// RVA: 0x340FBF4 Offset: 0x340FBF4 VA: 0x340FBF4
	private void SetCancelZoneVisual(bool showTag, bool highlight) { }

	// RVA: 0x340F4E4 Offset: 0x340F4E4 VA: 0x340F4E4
	private void CacheRunningTagLocalOffsetFromPrefab() { }

	// RVA: 0x340FE1C Offset: 0x340FE1C VA: 0x340FE1C
	private void RefreshRunningTagPosition() { }

	// RVA: 0x340FEB8 Offset: 0x340FEB8 VA: 0x340FEB8
	private bool CheckInCancelZone(Vector2 screenPos) { }

	// RVA: 0x3410188 Offset: 0x3410188 VA: 0x3410188
	public Vector3 GetRootLocalPosition() { }

	// RVA: 0x340FCAC Offset: 0x340FCAC VA: 0x340FCAC
	public void SetLineActive(bool active) { }

	// RVA: 0x34101FC Offset: 0x34101FC VA: 0x34101FC
	public Vector3 GetLineStartWorldPosition() { }

	// RVA: 0x3410264 Offset: 0x3410264 VA: 0x3410264
	public void RefreshLine(Vector3 fromWorld, Vector3 toWorld) { }

	// RVA: 0x341077C Offset: 0x341077C VA: 0x341077C
	private void RefreshStraightLine(Vector3 fromWorld, Vector3 toWorld) { }

	// RVA: 0x341038C Offset: 0x341038C VA: 0x341038C
	private void RefreshCurveLine(Vector3 fromWorld, Vector3 toWorld) { }

	// RVA: 0x3410B28 Offset: 0x3410B28 VA: 0x3410B28
	private Vector2 GetCurveAirlineMapPositionByRatio(float yParam, float ratio, float length) { }

	// RVA: 0x3410BC4 Offset: 0x3410BC4 VA: 0x3410BC4
	private void OnJoystickPress(GameObject go, bool isPressed) { }

	// RVA: 0x341108C Offset: 0x341108C VA: 0x341108C
	private void OnJoystickDrag(GameObject go, Vector2 delta) { }

	// RVA: 0x34111B0 Offset: 0x34111B0 VA: 0x34111B0
	private void RefreshJoystick(Vector2 currentScreenPos) { }

	// RVA: 0x3410EB8 Offset: 0x3410EB8 VA: 0x3410EB8
	private void InvokeMove(Vector2 axis, bool valid) { }

	// RVA: 0x34114A8 Offset: 0x34114A8 VA: 0x34114A8
	public void .ctor() { }

	// RVA: 0x3411530 Offset: 0x3411530 VA: 0x3411530
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3411538 Offset: 0x3411538 VA: 0x3411538
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3411540 Offset: 0x3411540 VA: 0x3411540
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3411548 Offset: 0x3411548 VA: 0x3411548
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
