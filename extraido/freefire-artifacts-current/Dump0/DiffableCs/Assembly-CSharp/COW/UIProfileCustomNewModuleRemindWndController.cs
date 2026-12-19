// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileCustomNewModuleRemindWndController : UIPopupWindowController // TypeDefIndex: 18373
{

	// Fields
	private UIProfileCustomNewModuleRemindWndView m_View; // 0xF0
	private EProfileCustomRemindWndType m_WndType; // 0xF8
	private List<UIProfileCustomNewModuleRemindItemController> m_ItemCtrlList; // 0x100
	private CommonRewardWindowStyleBaseController m_StyleBaseCtrl; // 0x108

	// Methods

	// RVA: 0x274724C Offset: 0x274724C VA: 0x274724C
	public static ResourceID GetResourceID() { }

	// RVA: 0x27472F8 Offset: 0x27472F8 VA: 0x27472F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27479DC Offset: 0x27479DC VA: 0x27479DC
	public void SetViewData(EProfileCustomRemindWndType type, List<int> newModuleIdList) { }

	// RVA: 0x2747534 Offset: 0x2747534 VA: 0x2747534
	private void RefreshBGView() { }

	// RVA: 0x2747A74 Offset: 0x2747A74 VA: 0x2747A74
	private void RefreshShowNewModule(List<int> idList) { }

	// RVA: 0x2747FCC Offset: 0x2747FCC VA: 0x2747FCC
	private void OnOkayBtnClick() { }

	// RVA: 0x2748030 Offset: 0x2748030 VA: 0x2748030
	public void .ctor() { }

	// RVA: 0x27480BC Offset: 0x27480BC VA: 0x27480BC
	public void <>iFixBaseProxy_OnUIInit() { }
}
