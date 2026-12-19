// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudSceneEditItemGenResultController : UIBaseController // TypeDefIndex: 18738
{

	// Fields
	private UIHudSceneEditItemGenResultView m_View; // 0xB0
	[CompilerGenerated]
	private IGADFDKGMEI <TemplateData>k__BackingField; // 0xB8
	private SceneEditAgent m_Agent; // 0xC0
	private bool mIsCurModeForbidden; // 0xC8
	private int index; // 0xCC

	// Properties
	public IGADFDKGMEI TemplateData { get; set; }
	public SceneEditAgent Agent { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x28BA670 Offset: 0x28BA670 VA: 0x28BA670
	public IGADFDKGMEI get_TemplateData() { }

	[CompilerGenerated]
	// RVA: 0x28BA678 Offset: 0x28BA678 VA: 0x28BA678
	private void set_TemplateData(IGADFDKGMEI value) { }

	// RVA: 0x28BA680 Offset: 0x28BA680 VA: 0x28BA680
	public SceneEditAgent get_Agent() { }

	// RVA: 0x28BA790 Offset: 0x28BA790 VA: 0x28BA790
	public static ResourceID GetResourceID() { }

	// RVA: 0x28BA844 Offset: 0x28BA844 VA: 0x28BA844 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x28B8F38 Offset: 0x28B8F38 VA: 0x28B8F38
	public void SetViewData(UIHudSceneEditItemGenResultController.UIData uiData) { }

	// RVA: 0x28BAB28 Offset: 0x28BAB28 VA: 0x28BAB28
	public void OnAddPrefabInPointDragMode() { }

	// RVA: 0x28BAD84 Offset: 0x28BAD84 VA: 0x28BAD84
	public void OnBtnClicked() { }

	// RVA: 0x28BAFC0 Offset: 0x28BAFC0 VA: 0x28BAFC0
	public void .ctor() { }

	// RVA: 0x28BB048 Offset: 0x28BB048 VA: 0x28BB048
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class UIData // TypeDefIndex: 18737
{

	// Fields
	public bool IsSelected; // 0x10
	public int Index; // 0x14
	public IGADFDKGMEI TemplateData; // 0x18

	// Methods

	// RVA: 0x28B8F30 Offset: 0x28B8F30 VA: 0x28B8F30
	public void .ctor() { }
}
