// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCModuleTransform : IUGCModule // TypeDefIndex: 38400
{

	// Methods

	//  Slot: 0
	public abstract string[] GetChildren(EntityIndex index);

	//  Slot: 1
	public abstract bool HasNode(string entityID);

	//  Slot: 2
	public abstract void AddNode(string entityID);

	//  Slot: 3
	public abstract bool TrySetNodePacketID(string entityID, uint newPacketID);

	//  Slot: 4
	public abstract void ApplyOrphanTRSState(int syncID, string entityID, uint packetID);

	//  Slot: 5
	public abstract void RemoveNode(string entityID);

	//  Slot: 6
	public abstract void UpdateFromDataStore(EntityIndex index);

	//  Slot: 7
	public abstract void SetVector3Property(string entityID, long propID, Vector3 v);

	//  Slot: 8
	public abstract Vector3 GetVector3Property(string entityID, long propID);

	//  Slot: 9
	public abstract void SetQuaternionProperty(string entityID, long propID, Quaternion v);

	//  Slot: 10
	public abstract Quaternion GetQuaternionProperty(string entityID, long propID);

	//  Slot: 11
	public abstract void OnTick(float gameTime, float deltaTime);

	//  Slot: 12
	public abstract void OnTransformNodeCreated(string id);

	//  Slot: 13
	public abstract void UpdateUnityTransformOnGameObjectChanged(string entityID, GameObject entityObject);

	//  Slot: 14
	public abstract bool SetParent(UGCLogicEntity parent, UGCLogicEntity child, bool keepWorldPos);

	//  Slot: 15
	public abstract List<string> GetAllParent(string entityID);

	//  Slot: 16
	public abstract string GetParent(string entityID);

	//  Slot: 17
	public abstract void RemoveFromWaitList(string entityID);

	//  Slot: 18
	public abstract void AddToWaitList(string entityID);
}
