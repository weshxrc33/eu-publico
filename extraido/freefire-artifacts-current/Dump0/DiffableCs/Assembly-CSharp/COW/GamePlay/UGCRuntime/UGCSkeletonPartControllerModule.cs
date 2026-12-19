// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCSkeletonPartControllerModule : IUGCModule // TypeDefIndex: 38228
{

	// Fields
	private UGCRuntime m_ugcRuntime; // 0x10
	private UGCEntityDataStore m_entityModule; // 0x18
	private int m_guid; // 0x20
	private uint m_prevGameTime; // 0x24
	private Dictionary<string, UGCSkeletonBoneOwner> m_skeletonOwners; // 0x28
	private Dictionary<string, UGCSkeletonPartController> m_skeletonPartControllerMap; // 0x30

	// Properties
	public UGCEntityDataStore DataStore { get; }

	// Methods

	// RVA: 0x6EE4EDC Offset: 0x6EE4EDC VA: 0x6EE4EDC
	public UGCEntityDataStore get_DataStore() { }

	// RVA: 0x6EE4F3C Offset: 0x6EE4F3C VA: 0x6EE4F3C
	public UGCSkeletonPartControllerModule Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x6EE4FB4 Offset: 0x6EE4FB4 VA: 0x6EE4FB4 Slot: 4
	public void Init(object[] args) { }

	// RVA: 0x6EE50B8 Offset: 0x6EE50B8 VA: 0x6EE50B8 Slot: 6
	public void Destroy() { }

	// RVA: 0x6EE5114 Offset: 0x6EE5114 VA: 0x6EE5114 Slot: 5
	public void LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x6EE5178 Offset: 0x6EE5178 VA: 0x6EE5178
	public void OnTickEventHandle() { }

	// RVA: 0x6EE52D4 Offset: 0x6EE52D4 VA: 0x6EE52D4
	public void Update(uint gt) { }

	// RVA: 0x6EE533C Offset: 0x6EE533C VA: 0x6EE533C
	public int allocateID() { }

	[IDTag(1)]
	// RVA: 0x6EE53A4 Offset: 0x6EE53A4 VA: 0x6EE53A4
	public UGCLogicEntity GetOrCreateSkeletonPoint(UGCLogicEntity ownerEntity, string boneName) { }

	// RVA: 0x6EE58CC Offset: 0x6EE58CC VA: 0x6EE58CC
	public UGCSkeletonBone FindSkeletonPoint(string skeletonPointEntityID) { }

	// RVA: 0x6EE5A20 Offset: 0x6EE5A20 VA: 0x6EE5A20
	public UGCSkeletonBoneOwner GetOrCreateSkeletonOwner(string ownerEntityID, GameObject ownerGameObject) { }

	[IDTag(0)]
	// RVA: 0x6EE5438 Offset: 0x6EE5438 VA: 0x6EE5438
	public UGCLogicEntity GetOrCreateSkeletonPoint(string ownerEntityID, string boneName) { }

	// RVA: 0x6EE5D2C Offset: 0x6EE5D2C VA: 0x6EE5D2C
	public void RemoveSkeletonOwner(UGCSkeletonBoneOwner owner) { }

	// RVA: 0x6EE5F3C Offset: 0x6EE5F3C VA: 0x6EE5F3C
	public void RemoveAllSkeletonPoint(string owner) { }

	// RVA: 0x6EE6020 Offset: 0x6EE6020 VA: 0x6EE6020
	public UGCLogicEntity NewLookAt(UGCLogicEntity controlBone, UGCLogicEntity lookAt) { }

	// RVA: 0x6EE6454 Offset: 0x6EE6454 VA: 0x6EE6454
	private void OnRemoveLookAtEntity(string entityID) { }

	// RVA: 0x6EE6560 Offset: 0x6EE6560 VA: 0x6EE6560
	public void .ctor() { }
}
