// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UINewbieRecPresetItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 22812
{

	// Fields
	private const string EQUIPPED_STATE_KEY_PREFIX = "NewbiePreset_Equipped_";
	private const uint MAXIM_AVATAR_ID = 102000007;
	private UINewbieRecPresetItemView m_View; // 0xB0
	private List<Transform> m_SlotPosList; // 0xB8
	private List<UIAvatarSkillSlotController> m_SlotCtrlList; // 0xC0
	private List<uint> m_SkillIdList; // 0xC8
	private uint[] m_AvatarIds; // 0xD0
	private UIAvatarSkillTipsController m_SkillTipsCtrl; // 0xD8
	private uint m_PresetId; // 0xE0
	private UINewbieRecPresetItemController.EPresetRewardState m_CurrentState; // 0xE4
	private uint m_ActiveSkillAvatarId; // 0xE8
	private UIModelLoadout m_ModelLoadout; // 0xF0

	// Methods

	// RVA: 0x3C70C4C Offset: 0x3C70C4C VA: 0x3C70C4C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C70D00 Offset: 0x3C70D00 VA: 0x3C70D00 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C71348 Offset: 0x3C71348 VA: 0x3C71348 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3C70F24 Offset: 0x3C70F24 VA: 0x3C70F24
	private void InitSkillUI() { }

	// RVA: 0x3C713CC Offset: 0x3C713CC VA: 0x3C713CC
	private void InitSkillContent() { }

	// RVA: 0x3C711E8 Offset: 0x3C711E8 VA: 0x3C711E8
	private void InitButtons() { }

	// RVA: 0x3C717FC Offset: 0x3C717FC VA: 0x3C717FC
	private void SetAllButtonsHidden() { }

	// RVA: 0x3C718DC Offset: 0x3C718DC VA: 0x3C718DC
	private void RefreshUIByState() { }

	// RVA: 0x3C71BCC Offset: 0x3C71BCC VA: 0x3C71BCC
	private bool IsRewardClaimed() { }

	// RVA: 0x3C71D50 Offset: 0x3C71D50 VA: 0x3C71D50
	private void SetEverEquipped() { }

	// RVA: 0x3C71F68 Offset: 0x3C71F68 VA: 0x3C71F68
	private uint GetFirstActiveSkillAvatarId() { }

	// RVA: 0x3C72150 Offset: 0x3C72150 VA: 0x3C72150
	private void OnClickGetBtn() { }

	// RVA: 0x3C723D4 Offset: 0x3C723D4 VA: 0x3C723D4
	private void ShowRewardPopupSequence() { }

	// RVA: 0x3C72628 Offset: 0x3C72628 VA: 0x3C72628
	private void ShowCongratulationPopup() { }

	// RVA: 0x3C724FC Offset: 0x3C724FC VA: 0x3C724FC
	private void ShowRewardBannerPopup() { }

	// RVA: 0x3C72238 Offset: 0x3C72238 VA: 0x3C72238
	private void RequestGrantRewards() { }

	// RVA: 0x3C728AC Offset: 0x3C728AC VA: 0x3C728AC
	private List<CommonRewardItemInfo> BuildAvatarRewardInfoList() { }

	// RVA: 0x3C72C08 Offset: 0x3C72C08 VA: 0x3C72C08
	private void OnClickUseBtn() { }

	// RVA: 0x3C73398 Offset: 0x3C73398 VA: 0x3C73398
	private RecommendPlanItem BuildRecommendPlanItem() { }

	// RVA: 0x3C735EC Offset: 0x3C735EC VA: 0x3C735EC
	private int FindEmptyPlanIndex(UIModelLoadout modelLoadout) { }

	// RVA: 0x3C738F0 Offset: 0x3C738F0 VA: 0x3C738F0
	private void CloseParentWindow() { }

	// RVA: 0x3C7376C Offset: 0x3C7376C VA: 0x3C7376C
	private void PlayNewbiePresetEquipEffect(int targetPlanIndex) { }

	// RVA: 0x3C73B80 Offset: 0x3C73B80 VA: 0x3C73B80
	private void OnClickSkillTipsBtn(int slotIndex) { }

	// RVA: 0x3C71E1C Offset: 0x3C71E1C VA: 0x3C71E1C
	private static string GetEquippedStateKey(uint presetId) { }

	// RVA: 0x3C71B0C Offset: 0x3C71B0C VA: 0x3C71B0C
	public static bool IsPresetEverEquipped(uint presetId) { }

	// RVA: 0x3C73A1C Offset: 0x3C73A1C VA: 0x3C73A1C
	public static bool IsPlanEmpty(PlayerPlanItem plan) { }

	// RVA: 0x3C70420 Offset: 0x3C70420 VA: 0x3C70420
	public void SetAvatarData(uint[] avatarIds) { }

	// RVA: 0x3C73E90 Offset: 0x3C73E90 VA: 0x3C73E90
	private void RefreshMainAvatarIcon(uint avatarId) { }

	// RVA: 0x3C7068C Offset: 0x3C7068C VA: 0x3C7068C
	public void SetPresetData(uint presetId, uint unlockLevel, uint currentPlayerLevel) { }

	// RVA: 0x3C740A4 Offset: 0x3C740A4 VA: 0x3C740A4
	private void SetTitleAndDescription(uint presetId) { }

	// RVA: 0x3C74038 Offset: 0x3C74038 VA: 0x3C74038
	public void SetState(UINewbieRecPresetItemController.EPresetRewardState state) { }

	// RVA: 0x3C7082C Offset: 0x3C7082C VA: 0x3C7082C
	public void ForceSetClaimedAndEquipped() { }

	// RVA: 0x3C743EC Offset: 0x3C743EC VA: 0x3C743EC Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3C74478 Offset: 0x3C74478 VA: 0x3C74478 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3C74548 Offset: 0x3C74548 VA: 0x3C74548
	private void OnPresetGuideAvatarSuccess(object[] param) { }

	// RVA: 0x3C746D0 Offset: 0x3C746D0 VA: 0x3C746D0
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3C747DC Offset: 0x3C747DC VA: 0x3C747DC
	private bool <RequestGrantRewards>b__28_0(NewbiePresetDesc x) { }

	// RVA: 0x3C74800 Offset: 0x3C74800 VA: 0x3C74800
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C74808 Offset: 0x3C74808 VA: 0x3C74808
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPresetRewardState // TypeDefIndex: 22810
{

	// Fields
	public int value__; // 0x0
	public const UINewbieRecPresetItemController.EPresetRewardState Locked = 0;
	public const UINewbieRecPresetItemController.EPresetRewardState CanClaim = 1;
	public const UINewbieRecPresetItemController.EPresetRewardState CanUse = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 22811
{

	// Fields
	public int slotIndex; // 0x10
	public UINewbieRecPresetItemController <>4__this; // 0x18

	// Methods

	// RVA: 0x3C717F4 Offset: 0x3C717F4 VA: 0x3C717F4
	public void .ctor() { }

	// RVA: 0x3C74810 Offset: 0x3C74810 VA: 0x3C74810
	internal void <InitSkillContent>b__0() { }
}
