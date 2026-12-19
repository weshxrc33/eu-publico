// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIRematchGroupMemberInfoController : UIBaseController // TypeDefIndex: 23261
{

	// Fields
	private static readonly float[] m_FakeMemberScale; // 0x0
	private static readonly float[] m_PentaFakeMemberScale; // 0x8
	private UIRematchGroupMemberInfoView m_View; // 0xB0
	private GroupReservationShowInfo m_Info; // 0xB8
	private RematchPlayer m_RematchPlayer; // 0xC0
	private GameObject m_FakeMemberObj; // 0xC8
	private Coroutine m_RematchCountDownCoroutine; // 0xD0

	// Methods

	// RVA: 0x3ED0EFC Offset: 0x3ED0EFC VA: 0x3ED0EFC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3ED0FB0 Offset: 0x3ED0FB0 VA: 0x3ED0FB0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3ED1278 Offset: 0x3ED1278 VA: 0x3ED1278 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3ED138C Offset: 0x3ED138C VA: 0x3ED138C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3ED14EC Offset: 0x3ED14EC VA: 0x3ED14EC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3ED15C0 Offset: 0x3ED15C0 VA: 0x3ED15C0
	public void SetViewData() { }

	// RVA: 0x3ED161C Offset: 0x3ED161C VA: 0x3ED161C
	public void RefreshView(GroupReservationShowInfo info, int idx, Vector3 fakeMemberTrans) { }

	// RVA: 0x3ED215C Offset: 0x3ED215C VA: 0x3ED215C
	public void RefreshViewWithRematchPlayer(RematchPlayer rematchPlayer, int idx, Vector3 fakeMemberTrans) { }

	// RVA: 0x3ED1D30 Offset: 0x3ED1D30 VA: 0x3ED1D30
	private void RefreshRematchStatus() { }

	// RVA: 0x3ED1BD8 Offset: 0x3ED1BD8 VA: 0x3ED1BD8
	private void StartRematchCountDown() { }

	// RVA: 0x3ED1460 Offset: 0x3ED1460 VA: 0x3ED1460
	private void StopRematchCountDown() { }

	[IteratorStateMachine]
	// RVA: 0x3ED22E0 Offset: 0x3ED22E0 VA: 0x3ED22E0
	private IEnumerator RematchCountDownCoroutine() { }

	// RVA: 0x3ED23BC Offset: 0x3ED23BC VA: 0x3ED23BC
	private void OnAddFriendBtnClick() { }

	// RVA: 0x3ED2610 Offset: 0x3ED2610 VA: 0x3ED2610
	public void .ctor() { }

	// RVA: 0x3ED2698 Offset: 0x3ED2698 VA: 0x3ED2698
	private static void .cctor() { }

	// RVA: 0x3ED2780 Offset: 0x3ED2780 VA: 0x3ED2780
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3ED2788 Offset: 0x3ED2788 VA: 0x3ED2788
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3ED2790 Offset: 0x3ED2790 VA: 0x3ED2790
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3ED2798 Offset: 0x3ED2798 VA: 0x3ED2798
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RematchCountDownCoroutine>d__18 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23260
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIRematchGroupMemberInfoController <>4__this; // 0x20
	private UIModelGroup <modelGroup>5__2; // 0x28
	private float <totalTime>5__3; // 0x30
	private float <elapsedTime>5__4; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3ED2390 Offset: 0x3ED2390 VA: 0x3ED2390
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3ED27A0 Offset: 0x3ED27A0 VA: 0x3ED27A0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3ED27A4 Offset: 0x3ED27A4 VA: 0x3ED27A4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3ED2BB4 Offset: 0x3ED2BB4 VA: 0x3ED2BB4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3ED2BBC Offset: 0x3ED2BBC VA: 0x3ED2BBC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3ED2BFC Offset: 0x3ED2BFC VA: 0x3ED2BFC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
