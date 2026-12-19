// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIRightReigonClickMask // TypeDefIndex: 39349
{

	// Fields
	private List<Rect> m_RectRegionList; // 0x10
	private Vector3 m_ClickWorldPos; // 0x18
	public Action OnClickInRightRegion; // 0x28
	private bool m_OnlyOnce; // 0x30

	// Methods

	// RVA: 0x72DE188 Offset: 0x72DE188 VA: 0x72DE188
	public void .ctor() { }

	// RVA: 0x72DE21C Offset: 0x72DE21C VA: 0x72DE21C
	public void OpenMask(bool onlyOnce = true) { }

	// RVA: 0x72DE3F0 Offset: 0x72DE3F0 VA: 0x72DE3F0
	public void CloseMask() { }

	// RVA: 0x72DE5D8 Offset: 0x72DE5D8 VA: 0x72DE5D8
	private bool GetMaskPressState() { }

	// RVA: 0x72DE760 Offset: 0x72DE760 VA: 0x72DE760
	private bool IsClickPosInRightRegion() { }

	// RVA: 0x72DE8B8 Offset: 0x72DE8B8 VA: 0x72DE8B8
	protected void OnUICameraCustomInput() { }

	// RVA: 0x72DEA98 Offset: 0x72DEA98 VA: 0x72DEA98
	public void AddMaskRegion(UIWidget maskRegion) { }

	// RVA: 0x72DEBD0 Offset: 0x72DEBD0 VA: 0x72DEBD0
	private Rect MaskRect(UIWidget maskWidget) { }
}
