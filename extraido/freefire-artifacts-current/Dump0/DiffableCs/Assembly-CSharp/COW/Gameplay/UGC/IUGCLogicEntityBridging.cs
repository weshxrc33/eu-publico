// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public interface IUGCLogicEntityBridging // TypeDefIndex: 32840
{

	// Properties
	public abstract SceneEditObjectBase EditObj { get; }

	// Methods

	//  Slot: 0
	public abstract bool Init(string entityID, SceneEditObjectBase editObj, long[] componentIDs);

	//  Slot: 1
	public abstract SceneEditObjectBase get_EditObj();

	//  Slot: 2
	public abstract void Destroy();

	//  Slot: 3
	public abstract void AddCustomProp(long propID, UGCVarValueDataV2 value);

	//  Slot: 4
	public abstract void RemoveCustomProp(long propID);

	//  Slot: 5
	public abstract void ManuallyApplyPropToEditObj(long propID, bool isManullyChanged = true);

	//  Slot: 6
	public abstract void ManualApplyAllDataStorePropsToEditObj(bool isManullyChanged = true);
}
