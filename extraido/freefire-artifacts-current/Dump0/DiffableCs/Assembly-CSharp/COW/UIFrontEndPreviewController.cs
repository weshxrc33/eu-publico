// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFrontEndPreviewController : UIBaseController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 24231
{

	// Fields
	public const uint ITEMCLOTHFEMALEMIN = 203000578;
	public const uint ITEMCLOTHFEMALEMAX = 203999999;
	public const uint ITEMCLOTHMALEMIN = 211000343;
	public const uint ITEMCLOTHMALEMAX = 211999999;
	private const string DEFAULTWEBSHOWSPRITENAME = "UI_Icon_PreviewWebview";
	private const string TREASUREBOXPROBABILITYSPRITENAME = "UI_Qualifying_Details_icon";
	private const string PREVIEW_CLICK_KEY_BATTLE_CARD_STATE_SWITCH = "BattleCardStateSwitch";
	private const string PREVIEW_CLICK_KEY_BACKPACK_SWITCH = "BackpackSwitch";
	private const string PREVIEW_CLICK_KEY_WEAPON_AVATAR_SWITCH = "WeaponAvatarSwitch";
	private const string PREVIEW_CLICK_KEY_PLAY_VIDEO = "PlayVideo";
	private Dictionary<uint, uint> m_PreviewTypeToClickType; // 0xB0
	private FrontEndPreviewComponent m_FrontEndPreviewComponent; // 0xB8
	private GameObject m_GachaEvoGunModel; // 0xC0
	private Vector3 m_GachaEvoGunRotation; // 0xC8
	private bool m_GachaEvoGunWaitingForEntrance; // 0xD4
	private Coroutine m_GachaEvoGunRotateCoroutine; // 0xD8
	private FrontEndPreviewUIConfigData m_FrontEndPreviewUIConfigData; // 0xE0
	private FrontEndPreviewConfigData m_FrontEndPreviewConfigData; // 0xE8
	private List<UIFrontEndPreviewUIComponentBaseController> m_UIFrontEndPreviewUIComponentBaseControllers; // 0xF0
	private UIFrontEndPreviewItemDescBaseController m_UIFrontEndPreviewItemDescBaseController; // 0xF8
	private UIFrontEndPreviewBundlePreviewBaseController m_UIFrontEndPreviewBundlePreviewBaseController; // 0x100
	private UIFrontEndPreviewWeaponPropertyPanelBaseController m_UIFrontEndPreviewWeaponPropertyPanelBaseController; // 0x108
	private UIFrontEndPreviewVehicleSkinScorePropertyPanelBaseController m_UIFrontEndPreviewVehicleSkinPropertyPanelBaseController; // 0x110
	private UIFrontEndPreviewWeaponSkinUpgradeBaseController m_UIFrontEndPreviewWeaponSkinUpgradeBaseController; // 0x118
	private UIFrontEndPreviewAvatarTransformLevelController m_UIFrontEndPreviewAvatarTransformBaseController; // 0x120
	private UIFrontEndPreviewWeaponChangeSkinController m_UIFrontEndPreviewWeaponChangeSkinBaseController; // 0x128
	private UIFrontEndPreviewBackpackLevelBaseController m_UIFrontEndPreviewBackpackLevelBaseController; // 0x130
	private UIFrontEndPreviewHairStyleLevelBaseController m_UIFrontEndPreviewHairStyleLevelBaseController; // 0x138
	private FrontEndPreviewDetailSkillInfoPanelBaseController m_UIFrontEndPreviewDetailSkillInfoPanelBaseController; // 0x140
	private UIFrontEndPreviewWeaponProgressBarBaseController m_UIFrontEndPreviewWeaponProgressBarBaseController; // 0x148
	private UIFrontEndPreviewTailorClothUpgradeBaseController m_UIFrontEndPreviewTailorClothUpgradeController; // 0x150
	private UIFrontEndPreviewVirtualBrandLinkBaseController m_UIFrontEndPreviewVirtualBrandLinkController; // 0x158
	private UIFrontEndPreviewEvoAccessBaseController m_UIFrontEndPreviewEvoAccessController; // 0x160
	private UIFrontEndPreviewSpecialBundleLinkBaseController m_UIFrontEndPreviewSpecialBundleLinkController; // 0x168
	private UIFrontEndPreviewOrangePlusWeaponBubbleBaseController m_UIFrontEndPreviewOrangePlusWeaponBubbleBaseController; // 0x170
	private UIFrontEndPreviewPrivilegeEffectBaseController m_UIFrontEndPreviewPrivilegeEffectBaseController; // 0x178
	private UIFrontEndPreviewAvatarProfileLinkBaseController m_UIFrontEndPreviewAvatarLinkController; // 0x180
	private Nullable<int> m_QuickMessageLinkPanelDepth; // 0x188
	private UIFrontEndPreviewQuickMessageLinkBaseController m_UIFrontEndPreviewQuickMessageLinkController; // 0x190
	private UIFrontEndPreviewRankCallsignLinkBaseController m_UIFrontEndPreviewRankCallsignLinkController; // 0x198
	private UIFrontEndPreviewSkillEffectsBaseController m_UIFrontEndPreviewSkillEffectsController; // 0x1A0
	private UIFrontEndPreviewPrivilegeCarouselBaseController m_UIFrontEndPreviewPrivilegeCarouselController; // 0x1A8
	private UIFrontEndPreviewLaunchTagBaseController m_UIFrontEndPreviewLaunchTagController; // 0x1B0
	private UIFrontEndPreviewUpgradableCallSignController m_UpgradableCallSignController; // 0x1B8
	private UIFrontendpreviewCollectionCustomBaseController m_UIFrontEndPreviewCollectionCustomController; // 0x1C0
	private UIFrontEndPreviewCollectionOnTrialBaseController m_UIFrontEndPreviewCollectionOnTrialController; // 0x1C8
	private UIFrontEndPreviewBooyahPassPreviewBaseController m_UIFrontEndPreviewBooyahPassPreviewController; // 0x1D0
	private UIModelPreviewWebShow m_ModelPreviewWebShow; // 0x1D8
	private UIFrontEndPreviewController.PropertyType m_PropertyType; // 0x1E0
	private UIFrontEndPreviewView m_View; // 0x1E8
	private UIClickMask m_ClickMask; // 0x1F0
	private uint m_CurrentItemID; // 0x1F8
	private uint m_ShowItemID; // 0x1FC
	private FrontendPreviewType m_UiType; // 0x200
	private string m_WishListSource; // 0x208
	private int m_PanelWidth; // 0x210
	[CompilerGenerated]
	private bool <IsShowOwned>k__BackingField; // 0x214
	private UIRoot m_UIRoot; // 0x218
	private UIFrontEndPreviewController.SwitchType m_Swithtype; // 0x220
	private UIFrontEndPreviewController.BackpackSwithType m_BackSwithType; // 0x224
	[CompilerGenerated]
	private float <ModelPosX>k__BackingField; // 0x228
	[CompilerGenerated]
	private float <ModelPosY>k__BackingField; // 0x22C
	[CompilerGenerated]
	private bool <MagnifierState>k__BackingField; // 0x230
	[CompilerGenerated]
	private bool <ClothEffectShowState>k__BackingField; // 0x231
	private const float m_RotateRate = 0.5;
	private Coroutine m_Cor; // 0x238
	private UIWeaponKillNotificationItemController m_KillNotification; // 0x240
	private GameObject m_HiddenVFX; // 0x248
	private uint m_WeaponScoreOpen; // 0x250
	private const uint AVATARNAMECOLOR = 285147322;
	private UIModelMall m_ModelMall; // 0x258
	private UIModelVirtualBrand m_ModedlVirtualBrand; // 0x260
	private UIModelWishList m_ModelWishList; // 0x268
	private UIModelInventory m_ModelInventory; // 0x270
	private UIModelHyperBook m_ModelHyperBook; // 0x278
	private UIModelGoPos m_ModelGoPos; // 0x280
	private UIModelEvoPass m_ModelEvoPass; // 0x288
	private UIModelIPCollab m_ModelIPCollab; // 0x290
	private UIModelCollectionCustom m_ModelCollectionCustom; // 0x298
	private UIModelUser m_ModelUser; // 0x2A0
	private bool m_SkillEffectIPCollabHandled; // 0x2A8
	private bool m_IsSpecialBundleLinkVisible; // 0x2A9
	private bool m_TreasureBoxOpenState; // 0x2AA
	private uint m_TreasureBoxID; // 0x2AC
	private uint m_InGameBonusID; // 0x2B0
	private bool m_CollectionBag; // 0x2B4
	private bool m_RefreshBundleTab; // 0x2B5
	private ItemStateInWishList m_WishListNodeState; // 0x2B8
	private string m_CurrentItemName; // 0x2C0
	private Dictionary<int, Transform> m_AnchorToParentDic; // 0x2C8
	private uint m_DelayShowKillNotify; // 0x2D0
	private UIHUDFeedbackItemBaseController m_KillNotifyCtrl; // 0x2D8
	private Coroutine m_ShowKillNotifyDelayCor; // 0x2E0
	private Vector3 m_OriginalIconGridPos; // 0x2E8
	private Vector3 m_DefaultIconGridPos; // 0x2F4
	private Action m_ShareAction; // 0x300
	private Coroutine m_WishListBubbleHideCoroutine; // 0x308

	// Properties
	private UIFrontEndPreviewItemDescBaseController UIFrontEndPreviewItemDescBaseController { get; }
	private UIFrontEndPreviewBundlePreviewBaseController UIFrontEndPreviewBundlePreviewBaseController { get; }
	private UIFrontEndPreviewWeaponPropertyPanelBaseController UIFrontEndPreviewWeaponPropertyPanelBaseController { get; }
	private UIFrontEndPreviewVehicleSkinScorePropertyPanelBaseController UIFrontEndPreviewVehicleSkinPropertyPanelBaseController { get; }
	private UIFrontEndPreviewWeaponSkinUpgradeBaseController UIFrontEndPreviewWeaponSkinUpgradeBaseController { get; }
	private UIFrontEndPreviewAvatarTransformLevelController UIFrontEndPreviewAvatarTransformBaseController { get; }
	private UIFrontEndPreviewWeaponChangeSkinController UIFrontEndPreviewWeaponChangeSkinBaseController { get; }
	private UIFrontEndPreviewBackpackLevelBaseController UIFrontEndPreviewBackpackLevelBaseController { get; }
	private UIFrontEndPreviewHairStyleLevelBaseController UIFrontEndPreviewHairStyleLevelBaseController { get; }
	private FrontEndPreviewDetailSkillInfoPanelBaseController UIFrontEndPreviewDetailSkillInfoPanelBaseController { get; }
	private UIFrontEndPreviewWeaponProgressBarBaseController UIFrontEndPreviewWeaponProgressBarBaseController { get; }
	private UIFrontEndPreviewTailorClothUpgradeBaseController UIFrontEndPreviewTailorClothUpgradeController { get; }
	private UIFrontEndPreviewVirtualBrandLinkBaseController UIFrontEndPreviewVirtualBrandLinkController { get; }
	private UIFrontEndPreviewEvoAccessBaseController UIFrontEndPreviewEvoAccessController { get; }
	private UIFrontEndPreviewSpecialBundleLinkBaseController UIFrontEndPreviewSpecialBundleLinkController { get; }
	private UIFrontEndPreviewOrangePlusWeaponBubbleBaseController UIFrontEndPreviewOrangePlusWeaponBubbleController { get; }
	private UIFrontEndPreviewPrivilegeEffectBaseController UIFrontEndPreviewPrivilegeEffectBaseController { get; }
	private UIFrontEndPreviewAvatarProfileLinkBaseController UIFrontEndPreviewAvatarLinkController { get; }
	private UIFrontEndPreviewQuickMessageLinkBaseController UIFrontEndPreviewQuickMessageLinkController { get; }
	private UIFrontEndPreviewRankCallsignLinkBaseController UIFrontEndPreviewRankCallsignLinkController { get; }
	private UIFrontEndPreviewSkillEffectsBaseController UIFrontendPreviewSkillEffectsController { get; }
	private UIFrontEndPreviewPrivilegeCarouselBaseController UIFrontEndPreviewPrivilegeCarouselController { get; }
	private UIFrontEndPreviewLaunchTagBaseController UIFrontEndPreviewLaunchTagController { get; }
	private UIFrontendpreviewCollectionCustomBaseController UIFrontEndPreviewCollectionCustomController { get; }
	private UIFrontEndPreviewCollectionOnTrialBaseController UIFrontEndPreviewCollectionOnTrialController { get; }
	private UIFrontEndPreviewBooyahPassPreviewBaseController UIFrontEndPreviewBooyahPassPreviewController { get; }
	public UIFrontEndPreviewView View { get; }
	public uint CurrentItemID { get; set; }
	public uint ShowItemID { get; set; }
	public FrontendPreviewType FrontendPreviewType { get; }
	public bool IsShowOwned { get; set; }
	public UIFrontEndPreviewController.BackpackSwithType BackSwithType { get; }
	public float ModelPosX { get; set; }
	public float ModelPosY { get; set; }
	public bool MagnifierState { get; set; }
	public bool ClothEffectShowState { get; set; }
	private UIWeaponKillNotificationItemController KillNotification { get; }

	// Methods

	// RVA: 0x42F9528 Offset: 0x42F9528 VA: 0x42F9528
	private UIFrontEndPreviewItemDescBaseController get_UIFrontEndPreviewItemDescBaseController() { }

	// RVA: 0x42F9A68 Offset: 0x42F9A68 VA: 0x42F9A68
	private UIFrontEndPreviewBundlePreviewBaseController get_UIFrontEndPreviewBundlePreviewBaseController() { }

	// RVA: 0x42F9E34 Offset: 0x42F9E34 VA: 0x42F9E34
	private UIFrontEndPreviewWeaponPropertyPanelBaseController get_UIFrontEndPreviewWeaponPropertyPanelBaseController() { }

	// RVA: 0x42FA1C8 Offset: 0x42FA1C8 VA: 0x42FA1C8
	private UIFrontEndPreviewVehicleSkinScorePropertyPanelBaseController get_UIFrontEndPreviewVehicleSkinPropertyPanelBaseController() { }

	// RVA: 0x42FA5B4 Offset: 0x42FA5B4 VA: 0x42FA5B4
	private UIFrontEndPreviewWeaponSkinUpgradeBaseController get_UIFrontEndPreviewWeaponSkinUpgradeBaseController() { }

	// RVA: 0x42FA894 Offset: 0x42FA894 VA: 0x42FA894
	private UIFrontEndPreviewAvatarTransformLevelController get_UIFrontEndPreviewAvatarTransformBaseController() { }

	// RVA: 0x42FAAB8 Offset: 0x42FAAB8 VA: 0x42FAAB8
	private UIFrontEndPreviewWeaponChangeSkinController get_UIFrontEndPreviewWeaponChangeSkinBaseController() { }

	// RVA: 0x42FACE0 Offset: 0x42FACE0 VA: 0x42FACE0
	private bool HasWeaponChangeSkinDataForCurrentItem() { }

	// RVA: 0x42FAE34 Offset: 0x42FAE34 VA: 0x42FAE34
	private UIFrontEndPreviewBackpackLevelBaseController get_UIFrontEndPreviewBackpackLevelBaseController() { }

	// RVA: 0x42FB190 Offset: 0x42FB190 VA: 0x42FB190
	private UIFrontEndPreviewHairStyleLevelBaseController get_UIFrontEndPreviewHairStyleLevelBaseController() { }

	// RVA: 0x42FB48C Offset: 0x42FB48C VA: 0x42FB48C
	private FrontEndPreviewDetailSkillInfoPanelBaseController get_UIFrontEndPreviewDetailSkillInfoPanelBaseController() { }

	// RVA: 0x42FB7FC Offset: 0x42FB7FC VA: 0x42FB7FC
	private UIFrontEndPreviewWeaponProgressBarBaseController get_UIFrontEndPreviewWeaponProgressBarBaseController() { }

	// RVA: 0x42FBA88 Offset: 0x42FBA88 VA: 0x42FBA88
	private UIFrontEndPreviewTailorClothUpgradeBaseController get_UIFrontEndPreviewTailorClothUpgradeController() { }

	// RVA: 0x42FBDCC Offset: 0x42FBDCC VA: 0x42FBDCC
	private UIFrontEndPreviewVirtualBrandLinkBaseController get_UIFrontEndPreviewVirtualBrandLinkController() { }

	// RVA: 0x42FC108 Offset: 0x42FC108 VA: 0x42FC108
	private UIFrontEndPreviewEvoAccessBaseController get_UIFrontEndPreviewEvoAccessController() { }

	// RVA: 0x42FC454 Offset: 0x42FC454 VA: 0x42FC454
	private UIFrontEndPreviewSpecialBundleLinkBaseController get_UIFrontEndPreviewSpecialBundleLinkController() { }

	// RVA: 0x42FC790 Offset: 0x42FC790 VA: 0x42FC790
	private UIFrontEndPreviewOrangePlusWeaponBubbleBaseController get_UIFrontEndPreviewOrangePlusWeaponBubbleController() { }

	// RVA: 0x42FCA1C Offset: 0x42FCA1C VA: 0x42FCA1C
	private UIFrontEndPreviewPrivilegeEffectBaseController get_UIFrontEndPreviewPrivilegeEffectBaseController() { }

	// RVA: 0x42FCCE0 Offset: 0x42FCCE0 VA: 0x42FCCE0
	private UIFrontEndPreviewAvatarProfileLinkBaseController get_UIFrontEndPreviewAvatarLinkController() { }

	// RVA: 0x42FD01C Offset: 0x42FD01C VA: 0x42FD01C
	public void SetQuickMessageLinkPanelDepth(int depth) { }

	// RVA: 0x42FD154 Offset: 0x42FD154 VA: 0x42FD154
	private UIFrontEndPreviewQuickMessageLinkBaseController get_UIFrontEndPreviewQuickMessageLinkController() { }

	// RVA: 0x42FD430 Offset: 0x42FD430 VA: 0x42FD430
	private UIFrontEndPreviewRankCallsignLinkBaseController get_UIFrontEndPreviewRankCallsignLinkController() { }

	// RVA: 0x42FD76C Offset: 0x42FD76C VA: 0x42FD76C
	private UIFrontEndPreviewSkillEffectsBaseController get_UIFrontendPreviewSkillEffectsController() { }

	// RVA: 0x42FD9F8 Offset: 0x42FD9F8 VA: 0x42FD9F8
	private UIFrontEndPreviewPrivilegeCarouselBaseController get_UIFrontEndPreviewPrivilegeCarouselController() { }

	// RVA: 0x42FDD34 Offset: 0x42FDD34 VA: 0x42FDD34
	private UIFrontEndPreviewLaunchTagBaseController get_UIFrontEndPreviewLaunchTagController() { }

	// RVA: 0x42FDFC0 Offset: 0x42FDFC0 VA: 0x42FDFC0
	private UIFrontendpreviewCollectionCustomBaseController get_UIFrontEndPreviewCollectionCustomController() { }

	// RVA: 0x42FE24C Offset: 0x42FE24C VA: 0x42FE24C
	private UIFrontEndPreviewCollectionOnTrialBaseController get_UIFrontEndPreviewCollectionOnTrialController() { }

	// RVA: 0x42FE4D8 Offset: 0x42FE4D8 VA: 0x42FE4D8
	private UIFrontEndPreviewBooyahPassPreviewBaseController get_UIFrontEndPreviewBooyahPassPreviewController() { }

	// RVA: 0x42FE7C8 Offset: 0x42FE7C8 VA: 0x42FE7C8
	public UIFrontEndPreviewView get_View() { }

	// RVA: 0x42FADDC Offset: 0x42FADDC VA: 0x42FADDC
	public uint get_CurrentItemID() { }

	// RVA: 0x42FE820 Offset: 0x42FE820 VA: 0x42FE820
	public void set_CurrentItemID(uint value) { }

	// RVA: 0x42FE9FC Offset: 0x42FE9FC VA: 0x42FE9FC
	public uint get_ShowItemID() { }

	// RVA: 0x42FEA54 Offset: 0x42FEA54 VA: 0x42FEA54
	public void set_ShowItemID(uint value) { }

	// RVA: 0x42FEBDC Offset: 0x42FEBDC VA: 0x42FEBDC
	public FrontendPreviewType get_FrontendPreviewType() { }

	[CompilerGenerated]
	// RVA: 0x42FEC3C Offset: 0x42FEC3C VA: 0x42FEC3C
	public bool get_IsShowOwned() { }

	[CompilerGenerated]
	// RVA: 0x42FEC44 Offset: 0x42FEC44 VA: 0x42FEC44
	private void set_IsShowOwned(bool value) { }

	// RVA: 0x42FEC4C Offset: 0x42FEC4C VA: 0x42FEC4C
	public UIFrontEndPreviewController.BackpackSwithType get_BackSwithType() { }

	[CompilerGenerated]
	// RVA: 0x42FECA4 Offset: 0x42FECA4 VA: 0x42FECA4
	public float get_ModelPosX() { }

	[CompilerGenerated]
	// RVA: 0x42FECAC Offset: 0x42FECAC VA: 0x42FECAC
	private void set_ModelPosX(float value) { }

	[CompilerGenerated]
	// RVA: 0x42FECB4 Offset: 0x42FECB4 VA: 0x42FECB4
	public float get_ModelPosY() { }

	[CompilerGenerated]
	// RVA: 0x42FECBC Offset: 0x42FECBC VA: 0x42FECBC
	private void set_ModelPosY(float value) { }

	[CompilerGenerated]
	// RVA: 0x42FECC4 Offset: 0x42FECC4 VA: 0x42FECC4
	public bool get_MagnifierState() { }

	[CompilerGenerated]
	// RVA: 0x42FECCC Offset: 0x42FECCC VA: 0x42FECCC
	private void set_MagnifierState(bool value) { }

	[CompilerGenerated]
	// RVA: 0x42FECD4 Offset: 0x42FECD4 VA: 0x42FECD4
	public bool get_ClothEffectShowState() { }

	[CompilerGenerated]
	// RVA: 0x42FECDC Offset: 0x42FECDC VA: 0x42FECDC
	private void set_ClothEffectShowState(bool value) { }

	// RVA: 0x42FECE4 Offset: 0x42FECE4 VA: 0x42FECE4
	private UIWeaponKillNotificationItemController get_KillNotification() { }

	// RVA: 0x42FEE44 Offset: 0x42FEE44 VA: 0x42FEE44
	public Transform GetKillNotifyContainer() { }

	// RVA: 0x42FEEAC Offset: 0x42FEEAC VA: 0x42FEEAC
	public Transform GetAnnouncementContainer() { }

	// RVA: 0x42FEF14 Offset: 0x42FEF14 VA: 0x42FEF14
	public object GetAnnouncementCtrl() { }

	// RVA: 0x42FEF74 Offset: 0x42FEF74 VA: 0x42FEF74
	public static ResourceID GetResourceID() { }

	// RVA: 0x42FF020 Offset: 0x42FF020 VA: 0x42FF020 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x42FFF8C Offset: 0x42FFF8C VA: 0x42FFF8C
	private void InitView() { }

	// RVA: 0x4300428 Offset: 0x4300428 VA: 0x4300428
	public void SetShowUIContainerVisible(bool visible) { }

	// RVA: 0x430052C Offset: 0x430052C VA: 0x430052C
	public void SetUIType(FrontendPreviewType eFrontendUIType, FrontEndPreviewComponent frontEndPreviewComponent) { }

	// RVA: 0x43007AC Offset: 0x43007AC VA: 0x43007AC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4300938 Offset: 0x4300938 VA: 0x4300938
	public void CloseItemDesc() { }

	[IDTag(1)]
	// RVA: 0x43009B0 Offset: 0x43009B0 VA: 0x43009B0
	public void OnTreasureBoxProbabilityClick() { }

	[IDTag(0)]
	// RVA: 0x4300A20 Offset: 0x4300A20 VA: 0x4300A20
	public void OnTreasureBoxProbabilityClick(Vector3 anchorPosition) { }

	// RVA: 0x4301048 Offset: 0x4301048 VA: 0x4301048
	private void OnInGameBonusProbabilityClick() { }

	// RVA: 0x4301148 Offset: 0x4301148 VA: 0x4301148
	public void SetTreasureBoxID(uint id) { }

	// RVA: 0x4301298 Offset: 0x4301298 VA: 0x4301298
	public void SetInGameBonusID(uint itemId) { }

	// RVA: 0x4300D04 Offset: 0x4300D04 VA: 0x4300D04
	private void ShowTreasureBoxProbabilityTips(CSGetTreasureBoxPRRes probability, Vector3 anchorPosition) { }

	// RVA: 0x43017B0 Offset: 0x43017B0 VA: 0x43017B0
	private void ShowInGameBonusProbabilityTips(CSGetInGameBonusPRRes probability) { }

	// RVA: 0x4300834 Offset: 0x4300834 VA: 0x4300834
	public void ClearCoroutineAndDelayCall() { }

	// RVA: 0x4301BF0 Offset: 0x4301BF0 VA: 0x4301BF0
	public void SetBackpackSwitchVisible(bool flag) { }

	// RVA: 0x4301DFC Offset: 0x4301DFC VA: 0x4301DFC
	public void ClearBackpck() { }

	// RVA: 0x4301E74 Offset: 0x4301E74 VA: 0x4301E74
	private void OnupdateScrollview() { }

	// RVA: 0x4301F74 Offset: 0x4301F74 VA: 0x4301F74
	private void OnWeaponSkinTimelineRefresh() { }

	// RVA: 0x4301FDC Offset: 0x4301FDC VA: 0x4301FDC
	public void OnHyperBookHiddenPageDescUpdate(string name, string desc) { }

	// RVA: 0x4302128 Offset: 0x4302128 VA: 0x4302128
	private void OnWeaponSkinAnimFinish(bool flag, bool flag1) { }

	// RVA: 0x4302878 Offset: 0x4302878 VA: 0x4302878
	public void SetGachaEvoGunWeaponRotation(GameObject model, WeaponSkinData skinData, bool skipAnim) { }

	// RVA: 0x4302AC8 Offset: 0x4302AC8 VA: 0x4302AC8
	public bool TryGetGachaEvoGunWeaponRotation(GameObject model, out Quaternion rotation) { }

	// RVA: 0x4302278 Offset: 0x4302278 VA: 0x4302278
	public void FinishGachaEvoGunEntrance(bool immediate = false) { }

	// RVA: 0x4302C94 Offset: 0x4302C94 VA: 0x4302C94
	public void StopGachaEvoGunRotation() { }

	// RVA: 0x4301B30 Offset: 0x4301B30 VA: 0x4301B30
	private void ClearGachaEvoGunRotation() { }

	// RVA: 0x4302D18 Offset: 0x4302D18 VA: 0x4302D18
	public void SetWeaponSkinUpgradeLevel(bool isMaxLv) { }

	// RVA: 0x4302E10 Offset: 0x4302E10 VA: 0x4302E10
	private void OnBtnZoomClick() { }

	// RVA: 0x43036D0 Offset: 0x43036D0 VA: 0x43036D0
	private void OnPlayBtnClick() { }

	// RVA: 0x43039AC Offset: 0x43039AC VA: 0x43039AC
	public void OnWishListNodeClick() { }

	// RVA: 0x4304398 Offset: 0x4304398 VA: 0x4304398
	public void SetWishListSource(string source) { }

	// RVA: 0x430411C Offset: 0x430411C VA: 0x430411C
	private string GetWishListSource() { }

	// RVA: 0x4300C14 Offset: 0x4300C14 VA: 0x4300C14
	private void LogPreviewButtonClick(string buttonName) { }

	// RVA: 0x4304408 Offset: 0x4304408 VA: 0x4304408
	private bool IsCurrentItemBackpackCollection() { }

	// RVA: 0x43035F8 Offset: 0x43035F8 VA: 0x43035F8
	private bool IsBackpackCollectionItem(uint itemID) { }

	// RVA: 0x43044A4 Offset: 0x43044A4 VA: 0x43044A4
	private bool IsInNewVaultNavigation() { }

	// RVA: 0x43045B4 Offset: 0x43045B4 VA: 0x43045B4
	private bool NeedHidePreviewWebGuideBtn() { }

	// RVA: 0x430460C Offset: 0x430460C VA: 0x430460C
	private void OnGotoWishListBubbleClick() { }

	// RVA: 0x4304220 Offset: 0x4304220 VA: 0x4304220
	private void ShowWishListBubble() { }

	// RVA: 0x4304AC8 Offset: 0x4304AC8 VA: 0x4304AC8
	private void HideWishListBubbleUIFX() { }

	// RVA: 0x43047E8 Offset: 0x43047E8 VA: 0x43047E8
	private void PlayUIFXAnimation(bool isShow, Action onComplete) { }

	[IteratorStateMachine]
	// RVA: 0x4304BB4 Offset: 0x4304BB4 VA: 0x4304BB4
	private IEnumerator WaitForAnimationComplete(Animation animation, string clipName, Action onComplete) { }

	[IteratorStateMachine]
	// RVA: 0x43049FC Offset: 0x43049FC VA: 0x43049FC
	private IEnumerator HideWishListBubbleAfterDelay(float delay) { }

	// RVA: 0x430497C Offset: 0x430497C VA: 0x430497C
	private void StopWishListBubbleHideCoroutine() { }

	// RVA: 0x4304CB0 Offset: 0x4304CB0 VA: 0x4304CB0
	private void HideWishListBubbleImmediately() { }

	// RVA: 0x4304D68 Offset: 0x4304D68 VA: 0x4304D68
	private void HideAvatarTransformLevelForNonTransformer(CSSharedItemData itemData) { }

	// RVA: 0x4304EFC Offset: 0x4304EFC VA: 0x4304EFC
	private void OnNewBieSimilarItemGotoBtnClick() { }

	// RVA: 0x430526C Offset: 0x430526C VA: 0x430526C
	private void OnChangeBattleCardUIStateBtnClick() { }

	// RVA: 0x4303590 Offset: 0x4303590 VA: 0x4303590
	public bool CheckAbReadyWhenClick() { }

	// RVA: 0x43053F8 Offset: 0x43053F8 VA: 0x43053F8
	private void OnBtnZoomWithCamera() { }

	// RVA: 0x4305564 Offset: 0x4305564 VA: 0x4305564
	private void OnBtnMagnifierClick() { }

	// RVA: 0x4305970 Offset: 0x4305970 VA: 0x4305970
	public void ExternalClickBtnMagnifier() { }

	// RVA: 0x4305A04 Offset: 0x4305A04 VA: 0x4305A04
	private void OnClothEffectBtnClick() { }

	// RVA: 0x43058DC Offset: 0x43058DC VA: 0x43058DC
	public void SetMagnifierState(bool zoom) { }

	// RVA: 0x4305C34 Offset: 0x4305C34 VA: 0x4305C34
	public void ForceSetMagniferStateAndCameraMove(bool state) { }

	// RVA: 0x4305BA0 Offset: 0x4305BA0 VA: 0x4305BA0
	public void SetClothEffectShowState(bool show) { }

	// RVA: 0x4305CB8 Offset: 0x4305CB8 VA: 0x4305CB8
	public void ShowBackpackWithAvatar() { }

	// RVA: 0x4306798 Offset: 0x4306798 VA: 0x4306798
	private void OnbackpckBtnSwitchClick() { }

	// RVA: 0x43069AC Offset: 0x43069AC VA: 0x43069AC
	private void OnBtnSwitchClick() { }

	// RVA: 0x43081A0 Offset: 0x43081A0 VA: 0x43081A0
	public void RefreshNotificationState() { }

	// RVA: 0x43082E4 Offset: 0x43082E4 VA: 0x43082E4
	public void TryShowShowKillNotifyAfterCgShow(bool needSkipKillNotify = false) { }

	// RVA: 0x430253C Offset: 0x430253C VA: 0x430253C
	public void ShowKillNotify(bool showNotify, bool needCombine = false, bool NeedSkipKillNotify = false) { }

	[IteratorStateMachine]
	// RVA: 0x43083D4 Offset: 0x43083D4 VA: 0x43083D4
	private IEnumerator ShowKillNotifyDelay(WeaponSkinData lData, bool showNotify, bool needCombine = false) { }

	// RVA: 0x43084C8 Offset: 0x43084C8 VA: 0x43084C8
	public void OnBtnNotificationClick() { }

	// RVA: 0x4308570 Offset: 0x4308570 VA: 0x4308570
	public void ClickDefaultAvatarTransform() { }

	// RVA: 0x4308640 Offset: 0x4308640 VA: 0x4308640
	public void ClickPreviewWeaponChangeSkin() { }

	// RVA: 0x430873C Offset: 0x430873C VA: 0x430873C
	public void ClickDefaultBackPack() { }

	// RVA: 0x4308810 Offset: 0x4308810 VA: 0x4308810
	public void ClickDefaultHairStyle(bool forceCreate = false) { }

	// RVA: 0x4308904 Offset: 0x4308904 VA: 0x4308904
	public void ClickDefaultEpicClothStyle() { }

	// RVA: 0x43089D8 Offset: 0x43089D8 VA: 0x43089D8
	public bool ProcessHairStyleWhenOptionalDownloadNotify() { }

	// RVA: 0x4308B00 Offset: 0x4308B00 VA: 0x4308B00
	public void SetCommonPanel(UIWidget previewBorder) { }

	// RVA: 0x430A308 Offset: 0x430A308 VA: 0x430A308
	public void SetCollecionBag(bool flag) { }

	// RVA: 0x42FFEE4 Offset: 0x42FFEE4 VA: 0x42FFEE4
	public void InitTreaboxOpenState() { }

	// RVA: 0x430A370 Offset: 0x430A370 VA: 0x430A370
	public void RefreshTreasureBox() { }

	// RVA: 0x430A3D0 Offset: 0x430A3D0 VA: 0x430A3D0
	private void ShowNonInlineTreasureBoxProbabilityButton() { }

	// RVA: 0x4301438 Offset: 0x4301438 VA: 0x4301438
	public void SetTreasureBoxProbabilityState(bool show, bool useBundleTitleLayout = true) { }

	// RVA: 0x430A4C4 Offset: 0x430A4C4 VA: 0x430A4C4
	public void SetSpecialData(string name, string desc, bool flag) { }

	// RVA: 0x430A944 Offset: 0x430A944 VA: 0x430A944
	public void RefreshAvatarTransformLevelUI() { }

	// RVA: 0x4307AC4 Offset: 0x4307AC4 VA: 0x4307AC4
	public void RefreshWeaponChangeSkinUI() { }

	// RVA: 0x430AB38 Offset: 0x430AB38 VA: 0x430AB38
	public void RefreshBackPackLevelUI() { }

	// RVA: 0x430ACA4 Offset: 0x430ACA4 VA: 0x430ACA4
	public bool RefreshAvatarTransformLevel(int index) { }

	// RVA: 0x430AE78 Offset: 0x430AE78 VA: 0x430AE78
	public bool RefreshBackPackLevel(ECollectionLevel level) { }

	// RVA: 0x430AEF0 Offset: 0x430AEF0 VA: 0x430AEF0
	public void CloseUIExceptMagn() { }

	// RVA: 0x430BFEC Offset: 0x430BFEC VA: 0x430BFEC
	public void SetRightIconGridHide() { }

	// RVA: 0x430C1B0 Offset: 0x430C1B0 VA: 0x430C1B0
	public void CloseAllUI() { }

	// RVA: 0x430D3B8 Offset: 0x430D3B8 VA: 0x430D3B8
	public void SetItemData(uint id) { }

	// RVA: 0x430DDA8 Offset: 0x430DDA8 VA: 0x430DDA8
	public void SetNewQuaityIcon(uint id) { }

	[IDTag(1)]
	// RVA: 0x430DE34 Offset: 0x430DE34 VA: 0x430DE34
	public void SetNewQuaitySpIcon(EInventory.AwardType type) { }

	[IDTag(0)]
	// RVA: 0x430DEC0 Offset: 0x430DEC0 VA: 0x430DEC0
	public void SetNewQuaitySpIcon(ESpecialItemWithoutDataType type) { }

	// RVA: 0x430DF4C Offset: 0x430DF4C VA: 0x430DF4C
	public void RefreshBundlePreviewTab(List<BaseItemInfo> list, CSSharedItemDataManager.ItemType type, bool showbundleTitle, bool isOwned, bool showPreviewScrollView = true, bool isHideBundleTips = false, uint clothesSetID = 0) { }

	// RVA: 0x430E51C Offset: 0x430E51C VA: 0x430E51C
	public void SetRefreshBundleFlag(bool flag) { }

	// RVA: 0x430E57C Offset: 0x430E57C VA: 0x430E57C
	public void RefreshCratePreviewTab(List<BaseItemInfo> list) { }

	// RVA: 0x430E654 Offset: 0x430E654 VA: 0x430E654
	public void ReRearrangePreviewTab() { }

	// RVA: 0x430D44C Offset: 0x430D44C VA: 0x430D44C
	public void SetOriginal() { }

	// RVA: 0x430E6DC Offset: 0x430E6DC VA: 0x430E6DC
	public void ResetUI() { }

	// RVA: 0x430F0D0 Offset: 0x430F0D0 VA: 0x430F0D0
	private void OnPvpToggleClick() { }

	// RVA: 0x430F404 Offset: 0x430F404 VA: 0x430F404
	private void OnPveToggleClick() { }

	// RVA: 0x430F164 Offset: 0x430F164 VA: 0x430F164
	private void ShowPropertyContainer(bool isVisible, UIFrontEndPreviewController.PropertyType pType) { }

	// RVA: 0x430F5A4 Offset: 0x430F5A4 VA: 0x430F5A4
	private void ShowPropertyLeftContainer(bool isVisible, UIFrontEndPreviewController.PropertyType pType) { }

	// RVA: 0x430F6B0 Offset: 0x430F6B0 VA: 0x430F6B0
	public Vector2 GetItemDescWorldPos() { }

	// RVA: 0x430F738 Offset: 0x430F738 VA: 0x430F738
	public float GetBoostCameraPosX() { }

	// RVA: 0x430FA4C Offset: 0x430FA4C VA: 0x430FA4C
	public void DisVisbleIconTableInfo() { }

	// RVA: 0x430FAB0 Offset: 0x430FAB0 VA: 0x430FAB0
	public void RefreshItemDesc(uint itemid) { }

	// RVA: 0x430DB00 Offset: 0x430DB00 VA: 0x430DB00
	public void RefreshItemView() { }

	// RVA: 0x430FB8C Offset: 0x430FB8C VA: 0x430FB8C
	public void RefreshPrivilegeContainerForTailorUpgrade(uint previewItemID) { }

	// RVA: 0x4302060 Offset: 0x4302060 VA: 0x4302060
	public void SetItemDesc(string name, string description) { }

	// RVA: 0x430FC7C Offset: 0x430FC7C VA: 0x430FC7C
	public void DisplayWeaponPropertyScore(bool show) { }

	// RVA: 0x4307CA0 Offset: 0x4307CA0 VA: 0x4307CA0
	public void RefreshWeaponPropertyScore(uint itemid) { }

	// RVA: 0x430FF1C Offset: 0x430FF1C VA: 0x430FF1C
	public void RefreshVehicleSkinPropertyScore(uint itemid) { }

	// RVA: 0x430FFF4 Offset: 0x430FFF4 VA: 0x430FFF4
	public void SetPropertyContainerVisible(bool isVisible) { }

	// RVA: 0x430F498 Offset: 0x430F498 VA: 0x430F498
	public bool SetWeaponPvpPropertyScoreVisble(bool isVisible) { }

	// RVA: 0x430FD9C Offset: 0x430FD9C VA: 0x430FD9C
	public void SetWeaponSkinUpgradeLevelVisble(bool isVisible) { }

	// RVA: 0x430BD24 Offset: 0x430BD24 VA: 0x430BD24
	public void SetLegendClothPrivilegeCarouselVisible(bool isVisible) { }

	// RVA: 0x430CB70 Offset: 0x430CB70 VA: 0x430CB70
	public void SetTailorClothUpgradeLevelVisble(bool isVisble) { }

	// RVA: 0x430CCB8 Offset: 0x430CCB8 VA: 0x430CCB8
	public void SetTailorClothTagVisible(bool isVisble) { }

	// RVA: 0x430CDD0 Offset: 0x430CDD0 VA: 0x430CDD0
	public void SetTokenExchangeVisible(bool isVisble) { }

	// RVA: 0x430CEE8 Offset: 0x430CEE8 VA: 0x430CEE8
	public void SetHyperBookVisible(bool isVisble) { }

	// RVA: 0x4310084 Offset: 0x4310084 VA: 0x4310084
	public void SetSkillEffectsChangeBtnVisble(bool isVisble) { }

	// RVA: 0x43101C0 Offset: 0x43101C0 VA: 0x43101C0
	public void SetBooyahPassPreviewVisible(bool isVisble) { }

	// RVA: 0x430D230 Offset: 0x430D230 VA: 0x430D230
	public void SetBooyahPassLinkVisible(bool isVisble) { }

	// RVA: 0x430D000 Offset: 0x430D000 VA: 0x430D000
	public void SetIPCollabVisible(bool isVisble) { }

	// RVA: 0x430D118 Offset: 0x430D118 VA: 0x430D118
	public void SetRankYearChestVisible(bool isVisble) { }

	// RVA: 0x431035C Offset: 0x431035C VA: 0x431035C
	public void SetTailorUpgradeLevel(bool isRecommend) { }

	// RVA: 0x4310474 Offset: 0x4310474 VA: 0x4310474
	public void SetBackPackLevelVisble(bool isVisble) { }

	// RVA: 0x4310644 Offset: 0x4310644 VA: 0x4310644
	public void SetHairStyleLevelVisble(bool isVisble) { }

	// RVA: 0x43107A4 Offset: 0x43107A4 VA: 0x43107A4
	public void SetEpicClothStyleIconVisble(bool isVisble) { }

	// RVA: 0x43108E8 Offset: 0x43108E8 VA: 0x43108E8
	public void SetMagnifierBtnVisble(bool isVisble) { }

	// RVA: 0x4310A1C Offset: 0x4310A1C VA: 0x4310A1C
	public void SetClothEffectTriggerBtnVisble(bool isVisble) { }

	// RVA: 0x43065D0 Offset: 0x43065D0 VA: 0x43065D0
	public void SetVerticalPreviewBtnVisble(bool isVisble, uint itemID, UIFrontEndPreviewController.BackpackSwithType backpackSwithType) { }

	// RVA: 0x4310C14 Offset: 0x4310C14 VA: 0x4310C14
	public void SetSkillVisble(bool isVisble) { }

	// RVA: 0x4310D64 Offset: 0x4310D64 VA: 0x4310D64
	public void SetAlignmentVisble(bool show) { }

	// RVA: 0x430BC54 Offset: 0x430BC54 VA: 0x430BC54
	public void SetLaunchTagVisble(bool show) { }

	// RVA: 0x4310EB4 Offset: 0x4310EB4 VA: 0x4310EB4
	public void RefreshLaunchTag(uint itemID) { }

	// RVA: -1 Offset: -1
	private void RefreshViewData<DataType>(List<DataType> dataList, bool needResort = true, uint clothesSetID = 0) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79D70E8 Offset: 0x79D70E8 VA: 0x79D70E8
	|-UIFrontEndPreviewController.RefreshViewData<object>
	|
	|-RVA: 0x79D719C Offset: 0x79D719C VA: 0x79D719C
	|-UIFrontEndPreviewController.RefreshViewData<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x4310FBC Offset: 0x4310FBC VA: 0x4310FBC Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x43110FC Offset: 0x43110FC VA: 0x43110FC Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x4307FA4 Offset: 0x4307FA4 VA: 0x4307FA4
	public void SetSwithBtnVisble(bool need_show, UIFrontEndPreviewController.SwitchType type = 0) { }

	// RVA: 0x430807C Offset: 0x430807C VA: 0x430807C
	public void SetNotificationBtnVisble(bool need_show, bool needCombine = false) { }

	// RVA: 0x431116C Offset: 0x431116C VA: 0x431116C
	public void SetKillNotifyContainerVisble(bool show) { }

	// RVA: 0x4311294 Offset: 0x4311294 VA: 0x4311294
	public void HideWeaponAnnouncement() { }

	// RVA: 0x4311364 Offset: 0x4311364 VA: 0x4311364
	public void HideKillNotifyCtrl() { }

	// RVA: 0x4311450 Offset: 0x4311450 VA: 0x4311450
	public void RefreshPrivilegeGridVisble(bool isVisable) { }

	// RVA: 0x43114C0 Offset: 0x43114C0 VA: 0x43114C0
	public void ShowAvatarSkill(uint avatarID) { }

	// RVA: 0x4311740 Offset: 0x4311740 VA: 0x4311740
	public void ShowAvatarAlignment(uint avatarID) { }

	// RVA: 0x431179C Offset: 0x431179C VA: 0x431179C
	public void ShowPetSkill(uint petid) { }

	// RVA: 0x4311958 Offset: 0x4311958 VA: 0x4311958
	public void SetOptionalDownloadShow(bool show, DownloadInfoSpecific downloadInfo, bool isAvatar = false) { }

	// RVA: 0x43119F0 Offset: 0x43119F0 VA: 0x43119F0
	public void OnRecoverPreview() { }

	// RVA: 0x4311A68 Offset: 0x4311A68 VA: 0x4311A68
	public void RefreshWeaponProgressBar(BaseItemInfo itemInfo) { }

	// RVA: 0x43073F4 Offset: 0x43073F4 VA: 0x43073F4
	private void SwitchChange(UIFrontEndPreviewController.SwitchType type) { }

	// RVA: 0x4311AD8 Offset: 0x4311AD8 VA: 0x4311AD8
	public void SetWeaponProgressBarVisible(bool isVisible) { }

	// RVA: 0x4311B58 Offset: 0x4311B58 VA: 0x4311B58
	public void SetBattleCardClearUIBtnVisible(bool isVisible) { }

	// RVA: 0x4300730 Offset: 0x4300730 VA: 0x4300730
	public void ResetBackpackSwitch() { }

	// RVA: 0x4301C80 Offset: 0x4301C80 VA: 0x4301C80
	private void BackPackSwitchChange(UIFrontEndPreviewController.BackpackSwithType type, bool show) { }

	// RVA: 0x4311C3C Offset: 0x4311C3C VA: 0x4311C3C
	public void SetTweenEnabled(bool enabled) { }

	// RVA: 0x4305FDC Offset: 0x4305FDC VA: 0x4305FDC
	public void SetWishListNodeVisible(bool isVisible) { }

	// RVA: 0x4311D90 Offset: 0x4311D90 VA: 0x4311D90
	public void SetShareBtnVisible(bool isVisible, Action shareAction) { }

	// RVA: 0x4311E58 Offset: 0x4311E58 VA: 0x4311E58
	public void OnShareBtnClick() { }

	// RVA: 0x4311CF4 Offset: 0x4311CF4 VA: 0x4311CF4
	private void RequestWishValue() { }

	// RVA: 0x4311F10 Offset: 0x4311F10 VA: 0x4311F10
	public void RefreshWishListNodeByCurrentItem() { }

	// RVA: 0x431200C Offset: 0x431200C VA: 0x431200C
	private void SendWishListChangeToToBackend() { }

	// RVA: 0x4306428 Offset: 0x4306428 VA: 0x4306428
	public void SetZoomBtnVisible(bool showzoomspr, bool showplayspr = true, bool ForceOverwrite = false) { }

	// RVA: 0x431268C Offset: 0x431268C VA: 0x431268C
	public void SetPlayBtnVisible(bool isShow, bool isFlight = false) { }

	// RVA: 0x431206C Offset: 0x431206C VA: 0x431206C
	private void RefreshZoomBtnSpriteByCurrentItem() { }

	// RVA: 0x4312744 Offset: 0x4312744 VA: 0x4312744
	public void SetZoomWithCameraBtnVisible(bool isShow, string spriteName = "") { }

	// RVA: 0x43128D8 Offset: 0x43128D8 VA: 0x43128D8
	public FrontEndPreviewUIConfigData GetUIConfigData() { }

	// RVA: 0x4312938 Offset: 0x4312938 VA: 0x4312938
	public void ShowWebGuideBtn(uint id) { }

	// RVA: 0x4312BC8 Offset: 0x4312BC8 VA: 0x4312BC8
	private void OnWebGuideBtnClick() { }

	// RVA: 0x4312E88 Offset: 0x4312E88 VA: 0x4312E88
	private void OnVerticalPreviewBtnClicked() { }

	// RVA: 0x430B740 Offset: 0x430B740 VA: 0x430B740
	public void SetPrivilegeEffectBtnVisible(bool visible) { }

	// RVA: 0x431346C Offset: 0x431346C VA: 0x431346C
	private uint GetTailorEffectivePrivilegeItemID(uint id) { }

	// RVA: 0x4313570 Offset: 0x4313570 VA: 0x4313570
	public void RefreshPrivilegeEffectBtn(uint itemId) { }

	// RVA: 0x4313710 Offset: 0x4313710 VA: 0x4313710
	public void RefreshLegendClothPrivilegeCarousel(uint itemId, int itemType) { }

	// RVA: 0x4310AD4 Offset: 0x4310AD4 VA: 0x4310AD4
	public bool IsNeedVerticalPreviewBtn(uint itemId, UIFrontEndPreviewController.BackpackSwithType backpackSwithType) { }

	// RVA: 0x430B9E8 Offset: 0x430B9E8 VA: 0x430B9E8
	public void SetWebGuideBtnShow(bool show) { }

	// RVA: 0x430BEA4 Offset: 0x430BEA4 VA: 0x430BEA4
	public void SetAvatarSkillInfoPanelShow(bool show) { }

	// RVA: 0x431391C Offset: 0x431391C VA: 0x431391C
	public bool GetTailorUpgradeLevelRecommandSelectState() { }

	// RVA: 0x43139F0 Offset: 0x43139F0 VA: 0x43139F0
	public void RefreshVirtualBrandLink(uint id) { }

	// RVA: 0x4313C94 Offset: 0x4313C94 VA: 0x4313C94
	public void RefreshEvoPass(uint id) { }

	// RVA: 0x430A5A8 Offset: 0x430A5A8 VA: 0x430A5A8
	public void RefreshUpgradableCallSign(uint id) { }

	// RVA: 0x4313F48 Offset: 0x4313F48 VA: 0x4313F48
	public void PlayRankCallsignSweepLight(int rankCnt) { }

	// RVA: 0x431403C Offset: 0x431403C VA: 0x431403C
	public Transform GetRankCallsignPointTopBody(int rankCnt) { }

	// RVA: 0x430DC34 Offset: 0x430DC34 VA: 0x430DC34
	public void RefreshRankCallsignLink(uint itemId) { }

	// RVA: 0x430BB4C Offset: 0x430BB4C VA: 0x430BB4C
	public void SetRankCallsignLinkVisible(bool visible) { }

	// RVA: 0x4314134 Offset: 0x4314134 VA: 0x4314134
	public void RefreshRankCallsignStagePreview(RankCallsignAwardDesc desc, bool isBanner) { }

	// RVA: 0x4314284 Offset: 0x4314284 VA: 0x4314284
	public void RefreshSpecialBundleLink(uint id) { }

	// RVA: 0x43078D8 Offset: 0x43078D8 VA: 0x43078D8
	public void RefreshCustomBtn(uint id) { }

	// RVA: 0x43075B8 Offset: 0x43075B8 VA: 0x43075B8
	public void RefreshTrialBtn(uint id) { }

	// RVA: 0x4314354 Offset: 0x4314354 VA: 0x4314354
	public void SetBrandLinkClickCallback(Action func) { }

	// RVA: 0x4313AFC Offset: 0x4313AFC VA: 0x4313AFC
	private bool CheckVirtualBrandNeedMoveUp(uint id, uint checkCondition) { }

	// RVA: 0x43143CC Offset: 0x43143CC VA: 0x43143CC
	public void HideItemDesc() { }

	// RVA: 0x43144CC Offset: 0x43144CC VA: 0x43144CC
	public void HideWeaponProperty() { }

	// RVA: 0x43145CC Offset: 0x43145CC VA: 0x43145CC
	public void ShowItemDesc() { }

	// RVA: 0x43146CC Offset: 0x43146CC VA: 0x43146CC
	public void ShowWeaponProperty() { }

	// RVA: 0x43147CC Offset: 0x43147CC VA: 0x43147CC
	public void SetShowBackpackLevel() { }

	// RVA: 0x43148A8 Offset: 0x43148A8 VA: 0x43148A8
	public void SetHideBackpackLevel() { }

	// RVA: 0x4314984 Offset: 0x4314984 VA: 0x4314984
	public uint GetBackpackSelectLevel() { }

	// RVA: 0x430B880 Offset: 0x430B880 VA: 0x430B880
	public void SetVirtualBrandLinkVisible(bool visible) { }

	// RVA: 0x4313E00 Offset: 0x4313E00 VA: 0x4313E00
	public void SetEvoPassVisible(bool visible) { }

	// RVA: 0x430B900 Offset: 0x430B900 VA: 0x430B900
	public void SetSpecialBundleLinkVisible(bool visible) { }

	// RVA: 0x430BACC Offset: 0x430BACC VA: 0x430BACC
	public void SetQuickMessageLinkVisible(bool visible) { }

	// RVA: 0x4314A80 Offset: 0x4314A80 VA: 0x4314A80
	public void RefreshQuickMessageLink(uint itemId) { }

	// RVA: 0x4300398 Offset: 0x4300398 VA: 0x4300398
	private void SetIconGridOriginalPos(Vector3 pos) { }

	// RVA: 0x4314B74 Offset: 0x4314B74 VA: 0x4314B74
	public void RefreshUIWhenWeaponPropertyExpand(Vector3 pos) { }

	// RVA: 0x4314C38 Offset: 0x4314C38 VA: 0x4314C38
	public bool CheckIsBackPackCtrlActive() { }

	// RVA: 0x4314D20 Offset: 0x4314D20 VA: 0x4314D20
	public bool CheckIsWeaponChangeCtrlActive() { }

	// RVA: 0x4304E18 Offset: 0x4304E18 VA: 0x4304E18
	public bool CheckIsAvatarTransformLevelCtrlActive() { }

	// RVA: 0x4314E10 Offset: 0x4314E10 VA: 0x4314E10
	public bool CheckIsSkillEffectCtrlActive() { }

	// RVA: 0x4314F08 Offset: 0x4314F08 VA: 0x4314F08
	public void OnBooyahPassPreviewSmallItemClick() { }

	// RVA: 0x42F9884 Offset: 0x42F9884 VA: 0x42F9884
	public UIFrontEndPreviewItemDescBaseController GetPreviewItemDescBaseController() { }

	// RVA: 0x4315008 Offset: 0x4315008 VA: 0x4315008 Slot: 60
	public virtual bool IsCurrentUIPopWnd() { }

	// RVA: 0x42F9CC8 Offset: 0x42F9CC8 VA: 0x42F9CC8
	public UIFrontEndPreviewBundlePreviewBaseController GetBundlePreviewBaseController() { }

	// RVA: 0x42F9FE4 Offset: 0x42F9FE4 VA: 0x42F9FE4
	public UIFrontEndPreviewWeaponPropertyPanelBaseController GetWeaponPropertyPanelBaseController() { }

	// RVA: 0x42FA428 Offset: 0x42FA428 VA: 0x42FA428
	public UIFrontEndPreviewVehicleSkinScorePropertyPanelBaseController GetVehiclePropertyPanelBaseController() { }

	// RVA: 0x42FA764 Offset: 0x42FA764 VA: 0x42FA764
	public UIFrontEndPreviewWeaponSkinUpgradeBaseController GetWeaponSkinUpgradeBaseController() { }

	// RVA: 0x42FAFE4 Offset: 0x42FAFE4 VA: 0x42FAFE4
	public UIFrontEndPreviewBackpackLevelBaseController GetBackpackLevelBaseController() { }

	// RVA: 0x42FB340 Offset: 0x42FB340 VA: 0x42FB340
	public UIFrontEndPreviewHairStyleLevelBaseController GetHairStyleLevelBaseController() { }

	// RVA: 0x42FB6EC Offset: 0x42FB6EC VA: 0x42FB6EC
	public FrontEndPreviewDetailSkillInfoPanelBaseController GetDetailSkillInfoPanelBaseController() { }

	// RVA: 0x42FB9AC Offset: 0x42FB9AC VA: 0x42FB9AC
	public UIFrontEndPreviewWeaponProgressBarBaseController GetWeaponProgressBarBaseController() { }

	// RVA: 0x42FBCE8 Offset: 0x42FBCE8 VA: 0x42FBCE8
	public UIFrontEndPreviewTailorClothUpgradeBaseController GetTailorClothUpgradeBaseController() { }

	// RVA: 0x42FDC58 Offset: 0x42FDC58 VA: 0x42FDC58
	public UIFrontEndPreviewPrivilegeCarouselBaseController GetPrivilegeCarouselController() { }

	// RVA: 0x42FC02C Offset: 0x42FC02C VA: 0x42FC02C
	public UIFrontEndPreviewVirtualBrandLinkBaseController GetVirtualBrandLinkBaseController() { }

	// RVA: 0x42FC368 Offset: 0x42FC368 VA: 0x42FC368
	public UIFrontEndPreviewEvoAccessBaseController GetEvoAccessBaseController() { }

	// RVA: 0x42FC6B4 Offset: 0x42FC6B4 VA: 0x42FC6B4
	public UIFrontEndPreviewSpecialBundleLinkBaseController GetSpecialBundleLinkBaseController() { }

	// RVA: 0x42FC940 Offset: 0x42FC940 VA: 0x42FC940
	public UIFrontEndPreviewOrangePlusWeaponBubbleBaseController GetOrangePlusWeaponBubbleBaseController() { }

	// RVA: 0x42FCBF4 Offset: 0x42FCBF4 VA: 0x42FCBF4
	public UIFrontEndPreviewPrivilegeEffectBaseController GetPrivilegeEffectBaseController() { }

	// RVA: 0x42FCF40 Offset: 0x42FCF40 VA: 0x42FCF40
	public UIFrontEndPreviewAvatarProfileLinkBaseController GetAvatarProfileLinkBaseController() { }

	// RVA: 0x42FD354 Offset: 0x42FD354 VA: 0x42FD354
	public UIFrontEndPreviewQuickMessageLinkBaseController GetQuickMessageLinkBaseController() { }

	// RVA: 0x42FD690 Offset: 0x42FD690 VA: 0x42FD690
	public UIFrontEndPreviewRankCallsignLinkBaseController GetRankCallsignLinkBaseController() { }

	// RVA: 0x42FD91C Offset: 0x42FD91C VA: 0x42FD91C
	public UIFrontEndPreviewSkillEffectsBaseController GetSkillEffectsBaseController() { }

	// RVA: 0x42FDEE4 Offset: 0x42FDEE4 VA: 0x42FDEE4
	public UIFrontEndPreviewLaunchTagBaseController GetLaunchTagBaseController() { }

	// RVA: 0x42FE170 Offset: 0x42FE170 VA: 0x42FE170
	public UIFrontendpreviewCollectionCustomBaseController GetCollectionCustomBaseController() { }

	// RVA: 0x42FE3FC Offset: 0x42FE3FC VA: 0x42FE3FC
	public UIFrontEndPreviewCollectionOnTrialBaseController GetTrialBtnBaseController() { }

	// RVA: 0x42FE688 Offset: 0x42FE688 VA: 0x42FE688
	public UIFrontEndPreviewBooyahPassPreviewBaseController GetBooyahPassPreviewBaseController() { }

	// RVA: 0x4315080 Offset: 0x4315080 VA: 0x4315080
	public void CreatHiddenPageVFX(uint itemID) { }

	// RVA: 0x431582C Offset: 0x431582C VA: 0x431582C
	public void CloseHiddenPageVfxItem() { }

	// RVA: 0x4315934 Offset: 0x4315934 VA: 0x4315934
	public void OnShowPreviewById(CSSharedItemData itemData, BaseItemInfo itemInfo, ECollectionLevel level, List<BaseItemInfo> previewUIList, List<uint> preview3DList, bool isSpecial, bool isShowDescription = true, bool isShowOwned = true, bool showBundleScrollView = true, bool showBundleTitle = true, bool needResetUI = true, bool isHideIPTag = false, bool isHideBundleTips = false, bool skipWeaponAnim = false, bool needSkipKillNotify = false, bool isShowTailorUpgradeLevel = true, uint clothesSetID = 0, bool notShowAvatar = false) { }

	// RVA: 0x4317910 Offset: 0x4317910 VA: 0x4317910 Slot: 40
	public override void Hide() { }

	// RVA: 0x43179D0 Offset: 0x43179D0 VA: 0x43179D0 Slot: 39
	public override void Show() { }

	// RVA: 0x43169F4 Offset: 0x43169F4 VA: 0x43169F4
	private void SetCommonDescription(uint id) { }

	// RVA: 0x4316B94 Offset: 0x4316B94 VA: 0x4316B94
	private void ProcessTailorBundleUI(uint id, List<uint> preview3DList, bool isShowTailorUpgradeLevel = true) { }

	// RVA: 0x4316D08 Offset: 0x4316D08 VA: 0x4316D08
	public void Refresh2DPreviewUI(CSSharedItemData itemData) { }

	// RVA: 0x4306720 Offset: 0x4306720 VA: 0x4306720
	private void RefreshHyperBook(uint ItemId) { }

	// RVA: 0x43177D4 Offset: 0x43177D4 VA: 0x43177D4
	private void RefreshIPCollab(uint ItemId) { }

	// RVA: 0x4317A5C Offset: 0x4317A5C VA: 0x4317A5C
	private void SetTokenChannelShow(UIModelBigEvent.TokenTipsData data) { }

	// RVA: 0x4317620 Offset: 0x4317620 VA: 0x4317620
	private void RefreshPetUI(CSSharedItemData itemData) { }

	// RVA: 0x4317ACC Offset: 0x4317ACC VA: 0x4317ACC
	public void RefreshBoostAvatarUI(uint id, BoostState state) { }

	// RVA: 0x4317040 Offset: 0x4317040 VA: 0x4317040
	private void CheckEvoGunID(uint id, ECollectionLevel level) { }

	// RVA: 0x4317168 Offset: 0x4317168 VA: 0x4317168
	private void RefreshWeaponUI(CSSharedItemData itemData, BaseItemInfo itemInfo, ECollectionLevel level, bool skipWeaponAnim = false, bool needSkipKillNotify = false) { }

	// RVA: 0x4316ED8 Offset: 0x4316ED8 VA: 0x4316ED8
	private void ShowClothStyle(CSSharedItemData itemData) { }

	// RVA: 0x4316A64 Offset: 0x4316A64 VA: 0x4316A64
	private void RefreshJackpotUI(List<uint> preview3DList) { }

	// RVA: 0x4317BB8 Offset: 0x4317BB8 VA: 0x4317BB8
	public void OnShowAvatar(uint avatarID, List<uint> clothList, bool needClearUIData = false, bool needAddLobbyCloth = false, uint selectedClothID = 0, uint clothEffectItemID = 0) { }

	// RVA: 0x4317E18 Offset: 0x4317E18 VA: 0x4317E18
	private void RefreshClothEffectUI(uint clothEffectItemID) { }

	// RVA: 0x4317F48 Offset: 0x4317F48 VA: 0x4317F48
	public void OnShowVideo() { }

	// RVA: 0x4317FBC Offset: 0x4317FBC VA: 0x4317FBC
	public void OnClosePreview() { }

	// RVA: 0x4315388 Offset: 0x4315388 VA: 0x4315388
	public void ClearCahce(bool clearDesc = false, bool clearSpecialUI = true) { }

	// RVA: 0x4318090 Offset: 0x4318090 VA: 0x4318090 Slot: 58
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x43186AC Offset: 0x43186AC VA: 0x43186AC Slot: 59
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4318798 Offset: 0x4318798 VA: 0x4318798
	public void HideAvatarRotateTouchArea() { }

	// RVA: 0x4318874 Offset: 0x4318874 VA: 0x4318874
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4318A64 Offset: 0x4318A64 VA: 0x4318A64
	private void <OnInGameBonusProbabilityClick>b__196_0() { }

	[CompilerGenerated]
	// RVA: 0x4318AE0 Offset: 0x4318AE0 VA: 0x4318AE0
	private void <HideWishListBubbleUIFX>b__227_0() { }

	// RVA: 0x4318B18 Offset: 0x4318B18 VA: 0x4318B18
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4318B20 Offset: 0x4318B20 VA: 0x4318B20
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x4318B28 Offset: 0x4318B28 VA: 0x4318B28
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x4318B30 Offset: 0x4318B30 VA: 0x4318B30
	public void <>iFixBaseProxy_Show() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ProbabilityStyleType // TypeDefIndex: 24220
{

	// Fields
	public int value__; // 0x0
	public const UIFrontEndPreviewController.ProbabilityStyleType None = 0;
	public const UIFrontEndPreviewController.ProbabilityStyleType Default = 1;
	public const UIFrontEndPreviewController.ProbabilityStyleType TopRight = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SwitchType // TypeDefIndex: 24221
{

	// Fields
	public int value__; // 0x0
	public const UIFrontEndPreviewController.SwitchType Gun = 0;
	public const UIFrontEndPreviewController.SwitchType Person = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum BackpackSwithType // TypeDefIndex: 24222
{

	// Fields
	public int value__; // 0x0
	public const UIFrontEndPreviewController.BackpackSwithType Backpack = 0;
	public const UIFrontEndPreviewController.BackpackSwithType Person = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PropertyType // TypeDefIndex: 24223
{

	// Fields
	public int value__; // 0x0
	public const UIFrontEndPreviewController.PropertyType None = 0;
	public const UIFrontEndPreviewController.PropertyType Pve = 1;
	public const UIFrontEndPreviewController.PropertyType Pvp = 2;
	public const UIFrontEndPreviewController.PropertyType VehicleSkin = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SkillTipsType // TypeDefIndex: 24224
{

	// Fields
	public int value__; // 0x0
	public const UIFrontEndPreviewController.SkillTipsType IconOnly = 0;
	public const UIFrontEndPreviewController.SkillTipsType Detail = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass195_0 // TypeDefIndex: 24225
{

	// Fields
	public UIFrontEndPreviewController <>4__this; // 0x10
	public Vector3 anchorPosition; // 0x18

	// Methods

	// RVA: 0x431BA74 Offset: 0x431BA74 VA: 0x431BA74
	public void .ctor() { }

	// RVA: 0x431BA7C Offset: 0x431BA7C VA: 0x431BA7C
	internal void <OnTreasureBoxProbabilityClick>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass229_0 // TypeDefIndex: 24226
{

	// Fields
	public Animation animation; // 0x10
	public string clipName; // 0x18

	// Methods

	// RVA: 0x431BB10 Offset: 0x431BB10 VA: 0x431BB10
	public void .ctor() { }

	// RVA: 0x431BB18 Offset: 0x431BB18 VA: 0x431BB18
	internal bool <WaitForAnimationComplete>b__0() { }

	// RVA: 0x431BB3C Offset: 0x431BB3C VA: 0x431BB3C
	internal bool <WaitForAnimationComplete>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass250_0 // TypeDefIndex: 24227
{

	// Fields
	public UIFrontEndPreviewController <>4__this; // 0x10
	public WeaponSkinData lData; // 0x18
	public bool needCombine; // 0x20
	public bool showNotify; // 0x21

	// Methods

	// RVA: 0x431BB6C Offset: 0x431BB6C VA: 0x431BB6C
	public void .ctor() { }

	// RVA: 0x431BB74 Offset: 0x431BB74 VA: 0x431BB74
	internal void <ShowKillNotifyDelay>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <HideWishListBubbleAfterDelay>d__230 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24228
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float delay; // 0x20
	public UIFrontEndPreviewController <>4__this; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x431BBE0 Offset: 0x431BBE0 VA: 0x431BBE0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x431BC0C Offset: 0x431BC0C VA: 0x431BC0C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x431BC10 Offset: 0x431BC10 VA: 0x431BC10 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x431BE1C Offset: 0x431BE1C VA: 0x431BE1C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x431BE24 Offset: 0x431BE24 VA: 0x431BE24 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x431BE64 Offset: 0x431BE64 VA: 0x431BE64 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowKillNotifyDelay>d__250 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24229
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIFrontEndPreviewController <>4__this; // 0x20
	public WeaponSkinData lData; // 0x28
	public bool needCombine; // 0x30
	public bool showNotify; // 0x31
	private UIFrontEndPreviewController.<>c__DisplayClass250_0 <>8__1; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x431BE6C Offset: 0x431BE6C VA: 0x431BE6C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x431BE98 Offset: 0x431BE98 VA: 0x431BE98 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x431BE9C Offset: 0x431BE9C VA: 0x431BE9C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x431C3D0 Offset: 0x431C3D0 VA: 0x431C3D0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x431C3D8 Offset: 0x431C3D8 VA: 0x431C3D8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x431C418 Offset: 0x431C418 VA: 0x431C418 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitForAnimationComplete>d__229 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24230
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public Animation animation; // 0x20
	public string clipName; // 0x28
	private UIFrontEndPreviewController.<>c__DisplayClass229_0 <>8__1; // 0x30
	public Action onComplete; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x431C420 Offset: 0x431C420 VA: 0x431C420
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x431C44C Offset: 0x431C44C VA: 0x431C44C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x431C450 Offset: 0x431C450 VA: 0x431C450 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x431C660 Offset: 0x431C660 VA: 0x431C660 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x431C668 Offset: 0x431C668 VA: 0x431C668 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x431C6A8 Offset: 0x431C6A8 VA: 0x431C6A8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
