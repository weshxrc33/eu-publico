// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWeaponSkinMenuSecondItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 23864
{

	// Fields
	protected UIWeaponSkinMenuSecondItemView m_View; // 0xC8
	protected object m_Data; // 0xD0
	private UIModelCollection m_ModelCollection; // 0xD8
	private UIModelEvoPass m_ModelEvoPass; // 0xE0
	private UIModelWeaponSkinCustom m_ModelWeaponSkinCustom; // 0xE8
	private ResourceID m_LastSetSprite; // 0xF0
	private bool m_IconIsReady; // 0xF4
	private bool m_NeedSelectNextTabItem; // 0xF5
	private int m_SpriteWidth; // 0xF8
	private int m_SpriteHeight; // 0xFC

	// Methods

	// RVA: 0x41683B8 Offset: 0x41683B8 VA: 0x41683B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x4168464 Offset: 0x4168464 VA: 0x4168464 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x41684C0 Offset: 0x41684C0 VA: 0x41684C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x416891C Offset: 0x416891C VA: 0x416891C
	private void RefreshRedTips(bool flag) { }

	// RVA: 0x4168998 Offset: 0x4168998 VA: 0x4168998 Slot: 66
	protected virtual void OnRefreshRed() { }

	// RVA: 0x4168BC0 Offset: 0x4168BC0 VA: 0x4168BC0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4168D58 Offset: 0x4168D58 VA: 0x4168D58
	private void OnRefreshIcon(uint id) { }

	// RVA: 0x4168EA4 Offset: 0x4168EA4 VA: 0x4168EA4 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x4169068 Offset: 0x4169068 VA: 0x4169068 Slot: 67
	protected virtual void RefreshSecondGridIcon(uint weaponId) { }

	// RVA: 0x416A178 Offset: 0x416A178 VA: 0x416A178
	private void SetSpecialSpriteSize(UISprite sprite, uint id) { }

	// RVA: 0x4169F34 Offset: 0x4169F34 VA: 0x4169F34
	private void RefreshMultiSelectSpriteWithSpecialWeapon(UISprite spriteUI, ResourceID default_icon, UIUtils.SpriteScaleType scaleType, WeaponSkinBaseInfo weaponSkinInfo) { }

	// RVA: 0x416669C Offset: 0x416669C VA: 0x416669C
	public void NeedSelectNextTabItem(bool need) { }

	// RVA: 0x416A228 Offset: 0x416A228 VA: 0x416A228 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x416A2C4 Offset: 0x416A2C4 VA: 0x416A2C4 Slot: 68
	protected virtual List<WeaponSkinBaseInfo> GetWeaponSkins(uint weaponID) { }

	// RVA: 0x416A338 Offset: 0x416A338 VA: 0x416A338 Slot: 69
	protected virtual uint GetEquippedSkinID(uint weaponID) { }

	// RVA: 0x416A488 Offset: 0x416A488 VA: 0x416A488 Slot: 70
	protected virtual bool IsMultiSelectOpen(uint weaponID) { }

	// RVA: 0x416A554 Offset: 0x416A554 VA: 0x416A554 Slot: 71
	protected virtual bool IsCustomRandomSelectOpen(uint weaponID) { }

	// RVA: 0x416A620 Offset: 0x416A620 VA: 0x416A620 Slot: 72
	protected virtual void OnWeaponSelected() { }

	// RVA: 0x416A800 Offset: 0x416A800 VA: 0x416A800 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x416A880 Offset: 0x416A880 VA: 0x416A880 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x416AA68 Offset: 0x416AA68 VA: 0x416AA68 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x416AAF4 Offset: 0x416AAF4 VA: 0x416AAF4
	public void .ctor() { }

	// RVA: 0x416AB70 Offset: 0x416AB70 VA: 0x416AB70
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x416ABEC Offset: 0x416ABEC VA: 0x416ABEC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x416ABF4 Offset: 0x416ABF4 VA: 0x416ABF4
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x416ABFC Offset: 0x416ABFC VA: 0x416ABFC
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x416AC04 Offset: 0x416AC04 VA: 0x416AC04
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}
