// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISelectLanguageController : UIPopupWindowController // TypeDefIndex: 23464
{

	// Fields
	private UISelectLanguageView m_View; // 0xF0
	private LocLang m_SelectedLan; // 0xF8
	private List<UISelectLangItemController> m_ToggleItemList; // 0x100

	// Methods

	// RVA: 0x3FD0154 Offset: 0x3FD0154 VA: 0x3FD0154
	public static ResourceID GetResourceID() { }

	// RVA: 0x3FD0200 Offset: 0x3FD0200 VA: 0x3FD0200 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3FD0490 Offset: 0x3FD0490 VA: 0x3FD0490
	public void HideBtnUI() { }

	// RVA: 0x3FD0530 Offset: 0x3FD0530 VA: 0x3FD0530
	private void OnLocLanConfirm() { }

	// RVA: 0x3FD08DC Offset: 0x3FD08DC VA: 0x3FD08DC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3FD0998 Offset: 0x3FD0998 VA: 0x3FD0998
	public void SetUnLimitedData(PopMenuData data, int GroupID) { }

	// RVA: 0x3FD0B84 Offset: 0x3FD0B84 VA: 0x3FD0B84
	public void SetDatas(List<PopMenuData> dataList, int GroupID) { }

	// RVA: 0x3FD0DE0 Offset: 0x3FD0DE0 VA: 0x3FD0DE0
	private void ReFreshToggles() { }

	// RVA: 0x3FD0EE8 Offset: 0x3FD0EE8 VA: 0x3FD0EE8
	public void SetLanSelect(LocLang lan) { }

	// RVA: 0x3FD0F50 Offset: 0x3FD0F50 VA: 0x3FD0F50
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3FD0FDC Offset: 0x3FD0FDC VA: 0x3FD0FDC
	private void <OnLocLanConfirm>b__6_0() { }

	[CompilerGenerated]
	// RVA: 0x3FD1134 Offset: 0x3FD1134 VA: 0x3FD1134
	private void <OnLocLanConfirm>b__6_1() { }

	// RVA: 0x3FD11A0 Offset: 0x3FD11A0 VA: 0x3FD11A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3FD11A8 Offset: 0x3FD11A8 VA: 0x3FD11A8
	public void <>iFixBaseProxy_OnUIClose() { }
}
