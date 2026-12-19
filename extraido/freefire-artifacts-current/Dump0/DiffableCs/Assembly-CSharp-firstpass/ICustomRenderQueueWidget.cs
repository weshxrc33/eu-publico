// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public interface ICustomRenderQueueWidget // TypeDefIndex: 41727
{

	// Properties
	public abstract int depth { get; }
	public abstract int subDepth { get; }
	public abstract Material material { get; }

	// Methods

	//  Slot: 0
	public abstract int get_depth();

	//  Slot: 1
	public abstract int get_subDepth();

	//  Slot: 2
	public abstract Material get_material();

	//  Slot: 3
	public abstract void SetRenderQueue(int renderQueue, int sortingOrder);

	//  Slot: 4
	public abstract void Suspend();

	//  Slot: 5
	public abstract void Resume();
}
