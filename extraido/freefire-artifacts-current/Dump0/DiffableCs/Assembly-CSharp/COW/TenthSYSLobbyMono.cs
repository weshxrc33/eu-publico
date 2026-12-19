// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TenthSYSLobbyMono : MonoBehaviour // TypeDefIndex: 15235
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
	private const string TreeIdleAnimationName = "10PRE_Reskin_SYS_Tree_Idle02";
	private const string TreeSpecialAnimationName = "10PRE_Reskin_SYS_Tree_Special02";
	private const string TreeFireworkAnimationName = "UIFX_10PRE_Reskin_SYS_Lobby_Cuantianhou";
	private const string GiftIdleAnimationName = "UIFX_10PRE_Reskin_SYS_Lobby_Loop_01";
	private const string GiftOpenAnimationName = "UIFX_10PRE_Reskin_SYS_Lobby_Open";
	private const string GiftLoopAnimationName = "UIFX_10PRE_Reskin_SYS_Lobby_IdIe";
	private const string GiftCloseAnimationName = "UIFX_10PRE_Reskin_SYS_Lobby_Out";
	private Coroutine treeCoroutine; // 0x50
	private Coroutine giftCoroutine; // 0x58
	private bool treeReady; // 0x60
	private bool treeFireworkReady; // 0x61
	private bool giftReady; // 0x62

	// Methods

	// RVA: 0x18E9C4C Offset: 0x18E9C4C VA: 0x18E9C4C
	private void Awake() { }

	// RVA: 0x18EA1D4 Offset: 0x18EA1D4 VA: 0x18EA1D4
	private void OnEnable() { }

	// RVA: 0x18EA2B4 Offset: 0x18EA2B4 VA: 0x18EA2B4
	private void OnDestroy() { }

	// RVA: 0x18EA4C0 Offset: 0x18EA4C0 VA: 0x18EA4C0
	private void OnTreeClick() { }

	[IteratorStateMachine]
	// RVA: 0x18EA568 Offset: 0x18EA568 VA: 0x18EA568
	private IEnumerator PlayTreeInteraction() { }

	// RVA: 0x18EA63C Offset: 0x18EA63C VA: 0x18EA63C
	private void OnGiftClick() { }

	[IteratorStateMachine]
	// RVA: 0x18EA6D8 Offset: 0x18EA6D8 VA: 0x18EA6D8
	private IEnumerator PlayGiftInteraction() { }

	// RVA: 0x18EA7AC Offset: 0x18EA7AC VA: 0x18EA7AC
	private TrackEntry PlayTreeAnimation(string animationName, bool loop) { }

	// RVA: 0x18EA860 Offset: 0x18EA860 VA: 0x18EA860
	private static AnimationState PlayAnimation(Animation player, string animationName, bool loop) { }

	// RVA: 0x18EA254 Offset: 0x18EA254 VA: 0x18EA254
	private void ResetInteraction() { }

	// RVA: 0x18EA934 Offset: 0x18EA934 VA: 0x18EA934
	private void ResetTreeInteraction() { }

	// RVA: 0x18EAC44 Offset: 0x18EAC44 VA: 0x18EAC44
	private void RestoreTreeIdle() { }

	// RVA: 0x18EAAC8 Offset: 0x18EAAC8 VA: 0x18EAAC8
	private void ResetGiftInteraction() { }

	// RVA: 0x18EAD70 Offset: 0x18EAD70 VA: 0x18EAD70
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayGiftInteraction>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15233
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public TenthSYSLobbyMono <>4__this; // 0x20
	private AnimationState <state>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x18EA780 Offset: 0x18EA780 VA: 0x18EA780
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x18EAD78 Offset: 0x18EAD78 VA: 0x18EAD78 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x18EAD7C Offset: 0x18EAD7C VA: 0x18EAD7C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x18EAFFC Offset: 0x18EAFFC VA: 0x18EAFFC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x18EB004 Offset: 0x18EB004 VA: 0x18EB004 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x18EB044 Offset: 0x18EB044 VA: 0x18EB044 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayTreeInteraction>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15234
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public TenthSYSLobbyMono <>4__this; // 0x20
	private TrackEntry <entry>5__2; // 0x28
	private AnimationState <state>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x18EA610 Offset: 0x18EA610 VA: 0x18EA610
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x18EB04C Offset: 0x18EB04C VA: 0x18EB04C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x18EB050 Offset: 0x18EB050 VA: 0x18EB050 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x18EB310 Offset: 0x18EB310 VA: 0x18EB310 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x18EB318 Offset: 0x18EB318 VA: 0x18EB318 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x18EB358 Offset: 0x18EB358 VA: 0x18EB358 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
