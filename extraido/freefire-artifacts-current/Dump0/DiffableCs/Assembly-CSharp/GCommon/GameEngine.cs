// Dll : Assembly-CSharp.dll
// Namespace: GCommon
internal class GameEngine : MonoBehaviour // TypeDefIndex: 38765
{

	// Fields
	public static GameEngine instance; // 0x0
	public static ObjectPool<TimerAction> GlobalTimerActionPool; // 0x8
	private BaseGame m_CurrentGame; // 0x20
	private TimeService m_EngineTimer; // 0x28
	private ResourceID m_LoadingSceneResourceID; // 0x30
	private Type m_PendingGameType; // 0x38
	private BaseGameContext m_PendingGameContext; // 0x40
	private float m_LoadingPreloadedResourceProgress; // 0x48
	private bool m_LoadingInProcess; // 0x4C
	private bool m_UseAdditiveLoading; // 0x4D
	private Action m_OnLoadAndRunFinished; // 0x50
	private bool MaualGcWhenCloseInGameAutoGC; // 0x58
	private bool MaualGcWhenInGameNoGC; // 0x59
	private FCoroutineMgr coroutineMgr; // 0x60
	private UniqueIDGenerator m_UniqueIDGen; // 0x68
	private Dictionary<uint, TimerAction> m_TimerActions; // 0x70
	private List<uint> m_ExpiredTimerActions; // 0x78
	private Dictionary<uint, Action> m_TimerActionsToBeCalled; // 0x80
	public static Action<string, string, string> BugReportSetKeyValue; // 0x10
	private float m_LoadingPendingGameProgress; // 0x88
	private bool m_isLoading; // 0x8C
	private List<ResourceID> m_PreloadAudio_Unity; // 0x90
	private Dictionary<uint, bool> m_WaitingAsyncLoadResource; // 0x98

	// Properties
	public float LoadingPreloadedResourceProgress { get; }
	public float LoadingPendingGameProgress { get; }
	public TimeService EngineTimer { get; }
	public Type PendingGameType { get; }
	public bool LoadingInProcess { get; }
	public bool IsLoading { get; set; }

	// Methods

	// RVA: 0x714188C Offset: 0x714188C VA: 0x714188C
	public float get_LoadingPreloadedResourceProgress() { }

	// RVA: 0x7141894 Offset: 0x7141894 VA: 0x7141894
	public float get_LoadingPendingGameProgress() { }

	// RVA: 0x714189C Offset: 0x714189C VA: 0x714189C
	public TimeService get_EngineTimer() { }

	// RVA: 0x71418A4 Offset: 0x71418A4 VA: 0x71418A4
	public Type get_PendingGameType() { }

	// RVA: 0x71418AC Offset: 0x71418AC VA: 0x71418AC
	public bool get_LoadingInProcess() { }

	// RVA: 0x71418B4 Offset: 0x71418B4 VA: 0x71418B4
	public bool get_IsLoading() { }

	// RVA: 0x71418BC Offset: 0x71418BC VA: 0x71418BC
	public void set_IsLoading(bool value) { }

	// RVA: 0x71418C4 Offset: 0x71418C4 VA: 0x71418C4
	private void Awake() { }

	// RVA: 0x714197C Offset: 0x714197C VA: 0x714197C
	public BaseGame GetCurrentGame() { }

	// RVA: 0x7141984 Offset: 0x7141984 VA: 0x7141984
	public void SetLoadingSceneResourceID(ResourceID id) { }

	// RVA: 0x714198C Offset: 0x714198C VA: 0x714198C
	public void StartFCoroutine(IEnumerator inEnu) { }

	// RVA: 0x71419A8 Offset: 0x71419A8 VA: 0x71419A8
	public void FinishImmdiateFCoroutine(IEnumerator inEnu) { }

	// RVA: 0x71419C4 Offset: 0x71419C4 VA: 0x71419C4
	public void StopFCoroutine(IEnumerator inEnu) { }

	// RVA: 0x71419E0 Offset: 0x71419E0 VA: 0x71419E0
	public uint DelayCall(float delayTime, Action action, bool isRepeated = false) { }

	// RVA: 0x7141B14 Offset: 0x7141B14 VA: 0x7141B14
	public void CancelDelayCall(uint id) { }

	// RVA: 0x7141C0C Offset: 0x7141C0C VA: 0x7141C0C
	public void RunOneFrame() { }

	// RVA: 0x71424C8 Offset: 0x71424C8 VA: 0x71424C8
	public void FixedRunOneFrame() { }

