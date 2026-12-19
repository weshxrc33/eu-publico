// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public abstract class BaseGame // TypeDefIndex: 38756
{

	// Fields
	internal static Dictionary<uint, IEntityTicker> sTickedEntities; // 0x0
	internal static Dictionary<uint, Entity> sAllEntities; // 0x8
	internal static Dictionary<uint, LEntity> sAllLEntities; // 0x10
	protected UIBaseScene m_UIScene; // 0x10
	protected TimeService m_GameTimer; // 0x18
	protected TimeService m_SimulationTimer; // 0x20
	protected EventDispatcher m_GameEventDispatcher; // 0x28
	protected BaseGameContext m_GameContext; // 0x30
	protected LoadingProcessManager m_LoadingProcessManager; // 0x38
	protected UniqueIDGenerator m_UniqueIDGen; // 0x40
	protected DelayCallTimer m_ClientTimeDelayCall; // 0x48
	protected DelayCallTimer m_ServerTimeDelayCall; // 0x50
	protected int m_CurFrameArranged; // 0x58
	protected ConditionActionManager m_conditionActionManager; // 0x60
	private EntityVisualEffectManager m_VisualEffectManager; // 0x68
	[CompilerGenerated]
	private BackgroundCacher <BgCacher>k__BackingField; // 0x70
	private IFMHCBNOEFB m_FullScreenVfxManager; // 0x78
	private bool m_HasInited; // 0x80
	private bool m_HasLoadingFailed; // 0x81
	private bool m_HasFixedUpdated; // 0x82
	private bool m_SceneLoaded; // 0x83
	protected bool m_IsPaused; // 0x84
	public uint sUniqueEntityID; // 0x88
	private bool m_IsMatchEnd; // 0x8C
	protected bool m_IsDuringInGameReload; // 0x8D
	public static uint[] LevelObjectTypeDoNotHandled; // 0x18

	// Properties
	public UIBaseScene UIScene { get; }
	public TimeService GameTimer { get; }
	public TimeService SimulationTimer { get; }
	public EventDispatcher GameEventDispatcher { get; }
	public BaseGameContext GameContext { get; }
	public BackgroundCacher BgCacher { get; set; }
	public EntityVisualEffectManager VisualEffectManager { get; }
	public bool IsMatchEnd { get; set; }
	public bool IsDuringInGameReload { get; }

	// Methods

	// RVA: 0x713EB78 Offset: 0x713EB78 VA: 0x713EB78
	internal static void RegisterEntity(LEntity entity) { }

	// RVA: 0x713ECE8 Offset: 0x713ECE8 VA: 0x713ECE8
	internal static void UnregisterEntity(LEntity entity) { }

	// RVA: 0x713EE64 Offset: 0x713EE64 VA: 0x713EE64
	internal static void RegisterEntity(Entity entity) { }

	// RVA: 0x713EFD4 Offset: 0x713EFD4 VA: 0x713EFD4
	internal static void UnregisterEntity(Entity entity) { }

	// RVA: 0x713F150 Offset: 0x713F150 VA: 0x713F150
	public static void HideAllEntity() { }

	// RVA: 0x713F380 Offset: 0x713F380 VA: 0x713F380
	public Entity GetEntityByUniqueID(uint id) { }

	// RVA: 0x713F440 Offset: 0x713F440 VA: 0x713F440
	public UIBaseScene get_UIScene() { }

	// RVA: 0x713F448 Offset: 0x713F448 VA: 0x713F448
	public TimeService get_GameTimer() { }

	// RVA: 0x713F450 Offset: 0x713F450 VA: 0x713F450
	public TimeService get_SimulationTimer() { }

	// RVA: 0x713F458 Offset: 0x713F458 VA: 0x713F458
	public EventDispatcher get_GameEventDispatcher() { }

	// RVA: 0x713F460 Offset: 0x713F460 VA: 0x713F460
	public BaseGameContext get_GameContext() { }

	[CompilerGenerated]
	// RVA: 0x713F468 Offset: 0x713F468 VA: 0x713F468
	public BackgroundCacher get_BgCacher() { }

	[CompilerGenerated]
	// RVA: 0x713F470 Offset: 0x713F470 VA: 0x713F470
	protected void set_BgCacher(BackgroundCacher value) { }

	// RVA: 0x713F478 Offset: 0x713F478 VA: 0x713F478
	public EntityVisualEffectManager get_VisualEffectManager() { }

	// RVA: 0x713F480 Offset: 0x713F480 VA: 0x713F480
	public uint GetUniqueID() { }

	// RVA: 0x713F494 Offset: 0x713F494 VA: 0x713F494
	public bool get_IsMatchEnd() { }

	// RVA: 0x713F49C Offset: 0x713F49C VA: 0x713F49C
	public void set_IsMatchEnd(bool value) { }

	// RVA: 0x713F4A4 Offset: 0x713F4A4 VA: 0x713F4A4
	public void Init(BaseGameContext gameContext) { }

	// RVA: 0x713F9E4 Offset: 0x713F9E4 VA: 0x713F9E4 Slot: 4
	protected virtual bool GetNeedUseOptEventDispatcher() { }

	// RVA: 0x713F9EC Offset: 0x713F9EC VA: 0x713F9EC
	public void SceneLoaded() { }

	// RVA: 0x713FA00 Offset: 0x713FA00 VA: 0x713FA00
	private void InitSceneIfNeed() { }

	// RVA: 0x713FA9C Offset: 0x713FA9C VA: 0x713FA9C
	public bool IsSceneLoaded() { }

	// RVA: 0x713FAA4 Offset: 0x713FAA4 VA: 0x713FAA4
	public void SceneStart() { }

	// RVA: 0x713FAA8 Offset: 0x713FAA8 VA: 0x713FAA8
	public void PreloadLoaded() { }

	// RVA: 0x713FAF0 Offset: 0x713FAF0 VA: 0x713FAF0 Slot: 5
	public virtual uint GetPreloadCountPerFrame() { }

	// RVA: 0x713FAF8 Offset: 0x713FAF8 VA: 0x713FAF8
	public void RunOneFrame() { }

	// RVA: 0x713FDDC Offset: 0x713FDDC VA: 0x713FDDC
	public void FixedRunOneFrame() { }

	// RVA: 0x714012C Offset: 0x714012C VA: 0x714012C
	public void LateRunOneFrame() { }

	// RVA: 0x71401A0 Offset: 0x71401A0 VA: 0x71401A0
	public void UnInit() { }

	// RVA: 0x7140420 Offset: 0x7140420 VA: 0x7140420
	public float GetNextArrageTime(float delayTime) { }

	// RVA: 0x71404C0 Offset: 0x71404C0 VA: 0x71404C0
	public uint DelayCall(float delayTime, Action action, bool isRepeated = false, bool forceSet = false, bool useServerTime = false) { }

	// RVA: 0x7140638 Offset: 0x7140638 VA: 0x7140638
	public void ChangeDelayCallTime(uint id, float deltaTime) { }

	// RVA: 0x714068C Offset: 0x714068C VA: 0x714068C
	public uint CancelAndDelayCall(uint id, float delayTime, Action action, bool isRepeated = false) { }

	// RVA: 0x714070C Offset: 0x714070C VA: 0x714070C
	public void CancelDelayCall(uint id) { }

	// RVA: 0x7140750 Offset: 0x7140750 VA: 0x7140750
	public void CancelDelayCallAnyWay(ref uint id) { }

	// RVA: 0x71407DC Offset: 0x71407DC VA: 0x71407DC
	public bool ExistDelayCall(uint id) { }

	// RVA: 0x7140834 Offset: 0x7140834 VA: 0x7140834
	public ConditionAction AddConditionAction(ConditionAction.ActionHandler callback) { }

	// RVA: 0x7140870 Offset: 0x7140870 VA: 0x7140870
	public void CancelConditionAction(int guid) { }

	// RVA: 0x714088C Offset: 0x714088C VA: 0x714088C
	public bool HasInited() { }

	// RVA: 0x7140894 Offset: 0x7140894 VA: 0x7140894
	public bool HasLoadingFailed() { }

	// RVA: 0x714089C Offset: 0x714089C VA: 0x714089C Slot: 6
	public virtual void OnStartLoadScene() { }

	// RVA: 0x71408A0 Offset: 0x71408A0 VA: 0x71408A0 Slot: 7
	public virtual bool NeedPreloadBeforeLoadScene() { }

	[IteratorStateMachine]
	// RVA: 0x71408A8 Offset: 0x71408A8 VA: 0x71408A8 Slot: 8
	public virtual IEnumerator OnPreprocessFinished() { }

	// RVA: 0x7140930 Offset: 0x7140930 VA: 0x7140930 Slot: 9
	protected virtual void OnAwake() { }

	// RVA: 0x7140934 Offset: 0x7140934 VA: 0x7140934 Slot: 10
	protected virtual void OnSceneLoaded() { }

	// RVA: 0x7140938 Offset: 0x7140938 VA: 0x7140938 Slot: 11
	protected virtual void OnPreloadLoaded() { }

	// RVA: 0x714093C Offset: 0x714093C VA: 0x714093C Slot: 12
	protected virtual void AfterPreloadLoaded() { }

	// RVA: 0x7140940 Offset: 0x7140940 VA: 0x7140940 Slot: 13
	protected virtual void OnUnInit() { }

	// RVA: 0x7140944 Offset: 0x7140944 VA: 0x7140944 Slot: 14
	protected virtual void OnDestroy() { }

	// RVA: 0x7140948 Offset: 0x7140948 VA: 0x7140948 Slot: 15
	protected virtual void OnUpdate() { }

	// RVA: 0x714094C Offset: 0x714094C VA: 0x714094C Slot: 16
	protected virtual void OnInputUpdate() { }

	// RVA: 0x7140950 Offset: 0x7140950 VA: 0x7140950 Slot: 17
	protected virtual void OnFixedUpdate() { }

	// RVA: 0x7140954 Offset: 0x7140954 VA: 0x7140954 Slot: 18
	protected virtual void OnLateUpdate() { }

	// RVA: 0x7140958 Offset: 0x7140958 VA: 0x7140958 Slot: 19
	protected virtual void OnNetworkFixedUpdate() { }

	// RVA: 0x714095C Offset: 0x714095C VA: 0x714095C Slot: 20
	public virtual bool SkipFixedUpdate() { }

	//  Slot: 21
	public abstract ResourceID[] GetResourceID();

	//  Slot: 22
	public abstract Type GetUISceneType();

	// RVA: 0x7140964 Offset: 0x7140964 VA: 0x7140964 Slot: 23
	public virtual bool AreSceneResourcesReady() { }

	// RVA: 0x714096C Offset: 0x714096C VA: 0x714096C Slot: 24
	public virtual void PreloadGameResource() { }

	// RVA: 0x7140970 Offset: 0x7140970 VA: 0x7140970 Slot: 25
	public virtual ResourceID[] GetPreloadResourceIDSeq() { }

	// RVA: 0x7140978 Offset: 0x7140978 VA: 0x7140978 Slot: 26
	public virtual ResourceID[] GetPreloadResourceID() { }

	// RVA: 0x7140980 Offset: 0x7140980 VA: 0x7140980 Slot: 27
	public virtual ResourceID[] GetAudioPreloadResourceID() { }

	// RVA: 0x7140988 Offset: 0x7140988 VA: 0x7140988 Slot: 28
	public virtual IEnumerator PreloadUmas() { }

	// RVA: 0x7140990 Offset: 0x7140990 VA: 0x7140990 Slot: 29
	public virtual List<int> GetPreloadUmaResource() { }

	// RVA: 0x7140998 Offset: 0x7140998 VA: 0x7140998 Slot: 30
	public virtual LoadingProcess[] GetLoadingProcesses() { }

	// RVA: 0x71409A0 Offset: 0x71409A0 VA: 0x71409A0 Slot: 31
	public virtual bool IsOptWaitGameInitAfterLoadScene() { }

	// RVA: 0x71409A8 Offset: 0x71409A8 VA: 0x71409A8 Slot: 32
	public virtual void OnLoadingFailed(int expectionProcessIndex) { }

	// RVA: 0x71409AC Offset: 0x71409AC VA: 0x71409AC Slot: 33
	public virtual void OnLoadingSceneFailed() { }

	// RVA: 0x71409B0 Offset: 0x71409B0 VA: 0x71409B0 Slot: 34
	public virtual int GetGameType() { }

	// RVA: 0x71409B8 Offset: 0x71409B8 VA: 0x71409B8 Slot: 35
	public virtual int GetSubGameType() { }

	// RVA: 0x71409C0 Offset: 0x71409C0 VA: 0x71409C0 Slot: 36
	public virtual bool NotUsingAB() { }

	// RVA: 0x71409C8 Offset: 0x71409C8 VA: 0x71409C8 Slot: 37
	public virtual void SetSceneABInfo(AssetBundle ab, bool useAB, string abPath, string streamPath) { }

	// RVA: 0x71409CC Offset: 0x71409CC VA: 0x71409CC Slot: 38
	public virtual void SetScenePatchABInfo(Dictionary<int, List<KFIECICGKAP>> patchAB) { }

	// RVA: 0x71409D0 Offset: 0x71409D0 VA: 0x71409D0 Slot: 39
	public virtual AssetBundle GetStreamSceneAB() { }

	// RVA: 0x71409D8 Offset: 0x71409D8 VA: 0x71409D8 Slot: 40
	public virtual Dictionary<int, List<KFIECICGKAP>> GetStreamScenePatchAB() { }

	// RVA: 0x71409E0 Offset: 0x71409E0 VA: 0x71409E0 Slot: 41
	public virtual byte[] GetStreamSceneABTexRefInfo() { }

	// RVA: 0x71409E8 Offset: 0x71409E8 VA: 0x71409E8 Slot: 42
	public virtual string GetSceneStreamABPath() { }

	// RVA: 0x7140A2C Offset: 0x7140A2C VA: 0x7140A2C Slot: 43
	public virtual string GetSceneABPath() { }

	// RVA: 0x7140A78 Offset: 0x7140A78 VA: 0x7140A78 Slot: 44
	public virtual string GetSceneName() { }

	// RVA: 0x7140AC4 Offset: 0x7140AC4 VA: 0x7140AC4 Slot: 45
	public virtual bool ShouldClearPreloadAssets(Type nextGameType) { }

	// RVA: 0x7140ACC Offset: 0x7140ACC VA: 0x7140ACC Slot: 46
	public virtual void PauseGame(bool v) { }

	// RVA: 0x7140AD0 Offset: 0x7140AD0 VA: 0x7140AD0 Slot: 47
	public virtual bool IsGamePaused() { }

	// RVA: 0x7140AD8 Offset: 0x7140AD8 VA: 0x7140AD8 Slot: 48
	public virtual bool NeedAimAssist() { }

	// RVA: 0x7140AE0 Offset: 0x7140AE0 VA: 0x7140AE0 Slot: 49
	public virtual void OnMatchStart() { }

	// RVA: 0x7140AE8 Offset: 0x7140AE8 VA: 0x7140AE8 Slot: 50
	public virtual void OnMatchEnd() { }

	// RVA: 0x7140AF4 Offset: 0x7140AF4 VA: 0x7140AF4 Slot: 51
	public virtual void LocalPlayerSelectEquipSet(uint index) { }

	// RVA: 0x7140AF8 Offset: 0x7140AF8 VA: 0x7140AF8 Slot: 52
	public virtual void OnLoadingMaskClosed() { }

	// RVA: 0x7140AFC Offset: 0x7140AFC VA: 0x7140AFC Slot: 53
	public virtual bool CanShowGodEffect() { }

	// RVA: 0x7140B04 Offset: 0x7140B04 VA: 0x7140B04 Slot: 54
	public virtual bool EnableGlassBG() { }

	// RVA: 0x7140B0C Offset: 0x7140B0C VA: 0x7140B0C Slot: 55
	public virtual bool IsGameNeedCheckObserverMatchEnd() { }

	// RVA: 0x7140B14 Offset: 0x7140B14 VA: 0x7140B14 Slot: 56
	public virtual bool EnableAvatarManager() { }

	// RVA: 0x7140B1C Offset: 0x7140B1C VA: 0x7140B1C Slot: 57
	public virtual bool EnableSpecialTick() { }

	// RVA: 0x7140B24 Offset: 0x7140B24 VA: 0x7140B24 Slot: 58
	public virtual void SimulationSpecialTick(float gameTime, float deltaTime) { }

	// RVA: 0x7140B28 Offset: 0x7140B28 VA: 0x7140B28 Slot: 59
	public virtual bool IsMatchFighting() { }

	// RVA: 0x7140B30 Offset: 0x7140B30 VA: 0x7140B30 Slot: 60
	public virtual bool IsCabinWaitingGame() { }

	// RVA: 0x7140B38 Offset: 0x7140B38 VA: 0x7140B38 Slot: 61
	public virtual bool CheckLeaderBoardTitleCanAutoShow() { }

	// RVA: 0x7140B40 Offset: 0x7140B40 VA: 0x7140B40
	public uint AppendFullScreenVfx(GKKAMFHMPCH priority, ResourceID resId, ManagedVisualInstanceHolder.OnManagedInstanceAttached onCreated) { }

	// RVA: 0x7140B58 Offset: 0x7140B58 VA: 0x7140B58
	public uint AppendFullScreenVfx(GKKAMFHMPCH priority, Action<bool> customVisibilityChangeCallback) { }

	// RVA: 0x7140B6C Offset: 0x7140B6C VA: 0x7140B6C
	public void RemoveFullScreenVfx(ref uint uniqueId) { }

	// RVA: 0x7140B80 Offset: 0x7140B80 VA: 0x7140B80
	public void RemoveAllFullScreenVfx() { }

	// RVA: 0x7140B94 Offset: 0x7140B94 VA: 0x7140B94
	public bool IsFullScreenVfxExisted(uint uniqueId) { }

	// RVA: 0x7140BA8 Offset: 0x7140BA8 VA: 0x7140BA8
	public void RefreshFullScreenVfxByUIGroup(UInt128 uiGroup) { }

	// RVA: 0x7140BBC Offset: 0x7140BBC VA: 0x7140BBC Slot: 62
	public virtual byte GetIIVFloatingLandPlayerCount() { }

	// RVA: 0x7140BC4 Offset: 0x7140BC4 VA: 0x7140BC4 Slot: 63
	public virtual int GetIIVFloatingLandMaxPlayerCount() { }

	// RVA: 0x7140BCC Offset: 0x7140BCC VA: 0x7140BCC Slot: 64
	public virtual uint GetUniqueReplicationEntityID() { }

	// RVA: 0x7140BE0 Offset: 0x7140BE0 VA: 0x7140BE0 Slot: 65
	public virtual OCFCHPGPLOO GetUGCBridge() { }

	// RVA: 0x7140BE8 Offset: 0x7140BE8 VA: 0x7140BE8
	public bool get_IsDuringInGameReload() { }

	// RVA: 0x7140BF0 Offset: 0x7140BF0 VA: 0x7140BF0
	public void CheckLevelObjectTypePreRegistered(uint lvlobjType) { }

	[IteratorStateMachine]
	// RVA: 0x7140D6C Offset: 0x7140D6C VA: 0x7140D6C
	public IEnumerator StartInGameReloadCo() { }

	// RVA: 0x7140E10 Offset: 0x7140E10 VA: 0x7140E10
	private void InitWithInGameReload() { }

	// RVA: 0x7140E44 Offset: 0x7140E44 VA: 0x7140E44
	private void UnInitWithInGameReload() { }

	// RVA: 0x7140E78 Offset: 0x7140E78 VA: 0x7140E78 Slot: 66
	protected virtual void OnInitWithInGameReload() { }

	// RVA: 0x7141044 Offset: 0x7141044 VA: 0x7141044 Slot: 67
	protected virtual void OnUnInitWithInGameReload() { }

	// RVA: 0x7141204 Offset: 0x7141204 VA: 0x7141204
	protected void .ctor() { }

	// RVA: 0x714120C Offset: 0x714120C VA: 0x714120C
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x71413B0 Offset: 0x71413B0 VA: 0x71413B0
	private void <Init>b__49_0(bool result, int exceptionProcessIndex) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnPreprocessFinished>d__74 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 38754
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x7140904 Offset: 0x7140904 VA: 0x7140904
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x7141408 Offset: 0x7141408 VA: 0x7141408 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x714140C Offset: 0x714140C VA: 0x714140C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x7141468 Offset: 0x7141468 VA: 0x7141468 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x7141470 Offset: 0x7141470 VA: 0x7141470 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x71414B0 Offset: 0x71414B0 VA: 0x71414B0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartInGameReloadCo>d__143 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 38755
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public BaseGame <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x7140DE4 Offset: 0x7140DE4 VA: 0x7140DE4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x71414B8 Offset: 0x71414B8 VA: 0x71414B8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x71414BC Offset: 0x71414BC VA: 0x71414BC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x71417D0 Offset: 0x71417D0 VA: 0x71417D0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x71417D8 Offset: 0x71417D8 VA: 0x71417D8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x7141818 Offset: 0x7141818 VA: 0x7141818 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
