// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IUGCPlayable // TypeDefIndex: 38402
{

	// Properties
	public abstract bool IsDestroyed { get; }
	public abstract bool NeedUpdate { get; }

	// Methods

	//  Slot: 0
	public abstract bool get_IsDestroyed();

	//  Slot: 1
	public abstract bool get_NeedUpdate();

	//  Slot: 2
	public abstract void Update(float dt);

	//  Slot: 3
	public abstract void Destroy();
}
