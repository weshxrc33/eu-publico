// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBooyahPassEXPShareItemController : UIEasyListItemController // TypeDefIndex: 16019
{

	// Fields
	private UIModelBooyahPass m_ModelBooyahPass; // 0xC8
	private UIBooyahPassEXPShareItemView m_View; // 0xD0
	private BooyahPassShareExpData m_ItemData; // 0xD8
	private UIBaseProfileInfoController m_CtrlProfile; // 0xE0
	private static string RECEIVE_TIME_MAX_TEXT; // 0x0
	private const uint RECEIVE_MAX_TIMES = 99;

	// Methods

	// RVA: 0x1BB45DC Offset: 0x1BB45DC VA: 0x1BB45DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1BB4680 Offset: 0x1BB4680 VA: 0x1BB4680 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1BB4C0C Offset: 0x1BB4C0C VA: 0x1BB4C0C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1BB4C68 Offset: 0x1BB4C68 VA: 0x1BB4C68
	private void OnCanSendExp() { }

	// RVA: 0x1BB4E18 Offset: 0x1BB4E18 VA: 0x1BB4E18
	private void OnCanNotSendExp() { }

	// RVA: 0x1BB51B0 Offset: 0x1BB51B0 VA: 0x1BB51B0
	private void OnClaimxp() { }

	// RVA: 0x1BB4AAC Offset: 0x1BB4AAC VA: 0x1BB4AAC
	private void PrepareCtrl() { }

	// RVA: 0x1BB548C Offset: 0x1BB548C VA: 0x1BB548C
	private void SetLevel() { }

	// RVA: 0x1BB56B0 Offset: 0x1BB56B0 VA: 0x1BB56B0 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1BB4908 Offset: 0x1BB4908 VA: 0x1BB4908
	private void AddEventDelegate() { }

	// RVA: 0x1BB33DC Offset: 0x1BB33DC VA: 0x1BB33DC
	public UIWidget GetGuide1Widget() { }

	// RVA: 0x1BB346C Offset: 0x1BB346C VA: 0x1BB346C
	public UIWidget GetGuide2Widget() { }

	// RVA: 0x1BB270C Offset: 0x1BB270C VA: 0x1BB270C
	public void ShowClaimVfx(bool flag) { }

	// RVA: 0x1BB28C4 Offset: 0x1BB28C4 VA: 0x1BB28C4
	public void ShowSendVfx(bool flag) { }

	// RVA: 0x1BB1480 Offset: 0x1BB1480 VA: 0x1BB1480
	public float GetClaimVfxTime() { }

	// RVA: 0x1BB1584 Offset: 0x1BB1584 VA: 0x1BB1584
	public float GetSendVfxTime() { }

	// RVA: 0x1BB5C18 Offset: 0x1BB5C18 VA: 0x1BB5C18
	public void .ctor() { }

	// RVA: 0x1BB5C20 Offset: 0x1BB5C20 VA: 0x1BB5C20
	private static void .cctor() { }

	// RVA: 0x1BB5C8C Offset: 0x1BB5C8C VA: 0x1BB5C8C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1BB5C94 Offset: 0x1BB5C94 VA: 0x1BB5C94
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
