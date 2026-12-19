// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkShopCollaborationResourcesManager : SingletonModule<WorkShopCollaborationResourcesManager> // TypeDefIndex: 12075
{

	// Fields
	private List<WorkShopCollaborationResources> mAllResource; // 0x18
	private Dictionary<uint, List<WorkShopCollaborationResources>> mResDic; // 0x20

	// Methods

	// RVA: 0x51A8778 Offset: 0x51A8778 VA: 0x51A8778 Slot: 7
	protected override void OnInit() { }

	[IDTag(0)]
	// RVA: 0x51A8C14 Offset: 0x51A8C14 VA: 0x51A8C14
	public List<WorkShopCollaborationResources> GetCollaborationResourcesList() { }

	[IDTag(1)]
	// RVA: 0x51A8C6C Offset: 0x51A8C6C VA: 0x51A8C6C
	public List<WorkShopCollaborationResources> GetCollaborationResourcesList(WorkShopCollaborationResources.ECollaborationResType resType) { }

	// RVA: 0x51A8D80 Offset: 0x51A8D80 VA: 0x51A8D80 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x51A8E4C Offset: 0x51A8E4C VA: 0x51A8E4C
	public void .ctor() { }
}
