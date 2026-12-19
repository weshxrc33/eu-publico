// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBasePopMenuController<T> : UIPopupWindowController // TypeDefIndex: 19843
{

	// Fields
	protected int CellWidth; // 0x0
	protected int CellHeight; // 0x0
	protected int CellWidthPadding; // 0x0
	protected int m_NewCellWidth; // 0x0
	private Vector2 m_showOffset; // 0x0
	private Vector2 m_clickPos; // 0x0
	private int m_offset; // 0x0
	private int m_activatedMenuWidth; // 0x0
	private int m_activatedMenuHeight; // 0x0
	private float m_scale; // 0x0
	private UIClickMask m_ClickMask; // 0x0
	private UICommonPopMenuView m_View; // 0x0
	protected List<T> m_ItemControllerList; // 0x0
	protected string m_Region; // 0x0

	// Methods

	// RVA: -1 Offset: -1 Slot: 64
	protected override bool UseCustomizedAnimation() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864B56C Offset: 0x864B56C VA: 0x864B56C
	|-UIBasePopMenuController<object>.UseCustomizedAnimation
	*/

	// RVA: -1 Offset: -1 Slot: 26
	protected override void OnUIInit() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864B574 Offset: 0x864B574 VA: 0x864B574
	|-UIBasePopMenuController<object>.OnUIInit
	*/

	// RVA: -1 Offset: -1 Slot: 32
	protected override void OnUIDestory() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864B82C Offset: 0x864B82C VA: 0x864B82C
	|-UIBasePopMenuController<object>.OnUIDestory
	*/

	// RVA: -1 Offset: -1
	public void UpdateMenuData(List<CommonPopMenuData> list, bool isRightPopup = true) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864B92C Offset: 0x864B92C VA: 0x864B92C
	|-UIBasePopMenuController<object>.UpdateMenuData
	*/

	// RVA: -1 Offset: -1
	public void SetClanWarBG(string BGName = "FF_roundness_bg", string BGBorderName = "UI_icon_BG", uint BGColor = 285174099, uint BGBorderColor = 520094212) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864BB28 Offset: 0x864BB28 VA: 0x864BB28
	|-UIBasePopMenuController<object>.SetClanWarBG
	*/

	// RVA: -1 Offset: -1
	protected void CreateMenuData(List<CommonPopMenuData> list) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864BC58 Offset: 0x864BC58 VA: 0x864BC58
	|-UIBasePopMenuController<object>.CreateMenuData
	*/

	// RVA: -1 Offset: -1
	private void ResizeMenuWidth() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864C090 Offset: 0x864C090 VA: 0x864C090
	|-UIBasePopMenuController<object>.ResizeMenuWidth
	*/

	// RVA: -1 Offset: -1
	private void ComputePopPosition(int itemNum, bool isRightPop) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864C44C Offset: 0x864C44C VA: 0x864C44C
	|-UIBasePopMenuController<object>.ComputePopPosition
	*/

	// RVA: -1 Offset: -1
	private void OnClickeMenuItem() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864C794 Offset: 0x864C794 VA: 0x864C794
	|-UIBasePopMenuController<object>.OnClickeMenuItem
	*/

	// RVA: -1 Offset: -1
	public void SetDepth(int depth) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864C7AC Offset: 0x864C7AC VA: 0x864C7AC
	|-UIBasePopMenuController<object>.SetDepth
	*/

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x864C7D4 Offset: 0x864C7D4 VA: 0x864C7D4
	|-UIBasePopMenuController<object>..ctor
	*/
}
