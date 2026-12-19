// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWeaponSkinMenuThirdItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 23866
{

	// Fields
	protected UIWeaponSkinMenuThirdItemView m_View; // 0xC8
	private UIModelInventory m_ModelInventory; // 0xD0
	private UIModelCollection m_ModelCollection; // 0xD8
	private UIModelEvoPass m_ModelEvoPass; // 0xE0
	private UIModelWeaponSkinUpgrader m_ModelWeaponSkinUpgrader; // 0xE8
	private UIModelWeaponSkinCustom m_ModelWeaponSkinCustom; // 0xF0
	private UIModelClan m_ModelClan; // 0xF8
	private object m_Data; // 0x100
	private bool m_IsABReady; // 0x108
	private bool m_IsIconAbReady; // 0x109
	private ResourceID m_LastResourseId; // 0x10C
	private uint m_ItemIconGrey; // 0x110
	private GameObject m_GODiscolorItem; // 0x118
	private UIModelRandomCollection m_ModelRandomCollection; // 0x120

	// Properties
	private CollectionBaseInfo m_DataAsCollectionBaseInfo { get; }
	protected WeaponSkinBaseInfo m_DataAsWeaponSkinBaseInfo { get; }
	public uint WeaponSkinId { get; }
	public UIWidget GuideWidget { get; }
	public UIButton GuideButton { get; }
	protected virtual bool ShowIconDownloadIndicator { get; }

	// Methods

	// RVA: 0x416AC0C Offset: 0x416AC0C VA: 0x416AC0C
	private CollectionBaseInfo get_m_DataAsCollectionBaseInfo() { }

	// RVA: 0x416ACD4 Offset: 0x416ACD4 VA: 0x416ACD4
	protected WeaponSkinBaseInfo get_m_DataAsWeaponSkinBaseInfo() { }

	// RVA: 0x416AD9C Offset: 0x416AD9C VA: 0x416AD9C
	public uint get_WeaponSkinId() { }

	// RVA: 0x416AF50 Offset: 0x416AF50 VA: 0x416AF50
	public UIWidget get_GuideWidget() { }

	// RVA: 0x416AFB8 Offset: 0x416AFB8 VA: 0x416AFB8
	public UIButton get_GuideButton() { }

	// RVA: 0x416B020 Offset: 0x416B020 VA: 0x416B020
	public void RefreshMultiSelectEquipState() { }

	// RVA: 0x416B7BC Offset: 0x416B7BC VA: 0x416B7BC
	public static ResourceID GetResourceID() { }

	// RVA: 0x416B868 Offset: 0x416B868 VA: 0x416B868 Slot: 53
	protected override ResourceID GetResID() { }

	// RVA: 0x416B8C4 Offset: 0x416B8C4 VA: 0x416B8C4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x416BFB8 Offset: 0x416BFB8 VA: 0x416BFB8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x416C1C8 Offset: 0x416C1C8 VA: 0x416C1C8
	private void RefreshNewTipsEffect(bool flag) { }

	// RVA: 0x416C244 Offset: 0x416C244 VA: 0x416C244
	public void DisableDiscoloration(UISprite spr) { }

	// RVA: 0x416C3E0 Offset: 0x416C3E0 VA: 0x416C3E0 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x416ED10 Offset: 0x416ED10 VA: 0x416ED10 Slot: 66
	protected virtual void RefreshEquipmentState() { }

	// RVA: 0x416F328 Offset: 0x416F328 VA: 0x416F328 Slot: 67
	protected virtual bool get_ShowIconDownloadIndicator() { }

	// RVA: 0x416DE70 Offset: 0x416DE70 VA: 0x416DE70
	private void SetWeaponShowIcon(UIUtils.SpriteScaleType scaleType) { }

	// RVA: 0x416F390 Offset: 0x416F390 VA: 0x416F390
	private void DisColorDataSet(UISprite tempspr, DiscolorationCollectionData DisData) { }

	// RVA: 0x416DCB4 Offset: 0x416DCB4 VA: 0x416DCB4
	private void RefreshChangeWeaponStatIcon(uint skinId) { }

	// RVA: 0x416F804 Offset: 0x416F804 VA: 0x416F804
	private void OnItemDownloadUpdate() { }

	// RVA: 0x416F8F0 Offset: 0x416F8F0 VA: 0x416F8F0 Slot: 68
	protected virtual void OnItemUpdate(UiCollectionCommonUpdateContext ctx) { }

	// RVA: 0x416FE9C Offset: 0x416FE9C VA: 0x416FE9C Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x4170084 Offset: 0x4170084 VA: 0x4170084 Slot: 69
	protected virtual void OnWeaponSkinSelected() { }

	// RVA: 0x4170610 Offset: 0x4170610 VA: 0x4170610 Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x41706AC Offset: 0x41706AC VA: 0x41706AC Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4170824 Offset: 0x4170824 VA: 0x4170824 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x41708B0 Offset: 0x41708B0 VA: 0x41708B0
	private void OnClickGoToMallWeapon() { }

	// RVA: 0x4170B7C Offset: 0x4170B7C VA: 0x4170B7C
	private void OnCustomLockMaskClick() { }

	// RVA: 0x4170C64 Offset: 0x4170C64 VA: 0x4170C64
	public bool IsCustomWeaponUnLock() { }

	// RVA: 0x4170E38 Offset: 0x4170E38 VA: 0x4170E38
	public void .ctor() { }

	// RVA: 0x4170EC0 Offset: 0x4170EC0 VA: 0x4170EC0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4170EC8 Offset: 0x4170EC8 VA: 0x4170EC8
	public ResourceID <>iFixBaseProxy_GetResID() { }

	// RVA: 0x4170F44 Offset: 0x4170F44 VA: 0x4170F44
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x4170F4C Offset: 0x4170F4C VA: 0x4170F4C
	public void <>iFixBaseProxy_OnItemBtnSelect() { }

	// RVA: 0x4170F54 Offset: 0x4170F54 VA: 0x4170F54
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 23865
{

	// Fields
	public UIWeaponSkinMenuThirdItemController <>4__this; // 0x10
	public UISprite tempspr; // 0x18
	public DiscolorationCollectionData DisData; // 0x20

	// Methods

	// RVA: 0x416F388 Offset: 0x416F388 VA: 0x416F388
	public void .ctor() { }

	// RVA: 0x4170F5C Offset: 0x4170F5C VA: 0x4170F5C
	internal void <SetWeaponShowIcon>b__0() { }

	// RVA: 0x4170F7C Offset: 0x4170F7C VA: 0x4170F7C
	internal void <SetWeaponShowIcon>b__1() { }
}
