// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[AddComponentMenu("")]
public class UGCHudEasyListItemController : UIEasyListItemController // TypeDefIndex: 33566
{

	// Fields
	private UGCHudEasyList m_Owner; // 0xC8
	private string m_CellEntityID; // 0xD0
	private int m_WrapIndex; // 0xD8
	private UIHUDUGC_UIWidgetEasyCellController m_EasyCellController; // 0xE0
	private UIButton m_InteractionButton; // 0xE8

	// Properties
	public string CellEntityID { get; }
	public int WrapIndex { get; }
	public string TriggerButtonEntityID { get; }

	// Methods

	// RVA: 0x59D0D50 Offset: 0x59D0D50 VA: 0x59D0D50
	public string get_CellEntityID() { }

	// RVA: 0x59D1048 Offset: 0x59D1048 VA: 0x59D1048
	public int get_WrapIndex() { }

	// RVA: 0x59D0CA8 Offset: 0x59D0CA8 VA: 0x59D0CA8
	public string get_TriggerButtonEntityID() { }

	// RVA: 0x59D24B4 Offset: 0x59D24B4 VA: 0x59D24B4
	public void Bind(UGCHudEasyList owner, string cellEntityID, UIHUDUGC_UIWidgetEasyCellController easyCellController) { }

	// RVA: 0x59D2798 Offset: 0x59D2798 VA: 0x59D2798 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x59D2900 Offset: 0x59D2900 VA: 0x59D2900 Slot: 63
	public override void SetEasyListData(int wrapIndex, int realIndex) { }

	// RVA: 0x59D2980 Offset: 0x59D2980 VA: 0x59D2980 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x59D29DC Offset: 0x59D29DC VA: 0x59D29DC Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x59D2A38 Offset: 0x59D2A38 VA: 0x59D2A38 Slot: 61
	public override void OnItemBtnCancelSelect() { }

	// RVA: 0x59D2A94 Offset: 0x59D2A94 VA: 0x59D2A94
	public void HandleClick() { }

	// RVA: 0x59D0A48 Offset: 0x59D0A48 VA: 0x59D0A48
	public void BindInteractionButton(UIButton button) { }

	// RVA: 0x59D268C Offset: 0x59D268C VA: 0x59D268C
	private void BindEasyCellController(UIHUDUGC_UIWidgetEasyCellController easyCellController) { }

	// RVA: 0x59D2594 Offset: 0x59D2594 VA: 0x59D2594
	private void ReleaseEasyCellController() { }

	// RVA: 0x59D2B6C Offset: 0x59D2B6C VA: 0x59D2B6C
	private void OnTriggerButtonChanged(string buttonEntityID) { }

	// RVA: 0x59D2C5C Offset: 0x59D2C5C VA: 0x59D2C5C
	private void OnClick() { }

	// RVA: 0x59D2CBC Offset: 0x59D2CBC VA: 0x59D2CBC Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x59D2D54 Offset: 0x59D2D54 VA: 0x59D2D54
	public void .ctor() { }

	// RVA: 0x59D2D64 Offset: 0x59D2D64 VA: 0x59D2D64
	public void <>iFixBaseProxy_SetEasyListData(int P0, int P1) { }

	// RVA: 0x59D2D6C Offset: 0x59D2D6C VA: 0x59D2D6C
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x59D2D74 Offset: 0x59D2D74 VA: 0x59D2D74
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x59D2D7C Offset: 0x59D2D7C VA: 0x59D2D7C
	public void <>iFixBaseProxy_OnItemBtnCancelSelect() { }

	// RVA: 0x59D2D84 Offset: 0x59D2D84 VA: 0x59D2D84
	public void <>iFixBaseProxy_OnDestroy() { }
}
