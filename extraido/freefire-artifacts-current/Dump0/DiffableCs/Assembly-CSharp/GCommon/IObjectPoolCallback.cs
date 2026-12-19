// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public interface IObjectPoolCallback // TypeDefIndex: 38697
{

	// Methods

	//  Slot: 0
	public abstract void OnAllocated();

	//  Slot: 1
	public abstract void OnCollected();

	//  Slot: 2
	public abstract bool IsInPool();
}
