// Dll : Assembly-CSharp.dll
// Namespace: COW
[RequireComponent]
public class UGCEditPanel : UGCUIWidget // TypeDefIndex: 19465
{

	// Fields
	public bool dragRestrict; // 0xF1
	public Action onClick; // 0xF8
	public Action<Vector2, Vector2> onDrag; // 0x100
	public Action<float, float> onPinchAndSpread; // 0x108
	private float m_InitScale; // 0x110
	private float m_MinZoomRatio; // 0x114
	private float m_MaxZoomRatio; // 0x118
	private float m_DragRestrictRatioX; // 0x11C
	private float m_DragRestrictRatioY; // 0x120

	// Properties
	public float CurrentScale { get; }

	// Methods

	// RVA: 0x2BC1A80 Offset: 0x2BC1A80 VA: 0x2BC1A80
	public float get_CurrentScale() { }

	// RVA: 0x2BC1AF0 Offset: 0x2BC1AF0 VA: 0x2BC1AF0 Slot: 7
	public override void OnInternalInit() { }

	// RVA: 0x2BC1C88 Offset: 0x2BC1C88 VA: 0x2BC1C88 Slot: 9
	protected override void OnInternalEnable() { }

	// RVA: 0x2BC1E20 Offset: 0x2BC1E20 VA: 0x2BC1E20 Slot: 10
	protected override void OnInternalDisable() { }

	// RVA: 0x2BC1FB8 Offset: 0x2BC1FB8 VA: 0x2BC1FB8
	private void OnClick() { }

	// RVA: 0x2BC2034 Offset: 0x2BC2034 VA: 0x2BC2034
	private void OnDrag(Vector2 delta) { }

	// RVA: 0x2BC2164 Offset: 0x2BC2164 VA: 0x2BC2164
	private void OnGesture(List<LeanFinger> fingers) { }

	// RVA: 0x2BC2270 Offset: 0x2BC2270 VA: 0x2BC2270
	public void SetZoomLimit(float minRatio, float maxRatio) { }

	// RVA: 0x2BC22F0 Offset: 0x2BC22F0 VA: 0x2BC22F0
	public void DragSelf(Vector2 currentScreenPosition, Vector2 delta) { }

	// RVA: 0x2BC2528 Offset: 0x2BC2528 VA: 0x2BC2528
	public float Zoom(float delta) { }

	// RVA: 0x2BC2614 Offset: 0x2BC2614 VA: 0x2BC2614
	public void .ctor() { }

	// RVA: 0x2BC26C8 Offset: 0x2BC26C8 VA: 0x2BC26C8
	public void <>iFixBaseProxy_OnInternalInit() { }

	// RVA: 0x2BC26D0 Offset: 0x2BC26D0 VA: 0x2BC26D0
	public void <>iFixBaseProxy_OnInternalEnable() { }

	// RVA: 0x2BC26D8 Offset: 0x2BC26D8 VA: 0x2BC26D8
	public void <>iFixBaseProxy_OnInternalDisable() { }
}
