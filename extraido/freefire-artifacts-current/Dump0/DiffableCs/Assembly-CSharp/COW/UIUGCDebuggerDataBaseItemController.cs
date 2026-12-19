// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCDebuggerDataBaseItemController : UIEasyListItemController // TypeDefIndex: 19430
{

	// Fields
	private UIUGCDebuggerDataBaseItemView m_View; // 0xC8
	private UIPopMenuSmallControlerForScrollPanel m_BoolMenu; // 0xD0
	private List<PopMenuData> m_BoolMenuDataList; // 0xD8
	private const string TRUE_KEY = "T_34_M_WS_TRUE";
	private const string FALSE_KEY = "T_34_M_WS_FALSE";
	private LocalSheetItemData m_SheetData; // 0xE0

	// Methods

	// RVA: 0x2BAC91C Offset: 0x2BAC91C VA: 0x2BAC91C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2BAC9D0 Offset: 0x2BAC9D0 VA: 0x2BAC9D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2BACFA8 Offset: 0x2BACFA8 VA: 0x2BACFA8 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2BADC34 Offset: 0x2BADC34 VA: 0x2BADC34
	public void SetWidth(int width) { }

	// RVA: 0x2BADCB0 Offset: 0x2BADCB0 VA: 0x2BADCB0
	private void OnStandardValueUIInputSubmit() { }

	// RVA: 0x2BADDBC Offset: 0x2BADDBC VA: 0x2BADDBC
	private void OnVector2InputXSubmit() { }

	// RVA: 0x2BADE88 Offset: 0x2BADE88 VA: 0x2BADE88
	private void OnVector2InputYSubmit() { }

	// RVA: 0x2BADF54 Offset: 0x2BADF54 VA: 0x2BADF54
	private void OnVector3InputXSubmit() { }

	// RVA: 0x2BAE020 Offset: 0x2BAE020 VA: 0x2BAE020
	private void OnVector3InputYSubmit() { }

	// RVA: 0x2BAE0EC Offset: 0x2BAE0EC VA: 0x2BAE0EC
	private void OnVector3InputZSubmit() { }

	// RVA: 0x2BAE1B8 Offset: 0x2BAE1B8 VA: 0x2BAE1B8
	private void OnBoolValueClick() { }

	// RVA: 0x2BAD7B4 Offset: 0x2BAD7B4 VA: 0x2BAD7B4
	private void RefreshBoolMenu() { }

	// RVA: 0x2BAE2C0 Offset: 0x2BAE2C0 VA: 0x2BAE2C0
	private void GenerateBoolMenuData() { }

	// RVA: 0x2BAE6AC Offset: 0x2BAE6AC VA: 0x2BAE6AC
	private void OnBoolMenuSelected(object data) { }

	// RVA: 0x2BADA3C Offset: 0x2BADA3C VA: 0x2BADA3C
	private string SerializeLocalSheetValueToJson(LocalSheetValue value) { }

	// RVA: 0x2BAE79C Offset: 0x2BAE79C VA: 0x2BAE79C
	private void OnMoreBtnClick() { }

	// RVA: 0x2BAE860 Offset: 0x2BAE860 VA: 0x2BAE860
	private void ShowJsonPopupWindow(string jsonContent) { }

	// RVA: 0x2BAEA84 Offset: 0x2BAEA84 VA: 0x2BAEA84
	public void .ctor() { }

	// RVA: 0x2BAEB10 Offset: 0x2BAEB10 VA: 0x2BAEB10
	public void <>iFixBaseProxy_OnUIInit() { }
}
