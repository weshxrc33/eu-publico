// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IWL26SYSPromptObject // TypeDefIndex: 15543
{

	// Properties
	public abstract EWL26SYSPromptType PromptType { get; }
	public abstract bool IsRunning { get; }

	// Methods

	//  Slot: 0
	public abstract EWL26SYSPromptType get_PromptType();

	//  Slot: 1
	public abstract bool get_IsRunning();

	//  Slot: 2
	public abstract void SetActive(bool active);

	//  Slot: 3
	public abstract float Play(bool isFast = false);

	//  Slot: 4
	public abstract void Play(float delay);

	//  Slot: 5
	public abstract void Stop();

	//  Slot: 6
	public abstract void Destroy();
}
