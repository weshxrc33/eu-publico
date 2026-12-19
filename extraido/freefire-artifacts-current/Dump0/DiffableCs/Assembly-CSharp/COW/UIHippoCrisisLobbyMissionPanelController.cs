// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHippoCrisisLobbyMissionPanelController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 16950
{

	// Fields
	private UIHippoCrisisLobbyMissionPanelView m_View; // 0xB0
	private UIStandardItemMiniController m_ItemCtrl; // 0xB8
	private ClientActivityDesc m_ShowDesc; // 0xC0

	// Methods

	// RVA: 0x2012278 Offset: 0x2012278 VA: 0x2012278
	public static ResourceID GetResourceID() { }

	// RVA: 0x2012324 Offset: 0x2012324 VA: 0x2012324 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20125CC Offset: 0x20125CC VA: 0x20125CC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2012630 Offset: 0x2012630 VA: 0x2012630
	public void SetMissionView(List<ClientActivityDesc> taskList) { }

	// RVA: 0x2012B00 Offset: 0x2012B00 VA: 0x2012B00
	private void GotoAvtivity() { }

	// RVA: 0x2012DF4 Offset: 0x2012DF4 VA: 0x2012DF4 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2012F40 Offset: 0x2012F40 VA: 0x2012F40 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2012FCC Offset: 0x2012FCC VA: 0x2012FCC
	public void .ctor() { }

	// RVA: 0x2013054 Offset: 0x2013054 VA: 0x2013054
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x201305C Offset: 0x201305C VA: 0x201305C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
