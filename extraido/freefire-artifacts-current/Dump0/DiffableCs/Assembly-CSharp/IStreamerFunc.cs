// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IStreamerFunc // TypeDefIndex: 720
{

	// Methods

	//  Slot: 0
	public abstract Transform GetTargetPlayer();

	//  Slot: 1
	public abstract AsyncOperation LoadSceneAsync(string sourcePath, LoadSceneMode mode, bool forceSync = false);

	//  Slot: 2
	public abstract AssetBundle GetStreamSceneAB();

	//  Slot: 3
	public abstract Dictionary<int, List<KFIECICGKAP>> GetStreamScenePatchAB();

	//  Slot: 4
	public abstract byte[] GetStreamSceneABTexRefInfo();

	//  Slot: 5
	public abstract void OnLoadSceneFinish(bool result, string sourcePath);

	//  Slot: 6
	public abstract void RepeatAction(float interval, Action action);

	//  Slot: 7
	public abstract void NotifySceneEvent(StreamerType type, string name, GameObject go, bool loaded);
}
