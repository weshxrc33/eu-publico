// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UINewVaultClothItemController : UIEasyListItemController, IUINewVaultLovableItem // TypeDefIndex: 22836
{

	// Fields
	protected UIStandardItemMAXBController m_standardItemCtrl; // 0xC8
	protected UINewVaultCommonItemView m_View; // 0xD0
	protected UINewVaultItemViewData m_data; // 0xD8
	private UINewVaultController m_UINewVaultController; // 0xE0
	private FrontEndPreviewComponent_NewVault m_FrontEndPreviewComponent; // 0xE8
	private AvatarWardrobeData m_clothWardrobe; // 0xF0
	private InventoryClothSeriesInfo m_curClothSeriesInfo; // 0xF8
	private Item m_curProtoItem; // 0x100
	private CSSharedItemData m_curCSSharedItemData; // 0x108
	private UIModelInventory m_ModelInventory; // 0x110
	private UIModelAvatar m_ModelAvatar; // 0x118
	private UIModelTailor m_ModelTailor; // 0x120
	private UIModelNewVault m_ModelNewVault; // 0x128
	private bool m_IsItemABReady; // 0x130
	private bool m_IsInvalid; // 0x131
	private bool m_IsInvalidForAvatar; // 0x132
	private bool m_IsInvalidForSpecialAvatar; // 0x133
	private bool m_SkipClothesForAvatar; // 0x134
	private bool m_IsInvalidForTailor; // 0x135
	private GameObject m_FistGetEffect; // 0x138
	private GameObject m_LoveNode; // 0x140
	private GameObject m_LoveNodeVFX; // 0x148

	// Methods

	// RVA: 0x3CC2A58 Offset: 0x3CC2A58 VA: 0x3CC2A58
	public UINewVaultItemViewData GetData() { }

	// RVA: 0x3CC2AB8 Offset: 0x3CC2AB8 VA: 0x3CC2AB8
	public static ResourceID GetResourceID() { }

	// RVA: 0x3CC2B64 Offset: 0x3CC2B64 VA: 0x3CC2B64 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3CC31B0 Offset: 0x3CC31B0 VA: 0x3CC31B0
	public void SetFrontEndPreviewComponent(FrontEndPreviewComponent_NewVault comp) { }

	// RVA: 0x3CC32EC Offset: 0x3CC32EC VA: 0x3CC32EC Slot: 60
	public override void OnItemBtnUnSelect() { }

	// RVA: 0x3CC349C Offset: 0x3CC349C VA: 0x3CC349C
	public void OnlyShowPreviewItem(bool needRefreshAvatar = true) { }

	// RVA: 0x3CC3CD4 Offset: 0x3CC3CD4 VA: 0x3CC3CD4 Slot: 59
	public override void OnItemBtnSelect() { }

	// RVA: 0x3CC4974 Offset: 0x3CC4974 VA: 0x3CC4974
	private void PreviewClothWithoutEquip(AvatarWardrobeData cloth) { }

	// RVA: 0x3CC3BC8 Offset: 0x3CC3BC8 VA: 0x3CC3BC8
	private void ClickDefaultClothStyle() { }

	// RVA: 0x3CC37B8 Offset: 0x3CC37B8 VA: 0x3CC37B8
	private void UpdateLocalAvatarCloth(List<uint> checkOptionalIds) { }

	// RVA: 0x3CC5130 Offset: 0x3CC5130 VA: 0x3CC5130
	private void OnSeriesItemChangeIndex(uint seriesId, int seriesIndex) { }

	// RVA: 0x3CC52DC Offset: 0x3CC52DC VA: 0x3CC52DC Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3CC48F0 Offset: 0x3CC48F0 VA: 0x3CC48F0
	private AvatarWardrobeData CurrentClothWardrobe() { }

	// RVA: 0x3CC5E50 Offset: 0x3CC5E50 VA: 0x3CC5E50
	public void RefreshEquipState() { }

	// RVA: 0x3CC5064 Offset: 0x3CC5064 VA: 0x3CC5064
	public void RefreshNewGetState() { }

	// RVA: 0x3CC5FC4 Offset: 0x3CC5FC4 VA: 0x3CC5FC4 Slot: 64
	public void RefreshIsLoved(bool playVFX = false) { }

	// RVA: 0x3CC46E8 Offset: 0x3CC46E8 VA: 0x3CC46E8
	public void SetFirstGetEffectActive(bool active) { }

	// RVA: 0x3CC5B3C Offset: 0x3CC5B3C VA: 0x3CC5B3C
	public void SetLoveNodeActive(bool active) { }

	// RVA: 0x3CC5D94 Offset: 0x3CC5D94 VA: 0x3CC5D94
	public void SetLoveNodeVFXActive(bool active) { }

	// RVA: 0x3CC4530 Offset: 0x3CC4530 VA: 0x3CC4530
	private void BatchRemoveNewGet() { }

	// RVA: 0x3CC6104 Offset: 0x3CC6104 VA: 0x3CC6104
	public void .ctor() { }

	// RVA: 0x3CC610C Offset: 0x3CC610C VA: 0x3CC610C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3CC6114 Offset: 0x3CC6114 VA: 0x3CC6114
	public void <>iFixBaseProxy_OnItemBtnUnSelect() { }

	// RVA: 0x3CC611C Offset: 0x3CC611C VA: 0x3CC611C
	public void <>iFixBaseProxy_OnItemBtnSelect() { }
}
