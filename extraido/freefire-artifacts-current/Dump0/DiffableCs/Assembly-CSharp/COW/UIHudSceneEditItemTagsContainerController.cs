// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudSceneEditItemTagsContainerController : UIBaseController, IUIHudSceneEditInspectorItemAttribute // TypeDefIndex: 18510
{

	// Fields
	protected UIHudSceneEditItemTagsContainerView m_View; // 0xB0
	private SceneEditObjectBase m_ModifyObject; // 0xB8
	[CompilerGenerated]
	private Action OnRefreshListRequested; // 0xC0
	private List<string> m_TagsData; // 0xC8
	private List<UIHudSceneEditTagItemDisplayController> m_TagsControllers; // 0xD0

	// Methods

	[CompilerGenerated]
	// RVA: 0x27CCD40 Offset: 0x27CCD40 VA: 0x27CCD40 Slot: 56
	public void add_OnRefreshListRequested(Action value) { }

	[CompilerGenerated]
	// RVA: 0x27CCDE4 Offset: 0x27CCDE4 VA: 0x27CCDE4 Slot: 57
	public void remove_OnRefreshListRequested(Action value) { }

	// RVA: 0x27CCE88 Offset: 0x27CCE88 VA: 0x27CCE88
	public static ResourceID GetResourceID() { }

	// RVA: 0x27CCF3C Offset: 0x27CCF3C VA: 0x27CCF3C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27CB6D0 Offset: 0x27CB6D0 VA: 0x27CB6D0
	public void SetViewData(string entityType, SceneEditObjectBase objectBase) { }

	// RVA: 0x27CD6C0 Offset: 0x27CD6C0 VA: 0x27CD6C0
	private void OnClickEditTagsButton() { }

	// RVA: 0x27CD8F8 Offset: 0x27CD8F8 VA: 0x27CD8F8
	private void OnUpdateTags(List<string> tags) { }

	// RVA: 0x27CD218 Offset: 0x27CD218 VA: 0x27CD218
	private void RefreshTagsView(List<string> tagsData) { }

	// RVA: 0x27CDF30 Offset: 0x27CDF30 VA: 0x27CDF30
	public void RefreshTagsSelected() { }

	// RVA: 0x27CDC10 Offset: 0x27CDC10 VA: 0x27CDC10
	private void SetTagsToDataStore(List<string> tags) { }

	// RVA: 0x27CDA94 Offset: 0x27CDA94 VA: 0x27CDA94
	private bool IsSameTags(List<string> oldTags, List<string> newTags) { }

	// RVA: 0x27CB9D8 Offset: 0x27CB9D8 VA: 0x27CB9D8 Slot: 58
	public void TriggerRefresh() { }

	// RVA: 0x27CE244 Offset: 0x27CE244 VA: 0x27CE244
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x27CE2FC Offset: 0x27CE2FC VA: 0x27CE2FC
	private void <OnUIInit>b__8_0() { }

	// RVA: 0x27CE304 Offset: 0x27CE304 VA: 0x27CE304
	public void <>iFixBaseProxy_OnUIInit() { }
}
