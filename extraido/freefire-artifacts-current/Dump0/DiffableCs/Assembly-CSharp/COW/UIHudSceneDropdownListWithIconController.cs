// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudSceneDropdownListWithIconController : UIBaseController // TypeDefIndex: 19413
{

	// Fields
	private UIHudSceneDropdownListWithIconView m_View; // 0xB0
	private List<UIHudSceneDropDownItemWithIconData> m_DataList; // 0xB8
	private List<UIHudSceneDropdownItemWithIconController> m_ItemCtrls; // 0xC0
	private UIHudSceneDropDownItemWithIconData m_CurrentSelectData; // 0xC8
	private Action m_OnCloseCallBack; // 0xD0

	// Methods

	// RVA: 0x2BA3FC4 Offset: 0x2BA3FC4 VA: 0x2BA3FC4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2BA42FC Offset: 0x2BA42FC VA: 0x2BA42FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2BA421C Offset: 0x2BA421C VA: 0x2BA421C
	private void InitDropDownTableTemplate() { }

	// RVA: 0x2BA43B0 Offset: 0x2BA43B0 VA: 0x2BA43B0
	private void RefreshAllItemsState() { }

	// RVA: 0x2BA4544 Offset: 0x2BA4544 VA: 0x2BA4544
	private void OnCloseClick() { }

	// RVA: 0x2BA45D0 Offset: 0x2BA45D0 VA: 0x2BA45D0
	public void BuildDropDownTable(List<UIHudSceneDropDownItemWithIconData> list, float itemWidth, float itemHeight) { }

	// RVA: 0x2BA49BC Offset: 0x2BA49BC VA: 0x2BA49BC
	public void RegisterCallBack(Action onClose) { }

	// RVA: 0x2BA3E6C Offset: 0x2BA3E6C VA: 0x2BA3E6C
	public void OnItemClick(UIHudSceneDropDownItemWithIconData data) { }

	// RVA: 0x2BA4A2C Offset: 0x2BA4A2C VA: 0x2BA4A2C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2BA4AE4 Offset: 0x2BA4AE4 VA: 0x2BA4AE4
	private UITable2.IUITable2Item <InitDropDownTableTemplate>b__7_0() { }

	// RVA: 0x2BA4C3C Offset: 0x2BA4C3C VA: 0x2BA4C3C
	public void <>iFixBaseProxy_OnUIInit() { }
}
