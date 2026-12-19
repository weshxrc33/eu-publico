// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudCSCoinController : UIBaseController // TypeDefIndex: 16250
{

	// Fields
	private UIHudCSCoinView m_View; // 0xB0
	private int m_CurrentCoinValue; // 0xB8
	private int m_CachedCoinTargetValue; // 0xBC
	private float m_CoinRollDuration; // 0xC0
	private Vector3 OriginalPosition; // 0xC4
	private Coroutine m_CoinRollCoroutine; // 0xD0
	private UIHudCSReinforceTokenTipController m_ReinforceTokenTipController; // 0xD8
	private uint m_StopReinforceTokenVFXDelayCallID; // 0xE0
	private bool m_CanSendCoinMsg; // 0xE4

	// Methods

	// RVA: 0x1C9FE44 Offset: 0x1C9FE44 VA: 0x1C9FE44
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C9FEE8 Offset: 0x1C9FEE8 VA: 0x1C9FEE8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1CA051C Offset: 0x1CA051C VA: 0x1CA051C
	private void RefreshReinforceTokenNode() { }

	// RVA: 0x1CA08EC Offset: 0x1CA08EC VA: 0x1CA08EC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1CA0C14 Offset: 0x1CA0C14 VA: 0x1CA0C14
	private void OnEnable() { }

	// RVA: 0x1CA0708 Offset: 0x1CA0708 VA: 0x1CA0708
	private void OnHudSettingChanged() { }

	// RVA: 0x1CA0DA8 Offset: 0x1CA0DA8 VA: 0x1CA0DA8
	private void OnCurCoinChanged(int data) { }

	// RVA: 0x1CA1008 Offset: 0x1CA1008 VA: 0x1CA1008
	private void OnReinforceTokenChanged(int newTokenCount, int oldTokenCount) { }

	// RVA: 0x1CA0AB0 Offset: 0x1CA0AB0 VA: 0x1CA0AB0
	private void StopReinforceTokenVFX() { }

	// RVA: 0x1CA1278 Offset: 0x1CA1278 VA: 0x1CA1278
	private void OnReinforceTokenBtnClick() { }

	// RVA: 0x1CA1520 Offset: 0x1CA1520 VA: 0x1CA1520
	private void OnSpectatorTargetChanged(ObserverSwitchContext ctx) { }

	// RVA: 0x1CA183C Offset: 0x1CA183C VA: 0x1CA183C
	private void OnPinMark() { }

	// RVA: 0x1CA1CDC Offset: 0x1CA1CDC VA: 0x1CA1CDC
	private void OnCommonCoinsGot(int cnt, int reason) { }

	// RVA: 0x1CA1FB4 Offset: 0x1CA1FB4 VA: 0x1CA1FB4
	public void StartCoroutineUpdateCoinValue(int targetValue, float duration) { }

	// RVA: 0x1CA0C80 Offset: 0x1CA0C80 VA: 0x1CA0C80
	public void StopCoroutineUpdateCoinValue() { }

	[IteratorStateMachine]
	// RVA: 0x1CA20E0 Offset: 0x1CA20E0 VA: 0x1CA20E0
	private IEnumerator RollCoinValue(int targetValue, float duration) { }

	// RVA: 0x1CA0F98 Offset: 0x1CA0F98 VA: 0x1CA0F98
	private void ONShowRoundSettleCoinChange() { }

	// RVA: 0x1CA21E4 Offset: 0x1CA21E4 VA: 0x1CA21E4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1CA22C8 Offset: 0x1CA22C8 VA: 0x1CA22C8
	private void <OnPinMark>b__20_0() { }

	[CompilerGenerated]
	// RVA: 0x1CA22D4 Offset: 0x1CA22D4 VA: 0x1CA22D4
	private void <OnCommonCoinsGot>b__21_0() { }

	// RVA: 0x1CA235C Offset: 0x1CA235C VA: 0x1CA235C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1CA2364 Offset: 0x1CA2364 VA: 0x1CA2364
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RollCoinValue>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16249
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudCSCoinController <>4__this; // 0x20
	public int targetValue; // 0x28
	public float duration; // 0x2C
	private int <startValue>5__2; // 0x30
	private float <elapsedTime>5__3; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1CA21B8 Offset: 0x1CA21B8 VA: 0x1CA21B8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1CA236C Offset: 0x1CA236C VA: 0x1CA236C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1CA2370 Offset: 0x1CA2370 VA: 0x1CA2370 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1CA2534 Offset: 0x1CA2534 VA: 0x1CA2534 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1CA253C Offset: 0x1CA253C VA: 0x1CA253C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1CA257C Offset: 0x1CA257C VA: 0x1CA257C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
