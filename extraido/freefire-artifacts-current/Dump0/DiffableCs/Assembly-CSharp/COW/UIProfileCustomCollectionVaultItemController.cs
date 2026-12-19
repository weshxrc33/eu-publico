// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIProfileCustomCollectionVaultItemController : UIProfileCustomCollectionItemBaseController, UITable2.IUITable2Item // TypeDefIndex: 18360
{

	// Fields
	private UIProfileCustomCollectionVaultItemView m_View; // 0xD8
	private UILaunchTagFrameController m_LaunchTag; // 0xE0
	private UIModelInventory m_ModelInventory; // 0xE8
	private const float QUICK_MESSAGE_Bundle_SCALE = 0.7;

	// Methods

	// RVA: 0x2739C18 Offset: 0x2739C18 VA: 0x2739C18
	public static ResourceID GetResourceID() { }

	// RVA: 0x2739CC4 Offset: 0x2739CC4 VA: 0x2739CC4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x273A004 Offset: 0x273A004 VA: 0x273A004 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x273A068 Offset: 0x273A068 VA: 0x273A068 Slot: 62
	public override void SetViewData(ProfileCustomModuleData data) { }

	// RVA: 0x273ABBC Offset: 0x273ABBC VA: 0x273ABBC Slot: 59
	protected override ProfileCustomDragDropItem GetDragDropItem() { }

	// RVA: 0x273AC24 Offset: 0x273AC24 VA: 0x273AC24 Slot: 60
	public override GameObject GetIcon() { }

	// RVA: 0x273AC8C Offset: 0x273AC8C VA: 0x273AC8C
	private void OnUIUpdate(int dataSource, int moduleId) { }

	// RVA: 0x273A534 Offset: 0x273A534 VA: 0x273A534
	private void ShowLaunchTagOrIPTag(uint itemID, uint serialNumber) { }

	// RVA: 0x273AECC Offset: 0x273AECC VA: 0x273AECC
	private void ShowIPTag(uint itemID) { }

	// RVA: 0x273A878 Offset: 0x273A878 VA: 0x273A878
	private void RefreshSuperEmote(uint itemID) { }

	// RVA: 0x273A984 Offset: 0x273A984 VA: 0x273A984
	private void RefreshBundle(uint itemID) { }

	// RVA: 0x273B04C Offset: 0x273B04C VA: 0x273B04C
	public void .ctor() { }

	// RVA: 0x273B0D4 Offset: 0x273B0D4 VA: 0x273B0D4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x273B0D8 Offset: 0x273B0D8 VA: 0x273B0D8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x273B0E0 Offset: 0x273B0E0 VA: 0x273B0E0
	public void <>iFixBaseProxy_SetViewData(ProfileCustomModuleData P0) { }
}
