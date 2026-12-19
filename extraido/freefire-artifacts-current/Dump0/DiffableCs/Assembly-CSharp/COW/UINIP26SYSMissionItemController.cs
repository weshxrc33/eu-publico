// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINIP26SYSMissionItemController : UIBaseController // TypeDefIndex: 15132
{

	// Fields
	private UINIP26SYSMissionItemView m_View; // 0xB0
	private List<UINIP26SYSStandardItemMiniController> m_ListRewardItemCtrl; // 0xB8
	private ClientActivityDesc m_ActivityDesc; // 0xC0
	private EActivity.State m_ActivityState; // 0xC8
	protected int MAXTASKNUM; // 0xCC

	// Methods

	// RVA: 0x188D500 Offset: 0x188D500 VA: 0x188D500
	public static ResourceID GetResourceID() { }

	// RVA: 0x188D5AC Offset: 0x188D5AC VA: 0x188D5AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x188D838 Offset: 0x188D838 VA: 0x188D838 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x188D894 Offset: 0x188D894 VA: 0x188D894
	public void SetViewData(ClientActivityDesc desc, int data_index) { }

	// RVA: 0x188D934 Offset: 0x188D934 VA: 0x188D934
	private void RefreshView() { }

	// RVA: 0x188DE54 Offset: 0x188DE54 VA: 0x188DE54
	private void RefreshAward() { }

	// RVA: 0x188E2E0 Offset: 0x188E2E0 VA: 0x188E2E0
	private void OnClickBtnReceive() { }

	// RVA: 0x188E5DC Offset: 0x188E5DC VA: 0x188E5DC
	private void OnClickGotoBtn() { }

	// RVA: 0x188E870 Offset: 0x188E870 VA: 0x188E870
	public void .ctor() { }

	// RVA: 0x188E908 Offset: 0x188E908 VA: 0x188E908
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x188E910 Offset: 0x188E910 VA: 0x188E910
	public void <>iFixBaseProxy_OnUIDestory() { }
}
