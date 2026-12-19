// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIConfirmPlanItemController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20268
{

	// Fields
	private UIConfirmPlanItemView m_View; // 0xB0
	private RecommendPlanItem m_PlanData; // 0xB8
	private UIModelLoadout m_ModelLoadout; // 0xC0
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0xC8
	private UIModelInventory m_ModelInventory; // 0xD0
	private UIModelPet m_ModelPet; // 0xD8
	private UIModelMall m_ModelMall; // 0xE0
	private List<Transform> m_SlotPosList; // 0xE8
	private List<UIButton> m_PurchaseAvatarBtnList; // 0xF0
	private List<UIButton> m_SkillTipsBtnList; // 0xF8
	private List<UIAvatarSkillSlotController> m_SlotCtrlList; // 0x100
	private UIAvatarSkillTipsController m_SkillTipsCtrl; // 0x108
	private UIConfirmPlanWindowLoadoutItemController m_LoadoutItemController; // 0x110
	private Color32 Blue; // 0x118
	private Color32 Green; // 0x11C
	private bool m_BuyPetProcess; // 0x120
	private bool m_IsPlayerPlan; // 0x121
	private bool m_IsInEditPanel; // 0x122
	private bool m_IsInUploadPanel; // 0x123

	// Methods

	// RVA: 0x2FCCA88 Offset: 0x2FCCA88 VA: 0x2FCCA88
	public static ResourceID GetResourceID() { }

	// RVA: 0x2FCCB34 Offset: 0x2FCCB34 VA: 0x2FCCB34 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2FCD95C Offset: 0x2FCD95C VA: 0x2FCD95C
	private void OnClickPurchaseAvatarBtn(int slot) { }

	// RVA: 0x2FCDE00 Offset: 0x2FCDE00 VA: 0x2FCDE00
	private void OnClickSkillTipsBtn(int slot) { }

	// RVA: 0x2FCE1FC Offset: 0x2FCE1FC VA: 0x2FCE1FC
	private void OnClickPetPurchaseBtn() { }

	// RVA: 0x2FCE36C Offset: 0x2FCE36C VA: 0x2FCE36C
	private void OnClickPetTipsBtn() { }

	// RVA: 0x2FCE2E4 Offset: 0x2FCE2E4 VA: 0x2FCE2E4
	private void OnBuyPetClick() { }

	// RVA: 0x2FCE550 Offset: 0x2FCE550 VA: 0x2FCE550
	private void OnClickLoadoutPurchaseBtn() { }

	// RVA: 0x2FCE8F4 Offset: 0x2FCE8F4 VA: 0x2FCE8F4
	private void OnClickLoadoutTipsBtn() { }

	// RVA: 0x2FCED68 Offset: 0x2FCED68 VA: 0x2FCED68
	private void OnClickBGBtn() { }

	// RVA: 0x2FCEEB8 Offset: 0x2FCEEB8 VA: 0x2FCEEB8
	private void OnBGBtnSelect(UIToggleButton button) { }

	// RVA: 0x2FCD058 Offset: 0x2FCD058 VA: 0x2FCD058
	private void InitUI() { }

	// RVA: 0x2FCDAA8 Offset: 0x2FCDAA8 VA: 0x2FCDAA8
	private void BuyAvatarBySlot(int slot) { }

	// RVA: 0x2FCF338 Offset: 0x2FCF338 VA: 0x2FCF338
	private void BuyPet() { }

	// RVA: 0x2FCEF28 Offset: 0x2FCEF28 VA: 0x2FCEF28
	private void InitSkillContent() { }

	// RVA: 0x2FCF1E4 Offset: 0x2FCF1E4 VA: 0x2FCF1E4
	private void InitLoadout() { }

	// RVA: 0x2FCF7A4 Offset: 0x2FCF7A4 VA: 0x2FCF7A4
	private void RefreshPlanData() { }

	// RVA: 0x2FD0254 Offset: 0x2FD0254 VA: 0x2FD0254
	private void RefreshPlanCompleteness() { }

	// RVA: 0x2FCF8BC Offset: 0x2FCF8BC VA: 0x2FCF8BC
	private void RefreshAvatarSkill() { }

	// RVA: 0x2FD0328 Offset: 0x2FD0328 VA: 0x2FD0328
	private void RefreshMainSkill() { }

	// RVA: 0x2FCFD28 Offset: 0x2FCFD28 VA: 0x2FCFD28
	private void RefreshPetSkill() { }

	// RVA: 0x2FD0040 Offset: 0x2FD0040 VA: 0x2FD0040
	private void RefreshLoadout() { }

	// RVA: 0x2FD0544 Offset: 0x2FD0544 VA: 0x2FD0544
	public void SetData(RecommendPlanItem data) { }

	// RVA: 0x2FD05B4 Offset: 0x2FD05B4 VA: 0x2FD05B4
	public void SetIsPlayerPlan() { }

	// RVA: 0x2FD0618 Offset: 0x2FD0618 VA: 0x2FD0618
	public void SetIsInEditPanel(bool isInEditPanel) { }

	// RVA: 0x2FD06F0 Offset: 0x2FD06F0 VA: 0x2FD06F0
	public void SetIsInUploadPanel(bool isInUploadPanel) { }

	// RVA: 0x2FD0774 Offset: 0x2FD0774 VA: 0x2FD0774
	public void RegisterToggleBtn() { }

	// RVA: 0x2FD092C Offset: 0x2FD092C VA: 0x2FD092C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2FD0A48 Offset: 0x2FD0A48 VA: 0x2FD0A48 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2FD0C20 Offset: 0x2FD0C20 VA: 0x2FD0C20
	public void .ctor() { }

	// RVA: 0x2FD0CE4 Offset: 0x2FD0CE4 VA: 0x2FD0CE4
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20266
{

	// Fields
	public static readonly UIConfirmPlanItemController.<>c <>9; // 0x0
	public static Action<string> <>9__32_0; // 0x8

	// Methods

	// RVA: 0x2FD0CEC Offset: 0x2FD0CEC VA: 0x2FD0CEC
	private static void .cctor() { }

	// RVA: 0x2FD0D50 Offset: 0x2FD0D50 VA: 0x2FD0D50
	public void .ctor() { }

	// RVA: 0x2FD0D58 Offset: 0x2FD0D58 VA: 0x2FD0D58
	internal void <BuyPet>b__32_0(string st) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass30_0 // TypeDefIndex: 20267
{

	// Fields
	public int slotId; // 0x10
	public UIConfirmPlanItemController <>4__this; // 0x18

	// Methods

	// RVA: 0x2FCEF20 Offset: 0x2FCEF20 VA: 0x2FCEF20
	public void .ctor() { }

	// RVA: 0x2FD0DF0 Offset: 0x2FD0DF0 VA: 0x2FD0DF0
	internal void <InitUI>b__0() { }

	// RVA: 0x2FD0E10 Offset: 0x2FD0E10 VA: 0x2FD0E10
	internal void <InitUI>b__1() { }
}
