// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public interface IUIModelDataChangeObserver // TypeDefIndex: 39322
{

	// Methods

	//  Slot: 0
	public abstract void OnDataChanged(UIBaseModel model, uint propID, object[] param);

	//  Slot: 1
	public abstract uint GetInterestedPropID(UIBaseModel model);
}
