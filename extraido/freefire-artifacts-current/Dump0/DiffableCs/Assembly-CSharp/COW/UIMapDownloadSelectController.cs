// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIMapDownloadSelectController : UIPopupWindowController // TypeDefIndex: 22703
{

	// Fields
	private UIMapDownloadSelectView m_View; // 0xF0
	public Action<int> DownloadAction; // 0xF8
	private List<UIMapDownloadSelectItemController> m_ItemCtrlList; // 0x100

	// Methods

	// RVA: 0x3C1E0A0 Offset: 0x3C1E0A0 VA: 0x3C1E0A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C1E14C Offset: 0x3C1E14C VA: 0x3C1E14C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C1E3E0 Offset: 0x3C1E3E0 VA: 0x3C1E3E0
	public void SetUIData(List<MapModeData> mapDataList) { }

	// RVA: 0x3C1E9BC Offset: 0x3C1E9BC VA: 0x3C1E9BC
	private void OnBtnCancelClick() { }

	// RVA: 0x3C1EA20 Offset: 0x3C1EA20 VA: 0x3C1EA20
	private void OnBtnComfirmClick() { }

	// RVA: 0x3C1EC58 Offset: 0x3C1EC58 VA: 0x3C1EC58
	public void .ctor() { }

	// RVA: 0x3C1ECE4 Offset: 0x3C1ECE4 VA: 0x3C1ECE4
	public void <>iFixBaseProxy_OnUIInit() { }
}
