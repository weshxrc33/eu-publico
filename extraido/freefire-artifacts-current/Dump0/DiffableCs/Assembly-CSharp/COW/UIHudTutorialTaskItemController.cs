// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudTutorialTaskItemController : UIEasyListItemController // TypeDefIndex: 22182
{

	// Fields
	private const float GlowDuration = 0.9;
	private const float LineFxDelay = 1;
	private const float CompleteFxDuration = 0.85;
	private UIHudTutorialTaskItemView m_View; // 0xC8
	private HudTutorialTaskPayload m_Payload; // 0xD0
	private Coroutine m_CompleteRoutine; // 0xD8
	private UIWidget m_RootWidget; // 0xE0
	private GameObject m_LineFxNode; // 0xE8

	// Methods

	// RVA: 0x399C660 Offset: 0x399C660 VA: 0x399C660
	public static ResourceID GetResourceID() { }

	// RVA: 0x399C70C Offset: 0x399C70C VA: 0x399C70C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x399BCC0 Offset: 0x399BCC0 VA: 0x399BCC0
	public void BindScrollView(UIScrollView scrollView) { }

	// RVA: 0x399CD7C Offset: 0x399CD7C VA: 0x399CD7C
	private void OnClickTaskItem() { }

	// RVA: 0x399CFC0 Offset: 0x399CFC0 VA: 0x399CFC0
	private static void TryPlayBotAgent(UIModelBRTutorialTask model, uint taskId) { }

	// RVA: 0x399D2C4 Offset: 0x399D2C4 VA: 0x399D2C4
	private static bool TryResolveMarkObjectType(UIModelBRTutorialTask model, uint taskId, out DJPPHMNBDGN objectType) { }

	// RVA: 0x399D3B8 Offset: 0x399D3B8 VA: 0x399D3B8
	private void MarkNearestLevelObject(DJPPHMNBDGN objectType) { }

	// RVA: 0x399DB9C Offset: 0x399DB9C VA: 0x399DB9C
	private static BaseLevelObject FindNearestLevelObject(LPLGGKDIGIF levelObjectMgr, DJPPHMNBDGN objectType, Vector3 fromPos) { }

	// RVA: 0x399DF38 Offset: 0x399DF38 VA: 0x399DF38 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x399B8A8 Offset: 0x399B8A8 VA: 0x399B8A8
	public void RefreshDescription(HudTutorialTaskPayload payload) { }

	// RVA: 0x399BE9C Offset: 0x399BE9C VA: 0x399BE9C
	public void ShowTask(bool playItemAnim) { }

	// RVA: 0x399BDC4 Offset: 0x399BDC4 VA: 0x399BDC4
	public void HideTask() { }

	// RVA: 0x399BC38 Offset: 0x399BC38 VA: 0x399BC38
	public void StopCompleteSequence() { }

	// RVA: 0x399B3B0 Offset: 0x399B3B0 VA: 0x399B3B0
	public void PlayCompleteSequence(Action onFinished) { }

	[IteratorStateMachine]
	// RVA: 0x399E2D0 Offset: 0x399E2D0 VA: 0x399E2D0
	private IEnumerator CoComplete(Action onFinished) { }

	// RVA: 0x399CBB0 Offset: 0x399CBB0 VA: 0x399CBB0
	private void ResetTransientVisuals() { }

	// RVA: 0x399E568 Offset: 0x399E568 VA: 0x399E568
	private static void PlayEffectObject(GameObject effectRoot) { }

	// RVA: 0x399E760 Offset: 0x399E760 VA: 0x399E760
	private static void PlayPersistentEffectObject(GameObject effectRoot) { }

	// RVA: 0x399E3D0 Offset: 0x399E3D0 VA: 0x399E3D0
	private static void StopEffectObject(GameObject effectRoot) { }

	// RVA: 0x399E948 Offset: 0x399E948 VA: 0x399E948
	private void PlayLineEffect() { }

	// RVA: 0x399CA40 Offset: 0x399CA40 VA: 0x399CA40
	private GameObject FindLineFxNode() { }

	// RVA: 0x399EA3C Offset: 0x399EA3C VA: 0x399EA3C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x399EBB0 Offset: 0x399EBB0 VA: 0x399EBB0
	public void .ctor() { }

	// RVA: 0x399EBB8 Offset: 0x399EBB8 VA: 0x399EBB8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x399EBC0 Offset: 0x399EBC0 VA: 0x399EBC0
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <CoComplete>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22181
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudTutorialTaskItemController <>4__this; // 0x20
	public Action onFinished; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x399E3A4 Offset: 0x399E3A4 VA: 0x399E3A4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x399EBC8 Offset: 0x399EBC8 VA: 0x399EBC8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x399EBCC Offset: 0x399EBCC VA: 0x399EBCC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x399EE18 Offset: 0x399EE18 VA: 0x399EE18 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x399EE20 Offset: 0x399EE20 VA: 0x399EE20 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x399EE60 Offset: 0x399EE60 VA: 0x399EE60 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
