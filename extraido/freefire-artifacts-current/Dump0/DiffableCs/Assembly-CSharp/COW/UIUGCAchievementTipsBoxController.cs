// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIUGCAchievementTipsBoxController : UIBaseController // TypeDefIndex: 14741
{

	// Fields
	private const string AnimationName = "UIFX_UIAchievementTipsBox";
	private UIUGCAchievementTipsBoxView m_View; // 0xB0
	private UIAnchor m_BottomAnchor; // 0xB8
	private SceneEditSlotInfo m_SlotInfo; // 0xC0
	private WorkshopCompletedAchievementInfo m_CurrentAchievement; // 0xC8
	private UIHudUGCShareAchievementsController m_ShareController; // 0xD0
	private GameObject m_GlowEffect; // 0xD8
	private readonly Queue<WorkshopCompletedAchievementInfo> m_Achievements; // 0xE0
	private readonly HashSet<ulong> m_QueuedAchievementIDs; // 0xE8
	private float m_AnimationTime; // 0xF0
	private float m_RemainingTime; // 0xF4
	private bool m_IsShowing; // 0xF8
	private bool m_LoggedVisibilityBlock; // 0xF9

	// Methods

	// RVA: 0x1701EF0 Offset: 0x1701EF0 VA: 0x1701EF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1701F9C Offset: 0x1701F9C VA: 0x1701F9C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1702644 Offset: 0x1702644 VA: 0x1702644 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1702D3C Offset: 0x1702D3C VA: 0x1702D3C
	public void SetUIData(SceneEditSlotInfo slotInfo, IList<WorkshopCompletedAchievementInfo> achievements) { }

	// RVA: 0x1703530 Offset: 0x1703530 VA: 0x1703530
	private void Update() { }

	// RVA: 0x170507C Offset: 0x170507C VA: 0x170507C
	private void ShowAchievement(WorkshopCompletedAchievementInfo achievement) { }

	[IteratorStateMachine]
	// RVA: 0x1705974 Offset: 0x1705974 VA: 0x1705974
	private IEnumerator LogDisplayDiagnosticsAfterLayout(ulong achievementID) { }

	// RVA: 0x1703A60 Offset: 0x1703A60 VA: 0x1703A60
	private void LogDisplayDiagnostics(string stage) { }

	// RVA: 0x1705A60 Offset: 0x1705A60 VA: 0x1705A60
	private static void AppendWidgetDiagnostics(StringBuilder log, UIWidget widget, Camera camera) { }

	// RVA: 0x17063F0 Offset: 0x17063F0 VA: 0x17063F0
	private void OnIconLoaded() { }

	// RVA: 0x1705790 Offset: 0x1705790 VA: 0x1705790
	private void SetAchievementUIFX() { }

	// RVA: 0x1706464 Offset: 0x1706464 VA: 0x1706464
	private void OnGoPosArrowClick() { }

	// RVA: 0x170672C Offset: 0x170672C VA: 0x170672C
	private void OnShareButtonClick() { }

	// RVA: 0x1706B54 Offset: 0x1706B54 VA: 0x1706B54 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1706E14 Offset: 0x1706E14 VA: 0x1706E14 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1706F2C Offset: 0x1706F2C VA: 0x1706F2C
	public void .ctor() { }

	// RVA: 0x1707038 Offset: 0x1707038 VA: 0x1707038
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1707040 Offset: 0x1707040 VA: 0x1707040
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1707048 Offset: 0x1707048 VA: 0x1707048
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1707050 Offset: 0x1707050 VA: 0x1707050
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LogDisplayDiagnosticsAfterLayout>d__19 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14740
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIUGCAchievementTipsBoxController <>4__this; // 0x20
	public ulong achievementID; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1705A34 Offset: 0x1705A34 VA: 0x1705A34
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1707058 Offset: 0x1707058 VA: 0x1707058 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x170705C Offset: 0x170705C VA: 0x170705C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x17071F0 Offset: 0x17071F0 VA: 0x17071F0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x17071F8 Offset: 0x17071F8 VA: 0x17071F8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1707238 Offset: 0x1707238 VA: 0x1707238 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
