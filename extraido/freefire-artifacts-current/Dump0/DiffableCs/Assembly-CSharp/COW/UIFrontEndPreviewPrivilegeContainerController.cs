// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIFrontEndPreviewPrivilegeContainerController : UIBaseController // TypeDefIndex: 20507
{

	// Fields
	private UIFrontEndPreviewPrivilegeContainerView m_View; // 0xB0
	private List<UIPrivilegeItemIconController> m_PrivilegeIcons; // 0xB8
	private List<ResourceID> m_PrivilegeSpritesResId; // 0xC0
	private ResourceID m_IpSpritesResId; // 0xC8
	private FrontendPreviewType m_PreviewType; // 0xCC
	private UIModelWeaponSkinUpgrader m_modelWeaponSkinUpgrader; // 0xD0
	private UIModelCollectionCustom m_modelCollectionCustom; // 0xD8
	private List<WeaponSkinUpgradeInfoData> m_WeaponSkinUpgradeInfoDatas; // 0xE0
	private List<FinalShotSkinUpgradeInfoData> m_FinalShotSkinUpgradeInfoDatas; // 0xE8
	public uint CurrentItemID; // 0xF0
	private uint m_BundleIpItemId; // 0xF4
	private const int MaxPrivilegeNum = 8;
	private const int OneLinePrivilegeNum = 4;
	private const int MaxPrivilegeNumWithIptag = 5;
	private int m_paddingX; // 0xF8
	private int m_paddingY; // 0xFC
	private int m_HeightWithIpTag; // 0x100
	private int m_height; // 0x104
	private bool m_HasCollectionCustomPrivilege; // 0x108

	// Methods

	// RVA: 0x30DB4A8 Offset: 0x30DB4A8 VA: 0x30DB4A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x30DB554 Offset: 0x30DB554 VA: 0x30DB554 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x30DB788 Offset: 0x30DB788 VA: 0x30DB788 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x30DB9D0 Offset: 0x30DB9D0 VA: 0x30DB9D0
	public void SetData(uint itemId) { }

	// RVA: 0x30DBD34 Offset: 0x30DBD34 VA: 0x30DBD34
	public void SetAnchor(Transform obj, int topOffset = 0) { }

	// RVA: 0x30DBE68 Offset: 0x30DBE68 VA: 0x30DBE68
	public int GetHeight() { }

	// RVA: 0x30DC004 Offset: 0x30DC004 VA: 0x30DC004
	public int GetPrivilegeIconCount() { }

	// RVA: 0x30DC084 Offset: 0x30DC084 VA: 0x30DC084
	private void RefreshPrivilegeGrid() { }

	// RVA: 0x30DCBD0 Offset: 0x30DCBD0 VA: 0x30DCBD0
	public void SetIpTagPrivilegeIcon() { }

	// RVA: 0x30DCC80 Offset: 0x30DCC80 VA: 0x30DCC80
	public void SetCollectionCustomPrivilegeIcon() { }

	// RVA: 0x30DCDC8 Offset: 0x30DCDC8 VA: 0x30DCDC8
	public void SetWeaponPrivilegeGrid() { }

	// RVA: 0x30DD04C Offset: 0x30DD04C VA: 0x30DD04C
	private bool HasIceWallRandomVfxPrivilege() { }

	// RVA: 0x30DD0F4 Offset: 0x30DD0F4 VA: 0x30DD0F4
	private void OnWeaponPrivilegeClick(int index) { }

	// RVA: 0x30DD80C Offset: 0x30DD80C VA: 0x30DD80C
	private int GeteventClothesEffectsCount(uint clothId) { }

	// RVA: 0x30DDB38 Offset: 0x30DDB38 VA: 0x30DDB38
	private void CheckItemHasMultipleEffect(ref bool hasMultipleEffect, ref bool hasFootPrintEffect) { }

	// RVA: 0x30DDF08 Offset: 0x30DDF08 VA: 0x30DDF08
	private void CheckItemHasMultipleEffectInternal(uint id, ref bool hasMultipleEffect, ref bool hasFootPrintEffect) { }

	// RVA: 0x30DD96C Offset: 0x30DD96C VA: 0x30DD96C
	private bool HasKillAndBeKilledSpecialEffect(List<EventClothEffectsData> eventClothesEffects) { }

	// RVA: 0x30DE144 Offset: 0x30DE144 VA: 0x30DE144
	public void SetClothesPrivilegeGrid() { }

	// RVA: 0x30DE5A8 Offset: 0x30DE5A8 VA: 0x30DE5A8
	private void OnClothesPrivilegeClick(int index) { }

	// RVA: 0x30DE794 Offset: 0x30DE794 VA: 0x30DE794
	public void SetBundlePrivilegeGrid() { }

	// RVA: 0x30DF198 Offset: 0x30DF198 VA: 0x30DF198
	private void OnBundlePrivilegeClick(int index) { }

	// RVA: 0x30DF3C8 Offset: 0x30DF3C8 VA: 0x30DF3C8
	public void SetTransformPrivilegeGrid() { }

	// RVA: 0x30DF6FC Offset: 0x30DF6FC VA: 0x30DF6FC
	private void OnTransformPrivilegeClick(int index) { }

	// RVA: 0x30DF8E8 Offset: 0x30DF8E8 VA: 0x30DF8E8
	public void SetSuperEmotePrivilegeGrid() { }

	// RVA: 0x30DFA60 Offset: 0x30DFA60 VA: 0x30DFA60
	private void OnSuperEmotePrivilegeClick(int index) { }

	// RVA: 0x30DFC4C Offset: 0x30DFC4C VA: 0x30DFC4C
	private void OnFinishMovePrivilegeClick(int index) { }

	// RVA: 0x30DFEB0 Offset: 0x30DFEB0 VA: 0x30DFEB0
	private void OnFinalShotPrivilegeClick(int index) { }

	// RVA: 0x30E0540 Offset: 0x30E0540 VA: 0x30E0540
	public void SetEmotePrivilegeGrid() { }

	// RVA: 0x30E06E4 Offset: 0x30E06E4 VA: 0x30E06E4
	private void OnEmotePrivilegeClick(int index) { }

	// RVA: 0x30E08B4 Offset: 0x30E08B4 VA: 0x30E08B4
	public void SetFlightPrivilegeGrid() { }

	// RVA: 0x30E0CE8 Offset: 0x30E0CE8 VA: 0x30E0CE8
	private void OnFlightPrivilegeClick(int index) { }

	// RVA: 0x30E0ED4 Offset: 0x30E0ED4 VA: 0x30E0ED4
	public void SetBackpackPrivilegeGrid() { }

	// RVA: 0x30E10FC Offset: 0x30E10FC VA: 0x30E10FC
	private void SetLootBoxPrivilegeGrid() { }

	// RVA: 0x30E11AC Offset: 0x30E11AC VA: 0x30E11AC
	private void SetVehicleSkinPrivilegeGrid() { }

	// RVA: 0x30E1428 Offset: 0x30E1428 VA: 0x30E1428
	private void SetSkyboardPrivilegeGrid() { }

	// RVA: 0x30E14D8 Offset: 0x30E14D8 VA: 0x30E14D8
	private void SetGroupAnimPrivilegeGrid() { }

	// RVA: 0x30E16A4 Offset: 0x30E16A4 VA: 0x30E16A4
	private void SetFinishMovePrivilegeGrid() { }

	// RVA: 0x30E17F4 Offset: 0x30E17F4 VA: 0x30E17F4
	private void SetFinalShotPrivilegeGrid() { }

	// RVA: 0x30E1280 Offset: 0x30E1280 VA: 0x30E1280
	private void AddVehicleSkinPrivilegeIcon(ResourceID privilegeRes, CollectionPrivilegeTagType privilegeType) { }

	// RVA: 0x30E1B78 Offset: 0x30E1B78 VA: 0x30E1B78
	private void AddVehicleSkinPrivilegeInfo(ResourceID privilegeRes, CollectionPrivilegeTagType privilegeType, List<ResourceID> spritesResId, List<string> descList) { }

	// RVA: 0x30E0B88 Offset: 0x30E0B88 VA: 0x30E0B88
	private void AddNewMatTypePrivilegeToList(uint newMatType, List<ResourceID> list) { }

	// RVA: 0x30E1DD0 Offset: 0x30E1DD0 VA: 0x30E1DD0
	private void OnBackpackPrivilegeClick(int index) { }

	// RVA: 0x30E1FBC Offset: 0x30E1FBC VA: 0x30E1FBC
	private void OnLootBoxPrivilegeClick(int index) { }

	// RVA: 0x30E238C Offset: 0x30E238C VA: 0x30E238C
	private void OnVehicleSkinPrivilegeClick(int index) { }

	// RVA: 0x30E278C Offset: 0x30E278C VA: 0x30E278C
	private void OnSkyboardPrivilegeClick(int index) { }

	// RVA: 0x30E2B5C Offset: 0x30E2B5C VA: 0x30E2B5C
	private void OnGroupAnimPrivilegeClick(int index) { }

	// RVA: 0x30E2D48 Offset: 0x30E2D48 VA: 0x30E2D48
	private void OnIpTagPrivilegeClick(int index) { }

	// RVA: 0x30E32BC Offset: 0x30E32BC VA: 0x30E32BC
	private void OnPrivilegeGridClick(int index) { }

	// RVA: 0x30DBA38 Offset: 0x30DBA38 VA: 0x30DBA38
	public void SetPrivilegeGridShow() { }

	// RVA: 0x30E3618 Offset: 0x30E3618 VA: 0x30E3618
	public void SetPreviewType(FrontendPreviewType previewType) { }

	// RVA: 0x30E3678 Offset: 0x30E3678 VA: 0x30E3678
	public void .ctor() { }

	// RVA: 0x30E37C0 Offset: 0x30E37C0 VA: 0x30E37C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x30E37C8 Offset: 0x30E37C8 VA: 0x30E37C8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
