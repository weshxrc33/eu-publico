// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIConnectionReportController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 20270
{

	// Fields
	private UIConnectionReportView m_View; // 0xF0
	private UIModelConnectionReport m_Model; // 0xF8
	private bool m_NeedShowState; // 0x100

	// Properties
	private UIModelConnectionReport ConnectionModel { get; }

	// Methods

	// RVA: 0x2FD15CC Offset: 0x2FD15CC VA: 0x2FD15CC
	private UIModelConnectionReport get_ConnectionModel() { }

	// RVA: 0x2FD1698 Offset: 0x2FD1698 VA: 0x2FD1698
	public static ResourceID GetResourceID() { }

	// RVA: 0x2FD1744 Offset: 0x2FD1744 VA: 0x2FD1744 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2FD1A14 Offset: 0x2FD1A14 VA: 0x2FD1A14 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2FD1A90 Offset: 0x2FD1A90 VA: 0x2FD1A90
	public void ShowInfo(string loc_key) { }

	// RVA: 0x2FD1CE0 Offset: 0x2FD1CE0 VA: 0x2FD1CE0
	private void OnSendBtnClick() { }

	// RVA: 0x2FD1B88 Offset: 0x2FD1B88 VA: 0x2FD1B88
	private void RefreshButtonState() { }

	// RVA: 0x2FD1D70 Offset: 0x2FD1D70 VA: 0x2FD1D70 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2FD1E3C Offset: 0x2FD1E3C VA: 0x2FD1E3C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2FD1EC8 Offset: 0x2FD1EC8 VA: 0x2FD1EC8
	public void .ctor() { }

	// RVA: 0x2FD1ED0 Offset: 0x2FD1ED0 VA: 0x2FD1ED0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2FD1ED8 Offset: 0x2FD1ED8 VA: 0x2FD1ED8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
