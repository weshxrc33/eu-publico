// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIPreVeteranController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 18258
{

	// Fields
	private UIPreVeteranView m_View; // 0xF0
	private uint m_DelayCallClose; // 0xF8
	private const int TASK_NUM = 4;
	private List<UIPreVeteranRewardItemController> m_RewardItemCtrlList; // 0x100
	private UIModelPreVeteran m_Model; // 0x108

	// Methods

	// RVA: 0x26D0268 Offset: 0x26D0268 VA: 0x26D0268
	public static ResourceID GetResourceID() { }

	// RVA: 0x26D0314 Offset: 0x26D0314 VA: 0x26D0314 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26D0E1C Offset: 0x26D0E1C VA: 0x26D0E1C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x26D06EC Offset: 0x26D06EC VA: 0x26D06EC
	private void InitRewardItem() { }

	// RVA: 0x26D0EE8 Offset: 0x26D0EE8 VA: 0x26D0EE8
	public void SetViewData() { }

	// RVA: 0x26D18FC Offset: 0x26D18FC VA: 0x26D18FC
	private void CloseWindow() { }

	// RVA: 0x26D19CC Offset: 0x26D19CC VA: 0x26D19CC
	private void OnCloseBtnClick() { }

	// RVA: 0x26D1BB8 Offset: 0x26D1BB8 VA: 0x26D1BB8
	private void OnGotoBtnClick() { }

	// RVA: 0x26D1CA8 Offset: 0x26D1CA8 VA: 0x26D1CA8 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x26D20B4 Offset: 0x26D20B4 VA: 0x26D20B4 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x26D2140 Offset: 0x26D2140 VA: 0x26D2140
	public void .ctor() { }

	// RVA: 0x26D21CC Offset: 0x26D21CC VA: 0x26D21CC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x26D21D4 Offset: 0x26D21D4 VA: 0x26D21D4
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass13_0 // TypeDefIndex: 18257
{

	// Fields
	public uint taskId; // 0x10

	// Methods

	// RVA: 0x26D1EDC Offset: 0x26D1EDC VA: 0x26D1EDC
	public void .ctor() { }

	// RVA: 0x26D21DC Offset: 0x26D21DC VA: 0x26D21DC
	internal bool <OnDataChanged>b__0(ClientVeteranTaskDesc desc) { }
}
