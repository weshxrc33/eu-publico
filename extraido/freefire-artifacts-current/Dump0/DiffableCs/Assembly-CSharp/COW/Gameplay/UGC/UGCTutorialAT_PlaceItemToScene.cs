// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCTutorialAT_PlaceItemToScene : UGCTutorialAtomicTaskBase // TypeDefIndex: 33182
{

	// Fields
	private EventDispatcher.VEventHandler m_AddObjectHandler; // 0x38
	private uint m_TargetItemId; // 0x40
	private bool m_Registered; // 0x44
	private UGCTutorialAtomicTaskParam_PlaceItemToScene m_Param; // 0x48
	private HashSet<int> m_PreExistingInstances; // 0x50
	public const string REGISTRY_KEY_SCENE_CENTER = "Scene_Center";

	// Methods

	// RVA: 0x58B18CC Offset: 0x58B18CC VA: 0x58B18CC Slot: 5
	protected override void OnStart() { }

	// RVA: 0x58B21F8 Offset: 0x58B21F8 VA: 0x58B21F8 Slot: 6
	protected override void OnDispose() { }

	// RVA: 0x58B22D0 Offset: 0x58B22D0 VA: 0x58B22D0 Slot: 4
	public override bool CheckCompletion() { }

	// RVA: 0x58B2748 Offset: 0x58B2748 VA: 0x58B2748 Slot: 7
	protected override void AutoComplete() { }

	// RVA: 0x58B2828 Offset: 0x58B2828 VA: 0x58B2828
	private void OnAddObject() { }

	// RVA: 0x58B233C Offset: 0x58B233C VA: 0x58B233C
	private int FindNewTargetInstanceIndex() { }

	// RVA: 0x58B1D30 Offset: 0x58B1D30 VA: 0x58B1D30
	private HashSet<int> SnapshotTargetInstances() { }

	// RVA: 0x58B2B20 Offset: 0x58B2B20 VA: 0x58B2B20
	private void ProduceOutputContext(int instanceIndex) { }

	// RVA: 0x58B2C18 Offset: 0x58B2C18 VA: 0x58B2C18
	public void .ctor() { }

	// RVA: 0x58B2C20 Offset: 0x58B2C20 VA: 0x58B2C20
	public void <>iFixBaseProxy_AutoComplete() { }
}
