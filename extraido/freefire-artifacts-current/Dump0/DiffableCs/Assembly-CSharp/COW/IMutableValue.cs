// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IMutableValue // TypeDefIndex: 14212
{

	// Methods

	//  Slot: 0
	public abstract EUGCMutableValueType GetValueType();

	//  Slot: 1
	public abstract void SetValue(bool value);

	//  Slot: 2
	public abstract void SetValue(int value);

	//  Slot: 3
	public abstract void SetValue(long value);

	//  Slot: 4
	public abstract void SetValue(float value);

	//  Slot: 5
	public abstract void SetValue(string value);

	//  Slot: 6
	public abstract void SetValue(Vector2 value);

	//  Slot: 7
	public abstract void SetValue(Vector3 value);

	//  Slot: 8
	public abstract void SetValue(Quaternion value);
}
