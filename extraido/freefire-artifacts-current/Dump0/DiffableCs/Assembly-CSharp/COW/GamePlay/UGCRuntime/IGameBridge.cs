// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public interface IGameBridge // TypeDefIndex: 38384
{

	// Properties
	public abstract UGCRuntime Runtime { get; }

	// Methods

	//  Slot: 0
	public abstract UGCRuntime get_Runtime();

	//  Slot: 1
	public abstract IModeConfig ModeConfig();

	//  Slot: 2
	public abstract void InitUGCRuntime();

	//  Slot: 3
	public abstract void UnInitUGCRuntime();

	//  Slot: 4
	public abstract bool LoadGameData(KLKGABNDALD runtimeData);

	//  Slot: 5
	public abstract bool UnloadGameData();

	//  Slot: 6
	public abstract uint GetTickCount();

	//  Slot: 7
	public abstract uint GetGameTimeMs();

	//  Slot: 8
	public abstract float GetDeltaTime();

	//  Slot: 9
	public abstract float GetFixedDeltaTime();

	//  Slot: 10
	public abstract uint GetUniqueReplicationEntityID();

	//  Slot: 11
	public abstract string GetLocalPlayer();

	//  Slot: 12
	public abstract string GetLocalObserver();

	//  Slot: 13
	public abstract IUGCPlayer GetPlayer(uint playerID, bool isIncludePendingRevivePlayer = false);

	//  Slot: 14
	public abstract void DebugPauseGame(bool isPaused);

	//  Slot: 15
	public abstract IUGCWorkflowModule NewModuleWorkflow(CODKNFLIBBP workflowData);
}
