// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCValue : IUGCObjectPoolItem // TypeDefIndex: 38216
{

	// Methods

	//  Slot: 0
	public abstract void SetBool(bool v);

	//  Slot: 1
	public abstract bool GetBool();

	//  Slot: 2
	public abstract void SetInt(int v);

	//  Slot: 3
	public abstract int GetInt();

	//  Slot: 4
	public abstract void SetInt64(long v);

	//  Slot: 5
	public abstract long GetInt64();

	//  Slot: 6
	public abstract void SetFloat(float v);

	//  Slot: 7
	public abstract float GetFloat();

	//  Slot: 8
	public abstract void SetVector2(Vector2 v);

	//  Slot: 9
	public abstract void SetVector2(float x, float y);

	//  Slot: 10
	public abstract Vector2 GetVector2();

	//  Slot: 11
	public abstract void SetVector3(Vector3 v);

	//  Slot: 12
	public abstract void SetVector3(float x, float y, float z);

	//  Slot: 13
	public abstract Vector3 GetVector3();

	//  Slot: 14
	public abstract void SetQuaternion(Quaternion q);

	//  Slot: 15
	public abstract Quaternion GetQuaternion();

	//  Slot: 16
	public abstract void SetObj(object v);

	//  Slot: 17
	public abstract object GetObj();

	//  Slot: 18
	public abstract object GetValue();

	//  Slot: 19
	public abstract DCJIINBALOC ValueType();
}
