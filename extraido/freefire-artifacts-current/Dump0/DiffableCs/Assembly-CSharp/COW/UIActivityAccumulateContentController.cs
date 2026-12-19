// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityAccumulateContentController : UIActivityContentController, IUIModelDataChangeObserver // TypeDefIndex: 15277
{

	// Fields
	private const int TOTALWIDTH = 490;
	private const int FIRSTOFFSET = 30;
	private ActivityGroupDesc m_GroupDesc; // 0xB0
	private List<UIActivityAccumulateItemController> m_ProgressItemControllers; // 0xB8
	private UIActivityAccumulateContentView m_View; // 0xC0
	private UIModelActivity m_Model; // 0xC8
	private uint m_MaxAccumulate; // 0xD0
	private UIActivityAccumulateContentController.OperateStatus m_OperateState; // 0xD4
	private bool m_ShowModel; // 0xD8

	// Methods

	// RVA: 0x19191E0 Offset: 0x19191E0 VA: 0x19191E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1919284 Offset: 0x1919284 VA: 0x1919284 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x191951C Offset: 0x191951C VA: 0x191951C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1919638 Offset: 0x1919638 VA: 0x1919638 Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x191A994 Offset: 0x191A994 VA: 0x191A994
	private int SortByCondtionValue(ClientActivityDesc a, ClientActivityDesc b) { }

	// RVA: 0x191A5BC Offset: 0x191A5BC VA: 0x191A5BC
	public void RefreshActivityInfo() { }

	// RVA: 0x191B1C0 Offset: 0x191B1C0 VA: 0x191B1C0
	private void RefreshOperateState() { }

	// RVA: 0x191B608 Offset: 0x191B608 VA: 0x191B608
	private void OperationBtnClick() { }

	// RVA: 0x191B6C8 Offset: 0x191B6C8 VA: 0x191B6C8 Slot: 71
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x191B74C Offset: 0x191B74C VA: 0x191B74C Slot: 70
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x191B7FC Offset: 0x191B7FC VA: 0x191B7FC
	public void .ctor() { }

	// RVA: 0x191B888 Offset: 0x191B888 VA: 0x191B888
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x191B890 Offset: 0x191B890 VA: 0x191B890
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x191B898 Offset: 0x191B898 VA: 0x191B898
	public void <>iFixBaseProxy_SetData(object P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum OperateStatus // TypeDefIndex: 15276
{

	// Fields
	public int value__; // 0x0
	public const UIActivityAccumulateContentController.OperateStatus GoTo = 0;
	public const UIActivityAccumulateContentController.OperateStatus Available = 1;
	public const UIActivityAccumulateContentController.OperateStatus Received = 2;
}
