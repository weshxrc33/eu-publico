// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHUDUGCLevelEndShowController : UIHUDUGC_InternalHudController // TypeDefIndex: 19542
{

	// Fields
	private UIHUDRushingPetsLevelEndShowView _view; // 0xC8
	private UIHUDUGCLevelEndShowController.UGCLevelEndShowData _viewData; // 0xD0
	private Coroutine _delayCorHandler; // 0xD8

	// Methods

	// RVA: 0x2C22FB4 Offset: 0x2C22FB4 VA: 0x2C22FB4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C23060 Offset: 0x2C23060 VA: 0x2C23060 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C23458 Offset: 0x2C23458 VA: 0x2C23458 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2C23250 Offset: 0x2C23250 VA: 0x2C23250
	private void _ApplyViewData() { }

	[IteratorStateMachine]
	// RVA: 0x2C234BC Offset: 0x2C234BC VA: 0x2C234BC
	private IEnumerator DelayShowCoroutine() { }

	// RVA: 0x2C23598 Offset: 0x2C23598 VA: 0x2C23598 Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2C23634 Offset: 0x2C23634 VA: 0x2C23634 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2C236C4 Offset: 0x2C236C4 VA: 0x2C236C4
	public void .ctor() { }

	// RVA: 0x2C236CC Offset: 0x2C236CC VA: 0x2C236CC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C236D4 Offset: 0x2C236D4 VA: 0x2C236D4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2C236DC Offset: 0x2C236DC VA: 0x2C236DC
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2C236E4 Offset: 0x2C236E4 VA: 0x2C236E4
	public void <>iFixBaseProxy_DestroyEntity() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class UGCLevelEndShowData // TypeDefIndex: 19540
{

	// Fields
	public float WinShowTime; // 0x10
	public float RoundEndShowTime; // 0x14
	public bool IsShowWin; // 0x18
	public bool IsShowLevelEnd; // 0x19
	public int Rank; // 0x1C
	public int RankMax; // 0x20
	public int Score; // 0x24

	// Methods

	// RVA: 0x2C23248 Offset: 0x2C23248 VA: 0x2C23248
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayShowCoroutine>d__8 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19541
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHUDUGCLevelEndShowController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2C2356C Offset: 0x2C2356C VA: 0x2C2356C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2C236EC Offset: 0x2C236EC VA: 0x2C236EC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2C236F0 Offset: 0x2C236F0 VA: 0x2C236F0 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2C239D0 Offset: 0x2C239D0 VA: 0x2C239D0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2C239D8 Offset: 0x2C239D8 VA: 0x2C239D8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2C23A18 Offset: 0x2C23A18 VA: 0x2C23A18 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
