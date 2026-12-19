// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WL26SYSLobbyMono : MonoBehaviour // TypeDefIndex: 15589
{

	// Fields
	[SerializeField]
	private UIButton treeButton; // 0x20
	[SerializeField]
	private UIButton giftButton; // 0x28
	[SerializeField]
	private SkeletonAnimation treeSpine; // 0x30
	[SerializeField]
	private GameObject treeSnowEffect; // 0x38
	[SerializeField]
	private Animation treeFireworkAnimation; // 0x40
	[SerializeField]
	private Animation giftAnimation; // 0x48
	private const float TreeFireworkEndDelay = 1;
	private const string TreeIdleAnimationName = "WL26_Reskin_SYS_Tree_Idle";
	private const string TreeSpecialAnimationName = "WL26_Reskin_SYS_Tree_Special";
	private const string TreeFireworkAnimationName = "UIFX_WL26_Reskin_SYS_Lobby_Cuantianhou";
	private const string GiftIdleAnimationName = "UIFX_WL26_Reskin_SYS_Lobby_Loop_01";
	private const string GiftOpenAnimationName = "UIFX_WL26_Reskin_SYS_Lobby_Open";
	private const string GiftLoopAnimationName = "UIFX_WL26_Reskin_SYS_Lobby_IdIe";
	private const string GiftCloseAnimationName = "UIFX_WL26_Reskin_SYS_Lobby_Out";
	private Coroutine treeCoroutine; // 0x50
	private Coroutine giftCoroutine; // 0x58
	private bool treeReady; // 0x60
	private bool treeFireworkReady; // 0x61
	private bool giftReady; // 0x62

	// Methods

	// RVA: 0x1A10280 Offset: 0x1A10280 VA: 0x1A10280
	private void Awake() { }

	// RVA: 0x1A10808 Offset: 0x1A10808 VA: 0x1A10808
	private void OnEnable() { }

	// RVA: 0x1A108E8 Offset: 0x1A108E8 VA: 0x1A108E8
	private void OnDestroy() { }

	// RVA: 0x1A10AF4 Offset: 0x1A10AF4 VA: 0x1A10AF4
	private void OnTreeClick() { }

	[IteratorStateMachine]
	// RVA: 0x1A10B9C Offset: 0x1A10B9C VA: 0x1A10B9C
	private IEnumerator PlayTreeInteraction() { }

	// RVA: 0x1A10C70 Offset: 0x1A10C70 VA: 0x1A10C70
	private void OnGiftClick() { }

	[IteratorStateMachine]
	// RVA: 0x1A10D0C Offset: 0x1A10D0C VA: 0x1A10D0C
	private IEnumerator PlayGiftInteraction() { }

	// RVA: 0x1A10DE0 Offset: 0x1A10DE0 VA: 0x1A10DE0
	private TrackEntry PlayTreeAnimation(string animationName, bool loop) { }

	// RVA: 0x1A10E94 Offset: 0x1A10E94 VA: 0x1A10E94
	private static AnimationState PlayAnimation(Animation player, string animationName, bool loop) { }

	// RVA: 0x1A10888 Offset: 0x1A10888 VA: 0x1A10888
	private void ResetInteraction() { }

	// RVA: 0x1A10F68 Offset: 0x1A10F68 VA: 0x1A10F68
	private void ResetTreeInteraction() { }

	// RVA: 0x1A11278 Offset: 0x1A11278 VA: 0x1A11278
	private void RestoreTreeIdle() { }

	// RVA: 0x1A110FC Offset: 0x1A110FC VA: 0x1A110FC
	private void ResetGiftInteraction() { }

	// RVA: 0x1A113A4 Offset: 0x1A113A4 VA: 0x1A113A4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayGiftInteraction>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15587
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public WL26SYSLobbyMono <>4__this; // 0x20
	private AnimationState <state>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1A10DB4 Offset: 0x1A10DB4 VA: 0x1A10DB4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1A113AC Offset: 0x1A113AC VA: 0x1A113AC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1A113B0 Offset: 0x1A113B0 VA: 0x1A113B0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1A11630 Offset: 0x1A11630 VA: 0x1A11630 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1A11638 Offset: 0x1A11638 VA: 0x1A11638 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1A11678 Offset: 0x1A11678 VA: 0x1A11678 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayTreeInteraction>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15588
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public WL26SYSLobbyMono <>4__this; // 0x20
	private TrackEntry <entry>5__2; // 0x28
	private AnimationState <state>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1A10C44 Offset: 0x1A10C44 VA: 0x1A10C44
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1A11680 Offset: 0x1A11680 VA: 0x1A11680 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1A11684 Offset: 0x1A11684 VA: 0x1A11684 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1A11944 Offset: 0x1A11944 VA: 0x1A11944 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1A1194C Offset: 0x1A1194C VA: 0x1A1194C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1A1198C Offset: 0x1A1198C VA: 0x1A1198C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
