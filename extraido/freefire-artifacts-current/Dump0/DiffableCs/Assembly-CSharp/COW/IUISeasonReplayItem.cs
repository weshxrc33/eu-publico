// Dll : Assembly-CSharp.dll
// Namespace: COW
public interface IUISeasonReplayItem // TypeDefIndex: 23404
{

	// Methods

	//  Slot: 0
	public abstract void Selected(bool isFirstEnter);

	//  Slot: 1
	public abstract void UnSelected();

	//  Slot: 2
	public abstract void Init(bool isBR);

	//  Slot: 3
	public abstract void HidePreview();

	//  Slot: 4
	public abstract void RecoverPreview();

	//  Slot: 5
	public abstract void HideView();

	//  Slot: 6
	public abstract CombineScreenshotData BeforeCombineShare();

	//  Slot: 7
	public abstract void AfterCombineShare();

	//  Slot: 8
	public abstract void PrepareControllerBeforeScreenshot();
}
