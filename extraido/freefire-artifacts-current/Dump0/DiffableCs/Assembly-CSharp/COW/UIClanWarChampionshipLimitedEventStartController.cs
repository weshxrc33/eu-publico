// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIClanWarChampionshipLimitedEventStartController : UIPopupWindowController // TypeDefIndex: 20111
{

	// Fields
	private UIClanWarChampionshipLimitedEventStartView m_View; // 0xF0
	private UIModelGroup m_ModelGroup; // 0xF8
	private UIModelClanWarChampionship m_ModelClanWarChampionship; // 0x100
	private UIModelCDNAd m_ModelCdn; // 0x108
	private ulong m_CurrentTimeStamp; // 0x110
	private ulong m_EndTimeStamp; // 0x118
	private uint m_DelayCall; // 0x120
	private Coroutine m_Cor; // 0x128
	private const string GO_TO_TOURNAMENT_MODE_PARAMS = "V2_Team_4_Match_15_Map_99_Game_1";
	private bool m_IsReady; // 0x130

	// Methods

	// RVA: 0x2F40BA4 Offset: 0x2F40BA4 VA: 0x2F40BA4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F40C58 Offset: 0x2F40C58 VA: 0x2F40C58 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F41004 Offset: 0x2F41004 VA: 0x2F41004
	public void SetViewData(int roundId) { }

	[IteratorStateMachine]
	// RVA: 0x2F41910 Offset: 0x2F41910 VA: 0x2F41910
	private IEnumerator CreateBgVFX() { }

	// RVA: 0x2F41B18 Offset: 0x2F41B18 VA: 0x2F41B18
	private void OnJumpBtnClick() { }

	// RVA: 0x2F41D30 Offset: 0x2F41D30 VA: 0x2F41D30
	private void OnFunctionalBtnClick() { }

	// RVA: 0x2F41F90 Offset: 0x2F41F90 VA: 0x2F41F90
	private void OnCloseBtnClick() { }

	// RVA: 0x2F419B8 Offset: 0x2F419B8 VA: 0x2F419B8
	private void CountDown() { }

	// RVA: 0x2F42100 Offset: 0x2F42100 VA: 0x2F42100 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2F421E4 Offset: 0x2F421E4 VA: 0x2F421E4
	public void .ctor() { }

	// RVA: 0x2F421EC Offset: 0x2F421EC VA: 0x2F421EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F421F4 Offset: 0x2F421F4 VA: 0x2F421F4
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CreateBgVFX>d__13 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20110
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIClanWarChampionshipLimitedEventStartController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2F41AEC Offset: 0x2F41AEC VA: 0x2F41AEC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2F421FC Offset: 0x2F421FC VA: 0x2F421FC Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2F42200 Offset: 0x2F42200 VA: 0x2F42200 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2F42294 Offset: 0x2F42294 VA: 0x2F42294 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2F4229C Offset: 0x2F4229C VA: 0x2F4229C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2F422DC Offset: 0x2F422DC VA: 0x2F422DC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
