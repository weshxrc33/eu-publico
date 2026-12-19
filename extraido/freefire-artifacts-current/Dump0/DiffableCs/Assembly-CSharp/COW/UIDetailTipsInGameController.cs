// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIDetailTipsInGameController : UIPopupWindowController // TypeDefIndex: 20351
{

	// Fields
	private UIDetailTipsInGameView m_View; // 0xF0
	public static readonly Vector3 s_offset; // 0x0
	private const float m_HeightSpace = 40;
	private UIRoot m_UIRoot; // 0xF8

	// Methods

	// RVA: 0x3047180 Offset: 0x3047180 VA: 0x3047180
	public static ResourceID GetResourceID() { }

	// RVA: 0x304722C Offset: 0x304722C VA: 0x304722C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30474C0 Offset: 0x30474C0 VA: 0x30474C0 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3047524 Offset: 0x3047524 VA: 0x3047524 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3047588 Offset: 0x3047588 VA: 0x3047588 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x30475EC Offset: 0x30475EC VA: 0x30475EC
	public void SetViewData(Vector3 itemPos, string description, Vector3 LocalPosOffset) { }

	// RVA: 0x30476D4 Offset: 0x30476D4 VA: 0x30476D4
	private void SetPosition(Vector3 itemPos, Vector3 LocalPosOffset) { }

	// RVA: 0x3047920 Offset: 0x3047920 VA: 0x3047920
	private void OnMaskClick() { }

	// RVA: 0x3047984 Offset: 0x3047984 VA: 0x3047984
	public void .ctor() { }

	// RVA: 0x304798C Offset: 0x304798C VA: 0x304798C
	private static void .cctor() { }

	// RVA: 0x30479E4 Offset: 0x30479E4 VA: 0x30479E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30479EC Offset: 0x30479EC VA: 0x30479EC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x30479F4 Offset: 0x30479F4 VA: 0x30479F4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x30479FC Offset: 0x30479FC VA: 0x30479FC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
