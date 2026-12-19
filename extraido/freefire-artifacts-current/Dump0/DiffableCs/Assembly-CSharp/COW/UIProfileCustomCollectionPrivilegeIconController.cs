// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileCustomCollectionPrivilegeIconController : UIProfileCustomCollectionItemBaseController, UITable2.IUITable2Item // TypeDefIndex: 18352
{

	// Fields
	private UIProfileCustomCollectionPrivilegeIconItemView m_View; // 0xD8
	private ProfileCustomPrivilegeIconData m_Data; // 0xE0
	private UIModelRole m_ModelRole; // 0xE8
	private UIModelProfile m_ModelProfile; // 0xF0
	private UIPrivilegeIconController m_PrivilegeIconController; // 0xF8
	private string m_Tips; // 0x100

	// Methods

	// RVA: 0x2732FA8 Offset: 0x2732FA8 VA: 0x2732FA8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2733054 Offset: 0x2733054 VA: 0x2733054 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x273346C Offset: 0x273346C VA: 0x273346C Slot: 59
	protected override ProfileCustomDragDropItem GetDragDropItem() { }

	// RVA: 0x27334D4 Offset: 0x27334D4 VA: 0x27334D4 Slot: 60
	public override GameObject GetIcon() { }

	// RVA: 0x273353C Offset: 0x273353C VA: 0x273353C Slot: 62
	public override void SetViewData(ProfileCustomModuleData data) { }

	// RVA: 0x273373C Offset: 0x273373C VA: 0x273373C
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x27338A8 Offset: 0x27338A8 VA: 0x27338A8
	private void OnBtnShowTipsClick() { }

	// RVA: 0x2733A08 Offset: 0x2733A08 VA: 0x2733A08
	private void OnUIUpdate(int dataSource, int moduleId) { }

	// RVA: 0x2733C48 Offset: 0x2733C48 VA: 0x2733C48
	public void .ctor() { }

	// RVA: 0x2733CD0 Offset: 0x2733CD0 VA: 0x2733CD0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2733CD4 Offset: 0x2733CD4 VA: 0x2733CD4
	public void <>iFixBaseProxy_SetViewData(ProfileCustomModuleData P0) { }
}
