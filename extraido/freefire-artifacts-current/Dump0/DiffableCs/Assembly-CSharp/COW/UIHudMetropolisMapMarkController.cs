// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMetropolisMapMarkController : UIHudNameBaseController // TypeDefIndex: 17968
{

	// Fields
	private UIHudMetropolisMapMarkView m_View; // 0x108
	private UITimeLabelHelper m_TimeHelper; // 0x110
	private Color NORMAL_COLOR; // 0x118
	private Color AREA_INUSE_COLOR; // 0x128
	private Color AREA_OPEN_COLOR; // 0x138
	private Color AREA_FREEZE_COLOR; // 0x148
	private EOCMLAPAEPL m_Info; // 0x158
	private OFOEAAKAHBH m_AreaPointType; // 0x160
	private bool m_ShowProgress; // 0x164
	private Vector3 m_TrackPosition; // 0x168
	private Coroutine m_NoticeCoroutine; // 0x178

	// Properties
	public uint AreaID { get; }

	// Methods

	// RVA: 0x252F0C8 Offset: 0x252F0C8 VA: 0x252F0C8
	public uint get_AreaID() { }

	// RVA: 0x252F140 Offset: 0x252F140 VA: 0x252F140
	public static ResourceID GetResourceID() { }

	// RVA: 0x252F1EC Offset: 0x252F1EC VA: 0x252F1EC
	public void SetTrackAreaUI(EOCMLAPAEPL info, OFOEAAKAHBH pointType = 0) { }

	// RVA: 0x252F880 Offset: 0x252F880 VA: 0x252F880
	public void PlayNoticeEffect() { }

	[IteratorStateMachine]
	// RVA: 0x252F950 Offset: 0x252F950 VA: 0x252F950
	private IEnumerator ShowNoticeEffect() { }

	// RVA: 0x252FA2C Offset: 0x252FA2C VA: 0x252FA2C
	public void SetTrackPosition(Vector3 pos) { }

	// RVA: 0x252FAC4 Offset: 0x252FAC4 VA: 0x252FAC4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x252FD78 Offset: 0x252FD78 VA: 0x252FD78 Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x252FDD8 Offset: 0x252FDD8 VA: 0x252FDD8 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x252FE38 Offset: 0x252FE38 VA: 0x252FE38 Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x252FEA4 Offset: 0x252FEA4 VA: 0x252FEA4 Slot: 73
	protected override Vector2 GetWidgetBound() { }

	// RVA: 0x252F2BC Offset: 0x252F2BC VA: 0x252F2BC
	public void UpdateState() { }

	// RVA: 0x252F694 Offset: 0x252F694 VA: 0x252F694
	public void UpdateAreaStateEndTime() { }

	// RVA: 0x252FF10 Offset: 0x252FF10 VA: 0x252FF10
	private void ChangeColor(Color color) { }

	// RVA: 0x2530090 Offset: 0x2530090 VA: 0x2530090
	public void Update() { }

	// RVA: 0x2530174 Offset: 0x2530174 VA: 0x2530174
	public void .ctor() { }

	// RVA: 0x25301F4 Offset: 0x25301F4 VA: 0x25301F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x25301FC Offset: 0x25301FC VA: 0x25301FC
	public bool <>iFixBaseProxy_NeedShowDistance() { }

	// RVA: 0x2530204 Offset: 0x2530204 VA: 0x2530204
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x253020C Offset: 0x253020C VA: 0x253020C
	public Vector3 <>iFixBaseProxy_TargetPosition() { }

	// RVA: 0x2530214 Offset: 0x2530214 VA: 0x2530214
	public Vector2 <>iFixBaseProxy_GetWidgetBound() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowNoticeEffect>d__16 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17967
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudMetropolisMapMarkController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x252FA00 Offset: 0x252FA00 VA: 0x252FA00
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x253021C Offset: 0x253021C VA: 0x253021C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2530220 Offset: 0x2530220 VA: 0x2530220 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2530390 Offset: 0x2530390 VA: 0x2530390 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2530398 Offset: 0x2530398 VA: 0x2530398 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x25303D8 Offset: 0x25303D8 VA: 0x25303D8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
