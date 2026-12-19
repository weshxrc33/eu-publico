// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIVFXTrackController : UIBaseController // TypeDefIndex: 23806
{

	// Fields
	private UIVFXTrackView m_View; // 0xB0
	private uint m_DestroyDelay; // 0xB8
	private bool m_DestroyAfterTrackEnd; // 0xBC
	private int m_MyIndex; // 0xC0
	private static int m_Index; // 0x0

	// Properties
	private static int IndexGenerator { get; }

	// Methods

	// RVA: 0x4114EE8 Offset: 0x4114EE8 VA: 0x4114EE8
	public static ResourceID GetResourceID() { }

	// RVA: 0x4114F94 Offset: 0x4114F94 VA: 0x4114F94
	private static int get_IndexGenerator() { }

	// RVA: 0x4115024 Offset: 0x4115024 VA: 0x4115024 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x411528C Offset: 0x411528C VA: 0x411528C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x4115344 Offset: 0x4115344 VA: 0x4115344
	public void PlayVFX(Vector3 startPos, Vector3 endPos, bool destroyAfterTrackEnd = true) { }

	// RVA: 0x4115510 Offset: 0x4115510 VA: 0x4115510
	private void OnTrackEnd(int value) { }

	// RVA: 0x41156B4 Offset: 0x41156B4 VA: 0x41156B4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x411573C Offset: 0x411573C VA: 0x411573C
	private void <OnTrackEnd>b__11_0() { }

	// RVA: 0x4115788 Offset: 0x4115788 VA: 0x4115788
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4115790 Offset: 0x4115790 VA: 0x4115790
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
