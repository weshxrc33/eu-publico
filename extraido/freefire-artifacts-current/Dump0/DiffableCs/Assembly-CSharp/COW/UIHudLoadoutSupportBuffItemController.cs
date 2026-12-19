// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudLoadoutSupportBuffItemController : UIBaseController // TypeDefIndex: 21602
{

	// Fields
	private UIHudLoadoutSupportBuffItemView m_View; // 0xB0
	private LoadoutSupportBuffData m_Data; // 0xB8
	private bool m_IsEquiped; // 0xC0
	private bool m_IsChoosed; // 0xC1
	private bool m_IsEquipedByTeammate; // 0xC2
	private UIHudLoadoutSupportController m_ParentCtrl; // 0xC8

	// Properties
	public bool IsEquipedByTeammate { get; }

	// Methods

	// RVA: 0x36ACC40 Offset: 0x36ACC40 VA: 0x36ACC40
	public bool get_IsEquipedByTeammate() { }

	// RVA: 0x36ACCA0 Offset: 0x36ACCA0 VA: 0x36ACCA0
	public static ResourceID GetResourceID() { }

	// RVA: 0x36ACD54 Offset: 0x36ACD54 VA: 0x36ACD54 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36AD1B8 Offset: 0x36AD1B8 VA: 0x36AD1B8 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x36AD2E0 Offset: 0x36AD2E0 VA: 0x36AD2E0 Slot: 39
	public override void Show() { }

	// RVA: 0x36AD77C Offset: 0x36AD77C VA: 0x36AD77C
	public void InitData(LoadoutSupportBuffData data) { }

	// RVA: 0x36AD9F8 Offset: 0x36AD9F8 VA: 0x36AD9F8
	public uint GetDataId() { }

	// RVA: 0x36ADA6C Offset: 0x36ADA6C VA: 0x36ADA6C
	private void OnLoadoutSupportSlotStateAllModified(uint playerID) { }

	// RVA: 0x36ADBB8 Offset: 0x36ADBB8 VA: 0x36ADBB8
	private void OnLoadoutSupportSlotCacheBuffChanged(uint slotIndex) { }

	// RVA: 0x36AD890 Offset: 0x36AD890 VA: 0x36AD890
	private void RefreshSelectedState() { }

	// RVA: 0x36AD34C Offset: 0x36AD34C VA: 0x36AD34C
	private void RefreshTeammateSelectedState() { }

	// RVA: 0x36AE190 Offset: 0x36AE190 VA: 0x36AE190
	private void OnBtnBuffItemClick() { }

	// RVA: 0x36AD0D0 Offset: 0x36AD0D0 VA: 0x36AD0D0
	public void SetEquipedState(bool isEquiped) { }

	// RVA: 0x36AE2B8 Offset: 0x36AE2B8 VA: 0x36AE2B8
	public void SetChooseState(bool isChoose) { }

	// RVA: 0x36ADC20 Offset: 0x36ADC20 VA: 0x36ADC20
	private void SetTeammateActivationState(Player player) { }

	// RVA: 0x36AE22C Offset: 0x36AE22C VA: 0x36AE22C
	private void RefreshEquipedState() { }

	// RVA: 0x36AE334 Offset: 0x36AE334 VA: 0x36AE334
	public void .ctor() { }

	// RVA: 0x36AE3BC Offset: 0x36AE3BC VA: 0x36AE3BC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36AE3C4 Offset: 0x36AE3C4 VA: 0x36AE3C4
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x36AE3CC Offset: 0x36AE3CC VA: 0x36AE3CC
	public void <>iFixBaseProxy_Show() { }
}
