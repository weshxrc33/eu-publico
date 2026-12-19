// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAccountManagementPopWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 19713
{

	// Fields
	private UIAccountManagementPopWndView m_View; // 0xF0
	private UIModelSetting m_Modelsetting; // 0xF8
	private UIModelLogin m_ModelLogin; // 0x100
	private List<UIAccountManagementItemController> m_Ctrls; // 0x108

	// Methods

	// RVA: 0x2D02D94 Offset: 0x2D02D94 VA: 0x2D02D94
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D02E40 Offset: 0x2D02E40 VA: 0x2D02E40 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D0309C Offset: 0x2D0309C VA: 0x2D0309C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2D03100 Offset: 0x2D03100 VA: 0x2D03100
	public void SetViewData(List<UISettingAccountBtnController> list) { }

	// RVA: 0x2D0319C Offset: 0x2D0319C VA: 0x2D0319C
	private void SetMyPlatformInfo() { }

	// RVA: 0x2D0345C Offset: 0x2D0345C VA: 0x2D0345C
	private void SetOtherPlatformInfo(List<UISettingAccountBtnController> list) { }

	// RVA: 0x2D03880 Offset: 0x2D03880 VA: 0x2D03880 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2D03D68 Offset: 0x2D03D68 VA: 0x2D03D68 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2D03E24 Offset: 0x2D03E24 VA: 0x2D03E24
	public void .ctor() { }

	// RVA: 0x2D03EB0 Offset: 0x2D03EB0 VA: 0x2D03EB0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D03EB8 Offset: 0x2D03EB8 VA: 0x2D03EB8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
