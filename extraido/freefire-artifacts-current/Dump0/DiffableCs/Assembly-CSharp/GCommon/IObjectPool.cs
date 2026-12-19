// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public interface IObjectPool // TypeDefIndex: 39428
{

	// Properties
	public abstract int total { get; }
	public abstract int RTAllocCnt { get; }
	public abstract int Count { get; }
	public abstract int Capacity { get; }

	// Methods

	//  Slot: 0
	public abstract object Get(object constructData);

	//  Slot: 1
	public abstract void Init(PoolWrapper wrapper);

	//  Slot: 2
	public abstract void Release(PooledClassObject obj);

	//  Slot: 3
	public abstract void ClearUnused();

	//  Slot: 4
	public abstract void ClearAll(bool clearRef);

	//  Slot: 5
	public abstract int get_total();

	//  Slot: 6
	public abstract int get_RTAllocCnt();

	//  Slot: 7
	public abstract int get_Count();

	//  Slot: 8
	public abstract int get_Capacity();

	//  Slot: 9
	public abstract Type GetElemType();
}
