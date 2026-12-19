// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IBridgingEntity // TypeDefIndex: 38383
{

	// Methods

	//  Slot: 0
	public abstract int BridgingTypeID();

	//  Slot: 1
	public abstract string UGCEntityID();

	//  Slot: 2
	public abstract void OnLogicEntityCreated(string entityID);

	//  Slot: 3
	public abstract IUGCValue BridgingPropGetter(long bridgingProp);

	//  Slot: 4
	public abstract bool BridgingPropSetter(long bridgingProp, UGCSimpleValue value);
}
