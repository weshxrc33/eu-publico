// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudAdminAbuseSecondConfirmController : UISecondConfirmSmallContoller // TypeDefIndex: 15815
{

	// Fields
	private Action<bool> m_ConfirmAction; // 0x120
	private Action m_CloseAction; // 0x128
	private bool m_ConfirmInvoked; // 0x130
	private bool m_CloseInvoked; // 0x131

	// Methods

	// RVA: 0x1AF2244 Offset: 0x1AF2244 VA: 0x1AF2244
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AF22F0 Offset: 0x1AF22F0 VA: 0x1AF22F0 Slot: 66
	protected override ResourceID GetFrameResourceId() { }

	// RVA: 0x1AF23A4 Offset: 0x1AF23A4 VA: 0x1AF23A4
	public void SetViewData(AdminAbuseSecondConfirmRequest request, Action<bool> confirmAction, Action closeAction) { }

	// RVA: 0x1AF271C Offset: 0x1AF271C VA: 0x1AF271C
	private void Confirm(bool dontShowToday) { }

	// RVA: 0x1AF27AC Offset: 0x1AF27AC VA: 0x1AF27AC Slot: 79
	protected override void OnConfirmClick() { }

	// RVA: 0x1AF281C Offset: 0x1AF281C VA: 0x1AF281C Slot: 78
	protected override void OnCancelClick() { }

	// RVA: 0x1AF288C Offset: 0x1AF288C VA: 0x1AF288C
	private void NotifyClosed() { }

	// RVA: 0x1AF2910 Offset: 0x1AF2910 VA: 0x1AF2910 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1AF29CC Offset: 0x1AF29CC VA: 0x1AF29CC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1AF29D4 Offset: 0x1AF29D4 VA: 0x1AF29D4
	private void <SetViewData>b__6_0() { }

	[CompilerGenerated]
	// RVA: 0x1AF2A60 Offset: 0x1AF2A60 VA: 0x1AF2A60
	private void <SetViewData>b__6_1() { }

	// RVA: 0x1AF2AEC Offset: 0x1AF2AEC VA: 0x1AF2AEC
	public ResourceID <>iFixBaseProxy_GetFrameResourceId() { }

	// RVA: 0x1AF2AF4 Offset: 0x1AF2AF4 VA: 0x1AF2AF4
	public void <>iFixBaseProxy_OnConfirmClick() { }

	// RVA: 0x1AF2AFC Offset: 0x1AF2AFC VA: 0x1AF2AFC
	public void <>iFixBaseProxy_OnCancelClick() { }

	// RVA: 0x1AF2B04 Offset: 0x1AF2B04 VA: 0x1AF2B04
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
