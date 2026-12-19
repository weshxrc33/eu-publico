// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIActivityHistoryPatchNotesContentController : UIActivityContentController, IEasyList // TypeDefIndex: 20531
{

	// Fields
	private UIActivityHistoryPatchNotesContentView m_View; // 0xB0
	private List<UIActivityHistoryPatchNoteItemController> m_ItemControllers; // 0xB8
	private List<ClientActivityDesc> m_ActivityList; // 0xC0

	// Methods

	// RVA: 0x30FF0B4 Offset: 0x30FF0B4 VA: 0x30FF0B4
	public static ResourceID GetResourceID() { }

	// RVA: 0x30FF160 Offset: 0x30FF160 VA: 0x30FF160 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30FF334 Offset: 0x30FF334 VA: 0x30FF334 Slot: 64
	public override void SetData(object data) { }

	// RVA: 0x30FF6D8 Offset: 0x30FF6D8 VA: 0x30FF6D8
	private int PatchNotesSort(ClientActivityDesc x, ClientActivityDesc y) { }

	// RVA: 0x30FF764 Offset: 0x30FF764 VA: 0x30FF764 Slot: 69
	public override void OnVisibilityChange(bool isVisible, bool needRefresh) { }

	// RVA: 0x30FF808 Offset: 0x30FF808 VA: 0x30FF808 Slot: 65
	public override void Reload() { }

	// RVA: 0x30FF9CC Offset: 0x30FF9CC VA: 0x30FF9CC Slot: 70
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x30FFB6C Offset: 0x30FFB6C VA: 0x30FFB6C Slot: 71
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x30FFCF4 Offset: 0x30FFCF4 VA: 0x30FFCF4
	public void .ctor() { }

	// RVA: 0x30FFDD4 Offset: 0x30FFDD4 VA: 0x30FFDD4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30FFDDC Offset: 0x30FFDDC VA: 0x30FFDDC
	public void <>iFixBaseProxy_SetData(object P0) { }

	// RVA: 0x30FFDE4 Offset: 0x30FFDE4 VA: 0x30FFDE4
	public void <>iFixBaseProxy_OnVisibilityChange(bool P0, bool P1) { }

	// RVA: 0x30FFDEC Offset: 0x30FFDEC VA: 0x30FFDEC
	public void <>iFixBaseProxy_Reload() { }
}