	// RVA: 0x71424D8 Offset: 0x71424D8 VA: 0x71424D8
	public void LateRunOneFrame() { }

	// RVA: 0x7142550 Offset: 0x7142550 VA: 0x7142550
	public float GetEngineTime() { }

	// RVA: 0x714256C Offset: 0x714256C VA: 0x714256C
	public bool LoadAndRun(Type gameType, BaseGameContext sharedData, bool useAdditiveLoading = false, Action OnFinished, bool waitAssetCleanUp = true) { }

	// RVA: 0x7143148 Offset: 0x7143148 VA: 0x7143148
	private bool NeedLoadLoadingScene() { }

	// RVA: 0x7143208 Offset: 0x7143208 VA: 0x7143208
	private void AfterCleanAssets(bool shouldCleanPreloadResources) { }

	// RVA: 0x71433B0 Offset: 0x71433B0 VA: 0x71433B0
	public void LoadPendingGame() { }

	// RVA: 0x7143870 Offset: 0x7143870 VA: 0x7143870
	public void LoadPreloadResource() { }

	// RVA: -1 Offset: -1
	public void LoadAndRun<T>(BaseGameContext sharedData, bool useAdditiveLoading = false, Action onFinished, bool waitAssetCleanUp = true) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x794FF98 Offset: 0x794FF98 VA: 0x794FF98
	|-GameEngine.LoadAndRun<object>
	*/

	[IteratorStateMachine]
	// RVA: 0x71430B0 Offset: 0x71430B0 VA: 0x71430B0
	private IEnumerator CleanAssets(bool shouldCleanPreloadResources, bool isInGame, bool waitCleanUp) { }

	// RVA: 0x7143B4C Offset: 0x7143B4C VA: 0x7143B4C
	public void EnableMaualGcWhenCloseInGameAutoGC() { }

	// RVA: 0x7143B58 Offset: 0x7143B58 VA: 0x7143B58
	public void EnableMaualGcWhenCloseInGameNoGC() { }

	[IteratorStateMachine]
	// RVA: 0x7143330 Offset: 0x7143330 VA: 0x7143330
	private IEnumerator LoadLoadingScene(bool shouldCleanPreloadResources) { }

	// RVA: 0x7143B90 Offset: 0x7143B90 VA: 0x7143B90
	private void ChangeScreenSize() { }

	[IteratorStateMachine]
	// RVA: 0x7143A94 Offset: 0x7143A94 VA: 0x7143A94
	private IEnumerator LoadPreloadResource(BaseGame game) { }

	[IteratorStateMachine]
	// RVA: 0x7143D84 Offset: 0x7143D84 VA: 0x7143D84
	private IEnumerator PreloadAudioAsync(uint cntPerFrame, ResourceID[] audio_preloadedResource, int loadedCount = 0) { }

	// RVA: 0x7143E3C Offset: 0x7143E3C VA: 0x7143E3C
	private void OnAsyncPreLoaded(uint ticket, bool succeeded, Object resObj) { }

	// RVA: 0x7143EDC Offset: 0x7143EDC VA: 0x7143EDC
	public bool IsAsyncPreloadFinish() { }

	[IteratorStateMachine]
	// RVA: 0x7143A08 Offset: 0x7143A08 VA: 0x7143A08
	private IEnumerator AsyncLoadPreloadResource(BaseGame game) { }

	[IteratorStateMachine]
	// RVA: 0x71437E4 Offset: 0x71437E4 VA: 0x71437E4
	private IEnumerator LoadGameProcess(BaseGame game) { }

	// RVA: 0x7143F94 Offset: 0x7143F94 VA: 0x7143F94
	private bool LoadMapPatch(BaseGame game, ResourceID[] sceneList) { }

	// RVA: 0x7144614 Offset: 0x7144614 VA: 0x7144614
	private void AddToListAtIndex(List<KFIECICGKAP> patchOrder, AssetBundle scenePatchAB, int index) { }

	// RVA: 0x7144860 Offset: 0x7144860 VA: 0x7144860
	public void StartGameCoroutine(BaseGame game, IEnumerator enumerator) { }

	// RVA: 0x7144878 Offset: 0x7144878 VA: 0x7144878
	public float GetRealtimeSinceStartup() { }

	// RVA: 0x7144880 Offset: 0x7144880 VA: 0x7144880
	public void .ctor() { }

