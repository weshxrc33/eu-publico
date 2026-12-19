// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudLWSOMatchInfoController : UIBaseController // TypeDefIndex: 17636
{

	// Fields
	private UIHudLWSOMatchInfoView m_View; // 0xB0
	private int mSeconds; // 0xB8
	private StringBuilder m_Timer; // 0xC0
	private uint min; // 0xC8
	private uint sec; // 0xCC
	private List<UIHudCSPlayerStateInfoView> m_MyTeamViews; // 0xD0
	private List<UIHudCSPlayerStateInfoView> m_OppoTeamViews; // 0xD8
	private List<UISprite> m_MyTeamHP; // 0xE0
	private List<UISprite> m_OppoTeamHP; // 0xE8
	private OOIAPDCANGF mGame; // 0xF0
	private UIModelMatch m_ModelMatch; // 0xF8
	private int m_TeamCount; // 0x100
	private bool InitedHP; // 0x104
	private List<int> m_states; // 0x108

	// Methods

	// RVA: 0x239AA44 Offset: 0x239AA44 VA: 0x239AA44
	public static ResourceID GetResourceID() { }

	// RVA: 0x239AAF0 Offset: 0x239AAF0 VA: 0x239AAF0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x239B40C Offset: 0x239B40C VA: 0x239B40C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x239B8B0 Offset: 0x239B8B0 VA: 0x239B8B0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x239B9F8 Offset: 0x239B9F8 VA: 0x239B9F8
	private void OnBtnLeaderboardClick() { }

	// RVA: 0x239B93C Offset: 0x239B93C VA: 0x239B93C
	private void SetUIData() { }

	// RVA: 0x239C458 Offset: 0x239C458 VA: 0x239C458
	private void RefreshTeamStatesUI(HMGPJFPFGNN pId) { }

	// RVA: 0x239BB0C Offset: 0x239BB0C VA: 0x239BB0C
	private void SetTeamStatesUI(List<HMGPJFPFGNN> pids, List<UIHudCSPlayerStateInfoView> views, bool ascending = true) { }

	// RVA: 0x239C1C4 Offset: 0x239C1C4 VA: 0x239C1C4
	private void SetHP() { }

	// RVA: 0x239C5A0 Offset: 0x239C5A0 VA: 0x239C5A0
	private void Update() { }

	// RVA: 0x239C8D4 Offset: 0x239C8D4 VA: 0x239C8D4
	private void OnPlayerHPChanged(GEvent data) { }

	// RVA: 0x239C9E4 Offset: 0x239C9E4 VA: 0x239C9E4
	private void OnPlayerStateChanged(uint playerID) { }

	// RVA: 0x239CAC4 Offset: 0x239CAC4 VA: 0x239CAC4
	private void OnPlayerQuit(uint playerID) { }

	// RVA: 0x239CBA4 Offset: 0x239CBA4 VA: 0x239CBA4
	private void OnNewPhaseEnter(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x239D498 Offset: 0x239D498 VA: 0x239D498
	private void OnNewMiniPhaseEnter(uint id) { }

	// RVA: 0x239D75C Offset: 0x239D75C VA: 0x239D75C
	private void OnStartMatchEndShow() { }

	// RVA: 0x239CF54 Offset: 0x239CF54 VA: 0x239CF54
	private void SetRoundInfoUI() { }

	// RVA: 0x239B35C Offset: 0x239B35C VA: 0x239B35C
	private int CalTeamCount() { }

	// RVA: 0x239D0E8 Offset: 0x239D0E8 VA: 0x239D0E8
	private void InstantiateHP(object[] param) { }

	[IteratorStateMachine]
	// RVA: 0x239D7C0 Offset: 0x239D7C0 VA: 0x239D7C0
	private IEnumerator RefreshTeamHPBGWidth() { }

	// RVA: 0x239D89C Offset: 0x239D89C VA: 0x239D89C
	public void .ctor() { }

	// RVA: 0x239DA50 Offset: 0x239DA50 VA: 0x239DA50
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x239DA58 Offset: 0x239DA58 VA: 0x239DA58
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x239DA60 Offset: 0x239DA60 VA: 0x239DA60
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshTeamHPBGWidth>d__33 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17635
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudLWSOMatchInfoController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x239D870 Offset: 0x239D870 VA: 0x239D870
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x239DA68 Offset: 0x239DA68 VA: 0x239DA68 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x239DA6C Offset: 0x239DA6C VA: 0x239DA6C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x239DD2C Offset: 0x239DD2C VA: 0x239DD2C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x239DD34 Offset: 0x239DD34 VA: 0x239DD34 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x239DD74 Offset: 0x239DD74 VA: 0x239DD74 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
