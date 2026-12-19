// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDRushingPetsLevelEndShowController : UIBaseController, IEasyList // TypeDefIndex: 18492
{

	// Fields
	private UIHUDRushingPetsLevelEndShowView m_View; // 0xB0
	private const float WinShowTimeSec = 2.5;
	private const float RoundEndTipShowTimeSec = 3;
	private bool m_IsShowWin; // 0xB8
	private bool m_IsLevelEnd; // 0xB9
	private bool m_IsLastRound; // 0xBA
	protected UIModelMatch m_ModelMatch; // 0xC0
	private float m_EndTime; // 0xC8
	private List<int> m_PlayerInfoType; // 0xD0
	private UIHUDRushingPetsPlayerInfoItemController m_SelfUIItem; // 0xD8
	private int m_LocalPlayerItemIndex; // 0xE0
	private const int ShowSelfItemRank = 4;
	private int m_LastLeftTimeCeil; // 0xE4

	// Methods

	// RVA: 0x27B6F70 Offset: 0x27B6F70 VA: 0x27B6F70
	public static ResourceID GetResourceID() { }

	// RVA: 0x27B701C Offset: 0x27B701C VA: 0x27B701C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x27B73C4 Offset: 0x27B73C4 VA: 0x27B73C4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x27B74E4 Offset: 0x27B74E4 VA: 0x27B74E4
	public void InitData(JEIINENILOF msg) { }

	[IteratorStateMachine]
	// RVA: 0x27B7E80 Offset: 0x27B7E80 VA: 0x27B7E80
	private IEnumerator DelayShowCoroutine() { }

	// RVA: 0x27B7F54 Offset: 0x27B7F54 VA: 0x27B7F54 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x27B83C8 Offset: 0x27B83C8 VA: 0x27B83C8 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x27B765C Offset: 0x27B765C VA: 0x27B765C
	public void InitLeaderBoardInfo(List<ADOGAIPNMDE> playerList) { }

	// RVA: 0x27B8478 Offset: 0x27B8478 VA: 0x27B8478
	private void OnPhaseEndTimeCome(float value) { }

	// RVA: 0x27B84EC Offset: 0x27B84EC VA: 0x27B84EC
	protected void UpdateCheckLocalPlayerInfo() { }

	// RVA: 0x27B86EC Offset: 0x27B86EC VA: 0x27B86EC
	private void Update() { }

	// RVA: 0x27B8754 Offset: 0x27B8754 VA: 0x27B8754
	private void UpdateLeftTime() { }

	// RVA: 0x27B89FC Offset: 0x27B89FC VA: 0x27B89FC
	public void .ctor() { }

	// RVA: 0x27B8AC0 Offset: 0x27B8AC0 VA: 0x27B8AC0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x27B8AC8 Offset: 0x27B8AC8 VA: 0x27B8AC8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 18490
{

	// Fields
	public static readonly UIHUDRushingPetsLevelEndShowController.<>c <>9; // 0x0
	public static Comparison<TeammateStats> <>9__19_0; // 0x8

	// Methods

	// RVA: 0x27B8AD0 Offset: 0x27B8AD0 VA: 0x27B8AD0
	private static void .cctor() { }

	// RVA: 0x27B8B34 Offset: 0x27B8B34 VA: 0x27B8B34
	public void .ctor() { }

	// RVA: 0x27B8B3C Offset: 0x27B8B3C VA: 0x27B8B3C
	internal int <InitLeaderBoardInfo>b__19_0(TeammateStats x, TeammateStats y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DelayShowCoroutine>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 18491
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHUDRushingPetsLevelEndShowController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x27B7F28 Offset: 0x27B7F28 VA: 0x27B7F28
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x27B8B68 Offset: 0x27B8B68 VA: 0x27B8B68 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x27B8B6C Offset: 0x27B8B6C VA: 0x27B8B6C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x27B8E78 Offset: 0x27B8E78 VA: 0x27B8E78 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x27B8E80 Offset: 0x27B8E80 VA: 0x27B8E80 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x27B8EC0 Offset: 0x27B8EC0 VA: 0x27B8EC0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
