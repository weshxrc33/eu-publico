// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDUGC_ObjectEntityAttributeEditController : UIPopupWindowController, IEasyList // TypeDefIndex: 19632
{

	// Fields
	private string m_Id; // 0xF0
	private UIHUDUGC_ObjectEntityAttributeEditView m_View; // 0xF8
	private HKGAMAIHOJG m_Data; // 0x100
	private UIHUDUGC_ObjectEntityAttributeEditController.Tab m_CurrentTab; // 0x108
	private GameObject[] m_TabGameObjects; // 0x110
	private SceneEditPrefabConfigData m_ConfigData; // 0x118
	private bool m_Redefined; // 0x120

	// Methods

	// RVA: 0x2C8B968 Offset: 0x2C8B968 VA: 0x2C8B968
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C8BA14 Offset: 0x2C8BA14 VA: 0x2C8BA14 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C8BEA0 Offset: 0x2C8BEA0 VA: 0x2C8BEA0
	private void DeleteAttribute(UiHudSceneeditDelEntityAttributeContext ctx) { }

	// RVA: 0x2C8C1B0 Offset: 0x2C8C1B0 VA: 0x2C8C1B0
	private void OnClickAttributeTab() { }

	// RVA: 0x2C8C4D0 Offset: 0x2C8C4D0 VA: 0x2C8C4D0
	private void OnClickInfoTab() { }

	// RVA: 0x2C8C214 Offset: 0x2C8C214 VA: 0x2C8C214
	private void SwitchTab(UIHUDUGC_ObjectEntityAttributeEditController.Tab tab) { }

	// RVA: 0x2C8C534 Offset: 0x2C8C534 VA: 0x2C8C534
	private void OnClickConfirm() { }

	// RVA: 0x2C8C828 Offset: 0x2C8C828 VA: 0x2C8C828
	private bool CheckVaild(out string reason) { }

	// RVA: 0x2C8CAE8 Offset: 0x2C8CAE8 VA: 0x2C8CAE8
	private void OnClickAddBtn() { }

	// RVA: 0x2C8BFD0 Offset: 0x2C8BFD0 VA: 0x2C8BFD0
	private void RefreshItems() { }

	// RVA: 0x2C8CB48 Offset: 0x2C8CB48 VA: 0x2C8CB48
	private void AddAttributeView() { }

	// RVA: 0x2C8CE90 Offset: 0x2C8CE90 VA: 0x2C8CE90
	public void SetViewData(SceneEditPrefabConfigData prefabConfig, string type) { }

	// RVA: 0x2C8CF98 Offset: 0x2C8CF98 VA: 0x2C8CF98
	private void RefreshInfoView() { }

	// RVA: 0x2C8D058 Offset: 0x2C8D058 VA: 0x2C8D058 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2C8D424 Offset: 0x2C8D424 VA: 0x2C8D424 Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2C8D494 Offset: 0x2C8D494 VA: 0x2C8D494
	private void OnRedefineItem(int index) { }

	// RVA: 0x2C8D500 Offset: 0x2C8D500 VA: 0x2C8D500 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2C8D564 Offset: 0x2C8D564 VA: 0x2C8D564
	public void .ctor() { }

	// RVA: 0x2C8D56C Offset: 0x2C8D56C VA: 0x2C8D56C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C8D574 Offset: 0x2C8D574 VA: 0x2C8D574
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum Tab // TypeDefIndex: 19629
{

	// Fields
	public int value__; // 0x0
	public const UIHUDUGC_ObjectEntityAttributeEditController.Tab Attribute = 0;
	public const UIHUDUGC_ObjectEntityAttributeEditController.Tab Info = 1;
	public const UIHUDUGC_ObjectEntityAttributeEditController.Tab Count = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 19630
{

	// Fields
	public UIHUDUGC_ObjectEntityAttributeEditController <>4__this; // 0x10
	public int i; // 0x18

	// Methods

	// RVA: 0x2C8CAD8 Offset: 0x2C8CAD8 VA: 0x2C8CAD8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_1 // TypeDefIndex: 19631
{

	// Fields
	public string name; // 0x10
	public UIHUDUGC_ObjectEntityAttributeEditController.<>c__DisplayClass15_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x2C8CAE0 Offset: 0x2C8CAE0 VA: 0x2C8CAE0
	public void .ctor() { }

	// RVA: 0x2C8D57C Offset: 0x2C8D57C VA: 0x2C8D57C
	internal bool <CheckVaild>b__0(NEFHMBFIPBK data) { }
}
