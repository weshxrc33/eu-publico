// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINB2RESYSMissionItemController : UIBaseController // TypeDefIndex: 15102
{

	// Fields
	private UINB2RESYSMissionItemView m_View; // 0xB0
	private List<UIStandardItemMiniController> m_ListRewardItemCtrl; // 0xB8
	private ClientActivityDesc m_ActivityDesc; // 0xC0
	private EActivity.State m_ActivityState; // 0xC8
	protected int MAXTASKNUM; // 0xCC

	// Methods

	// RVA: 0x186332C Offset: 0x186332C VA: 0x186332C
	public static ResourceID GetResourceID() { }

	// RVA: 0x18633D8 Offset: 0x18633D8 VA: 0x18633D8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1863664 Offset: 0x1863664 VA: 0x1863664 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x18636C0 Offset: 0x18636C0 VA: 0x18636C0
	public void SetViewData(ClientActivityDesc desc, int data_index) { }

	// RVA: 0x1863760 Offset: 0x1863760 VA: 0x1863760
	private void RefreshView() { }

	// RVA: 0x1863C80 Offset: 0x1863C80 VA: 0x1863C80
	private void RefreshAward() { }

	// RVA: 0x186410C Offset: 0x186410C VA: 0x186410C
	private void OnClickBtnReceive() { }

	// RVA: 0x1864424 Offset: 0x1864424 VA: 0x1864424
	private void OnClickGotoBtn() { }

	// RVA: 0x1864558 Offset: 0x1864558 VA: 0x1864558
	public void .ctor() { }

	// RVA: 0x18645F0 Offset: 0x18645F0 VA: 0x18645F0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x18645F8 Offset: 0x18645F8 VA: 0x18645F8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
