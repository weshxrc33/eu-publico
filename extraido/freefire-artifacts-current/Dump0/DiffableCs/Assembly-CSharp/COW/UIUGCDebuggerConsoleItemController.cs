// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIUGCDebuggerConsoleItemController : UIEasyListItemController // TypeDefIndex: 19429
{

	// Fields
	public Action<int> SelectCallback; // 0xC8
	public Action<int, Vector3> LongPressCallback; // 0xD0
	public Action<int> OnViewDetail; // 0xD8
	public Action<UIUGCDebuggerConsoleItemController, UIModelUGCDebugger.LogData> ShowDetailCallback; // 0xE0
	private UIUGCDebuggerConsoleItemView m_View; // 0xE8
	private BoxCollider m_clickCollider; // 0xF0
	private UIModelUGCDebugger.LogData m_data; // 0xF8

	// Methods

	// RVA: 0x2BABECC Offset: 0x2BABECC VA: 0x2BABECC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2BABF78 Offset: 0x2BABF78 VA: 0x2BABF78 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2BAC25C Offset: 0x2BAC25C VA: 0x2BAC25C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x2BAC3C8 Offset: 0x2BAC3C8 VA: 0x2BAC3C8
	public void RefreshView() { }

	// RVA: 0x2BAC658 Offset: 0x2BAC658 VA: 0x2BAC658
	private void OnEditBtn() { }

	// RVA: 0x2BAC74C Offset: 0x2BAC74C VA: 0x2BAC74C
	private void OnDetailBtn() { }

	// RVA: 0x2BAC550 Offset: 0x2BAC550 VA: 0x2BAC550
	private void SetLogLevel(UIModelUGCDebugger.LogDataType level) { }

	// RVA: 0x2BAC7D0 Offset: 0x2BAC7D0 VA: 0x2BAC7D0
	private void OnSelect(bool selected) { }

	// RVA: 0x2BAC834 Offset: 0x2BAC834 VA: 0x2BAC834 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x2BAC898 Offset: 0x2BAC898 VA: 0x2BAC898 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x2BAC8FC Offset: 0x2BAC8FC VA: 0x2BAC8FC
	public void .ctor() { }

	// RVA: 0x2BAC904 Offset: 0x2BAC904 VA: 0x2BAC904
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2BAC90C Offset: 0x2BAC90C VA: 0x2BAC90C
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x2BAC914 Offset: 0x2BAC914 VA: 0x2BAC914
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
