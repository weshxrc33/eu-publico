// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudCSShopTeammateWeaponInfoItemV2Controller : UIBaseController // TypeDefIndex: 16285
{

	// Fields
	private UIHudCSShopTeammateWeaponInfoItemV2View m_View; // 0xB0
	private Player m_OwnerPlayer; // 0xB8
	private uint m_PrimaryWeapon1AsyncLoadUIAtlasTicket; // 0xC0
	private uint m_PrimaryWeapon2AsyncLoadUIAtlasTicket; // 0xC4
	private LLKBKJNHFAO m_Weapon1; // 0xC8
	private LLKBKJNHFAO m_Weapon2; // 0xD0

	// Methods

	// RVA: 0x1CFD9C0 Offset: 0x1CFD9C0 VA: 0x1CFD9C0 Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x1CFDA18 Offset: 0x1CFDA18 VA: 0x1CFDA18 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1CFDB8C Offset: 0x1CFDB8C VA: 0x1CFDB8C Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x1CFDE2C Offset: 0x1CFDE2C VA: 0x1CFDE2C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1CFDED8 Offset: 0x1CFDED8 VA: 0x1CFDED8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1CFDFCC Offset: 0x1CFDFCC VA: 0x1CFDFCC
	private void OnTeammateCoinChange(int value) { }

	// RVA: 0x1CFE1B4 Offset: 0x1CFE1B4 VA: 0x1CFE1B4
	private void OnReinforceRefresh(uint uniqueID) { }

	// RVA: 0x1CFE368 Offset: 0x1CFE368 VA: 0x1CFE368 Slot: 56
	protected virtual void OnInventoryEquipmentStateChanged(uint param0, uint playerID) { }

	// RVA: 0x1CFEC6C Offset: 0x1CFEC6C VA: 0x1CFEC6C
	private void OnWeaponChanged(uint playerID) { }

	// RVA: 0x1CFEDDC Offset: 0x1CFEDDC VA: 0x1CFEDDC
	public void SetData(HMGPJFPFGNN playerID) { }

	// RVA: 0x1CFE02C Offset: 0x1CFE02C VA: 0x1CFE02C
	private void RefreshCoin() { }

	// RVA: 0x1CFE4E0 Offset: 0x1CFE4E0 VA: 0x1CFE4E0
	private void RefreshEquipment() { }

	// RVA: 0x1CFF08C Offset: 0x1CFF08C VA: 0x1CFF08C
	private void SetWeaponIcon(LLKBKJNHFAO weapon, bool isFirstWeapon, bool usePrimarayIcon) { }

	// RVA: 0x1CFF2E0 Offset: 0x1CFF2E0 VA: 0x1CFF2E0
	private void RealSetWeaponIcon(LLKBKJNHFAO weapon, UISprite sprite) { }

	// RVA: 0x1CFF620 Offset: 0x1CFF620 VA: 0x1CFF620
	private void SetWeaponLevel(LLKBKJNHFAO weapon, GameObject QualityMark1, GameObject QualityMark2, GameObject QualityMark3, GameObject GoGradeLv1, GameObject GoGradeLv2, GameObject GoGradeLv3, UISprite AwakenIcon) { }

	// RVA: 0x1CFFB40 Offset: 0x1CFFB40 VA: 0x1CFFB40
	private void SetLevelEffect(LLKBKJNHFAO weapon, UISprite GoldEffectBG) { }

	// RVA: 0x1CFE270 Offset: 0x1CFE270 VA: 0x1CFE270
	private void SetWeaponReinforce(LLKBKJNHFAO weapon, GameObject reinforceSprite) { }

	// RVA: 0x1CFFCF0 Offset: 0x1CFFCF0 VA: 0x1CFFCF0
	public void .ctor() { }

	// RVA: 0x1CFFD78 Offset: 0x1CFFD78 VA: 0x1CFFD78
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x1CFFD80 Offset: 0x1CFFD80 VA: 0x1CFFD80
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1CFFD88 Offset: 0x1CFFD88 VA: 0x1CFFD88
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x1CFFD90 Offset: 0x1CFFD90 VA: 0x1CFFD90
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass19_0 // TypeDefIndex: 16284
{

	// Fields
	public UISprite sprite; // 0x10
	public Vector3 weaponSpriteScale; // 0x18

	// Methods

	// RVA: 0x1CFFCA8 Offset: 0x1CFFCA8 VA: 0x1CFFCA8
	public void .ctor() { }

	// RVA: 0x1CFFD98 Offset: 0x1CFFD98 VA: 0x1CFFD98
	internal void <RealSetWeaponIcon>b__0() { }
}
