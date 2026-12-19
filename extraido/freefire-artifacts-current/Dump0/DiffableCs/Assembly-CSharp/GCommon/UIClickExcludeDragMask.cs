// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIClickExcludeDragMask // TypeDefIndex: 39348
{

	// Fields
	private Action m_Action; // 0x10
	private List<Rect> m_RectRegionList; // 0x18
	private Vector3 m_ClickPos; // 0x20
	private bool m_IsPressing; // 0x2C
	private bool m_IsDragging; // 0x2D
	private Vector3 m_LastClickPos; // 0x30
	public bool Enable; // 0x3C

	// Methods

	// RVA: 0x72DD5D0 Offset: 0x72DD5D0 VA: 0x72DD5D0
	public void .ctor(Action Action, UIWidget maskRegion) { }

	// RVA: 0x72DD990 Offset: 0x72DD990 VA: 0x72DD990
	public void Destroy() { }

	// RVA: 0x72DDB58 Offset: 0x72DDB58 VA: 0x72DDB58
	private bool GetMaskPressState() { }

	// RVA: 0x72DDC70 Offset: 0x72DDC70 VA: 0x72DDC70
	private bool IsReleasingAndNotDrag() { }

	// RVA: 0x72DDD48 Offset: 0x72DDD48 VA: 0x72DDD48
	private bool IsClickPosInMaskRegion() { }

	// RVA: 0x72DDF44 Offset: 0x72DDF44 VA: 0x72DDF44
	private void OnUICameraCustomInput() { }

	// RVA: 0x72DD928 Offset: 0x72DD928 VA: 0x72DD928
	private Rect MaskRect(UIWidget maskWidget) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EClickExcludeDragMaskCheck // TypeDefIndex: 39347
{

	// Fields
	public int value__; // 0x0
	public const UIClickExcludeDragMask.EClickExcludeDragMaskCheck click = 0;
}
