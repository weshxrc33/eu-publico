// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisPreStartNoticePopController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 16971
{

	// Fields
	private UIHippoCrisisPreStartNoticePopView m_View; // 0xF0
	private List<UIHippoCrisisPreStartNoticeItemController> m_NoticeItemCtrlList; // 0xF8
	private bool m_IsBlock; // 0x100
	private List<uint> m_ConditionList; // 0x108
	private UIModelHippoCrisis m_ModelHippoCrisis; // 0x110

	// Methods

	// RVA: 0x2030578 Offset: 0x2030578 VA: 0x2030578
	public static ResourceID GetResourceID() { }

	// RVA: 0x2030624 Offset: 0x2030624 VA: 0x2030624 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20308C0 Offset: 0x20308C0 VA: 0x20308C0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x202E34C Offset: 0x202E34C VA: 0x202E34C
	public void SetViewData(List<uint> conditionList) { }

	// RVA: 0x2030964 Offset: 0x2030964 VA: 0x2030964
	private void OnConfirmBtnClick() { }

	// RVA: 0x2030D0C Offset: 0x2030D0C VA: 0x2030D0C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2030C1C Offset: 0x2030C1C VA: 0x2030C1C
	public void ReturnToLobby() { }

	// RVA: 0x2030DEC Offset: 0x2030DEC VA: 0x2030DEC Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2030E78 Offset: 0x2030E78 VA: 0x2030E78
	public void .ctor() { }

	// RVA: 0x2030F04 Offset: 0x2030F04 VA: 0x2030F04
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2030F0C Offset: 0x2030F0C VA: 0x2030F0C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
