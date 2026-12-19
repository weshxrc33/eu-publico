// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCGraph // TypeDefIndex: 38390
{

	// Methods

	//  Slot: 0
	public abstract void LoadGraph(BKLCNOOFKHN graph);

	//  Slot: 1
	public abstract void UnloadGraph(bool dispatchEvent);

	//  Slot: 2
	public abstract void OnTick();

	//  Slot: 3
	public abstract BKLCNOOFKHN GraphData();

	//  Slot: 4
	public abstract HJOMBGEIKCP GetFunction(string funcID);

	//  Slot: 5
	public abstract UGCLogicEntity OwnerEntity();

	//  Slot: 6
	public abstract long GetPropertyType(string propertyID);

	//  Slot: 7
	public abstract bool GetPropertyBool(string propertyID);

	//  Slot: 8
	public abstract int GetPropertyInt(string propertyID);

	//  Slot: 9
	public abstract long GetPropertyInt64(string propertyID);

	//  Slot: 10
	public abstract float GetPropertyFloat(string propertyID);

	//  Slot: 11
	public abstract Vector2 GetPropertyVector2(string propertyID);

	//  Slot: 12
	public abstract Vector3 GetPropertyVector3(string propertyID);

	//  Slot: 13
	public abstract void SetProperty(string propertyID, object value);

	//  Slot: 14
	public abstract void SetPropertyBool(string propertyID, bool value);

	//  Slot: 15
	public abstract void SetPropertyInt(string propertyID, int value);

	//  Slot: 16
	public abstract void SetPropertyInt64(string propertyID, long value);

	//  Slot: 17
	public abstract void SetPropertyFloat(string propertyID, float value);

	//  Slot: 18
	public abstract void SetPropertyVector2(string propertyID, Vector2 value);

	//  Slot: 19
	public abstract void SetPropertyVector3(string propertyID, Vector3 value);
}
