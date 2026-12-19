// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIPopInTipsController : UIPopupWindowController // TypeDefIndex: 22978
{

	// Fields
	private UIPopInTipsView m_View; // 0xF0
	private const int AUTO_SHOW_DETAIL_COUNTDOWN = 10;
	private ulong m_UserID; // 0xF8
	private string m_LockRegion; // 0x100
	private float m_CountDownTime; // 0x108

	// Methods

	// RVA: 0x3D5A088 Offset: 0x3D5A088 VA: 0x3D5A088 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D5A328 Offset: 0x3D5A328 VA: 0x3D5A328
	public void Update() { }

	// RVA: 0x3D5A564 Offset: 0x3D5A564 VA: 0x3D5A564
	private void OnClickRejectBtn() { }

	// RVA: 0x3D5A614 Offset: 0x3D5A614 VA: 0x3D5A614
	private void OnClickConfirmBtn() { }

	// RVA: 0x3D5A4E0 Offset: 0x3D5A4E0 VA: 0x3D5A4E0
	private bool CanUpdateCountDown() { }

	// RVA: 0x3D5A7A8 Offset: 0x3D5A7A8 VA: 0x3D5A7A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D5A854 Offset: 0x3D5A854 VA: 0x3D5A854
	public void SetData(ulong userId, string nickname, string lockRegion) { }

	// RVA: 0x3D5AB30 Offset: 0x3D5AB30 VA: 0x3D5AB30 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x3D5ABA4 Offset: 0x3D5ABA4 VA: 0x3D5ABA4 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x3D5AC18 Offset: 0x3D5AC18 VA: 0x3D5AC18
	public void .ctor() { }

	// RVA: 0x3D5AC84 Offset: 0x3D5AC84 VA: 0x3D5AC84
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D5AC8C Offset: 0x3D5AC8C VA: 0x3D5AC8C
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x3D5AC94 Offset: 0x3D5AC94 VA: 0x3D5AC94
	public void <>iFixBaseProxy_AfterScreenshot() { }
}
