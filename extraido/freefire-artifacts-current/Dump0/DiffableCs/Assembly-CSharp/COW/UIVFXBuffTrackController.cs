// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIVFXBuffTrackController : UIBaseController // TypeDefIndex: 23805
{

	// Fields
	private UIVFXBuffTrackView m_View; // 0xB0
	private uint m_DestroyDelay; // 0xB8
	private bool m_DestroyAfterTrackEnd; // 0xBC
	private int m_MyIndex; // 0xC0
	private static int m_Index; // 0x0

	// Properties
	private static int IndexGenerator { get; }

	// Methods

	// RVA: 0x41145AC Offset: 0x41145AC VA: 0x41145AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x4114658 Offset: 0x4114658 VA: 0x4114658
	private static int get_IndexGenerator() { }

	// RVA: 0x41146E8 Offset: 0x41146E8 VA: 0x41146E8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4114950 Offset: 0x4114950 VA: 0x4114950 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x4114A08 Offset: 0x4114A08 VA: 0x4114A08
	public void PlayVFX(Vector3 startPos, Vector3 endPos, bool destroyAfterTrackEnd = true) { }

	// RVA: 0x4114C60 Offset: 0x4114C60 VA: 0x4114C60
	private void OnTrackEnd(int value) { }

	// RVA: 0x4114E04 Offset: 0x4114E04 VA: 0x4114E04
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4114E8C Offset: 0x4114E8C VA: 0x4114E8C
	private void <OnTrackEnd>b__11_0() { }

	// RVA: 0x4114ED8 Offset: 0x4114ED8 VA: 0x4114ED8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4114EE0 Offset: 0x4114EE0 VA: 0x4114EE0
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
