// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IGuideQueueContainer // TypeDefIndex: 16844
{

	// Methods

	//  Slot: 0
	public abstract bool IsAvailable();

	//  Slot: 1
	public abstract bool IsStepAvailable(string stepKey, out UIWidget targetWidget, out UIButton finishButton);

	//  Slot: 2
	public abstract GameObject GetGuideMask();

	//  Slot: 3
	public abstract UICommonGuideController OpenGuideController(string stepKey);
}
