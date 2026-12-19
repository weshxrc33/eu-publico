// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMetropolisMapAreaIconController : UIBaseController // TypeDefIndex: 17965
{

	// Fields
	private UIHudMetropolisMapAreaIconView m_View; // 0xB0
	private UITimeLabelHelper m_TimeHelper; // 0xB8
	private EOCMLAPAEPL m_Info; // 0xC0
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0xC8
	private bool m_ShowProgress; // 0xD0
	private Coroutine m_NoticeCoroutine; // 0xD8

	// Properties
	public uint AreaID { get; }

	// Methods

	// RVA: 0x252D304 Offset: 0x252D304 VA: 0x252D304
	public static ResourceID GetResourceID() { }

	// RVA: 0x252D3B0 Offset: 0x252D3B0 VA: 0x252D3B0
	public uint get_AreaID() { }

	// RVA: 0x252D420 Offset: 0x252D420 VA: 0x252D420 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x252D6E4 Offset: 0x252D6E4 VA: 0x252D6E4
	public void SetAreaInfo(EOCMLAPAEPL info, UIMapUtil.MapOffsetContext ctx) { }

	// RVA: 0x252DE60 Offset: 0x252DE60 VA: 0x252DE60
	public void PlayNoticeEffect() { }

	[IteratorStateMachine]
	// RVA: 0x252DF30 Offset: 0x252DF30 VA: 0x252DF30
	private IEnumerator ShowNoticeEffect() { }

	// RVA: 0x252E00C Offset: 0x252E00C VA: 0x252E00C
	public void ShowTrackLoopEffect(bool isShow) { }

	// RVA: 0x252E0BC Offset: 0x252E0BC VA: 0x252E0BC
	public void HideMarkingEffect() { }

	// RVA: 0x252D820 Offset: 0x252D820 VA: 0x252D820
	public void UpdateState() { }

	// RVA: 0x252DC74 Offset: 0x252DC74 VA: 0x252DC74
	public void UpdateAreaStateEndTime() { }

	// RVA: 0x252E128 Offset: 0x252E128 VA: 0x252E128
	public void UpdatePlayerCount() { }

	// RVA: 0x252E1C0 Offset: 0x252E1C0 VA: 0x252E1C0
	public bool CheckPositionInArea(Vector3 position) { }

	// RVA: 0x252E2CC Offset: 0x252E2CC VA: 0x252E2CC
	public void SelectArea(bool select) { }

	// RVA: 0x252E408 Offset: 0x252E408 VA: 0x252E408
	public bool IsSelected() { }

	// RVA: 0x252E470 Offset: 0x252E470 VA: 0x252E470
	public void Update() { }

	// RVA: 0x252E548 Offset: 0x252E548 VA: 0x252E548
	public void .ctor() { }

	// RVA: 0x252E5D0 Offset: 0x252E5D0 VA: 0x252E5D0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowNoticeEffect>d__12 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 17964
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudMetropolisMapAreaIconController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x252DFE0 Offset: 0x252DFE0 VA: 0x252DFE0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x252E5D8 Offset: 0x252E5D8 VA: 0x252E5D8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x252E5DC Offset: 0x252E5DC VA: 0x252E5DC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x252E74C Offset: 0x252E74C VA: 0x252E74C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x252E754 Offset: 0x252E754 VA: 0x252E754 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x252E794 Offset: 0x252E794 VA: 0x252E794 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
