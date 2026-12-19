// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILobbyPingDescController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 17479
{

	// Fields
	private const string Title = "IDCname   Address              Ping\n";
	private string Content; // 0xB0
	private string GroupState; // 0xB8
	private UIModelLobbyPing m_ModelLobbyPing; // 0xC0
	private UILobbyPingDescView m_View; // 0xC8

	// Methods

	// RVA: 0x22C5F68 Offset: 0x22C5F68 VA: 0x22C5F68
	public static ResourceID GetResourceID() { }

	// RVA: 0x22C6014 Offset: 0x22C6014 VA: 0x22C6014 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x22C64F4 Offset: 0x22C64F4 VA: 0x22C64F4 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x22C622C Offset: 0x22C622C VA: 0x22C622C
	private void RefreshUI() { }

	// RVA: 0x22C65B4 Offset: 0x22C65B4 VA: 0x22C65B4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x22C6680 Offset: 0x22C6680 VA: 0x22C6680 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x22C670C Offset: 0x22C670C VA: 0x22C670C
	public void .ctor() { }

	// RVA: 0x22C67C0 Offset: 0x22C67C0 VA: 0x22C67C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x22C67C8 Offset: 0x22C67C8 VA: 0x22C67C8
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}
