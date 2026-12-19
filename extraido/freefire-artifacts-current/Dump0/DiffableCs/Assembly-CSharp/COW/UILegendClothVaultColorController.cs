// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILegendClothVaultColorController : UIBaseController // TypeDefIndex: 22482
{

	// Fields
	private UILegendClothVaultColorView m_View; // 0xB0
	private int m_LegendLevel; // 0xB8
	private Color m_Color; // 0xBC
	private bool m_Unlock; // 0xCC
	private bool m_Armed; // 0xCD
	private bool m_IsInInvotory; // 0xCE
	private bool m_IsTypeBig; // 0xCF

	// Methods

	// RVA: 0x3B1A94C Offset: 0x3B1A94C VA: 0x3B1A94C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B1A9F8 Offset: 0x3B1A9F8 VA: 0x3B1A9F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B1AEDC Offset: 0x3B1AEDC VA: 0x3B1AEDC Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3B1B118 Offset: 0x3B1B118 VA: 0x3B1B118
	public void SetData(LegendClothData data, bool isInInvotory, bool unLock) { }

	// RVA: 0x3B1B3E8 Offset: 0x3B1B3E8 VA: 0x3B1B3E8
	private void SetUnlock(bool canClick) { }

	// RVA: 0x3B1B56C Offset: 0x3B1B56C VA: 0x3B1B56C
	private void OnClickBtnPick() { }

	// RVA: 0x3B1B4DC Offset: 0x3B1B4DC VA: 0x3B1B4DC
	private void OnColorPick(UiLegendClothVaultColorPickContext ctx) { }

	// RVA: 0x3B1B9CC Offset: 0x3B1B9CC VA: 0x3B1B9CC
	private void OnSlotPick(int level) { }

	// RVA: 0x3B1B8DC Offset: 0x3B1B8DC VA: 0x3B1B8DC
	private void RefreshSelectType(int level) { }

	// RVA: 0x3B1AE3C Offset: 0x3B1AE3C VA: 0x3B1AE3C
	private void ChangeSlotArmState(bool armState) { }

	// RVA: 0x3B1BA38 Offset: 0x3B1BA38 VA: 0x3B1BA38
	public void .ctor() { }

	// RVA: 0x3B1BAC0 Offset: 0x3B1BAC0 VA: 0x3B1BAC0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B1BAC8 Offset: 0x3B1BAC8 VA: 0x3B1BAC8
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