	// RVA: 0x7144AF8 Offset: 0x7144AF8 VA: 0x7144AF8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AsyncLoadPreloadResource>d__63 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 38759
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GameEngine <>4__this; // 0x20
	public BaseGame game; // 0x28
	private ResourceID[] <audio_preloadedResource>5__2; // 0x30
	private uint <cntPerFrame>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x7143F3C Offset: 0x7143F3C VA: 0x7143F3C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x7144B8C Offset: 0x7144B8C VA: 0x7144B8C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x7144B90 Offset: 0x7144B90 VA: 0x7144B90 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x7145198 Offset: 0x7145198 VA: 0x7145198 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x71451A0 Offset: 0x71451A0 VA: 0x71451A0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x71451E0 Offset: 0x71451E0 VA: 0x71451E0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CleanAssets>d__52 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 38760
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GameEngine <>4__this; // 0x20
	public bool shouldCleanPreloadResources; // 0x28
	public bool waitCleanUp; // 0x29
	public bool isInGame; // 0x2A

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x7143B20 Offset: 0x7143B20 VA: 0x7143B20
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x71451E8 Offset: 0x71451E8 VA: 0x71451E8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x71451EC Offset: 0x71451EC VA: 0x71451EC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x7145894 Offset: 0x7145894 VA: 0x7145894 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x714589C Offset: 0x714589C VA: 0x714589C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x71458DC Offset: 0x71458DC VA: 0x71458DC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LoadGameProcess>d__64 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 38761
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BaseGame game; // 0x20
	public GameEngine <>4__this; // 0x28
	private float <gamescenestarttime>5__2; // 0x30
	private ResourceID[] <sceneList>5__3; // 0x38
	private string <sceneAbPath>5__4; // 0x40
	private bool <useAb>5__5; // 0x48
	private int <i>5__6; // 0x4C
	private AsyncOperation <sceneLoadState>5__7; // 0x50

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x7143F68 Offset: 0x7143F68 VA: 0x7143F68
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x71458E4 Offset: 0x71458E4 VA: 0x71458E4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x71458E8 Offset: 0x71458E8 VA: 0x71458E8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x7146AF0 Offset: 0x7146AF0 VA: 0x7146AF0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x7146AF8 Offset: 0x7146AF8 VA: 0x7146AF8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x7146B38 Offset: 0x7146B38 VA: 0x7146B38 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LoadLoadingScene>d__55 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 38762
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GameEngine <>4__this; // 0x20
	public bool shouldCleanPreloadResources; // 0x28
	private float <loadingscenestarttime>5__2; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x7143B64 Offset: 0x7143B64 VA: 0x7143B64
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x7146B40 Offset: 0x7146B40 VA: 0x7146B40 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x7146B44 Offset: 0x7146B44 VA: 0x7146B44 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x7147518 Offset: 0x7147518 VA: 0x7147518 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x7147520 Offset: 0x7147520 VA: 0x7147520 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x7147560 Offset: 0x7147560 VA: 0x7147560 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LoadPreloadResource>d__58 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 38763
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BaseGame game; // 0x20
	public GameEngine <>4__this; // 0x28
	private float <time>5__2; // 0x30
	private ResourceID[] <audio_preloadedResource>5__3; // 0x38
	private int <preload_count>5__4; // 0x40
	private int <loadedCount>5__5; // 0x44
	private uint <cntPerFrame>5__6; // 0x48
	private ResourceID[] <>7__wrap6; // 0x50
	private int <>7__wrap7; // 0x58

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x7143D58 Offset: 0x7143D58 VA: 0x7143D58
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x7147568 Offset: 0x7147568 VA: 0x7147568 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x714756C Offset: 0x714756C VA: 0x714756C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x7147B50 Offset: 0x7147B50 VA: 0x7147B50 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x7147B58 Offset: 0x7147B58 VA: 0x7147B58 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x7147B98 Offset: 0x7147B98 VA: 0x7147B98 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PreloadAudioAsync>d__59 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 38764
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public ResourceID[] audio_preloadedResource; // 0x20
	public GameEngine <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x7143E10 Offset: 0x7143E10 VA: 0x7143E10
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x7147BA0 Offset: 0x7147BA0 VA: 0x7147BA0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x7147BA4 Offset: 0x7147BA4 VA: 0x7147BA4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x7147F4C Offset: 0x7147F4C VA: 0x7147F4C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x7147F54 Offset: 0x7147F54 VA: 0x7147F54 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x7147F94 Offset: 0x7147F94 VA: 0x7147F94 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
