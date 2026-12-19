// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINB2RESYSVideoController : UINavigationController // TypeDefIndex: 15120
{

	// Fields
	private UINB2RESYSVideoView m_View; // 0x128
	private UIModelNB2RESYS m_ModelNB2RESYS; // 0x130
	private uint m_DelayAutoClose; // 0x138
	private uint m_DelayPrepareTimeout; // 0x13C
	private bool m_FirstShow; // 0x140

	// Methods

	// RVA: 0x1888AD8 Offset: 0x1888AD8 VA: 0x1888AD8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1888B84 Offset: 0x1888B84 VA: 0x1888B84 Slot: 72
	public override EFrontendBGMType GetBGMType() { }

	// RVA: 0x1888BD8 Offset: 0x1888BD8 VA: 0x1888BD8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1888DDC Offset: 0x1888DDC VA: 0x1888DDC Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x18895BC Offset: 0x18895BC VA: 0x18895BC Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x1889778 Offset: 0x1889778 VA: 0x1889778
	private void DestroyVideo() { }

	// RVA: 0x1888EFC Offset: 0x1888EFC VA: 0x1888EFC
	private bool PrepareVideo() { }

	// RVA: 0x18896C4 Offset: 0x18896C4 VA: 0x18896C4
	private void CancelPrepareTimeout() { }

	// RVA: 0x1889A70 Offset: 0x1889A70 VA: 0x1889A70
	private void OnPrepareTimeout() { }

	// RVA: 0x1889B24 Offset: 0x1889B24 VA: 0x1889B24
	private void OnVideoPrepareCallback() { }

	// RVA: 0x1889CAC Offset: 0x1889CAC VA: 0x1889CAC
	private void OnVideoStartCallback() { }

	// RVA: 0x1889834 Offset: 0x1889834 VA: 0x1889834
	private void SetTextureSize() { }

	// RVA: 0x1889334 Offset: 0x1889334 VA: 0x1889334
	private void NavigateToMainPage() { }

	// RVA: 0x1889D0C Offset: 0x1889D0C VA: 0x1889D0C Slot: 75
	public override bool IgnoreEsc() { }

	// RVA: 0x1889D64 Offset: 0x1889D64 VA: 0x1889D64
	public void .ctor() { }

	// RVA: 0x1889DFC Offset: 0x1889DFC VA: 0x1889DFC
	public EFrontendBGMType <>iFixBaseProxy_GetBGMType() { }

	// RVA: 0x1889E04 Offset: 0x1889E04 VA: 0x1889E04
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1889E0C Offset: 0x1889E0C VA: 0x1889E0C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x1889E14 Offset: 0x1889E14 VA: 0x1889E14
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x1889E1C Offset: 0x1889E1C VA: 0x1889E1C
	public bool <>iFixBaseProxy_IgnoreEsc() { }
}
