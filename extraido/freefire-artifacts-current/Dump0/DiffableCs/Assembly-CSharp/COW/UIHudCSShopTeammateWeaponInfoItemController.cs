// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudCSShopTeammateWeaponInfoItemController : UIBaseController // TypeDefIndex: 16283
{

	// Fields
	private UIHudCSShopTeammateWeaponInfoItemView m_View; // 0xB0
	private Player m_OwnerPlayer; // 0xB8
	private Dictionary<UISprite, uint> m_AsyncLoadUIAtlasTickets; // 0xC0

	// Methods

	// RVA: 0x1CFC234 Offset: 0x1CFC234 VA: 0x1CFC234 Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x1CFC28C Offset: 0x1CFC28C VA: 0x1CFC28C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1CFC400 Offset: 0x1CFC400 VA: 0x1CFC400 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x1CFC4C8 Offset: 0x1CFC4C8 VA: 0x1CFC4C8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1CFC56C Offset: 0x1CFC56C VA: 0x1CFC56C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1CFC7B4 Offset: 0x1CFC7B4 VA: 0x1CFC7B4 Slot: 56
	protected virtual void OnInventoryEquipmentStateChanged(uint param0, uint playerID) { }

	// RVA: 0x1CFBEAC Offset: 0x1CFBEAC VA: 0x1CFBEAC
	public void SetData(HMGPJFPFGNN playerID) { }

	// RVA: 0x1CFC92C Offset: 0x1CFC92C VA: 0x1CFC92C
	private void RefreshEquipment() { }

	// RVA: 0x1CFCDDC Offset: 0x1CFCDDC VA: 0x1CFCDDC
	private void SetWeaponIcon(LLKBKJNHFAO weapon, bool isFirstWeapon, bool usePrimarayIcon) { }

	// RVA: 0x1CFCFC4 Offset: 0x1CFCFC4 VA: 0x1CFCFC4
	private void RealSetWeaponIcon(LLKBKJNHFAO weapon, UISprite sprite) { }

	// RVA: 0x1CFD2D0 Offset: 0x1CFD2D0 VA: 0x1CFD2D0
	private void SetWeaponLevel(LLKBKJNHFAO weapon, GameObject QualityMark1, GameObject QualityMark2, GameObject QualityMark3, GameObject GoGradeLv1, GameObject GoGradeLv2, GameObject GoGradeLv3) { }

	// RVA: 0x1CFD740 Offset: 0x1CFD740 VA: 0x1CFD740
	private void SetLevelEffect(LLKBKJNHFAO weapon, UISprite GoldEffectBG) { }

	// RVA: 0x1CFD8E8 Offset: 0x1CFD8E8 VA: 0x1CFD8E8
	public void .ctor() { }

	// RVA: 0x1CFD9A0 Offset: 0x1CFD9A0 VA: 0x1CFD9A0
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x1CFD9A8 Offset: 0x1CFD9A8 VA: 0x1CFD9A8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1CFD9B0 Offset: 0x1CFD9B0 VA: 0x1CFD9B0
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x1CFD9B8 Offset: 0x1CFD9B8 VA: 0x1CFD9B8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
