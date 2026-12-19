// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public interface ICombineShare : IShare // TypeDefIndex: 39321
{

	// Methods

	//  Slot: 0
	public abstract CombineScreenshotData OnBeforeCombineScreenshot(int index);

	//  Slot: 1
	public abstract void OnAfterCombineScreenshot(int index);

	//  Slot: 2
	public abstract IEnumerator PrepareControllerBeforeScreenshot();
}
