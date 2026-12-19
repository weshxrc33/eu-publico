// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudFeedZoneController : UIBaseController // TypeDefIndex: 21369
{

	// Fields
	private UIHudFeedZoneView m_View; // 0xB0
	private ushort m_Feedid; // 0xB8
	protected float m_EnableFeedTime; // 0xBC
	private uint m_delaycall; // 0xC0

	// Methods

	// RVA: 0x350127C Offset: 0x350127C VA: 0x350127C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3501328 Offset: 0x3501328 VA: 0x3501328 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x35015F8 Offset: 0x35015F8 VA: 0x35015F8 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3501718 Offset: 0x3501718 VA: 0x3501718
	private void OnShowFeedZone(ushort feedId, bool flag) { }

	// RVA: 0x35018FC Offset: 0x35018FC VA: 0x35018FC
	private void OnFeedClick() { }

	// RVA: 0x3501AC8 Offset: 0x3501AC8 VA: 0x3501AC8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3501B68 Offset: 0x3501B68 VA: 0x3501B68
	private void <OnFeedClick>b__8_0() { }

	// RVA: 0x3501B94 Offset: 0x3501B94 VA: 0x3501B94
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3501B9C Offset: 0x3501B9C VA: 0x3501B9C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
