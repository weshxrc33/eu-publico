// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class UIClickMask // TypeDefIndex: 39351
{

	// Fields
	public bool IsVertical; // 0x10
	private Func<bool> CanCheckAction; // 0x18
	private Action m_Action; // 0x20
	private UIBaseController m_TargetUI; // 0x28
	private GameObject m_TargetGo; // 0x30
	private List<Rect> m_RectRegionList; // 0x38
	private Vector3 m_ClickWorldPos; // 0x40
	private bool HideTargetUI; // 0x4C
	private UIClickMask.ETouchCheck m_TouchCheck; // 0x50

	// Methods

	// RVA: 0x72DEC38 Offset: 0x72DEC38 VA: 0x72DEC38
	public void .ctor(Action Action, UIWidget maskRegion) { }

	// RVA: 0x72DF010 Offset: 0x72DF010 VA: 0x72DF010
	public void .ctor(UIBaseController targetUI, UIWidget maskRegion, bool isHide = false, bool isVertical = false) { }

	// RVA: 0x72DF38C Offset: 0x72DF38C VA: 0x72DF38C
	public void .ctor(UIBaseController targetUI, Rect maskRect, bool hideInsteadClose) { }

	// RVA: 0x72DF6EC Offset: 0x72DF6EC VA: 0x72DF6EC
	public void .ctor(GameObject targetGo, UIWidget maskRegion) { }

	// RVA: 0x72DFA4C Offset: 0x72DFA4C VA: 0x72DFA4C
	public void .ctor(Action Action, Rect maskRect) { }

	// RVA: 0x72DFD20 Offset: 0x72DFD20 VA: 0x72DFD20
	public void SetTriggeredCallback(Action action) { }

	// RVA: 0x72DFD28 Offset: 0x72DFD28 VA: 0x72DFD28
	public void ClearMaskRegion() { }

	// RVA: 0x72DFD7C Offset: 0x72DFD7C VA: 0x72DFD7C
	public void AddMaskRegion(UIWidget maskRegion) { }

	// RVA: 0x72DFF30 Offset: 0x72DFF30 VA: 0x72DFF30
	public void AddMaskRegion(Rect maskRect) { }

	// RVA: 0x72E0058 Offset: 0x72E0058 VA: 0x72E0058
	public void RemoveMaskRegion(UIWidget maskRegion) { }

	// RVA: 0x72E0110 Offset: 0x72E0110 VA: 0x72E0110
	public void Destroy() { }

	// RVA: 0x72E02D8 Offset: 0x72E02D8 VA: 0x72E02D8
	private bool GetMaskPressState() { }

	// RVA: 0x72E0460 Offset: 0x72E0460 VA: 0x72E0460
	private bool GetMaskReleaseState() { }

	// RVA: 0x72E05EC Offset: 0x72E05EC VA: 0x72E05EC
	private bool IsClickPosInRightRegion() { }

	// RVA: 0x72E0744 Offset: 0x72E0744 VA: 0x72E0744
	public void SetCanCheckAction(Func<bool> action) { }

	// RVA: 0x72E074C Offset: 0x72E074C VA: 0x72E074C
	private void OnUICameraCustomInput() { }

	// RVA: 0x72DEF54 Offset: 0x72DEF54 VA: 0x72DEF54
	private Rect MaskRect(UIWidget maskWidget) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETouchCheck // TypeDefIndex: 39350
{

	// Fields
	public int value__; // 0x0
	public const UIClickMask.ETouchCheck Press = 0;
	public const UIClickMask.ETouchCheck Release = 1;
}
