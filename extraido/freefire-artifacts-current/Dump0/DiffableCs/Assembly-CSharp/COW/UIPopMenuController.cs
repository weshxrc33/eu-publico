// Dll : Assembly-CSharp.dll
// Namespace: COW
[Obsolete("Not use Again,Use PopMenuSmall/PopMenuBig Instead")]
[AddComponentMenu("")]
public class UIPopMenuController : UIBaseController // TypeDefIndex: 22982
{

	// Fields
	private UIPopMenuView m_View; // 0xB0
	public PopMenuDelegate onPopMenuClose; // 0xB8

	// Methods

	// RVA: 0x3D5E214 Offset: 0x3D5E214 VA: 0x3D5E214
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D5E2C0 Offset: 0x3D5E2C0 VA: 0x3D5E2C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D5E590 Offset: 0x3D5E590 VA: 0x3D5E590 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D5E6B0 Offset: 0x3D5E6B0 VA: 0x3D5E6B0
	public void SetPopMenu(List<PopMenuData> dataList, int CellWidth, int CellHeight, int PanelMaxHeight, float itemLocalPositionX, NGUIText.Alignment labelAlignment, UIWidget.Pivot labelPivot) { }

	// RVA: -1 Offset: -1
	public void SetCustomizePopMenu<T>(List<PopMenuData> dataList, int CellWidth, int CellHeight, int PanelMaxHeight, bool showBg = true, bool showCustomizedBg = true, bool setSize = false) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E71AC Offset: 0x79E71AC VA: 0x79E71AC
	|-UIPopMenuController.SetCustomizePopMenu<object>
	*/

	// RVA: 0x3D5EBD0 Offset: 0x3D5EBD0 VA: 0x3D5EBD0
	private void UpdateViewUI() { }

	// RVA: 0x3D5EC2C Offset: 0x3D5EC2C VA: 0x3D5EC2C
	public void SetPopMenuDepth(int d) { }

	// RVA: 0x3D5ECCC Offset: 0x3D5ECCC VA: 0x3D5ECCC
	private void OnMaskClick() { }

	// RVA: 0x3D5ED30 Offset: 0x3D5ED30 VA: 0x3D5ED30
	private void OnClickeMenuItem() { }

	// RVA: 0x3D5ED94 Offset: 0x3D5ED94 VA: 0x3D5ED94 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3D5EE10 Offset: 0x3D5EE10 VA: 0x3D5EE10
	public void DisableMask() { }

	// RVA: 0x3D5EE90 Offset: 0x3D5EE90 VA: 0x3D5EE90
	public void ResetMutilPopMenuItemState() { }

	// RVA: 0x3D5EF78 Offset: 0x3D5EF78 VA: 0x3D5EF78
	public void .ctor() { }

	// RVA: 0x3D5F000 Offset: 0x3D5F000 VA: 0x3D5F000
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D5F008 Offset: 0x3D5F008 VA: 0x3D5F008
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3D5F010 Offset: 0x3D5F010 VA: 0x3D5F010
	public void <>iFixBaseProxy_OnUIClose() { }
}
