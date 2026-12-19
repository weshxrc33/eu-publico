// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UISecondRechargeController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 23458
{

	// Fields
	private UISecondRechargeView m_View; // 0xF0
	private List<UISecondRechargeRewardItemController> m_Items; // 0xF8
	private UIModelActivity m_ModelActivity; // 0x100
	private ActivityGroupDesc m_GroupDesc; // 0x108
	private UISecondRechargeController.OperateStatus m_OperateStatus; // 0x110
	private UISecondRechargeRewardItemController m_CurrentSelectItem; // 0x118

	// Methods

	// RVA: 0x3FCC5B0 Offset: 0x3FCC5B0 VA: 0x3FCC5B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FCC65C Offset: 0x3FCC65C VA: 0x3FCC65C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FCCEE4 Offset: 0x3FCCEE4 VA: 0x3FCCEE4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3FCCF5C Offset: 0x3FCCF5C VA: 0x3FCCF5C
	private void OnClickClose() { }

	// RVA: 0x3FCCFC0 Offset: 0x3FCCFC0 VA: 0x3FCCFC0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3FCCB7C Offset: 0x3FCCB7C VA: 0x3FCCB7C
	public void UpdateView(object data) { }

	// RVA: 0x3FCD78C Offset: 0x3FCD78C VA: 0x3FCD78C
	private void ShowUIAfterCDNLoaded() { }

	// RVA: 0x3FCD024 Offset: 0x3FCD024 VA: 0x3FCD024
	private void CreateRewardItemList() { }

	// RVA: 0x3FCD3D4 Offset: 0x3FCD3D4 VA: 0x3FCD3D4
	private void SetOperateButtonUI() { }

	// RVA: 0x3FCDD88 Offset: 0x3FCDD88 VA: 0x3FCDD88
	private void OnClickCharge() { }

	// RVA: 0x3FCDE3C Offset: 0x3FCDE3C VA: 0x3FCDE3C
	private void OnClickCliam() { }

	// RVA: 0x3FCD9B0 Offset: 0x3FCD9B0 VA: 0x3FCD9B0
	private bool HasReceived() { }

	// RVA: 0x3FCE47C Offset: 0x3FCE47C VA: 0x3FCE47C
	public void OnSelectItem(UISecondRechargeRewardItemController rewardItem) { }

	// RVA: 0x3FCE8E4 Offset: 0x3FCE8E4 VA: 0x3FCE8E4 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3FCE970 Offset: 0x3FCE970 VA: 0x3FCE970 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3FCEBEC Offset: 0x3FCEBEC VA: 0x3FCEBEC
	public void .ctor() { }

	// RVA: 0x3FCEC78 Offset: 0x3FCEC78 VA: 0x3FCEC78
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3FCEC80 Offset: 0x3FCEC80 VA: 0x3FCEC80
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3FCEC88 Offset: 0x3FCEC88 VA: 0x3FCEC88
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum OperateStatus // TypeDefIndex: 23457
{

	// Fields
	public int value__; // 0x0
	public const UISecondRechargeController.OperateStatus None = 0;
	public const UISecondRechargeController.OperateStatus GoTo = 1;
	public const UISecondRechargeController.OperateStatus UnFinished = 2;
	public const UISecondRechargeController.OperateStatus Available = 3;
	public const UISecondRechargeController.OperateStatus Received = 4;
}
