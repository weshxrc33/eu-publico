// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudUpgradeGemGetController : UIBaseController // TypeDefIndex: 17411
{

	// Fields
	private static UIHudUpgradeGemGetController.GEventUpgradeGemGet m_GEventUpgradeGemGet; // 0x0
	private UIHudUpgradeGemGetView m_View; // 0xB0
	private Queue<UIHudUpgradeGemGetController.GemGetPlayData> m_GemGetPlayDataQueue; // 0xB8
	private Queue<UIHudUpgradeGemGetController.GemGetPlayData> m_GemGetPlayDataPool; // 0xC0
	private uint m_LoadoutID; // 0xC8
	private UIHudUpgradeGemGetController.EGemGetPlayType m_CurrentPlayType; // 0xCC
	private float m_AbilityAimInTime; // 0xD0
	private float m_AbilityAimOutTime; // 0xD4

	// Methods

	// RVA: 0x2240C38 Offset: 0x2240C38 VA: 0x2240C38
	public static UIHudUpgradeGemGetController.GEventUpgradeGemGet GetGEvent() { }

	// RVA: 0x2240D18 Offset: 0x2240D18 VA: 0x2240D18
	private UIHudUpgradeGemGetController.GemGetPlayData GetGemGetPlayData() { }

	// RVA: 0x2240E00 Offset: 0x2240E00 VA: 0x2240E00
	private void ReturnGemGetPlayData(UIHudUpgradeGemGetController.GemGetPlayData data) { }

	// RVA: 0x2240EBC Offset: 0x2240EBC VA: 0x2240EBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2240F70 Offset: 0x2240F70 VA: 0x2240F70 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2241498 Offset: 0x2241498 VA: 0x2241498
	private void OnObserverSwitch(ObserverSwitchContext ctx) { }

	// RVA: 0x224164C Offset: 0x224164C VA: 0x224164C
	private void OnUpgradeGemGet(GEvent evt) { }

	// RVA: 0x2241570 Offset: 0x2241570 VA: 0x2241570
	public void CheckAndPlay() { }

	// RVA: 0x2241B00 Offset: 0x2241B00 VA: 0x2241B00
	private void PlayGemGet(UIHudUpgradeGemGetController.GemGetPlayData data) { }

	// RVA: 0x2241CB0 Offset: 0x2241CB0 VA: 0x2241CB0
	private void PlayFragmentGet(UIHudUpgradeGemGetController.GemGetPlayData data) { }

	[IteratorStateMachine]
	// RVA: 0x2242338 Offset: 0x2242338 VA: 0x2242338
	private IEnumerator PlayFragmentGetCoroutine(UIHudUpgradeGemGetController.GemGetPlayData data) { }

	// RVA: 0x2241FB0 Offset: 0x2241FB0 VA: 0x2241FB0
	private void PlayCompleteGet(UIHudUpgradeGemGetController.GemGetPlayData data) { }

	[IteratorStateMachine]
	// RVA: 0x22425EC Offset: 0x22425EC VA: 0x22425EC
	private IEnumerator PlayCompleteGetCoroutine(UIHudUpgradeGemGetController.GemGetPlayData data) { }

	// RVA: 0x22420F8 Offset: 0x22420F8 VA: 0x22420F8
	private void PlayLevelUp(UIHudUpgradeGemGetController.GemGetPlayData data) { }

	[IteratorStateMachine]
	// RVA: 0x2242834 Offset: 0x2242834 VA: 0x2242834
	private IEnumerator PlayAbilityGetCoroutine(UIHudUpgradeGemGetController.GemGetPlayData data) { }

	// RVA: 0x2242934 Offset: 0x2242934 VA: 0x2242934 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x22429D4 Offset: 0x22429D4 VA: 0x22429D4
	public void .ctor() { }

	// RVA: 0x2242ABC Offset: 0x2242ABC VA: 0x2242ABC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2242AC4 Offset: 0x2242AC4 VA: 0x2242AC4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class GEventUpgradeGemGet : GEvent // TypeDefIndex: 17405
{

	// Fields
	public DAGDMKKHHFC GemType; // 0x10
	public uint GemCnt; // 0x14
	public bool FragmentToOne; // 0x18
	public bool LevelUp; // 0x19
	public bool ReachMax; // 0x1A

	// Methods

	// RVA: 0x2242ACC Offset: 0x2242ACC VA: 0x2242ACC
	public void Reset(DAGDMKKHHFC gemType, uint gemCnt, bool fragmentToOne, bool levelUp, bool reachMax) { }

	// RVA: 0x2240D10 Offset: 0x2240D10 VA: 0x2240D10
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum EGemGetPlayType // TypeDefIndex: 17406
{

	// Fields
	public int value__; // 0x0
	public const UIHudUpgradeGemGetController.EGemGetPlayType PlayNone = 0;
	public const UIHudUpgradeGemGetController.EGemGetPlayType Fragment = 1;
	public const UIHudUpgradeGemGetController.EGemGetPlayType Complete = 2;
	public const UIHudUpgradeGemGetController.EGemGetPlayType LevelUp = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class GemGetPlayData // TypeDefIndex: 17407
{

	// Fields
	public UIHudUpgradeGemGetController.EGemGetPlayType PlayType; // 0x10
	public byte PrevFragCnt; // 0x14
	public byte CurFragCnt; // 0x15
	public byte PrevCompleteCnt; // 0x16
	public byte CurCompleteCnt; // 0x17
	public byte Level; // 0x18
	public byte CurLevelNeedGem; // 0x19

	// Methods

	// RVA: 0x2242B70 Offset: 0x2242B70 VA: 0x2242B70 Slot: 3
	public override string ToString() { }

	// RVA: 0x2240DF8 Offset: 0x2240DF8 VA: 0x2240DF8
	public void .ctor() { }

	// RVA: 0x2242E8C Offset: 0x2242E8C VA: 0x2242E8C
	public string <>iFixBaseProxy_ToString() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAbilityGetCoroutine>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17408
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudUpgradeGemGetController <>4__this; // 0x20
	public UIHudUpgradeGemGetController.GemGetPlayData data; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2242908 Offset: 0x2242908 VA: 0x2242908
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2242E94 Offset: 0x2242E94 VA: 0x2242E94 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2242E98 Offset: 0x2242E98 VA: 0x2242E98 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2243134 Offset: 0x2243134 VA: 0x2243134 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x224313C Offset: 0x224313C VA: 0x224313C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x224317C Offset: 0x224317C VA: 0x224317C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayCompleteGetCoroutine>d__23 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17409
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudUpgradeGemGetController <>4__this; // 0x20
	public UIHudUpgradeGemGetController.GemGetPlayData data; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x22426C0 Offset: 0x22426C0 VA: 0x22426C0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2243184 Offset: 0x2243184 VA: 0x2243184 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2243188 Offset: 0x2243188 VA: 0x2243188 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2243404 Offset: 0x2243404 VA: 0x2243404 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x224340C Offset: 0x224340C VA: 0x224340C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x224344C Offset: 0x224344C VA: 0x224344C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayFragmentGetCoroutine>d__21 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17410
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudUpgradeGemGetController <>4__this; // 0x20
	public UIHudUpgradeGemGetController.GemGetPlayData data; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x224240C Offset: 0x224240C VA: 0x224240C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2243454 Offset: 0x2243454 VA: 0x2243454 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2243458 Offset: 0x2243458 VA: 0x2243458 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x224373C Offset: 0x224373C VA: 0x224373C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2243744 Offset: 0x2243744 VA: 0x2243744 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2243784 Offset: 0x2243784 VA: 0x2243784 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
