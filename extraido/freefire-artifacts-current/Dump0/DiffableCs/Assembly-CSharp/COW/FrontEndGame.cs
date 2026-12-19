// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class FrontEndGame : COWGameBase // TypeDefIndex: 24100
{

	// Fields
	private static ResourceID[] SCENE_RESOURCE_LIST; // 0x0
	public PostEffectManager postEffect; // 0x90
	private bool m_SceneLoaded; // 0x98
	private ShadowResolution originalShadowResolution; // 0x9C
	private uint mStartFailedDrawPopupDelayCall; // 0xA0
	private static List<Type> CacheTypesNeedsUnload; // 0x8

	// Properties
	public bool SceneLoaded { get; }

	// Methods

	// RVA: 0x4278208 Offset: 0x4278208 VA: 0x4278208 Slot: 21
	public override ResourceID[] GetResourceID() { }

	// RVA: 0x42783BC Offset: 0x42783BC VA: 0x42783BC
	public bool get_SceneLoaded() { }

	// RVA: 0x4278414 Offset: 0x4278414 VA: 0x4278414 Slot: 22
	public override Type GetUISceneType() { }

	// RVA: 0x42784DC Offset: 0x42784DC VA: 0x42784DC Slot: 10
	protected override void OnSceneLoaded() { }

	// RVA: 0x42795CC Offset: 0x42795CC VA: 0x42795CC Slot: 7
	public override bool NeedPreloadBeforeLoadScene() { }

	// RVA: 0x4279094 Offset: 0x4279094 VA: 0x4279094
	private void OnReturnToLobbyFromInGame() { }

	// RVA: 0x4279628 Offset: 0x4279628 VA: 0x4279628
	private void DelayShowStartFailedDrawPopup(string contentKey, string titleKey) { }

	// RVA: 0x4279780 Offset: 0x4279780 VA: 0x4279780
	public void CheckReconnectIfReachMaxResendCount() { }

	// RVA: 0x4279E4C Offset: 0x4279E4C VA: 0x4279E4C
	private void OnLastGameNeedReconnectConfirm() { }

	// RVA: 0x427A41C Offset: 0x427A41C VA: 0x427A41C
	private void OnLastGameNeedReconnectCancel() { }

	// RVA: 0x427A630 Offset: 0x427A630 VA: 0x427A630 Slot: 25
	public override ResourceID[] GetPreloadResourceIDSeq() { }

	// RVA: 0x427A6A4 Offset: 0x427A6A4 VA: 0x427A6A4 Slot: 26
	public override ResourceID[] GetPreloadResourceID() { }

	// RVA: 0x427A7DC Offset: 0x427A7DC VA: 0x427A7DC Slot: 34
	public override int GetGameType() { }

	[IteratorStateMachine]
	// RVA: 0x427A838 Offset: 0x427A838 VA: 0x427A838 Slot: 8
	public override IEnumerator OnPreprocessFinished() { }

	// RVA: 0x427A904 Offset: 0x427A904 VA: 0x427A904 Slot: 15
	protected override void OnUpdate() { }

	// RVA: 0x427B0CC Offset: 0x427B0CC VA: 0x427B0CC
	private void OnCloseCallback(EAccount.Proto reason) { }

	// RVA: 0x427B2D8 Offset: 0x427B2D8 VA: 0x427B2D8 Slot: 6
	public override void OnStartLoadScene() { }

	// RVA: 0x427B748 Offset: 0x427B748 VA: 0x427B748
	public void SetPostEffectProfile(bool isHD) { }

	// RVA: 0x427B9B0 Offset: 0x427B9B0 VA: 0x427B9B0 Slot: 14
	protected override void OnDestroy() { }

	// RVA: 0x427BFF4 Offset: 0x427BFF4 VA: 0x427BFF4
	private void ClearUIEvent() { }

	// RVA: 0x427B450 Offset: 0x427B450 VA: 0x427B450
	private bool NeedUnloadCSVFromMemory() { }

	// RVA: 0x427BD78 Offset: 0x427BD78 VA: 0x427BD78
	private void UnloadCSVDataFromMemory() { }

	// RVA: 0x427C0B0 Offset: 0x427C0B0 VA: 0x427C0B0
	private void ReloadCSVData() { }

	// RVA: 0x427B590 Offset: 0x427B590 VA: 0x427B590
	private void ReloadCSVDataFromMemory() { }

	[IteratorStateMachine]
	// RVA: 0x427B698 Offset: 0x427B698 VA: 0x427B698
	private IEnumerator ReloadCSVDataFromMemoryWithGC() { }

	// RVA: 0x427C370 Offset: 0x427C370 VA: 0x427C370
	public void ReloadTranslation(bool needOverride = false) { }

	// RVA: 0x427CA04 Offset: 0x427CA04 VA: 0x427CA04
	private int GetResourcePoolInitCount(ResourceID resID) { }

	// RVA: 0x427CBE0 Offset: 0x427CBE0 VA: 0x427CBE0
	private void PrePoolInstantRes() { }

	// RVA: 0x427CDB4 Offset: 0x427CDB4 VA: 0x427CDB4 Slot: 11
	protected override void OnPreloadLoaded() { }

	// RVA: 0x427CED0 Offset: 0x427CED0 VA: 0x427CED0
	public void .ctor() { }

	// RVA: 0x427CEE0 Offset: 0x427CEE0 VA: 0x427CEE0
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x427D310 Offset: 0x427D310 VA: 0x427D310
	private void <OnLastGameNeedReconnectConfirm>b__14_0() { }

	// RVA: 0x427D4A8 Offset: 0x427D4A8 VA: 0x427D4A8
	public void <>iFixBaseProxy_OnSceneLoaded() { }

	// RVA: 0x427D4B0 Offset: 0x427D4B0 VA: 0x427D4B0
	public bool <>iFixBaseProxy_NeedPreloadBeforeLoadScene() { }

	// RVA: 0x427D4B8 Offset: 0x427D4B8 VA: 0x427D4B8
	public ResourceID[] <>iFixBaseProxy_GetPreloadResourceIDSeq() { }

	// RVA: 0x427D4C0 Offset: 0x427D4C0 VA: 0x427D4C0
	public ResourceID[] <>iFixBaseProxy_GetPreloadResourceID() { }

	// RVA: 0x427D4C8 Offset: 0x427D4C8 VA: 0x427D4C8
	public int <>iFixBaseProxy_GetGameType() { }

	// RVA: 0x427D4D0 Offset: 0x427D4D0 VA: 0x427D4D0
	public IEnumerator <>iFixBaseProxy_OnPreprocessFinished() { }

	// RVA: 0x427D4D8 Offset: 0x427D4D8 VA: 0x427D4D8
	public void <>iFixBaseProxy_OnUpdate() { }

	// RVA: 0x427D4E0 Offset: 0x427D4E0 VA: 0x427D4E0
	public void <>iFixBaseProxy_OnStartLoadScene() { }

	// RVA: 0x427D4E8 Offset: 0x427D4E8 VA: 0x427D4E8
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x427D4F0 Offset: 0x427D4F0 VA: 0x427D4F0
	public void <>iFixBaseProxy_OnPreloadLoaded() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 24095
{

	// Fields
	public static readonly FrontEndGame.<>c <>9; // 0x0
	public static Action <>9__20_4; // 0x8
	public static Action <>9__20_1; // 0x10

	// Methods

	// RVA: 0x427D4F8 Offset: 0x427D4F8 VA: 0x427D4F8
	private static void .cctor() { }

	// RVA: 0x427D55C Offset: 0x427D55C VA: 0x427D55C
	public void .ctor() { }

	// RVA: 0x427D564 Offset: 0x427D564 VA: 0x427D564
	internal void <OnUpdate>b__20_1() { }

	// RVA: 0x427D814 Offset: 0x427D814 VA: 0x427D814
	internal void <OnUpdate>b__20_4() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 24096
{

	// Fields
	public FrontEndGame <>4__this; // 0x10
	public string titleKey; // 0x18
	public string contentKey; // 0x20

	// Methods

	// RVA: 0x4279E44 Offset: 0x4279E44 VA: 0x4279E44
	public void .ctor() { }

	// RVA: 0x427D938 Offset: 0x427D938 VA: 0x427D938
	internal void <DelayShowStartFailedDrawPopup>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass20_0 // TypeDefIndex: 24097
{

	// Fields
	public FrontEndGame <>4__this; // 0x10
	public UIPopupMessageBoxController messageBox; // 0x18
	public EAccount.Proto reason; // 0x20

	// Methods

	// RVA: 0x427B0C4 Offset: 0x427B0C4 VA: 0x427B0C4
	public void .ctor() { }

	// RVA: 0x427DB54 Offset: 0x427DB54 VA: 0x427DB54
	internal void <OnUpdate>b__0() { }

	// RVA: 0x427DC1C Offset: 0x427DC1C VA: 0x427DC1C
	internal void <OnUpdate>b__2() { }

	// RVA: 0x427DCD4 Offset: 0x427DCD4 VA: 0x427DCD4
	internal void <OnUpdate>b__3() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <OnPreprocessFinished>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24098
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x427A8D8 Offset: 0x427A8D8 VA: 0x427A8D8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x427DCF4 Offset: 0x427DCF4 VA: 0x427DCF4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x427DCF8 Offset: 0x427DCF8 VA: 0x427DCF8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x427DD54 Offset: 0x427DD54 VA: 0x427DD54 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x427DD5C Offset: 0x427DD5C VA: 0x427DD5C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x427DD9C Offset: 0x427DD9C VA: 0x427DD9C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ReloadCSVDataFromMemoryWithGC>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24099
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public FrontEndGame <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x427C344 Offset: 0x427C344 VA: 0x427C344
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x427DDA4 Offset: 0x427DDA4 VA: 0x427DDA4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x427DDA8 Offset: 0x427DDA8 VA: 0x427DDA8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x427DEEC Offset: 0x427DEEC VA: 0x427DEEC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x427DEF4 Offset: 0x427DEF4 VA: 0x427DEF4 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x427DF34 Offset: 0x427DF34 VA: 0x427DF34 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
