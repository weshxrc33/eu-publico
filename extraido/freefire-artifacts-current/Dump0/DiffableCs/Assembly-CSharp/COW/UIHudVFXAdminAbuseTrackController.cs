// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudVFXAdminAbuseTrackController : UIBaseController // TypeDefIndex: 15828
{

	// Fields
	private UIHudVFXAdminAbuseTrackView m_View; // 0xB0
	private uint m_DestroyDelay; // 0xB8
	private bool m_DestroyAfterTrackEnd; // 0xBC
	private Action m_FinishedAction; // 0xC0

	// Methods

	// RVA: 0x1AFCB20 Offset: 0x1AFCB20 VA: 0x1AFCB20
	public static ResourceID GetResourceID() { }

	// RVA: 0x1AFCBCC Offset: 0x1AFCBCC VA: 0x1AFCBCC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1AFCD7C Offset: 0x1AFCD7C VA: 0x1AFCD7C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1AFCE5C Offset: 0x1AFCE5C VA: 0x1AFCE5C
	public void PlayVFX(Vector3 startPos, Vector3 endPos, bool destroyAfterTrackEnd = true, Action finishedAction) { }

	// RVA: 0x1AFD100 Offset: 0x1AFD100 VA: 0x1AFD100
	private void OnTrackEnd(TweenPositionArc tween) { }

	// RVA: 0x1AFD2AC Offset: 0x1AFD2AC VA: 0x1AFD2AC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1AFD334 Offset: 0x1AFD334 VA: 0x1AFD334
	private void <OnTrackEnd>b__8_0() { }

	// RVA: 0x1AFD380 Offset: 0x1AFD380 VA: 0x1AFD380
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1AFD388 Offset: 0x1AFD388 VA: 0x1AFD388
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
