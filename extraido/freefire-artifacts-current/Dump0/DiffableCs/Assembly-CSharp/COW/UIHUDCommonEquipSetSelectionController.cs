// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDCommonEquipSetSelectionController : UIPopupWindowController // TypeDefIndex: 21248
{

	// Fields
	private UIEquipSetSelectionView m_View; // 0xF0
	private int m_SelectedIndex; // 0xF8
	private List<UIEquipSetItemController> m_SetItemUIs; // 0x100
	private UITimeLabelHelper m_EndTime; // 0x108

	// Methods

	// RVA: 0x347DB8C Offset: 0x347DB8C VA: 0x347DB8C
	public static ResourceID GetResourceID() { }

	// RVA: 0x347DC38 Offset: 0x347DC38 VA: 0x347DC38 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x347E2F4 Offset: 0x347E2F4 VA: 0x347E2F4
	public void ShowWindow(int defalutIndex, float showTime) { }

	// RVA: 0x347E270 Offset: 0x347E270 VA: 0x347E270
	private void OnSelectItem(int index) { }

	// RVA: 0x347E580 Offset: 0x347E580 VA: 0x347E580
	private void HighLightIndex(int index, bool hightlight) { }

	// RVA: 0x347E66C Offset: 0x347E66C VA: 0x347E66C
	private void OnConfirm() { }

	// RVA: 0x347E748 Offset: 0x347E748 VA: 0x347E748
	private void Update() { }

	// RVA: 0x347E7D8 Offset: 0x347E7D8 VA: 0x347E7D8
	public void .ctor() { }

	// RVA: 0x347E7E0 Offset: 0x347E7E0 VA: 0x347E7E0
	public void <>iFixBaseProxy_OnUIInit() { }
}
