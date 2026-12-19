// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIConfirmPlanWindowController : UIPopupWindowController // TypeDefIndex: 27777
{

	// Fields
	private UIConfirmPlanWindowView m_View; // 0xF0
	private RecommendPlanItem m_RecPlanData; // 0xF8
	private UIModelLoadout m_ModelLoadout; // 0x100
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0x108
	private UIModelPet m_ModelPet; // 0x110
	private UIConfirmPlanItemController m_RecPlanItem; // 0x118
	private List<UIConfirmPlanItemController> m_PlayerPlanItemList; // 0x120
	private bool m_IsPaste; // 0x128
	private uint m_PlanIndex; // 0x12C
	private UIModelLoadout.CHANGE_LOADOUT_PLAN_STATUS m_AvatarStatus; // 0x130
	private UIModelLoadout.CHANGE_LOADOUT_PLAN_STATUS m_LoadoutStatus; // 0x134
	private UIModelLoadout.CHANGE_LOADOUT_PLAN_STATUS m_PetStatus; // 0x138

	// Methods

	// RVA: 0x4F623D4 Offset: 0x4F623D4 VA: 0x4F623D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x4F62480 Offset: 0x4F62480 VA: 0x4F62480 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4F628D4 Offset: 0x4F628D4 VA: 0x4F628D4
	private void OnClickConfirm() { }

	// RVA: 0x4F62E70 Offset: 0x4F62E70 VA: 0x4F62E70
	private void ConfirmCallback() { }

	// RVA: 0x4F6363C Offset: 0x4F6363C VA: 0x4F6363C
	private void OnPlayerPlanSwitch(uint planIndex) { }

	// RVA: 0x4F627D8 Offset: 0x4F627D8 VA: 0x4F627D8
	private void InitUI() { }

	// RVA: 0x4F637A8 Offset: 0x4F637A8 VA: 0x4F637A8
	private void InitPlayerPlan() { }

	// RVA: 0x4F63470 Offset: 0x4F63470 VA: 0x4F63470
	private void RefreshApplyState() { }

	// RVA: 0x4F62DE0 Offset: 0x4F62DE0 VA: 0x4F62DE0
	private bool WillHaveEmptyAfterApply() { }

	// RVA: 0x4F63B9C Offset: 0x4F63B9C VA: 0x4F63B9C
	public void SetRecommendPlan(RecommendPlanItem item, bool isPaste) { }

	// RVA: 0x4F63CC8 Offset: 0x4F63CC8 VA: 0x4F63CC8
	private void FixSkillId() { }

	// RVA: 0x4F63E94 Offset: 0x4F63E94 VA: 0x4F63E94
	public void .ctor() { }

	// RVA: 0x4F63F30 Offset: 0x4F63F30 VA: 0x4F63F30
	public void <>iFixBaseProxy_OnUIInit() { }
}
