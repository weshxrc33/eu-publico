// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIActivityIndependentContentController : UIActivityContentController, IUIModelDataChangeObserver // TypeDefIndex: 15350
{

	// Fields
	private ActivityGroupDesc m_GroupDesc; // 0xB0
	private List<UIActivityIndependentItemController> m_ItemControllers; // 0xB8
	private UIActivityIndependentContentView m_View; // 0xC0
	private UIModelActivity m_Model; // 0xC8
	private bool m_ShowModel; // 0xD0

	// Methods

	// RVA: 0x19527DC Offset: 0x19527DC VA: 0x19527DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1952880 Offset: 0x1952880 VA: 0x1952880 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1952A8C Offset: 0x1952A8C VA: 0x1952A8C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1952AFC Offset: 0x1952AFC VA: 0x1952AFC Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x195314C Offset: 0x195314C VA: 0x195314C
	private void RefreshActivityInfo() { }

	// RVA: 0x19532E0 Offset: 0x19532E0 VA: 0x19532E0 Slot: 71
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1953364 Offset: 0x1953364 VA: 0x1953364 Slot: 70
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1953414 Offset: 0x1953414 VA: 0x1953414
	public void .ctor() { }

	// RVA: 0x19534A0 Offset: 0x19534A0 VA: 0x19534A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19534A8 Offset: 0x19534A8 VA: 0x19534A8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x19534B0 Offset: 0x19534B0 VA: 0x19534B0
	public void <>iFixBaseProxy_SetData(object P0) { }
}
