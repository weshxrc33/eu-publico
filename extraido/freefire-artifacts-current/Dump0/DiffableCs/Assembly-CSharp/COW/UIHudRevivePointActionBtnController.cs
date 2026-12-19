// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudRevivePointActionBtnController : UIBaseController // TypeDefIndex: 21935
{

	// Fields
	private UIHudRevivePointActionBtnView m_View; // 0xB0
	private BitArrayBoolean m_Visible; // 0xB8
	private const uint ISVISIBLE_INREVIVEPOINT = 1;
	private const uint ISVISIBLE_SHOWACTION = 2;
	private int reviveCardItemId; // 0xC0
	private HPNFKCFLLDJ m_ReviveCardItem; // 0xC8
	private int m_TokenCount; // 0xD0

	// Methods

	// RVA: 0x386C4A4 Offset: 0x386C4A4 VA: 0x386C4A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x386C558 Offset: 0x386C558 VA: 0x386C558 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x386C98C Offset: 0x386C98C VA: 0x386C98C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x386C9F0 Offset: 0x386C9F0 VA: 0x386C9F0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x386CC20 Offset: 0x386CC20 VA: 0x386CC20
	private void OnClickBtn() { }

	// RVA: 0x386CF30 Offset: 0x386CF30 VA: 0x386CF30
	public void OnActionBtnVisibleChange(bool visible) { }

	// RVA: 0x386D0A0 Offset: 0x386D0A0 VA: 0x386D0A0
	private void OnEnterRevivePointBuffShop(bool isEnter) { }

	// RVA: 0x386C8EC Offset: 0x386C8EC VA: 0x386C8EC
	private void SetBtnVisibility(uint flag, bool visible) { }

	// RVA: 0x386D218 Offset: 0x386D218 VA: 0x386D218
	private void RefreshVFX() { }

	// RVA: 0x386CCFC Offset: 0x386CCFC VA: 0x386CCFC
	private void RefreshItemData() { }

	// RVA: 0x386CBB4 Offset: 0x386CBB4 VA: 0x386CBB4
	private void OnTokenChanged(int data) { }

	// RVA: 0x386D2C4 Offset: 0x386D2C4 VA: 0x386D2C4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x386D380 Offset: 0x386D380 VA: 0x386D380
	private void <OnUIInit>b__8_0() { }

	// RVA: 0x386D388 Offset: 0x386D388 VA: 0x386D388
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x386D390 Offset: 0x386D390 VA: 0x386D390
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x386D398 Offset: 0x386D398 VA: 0x386D398
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
