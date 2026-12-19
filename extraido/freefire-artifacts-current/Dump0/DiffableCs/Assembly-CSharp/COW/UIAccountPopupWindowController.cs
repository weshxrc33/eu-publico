// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAccountPopupWindowController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 19715
{

	// Fields
	private UIAccountPopupWindowView m_View; // 0xF0
	private UIAccountPopupWindowController.State _State; // 0xF8
	private bool m_SavePassward; // 0xFC
	private string m_RegionString; // 0x100

	// Methods

	// RVA: 0x2D03EC0 Offset: 0x2D03EC0 VA: 0x2D03EC0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D03F6C Offset: 0x2D03F6C VA: 0x2D03F6C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D044F8 Offset: 0x2D044F8 VA: 0x2D044F8 Slot: 14
	protected override void Awake() { }

	// RVA: 0x2D048A8 Offset: 0x2D048A8 VA: 0x2D048A8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2D0496C Offset: 0x2D0496C VA: 0x2D0496C
	private void OnRightButtonClick() { }

	// RVA: 0x2D049C8 Offset: 0x2D049C8 VA: 0x2D049C8
	private void SetTitle(string title) { }

	// RVA: 0x2D04568 Offset: 0x2D04568 VA: 0x2D04568
	private void ToggleState(UIAccountPopupWindowController.State state) { }

	// RVA: 0x2D042F4 Offset: 0x2D042F4 VA: 0x2D042F4
	public void RefreshRegionLabel() { }

	// RVA: 0x2D04B74 Offset: 0x2D04B74 VA: 0x2D04B74 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2D04C04 Offset: 0x2D04C04 VA: 0x2D04C04 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2D04C9C Offset: 0x2D04C9C VA: 0x2D04C9C
	public void .ctor() { }

	// RVA: 0x2D04D10 Offset: 0x2D04D10 VA: 0x2D04D10
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D04D18 Offset: 0x2D04D18 VA: 0x2D04D18
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x2D04D20 Offset: 0x2D04D20 VA: 0x2D04D20
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum State // TypeDefIndex: 19714
{

	// Fields
	public int value__; // 0x0
	public const UIAccountPopupWindowController.State Register = 0;
	public const UIAccountPopupWindowController.State Login = 1;
}
