// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UISparkPetProfileController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 19199
{

	// Fields
	private UISparkPetProfileView m_View; // 0xB0
	private UIRoot m_UIRoot; // 0xB8
	private UIModelSparkPet m_ModelSparkPet; // 0xC0
	private Transform m_ParentTransform; // 0xC8
	private uint m_RequestShowBoardDataOrder; // 0xD0
	private ulong m_BuddyID; // 0xD8
	private const string HAS_SHOW_BUDDY_LINK_BUTTON_KEY = "HasShowBuddyLinkButton";
	private const string HAS_SHOW_COSMETIC_VAULT_BUTTON_KEY = "HasShowCosmeticVaultButton";
	private const float RECOVERY_PANEL_SWITCH_DELAY = 1.5;
	private uint m_RecoveryPanelSwitchDelayCall; // 0xE0
	private Dictionary<Transform, Bounds> m_TableItemBoundsCache; // 0xE8
	private readonly Vector3[] m_LocalCornerBuffer; // 0xF0
	private bool isUseNewAdjustFunc; // 0xF8

	// Methods

	// RVA: 0x2A9C130 Offset: 0x2A9C130 VA: 0x2A9C130
	public static ResourceID GetResourceID() { }

	// RVA: 0x2A9C1E4 Offset: 0x2A9C1E4 VA: 0x2A9C1E4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2A9DE00 Offset: 0x2A9DE00 VA: 0x2A9DE00 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2A9CBA0 Offset: 0x2A9CBA0 VA: 0x2A9CBA0
	private void RefreshUI() { }

	// RVA: 0x2A9DF3C Offset: 0x2A9DF3C VA: 0x2A9DF3C
	private void RefreshDailyRankMissionUI() { }

	// RVA: 0x2A9E4C8 Offset: 0x2A9E4C8 VA: 0x2A9E4C8
	private void UpdateBuddyLinkButtonState(EFriend.SparkState displayState) { }

	// RVA: 0x2A9F310 Offset: 0x2A9F310 VA: 0x2A9F310
	private void RefreshBuddyNickNameLabel(bool show) { }

	// RVA: 0x2A9E6B0 Offset: 0x2A9E6B0 VA: 0x2A9E6B0
	private void UpdateToggleStates() { }

	// RVA: 0x2A9F264 Offset: 0x2A9F264 VA: 0x2A9F264
	public bool IsSelfCollabSparkFeatureAvailable() { }

	// RVA: 0x2A9E604 Offset: 0x2A9E604 VA: 0x2A9E604
	public bool IsSelfCosmeticVaultFeatureAvailable() { }

	// RVA: 0x2A9F564 Offset: 0x2A9F564 VA: 0x2A9F564
	private bool CanDrawSparkGachaPool() { }

	// RVA: 0x2A9F634 Offset: 0x2A9F634 VA: 0x2A9F634
	private void OnDetailButtonClick() { }

	// RVA: 0x2A9F8AC Offset: 0x2A9F8AC VA: 0x2A9F8AC
	private void OnCosmeticVaultButtonClick() { }

	// RVA: 0x2A9FC14 Offset: 0x2A9FC14 VA: 0x2A9FC14
	private void OnChangeAppearanceButtonClick() { }

	// RVA: 0x2A9FE8C Offset: 0x2A9FE8C VA: 0x2A9FE8C
	private void OnShowInLobbyToggleClick() { }

	// RVA: 0x2A9FF18 Offset: 0x2A9FF18 VA: 0x2A9FF18
	private void OnShareButtonClick() { }

	// RVA: 0x2AA04F4 Offset: 0x2AA04F4 VA: 0x2AA04F4
	private void OnShowBuddySparkPetToggleClick() { }

	// RVA: 0x2AA05F8 Offset: 0x2AA05F8 VA: 0x2AA05F8
	private void CloseWithEvent() { }

	// RVA: 0x2AA072C Offset: 0x2AA072C VA: 0x2AA072C
	private void OnBuddyLinkButtonClick() { }

	// RVA: 0x2AA0934 Offset: 0x2AA0934 VA: 0x2AA0934
	private void OnBuddyCheckBtnClick() { }

	// RVA: 0x2AA0B08 Offset: 0x2AA0B08 VA: 0x2AA0B08
	private void OnGetShowBoardDataSuccess(AccountPersonalShowInfo buddyInfo) { }

	[ContextMenu("Test Profile with different SparkPet State")]
	// RVA: 0x2AA0D24 Offset: 0x2AA0D24 VA: 0x2AA0D24
	public void TestProfileWithDifferentSparkPetState() { }

	// RVA: 0x2A9C9E4 Offset: 0x2A9C9E4 VA: 0x2A9C9E4
	private void CacheTableItemBounds() { }

	// RVA: 0x2AA0E8C Offset: 0x2AA0E8C VA: 0x2AA0E8C
	private Bounds CalculateDesignedLocalBounds(Transform item) { }

	// RVA: 0x2AA1080 Offset: 0x2AA1080 VA: 0x2AA1080
	private void EncapsulateDesignedLocalBounds(Transform itemRoot, Transform current, bool isRoot, ref Vector3 min, ref Vector3 max, ref bool isSet) { }

	// RVA: 0x2AA16B4 Offset: 0x2AA16B4 VA: 0x2AA16B4
	private static bool IsLayoutWidget(UIWidget widget) { }

	// RVA: 0x2AA1838 Offset: 0x2AA1838 VA: 0x2AA1838
	private static Matrix4x4 GetLocalToAncestorMatrix(Transform ancestor, Transform node) { }

	// RVA: 0x2AA1A88 Offset: 0x2AA1A88 VA: 0x2AA1A88
	private Bounds GetCachedTableItemBounds(Transform item) { }

	[ContextMenu("Test Adjust Bg Size")]
	// RVA: 0x2A9EA1C Offset: 0x2A9EA1C VA: 0x2A9EA1C
	public void AdjustBgSizeToContent() { }

	[ContextMenu("Test Adjust Bg Size By Cached Bounds")]
	// RVA: 0x2A9E820 Offset: 0x2A9E820 VA: 0x2A9E820
	public void AdjustBgSizeToContentByCachedBounds() { }

	// RVA: 0x2AA1B84 Offset: 0x2AA1B84 VA: 0x2AA1B84
	private void AdjustSingleBgSize(GameObject bgObject, float targetBgBottomY) { }

	// RVA: 0x2AA1DD8 Offset: 0x2AA1DD8 VA: 0x2AA1DD8
	public void SetPositionAvoidingScreenEdges(Vector3 targetPosition, bool preferRight, bool preferUp) { }

	// RVA: 0x2AA21E0 Offset: 0x2AA21E0 VA: 0x2AA21E0
	public void SetParentTransform(Transform parentTransform) { }

	// RVA: 0x2A9E020 Offset: 0x2A9E020 VA: 0x2A9E020
	private void RepositionVFXToRecoverProgress(UILabel label, uint recoverProgress, float xOffset, float yOffset) { }

	// RVA: 0x2A9EF4C Offset: 0x2A9EF4C VA: 0x2A9EF4C
	private void ShowDeadRecoveryPanelTransition() { }

	// RVA: 0x2AA2248 Offset: 0x2AA2248 VA: 0x2AA2248
	private void OnDeadRecoveryPanelSwitchDelay() { }

	// RVA: 0x2A9EB60 Offset: 0x2A9EB60 VA: 0x2A9EB60
	private void ShowDormantRecoveryPanelTransition() { }

	// RVA: 0x2AA23E4 Offset: 0x2AA23E4 VA: 0x2AA23E4
	private void OnDormantRecoveryPanelSwitchDelay() { }

	// RVA: 0x2A9DE80 Offset: 0x2A9DE80 VA: 0x2A9DE80
	private void CancelRecoveryPanelSwitchDelayCall() { }

	// RVA: 0x2AA2580 Offset: 0x2AA2580 VA: 0x2AA2580
	private void OnGotoMatchBtnClick() { }

	// RVA: 0x2AA2868 Offset: 0x2AA2868 VA: 0x2AA2868
	private void OnTipsButtonClick() { }

	// RVA: 0x2AA2914 Offset: 0x2AA2914 VA: 0x2AA2914 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2AA29D0 Offset: 0x2AA29D0 VA: 0x2AA29D0 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2AA2C44 Offset: 0x2AA2C44 VA: 0x2AA2C44
	public void .ctor() { }

	// RVA: 0x2AA2CFC Offset: 0x2AA2CFC VA: 0x2AA2CFC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2AA2D04 Offset: 0x2AA2D04 VA: 0x2AA2D04
	public void <>iFixBaseProxy_OnUIDestory() { }
}
