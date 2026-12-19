// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRecPresetItemController : UIEasyListItemController, IUIModelDataChangeObserver // TypeDefIndex: 23239
{

	// Fields
	private UIRecPresetItemView m_View; // 0xC8
	private RecommendPlanItem m_PlanData; // 0xD0
	private UIModelLoadout m_ModelLoadout; // 0xD8
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0xE0
	private UIModelInventory m_ModelInventory; // 0xE8
	private UIModelPet m_ModelPet; // 0xF0
	private UIModelMall m_ModelMall; // 0xF8
	private UIModelFriends m_ModelFriends; // 0x100
	private List<Transform> m_SlotPosList; // 0x108
	private List<Transform> m_TipsSlotPosList; // 0x110
	private List<UIButton> m_PurchaseAvatarBtnList; // 0x118
	private List<UIButton> m_SkillTipsBtnList; // 0x120
	private List<UIAvatarSkillSlotController> m_SlotCtrlList; // 0x128
	private UIAvatarSkillTipsController m_SkillTipsCtrl; // 0x130
	private UIRecommendPresetWindowLoadoutItemController m_LoadoutItemController; // 0x138
	private List<UILoadoutTagController> m_TagControllerList; // 0x140
	private UIPrivilegeIconController m_PrivilegeIconController; // 0x148
	private Color32 Blue; // 0x150
	private Color32 Green; // 0x154
	private uint m_TagCarouselCallID; // 0x158
	private string m_TagCarouselAnimName; // 0x160
	private bool m_BuyPetProcess; // 0x168
	private int m_UnownedAvatarSkillCount; // 0x16C
	private bool m_PetSkillUnowned; // 0x170
	private float m_DefaultDescInputWidth; // 0x174
	private Vector3 m_DefaultLabelPosition; // 0x178

	// Methods

	// RVA: 0x3EAE7AC Offset: 0x3EAE7AC VA: 0x3EAE7AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3EAE858 Offset: 0x3EAE858 VA: 0x3EAE858 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3EAFAE0 Offset: 0x3EAFAE0 VA: 0x3EAFAE0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3EAFB4C Offset: 0x3EAFB4C VA: 0x3EAFB4C
	private void StopTagCarousel() { }

	// RVA: 0x3EAFC08 Offset: 0x3EAFC08 VA: 0x3EAFC08
	private void StartTagCarousel() { }

	// RVA: 0x3EAFF18 Offset: 0x3EAFF18 VA: 0x3EAFF18
	private void UpdateTagCarouselDisplay() { }

	// RVA: 0x3EAFFA0 Offset: 0x3EAFFA0 VA: 0x3EAFFA0
	private void PlayTagsAnimationForward(string clipName) { }

	// RVA: 0x3EAFDCC Offset: 0x3EAFDCC VA: 0x3EAFDCC
	private void ResetTagCarouselAnimation() { }

	// RVA: 0x3EB009C Offset: 0x3EB009C VA: 0x3EB009C
	private void RefreshTagCarousel() { }

	// RVA: 0x3EB0340 Offset: 0x3EB0340 VA: 0x3EB0340 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3EB052C Offset: 0x3EB052C VA: 0x3EB052C
	private void OnClickDetailInfoBtn() { }

	// RVA: 0x3EB0658 Offset: 0x3EB0658 VA: 0x3EB0658
	private void OnNoLikeIconClick() { }

	// RVA: 0x3EB07D4 Offset: 0x3EB07D4 VA: 0x3EB07D4
	private void OnClickPurchaseAvatarBtn(int slot) { }

	// RVA: 0x3EB0CAC Offset: 0x3EB0CAC VA: 0x3EB0CAC
	private void OnClickSkillTipsBtn(int slot) { }

	// RVA: 0x3EB108C Offset: 0x3EB108C VA: 0x3EB108C
	public void OnClickPlayerInfoBtn() { }

	// RVA: 0x3EB11E8 Offset: 0x3EB11E8 VA: 0x3EB11E8
	private void OnClickApply() { }

	// RVA: 0x3EB1538 Offset: 0x3EB1538 VA: 0x3EB1538
	private void OnClickDisable() { }

	// RVA: 0x3EB17D4 Offset: 0x3EB17D4 VA: 0x3EB17D4
	private void OnClickPetPurchaseBtn() { }

	// RVA: 0x3EB1944 Offset: 0x3EB1944 VA: 0x3EB1944
	private void OnClickPetTipsBtn() { }

	// RVA: 0x3EB18BC Offset: 0x3EB18BC VA: 0x3EB18BC
	private void OnBuyPetClick() { }

	// RVA: 0x3EB1B00 Offset: 0x3EB1B00 VA: 0x3EB1B00
	private void OnClickLoadoutPurchaseBtn() { }

	// RVA: 0x3EB1F18 Offset: 0x3EB1F18 VA: 0x3EB1F18
	private void OnClickLoadoutTipsBtn() { }

	// RVA: 0x3EB2370 Offset: 0x3EB2370 VA: 0x3EB2370
	private void ResizePlanDescLabel(string content) { }

	// RVA: 0x3EAF010 Offset: 0x3EAF010 VA: 0x3EAF010
	private void InitUI() { }

	// RVA: 0x3EB0920 Offset: 0x3EB0920 VA: 0x3EB0920
	private void BuyAvatarBySlot(int slot) { }

	// RVA: 0x3EB2988 Offset: 0x3EB2988 VA: 0x3EB2988
	private void BuyPet() { }

	// RVA: 0x3EB1B74 Offset: 0x3EB1B74 VA: 0x3EB1B74
	private void OnClickLoadoutShop() { }

	// RVA: 0x3EB259C Offset: 0x3EB259C VA: 0x3EB259C
	private void InitSkillContent() { }

	// RVA: 0x3EB2834 Offset: 0x3EB2834 VA: 0x3EB2834
	private void InitLoadout() { }

	// RVA: 0x3EB0434 Offset: 0x3EB0434 VA: 0x3EB0434
	private void RefreshPlanData() { }

	// RVA: 0x3EB40D0 Offset: 0x3EB40D0 VA: 0x3EB40D0
	private void RefreshLikeInfo() { }

	// RVA: 0x3EB3D38 Offset: 0x3EB3D38 VA: 0x3EB3D38
	private void RefreshRoleInfo() { }

	// RVA: 0x3EB420C Offset: 0x3EB420C VA: 0x3EB420C
	private void RefreshPlayerInfo(UiRequestAccountInfoFinishContext ctx) { }

	// RVA: 0x3EB4678 Offset: 0x3EB4678 VA: 0x3EB4678
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x3EB44E0 Offset: 0x3EB44E0 VA: 0x3EB44E0
	private void RefreshPrivilegeIcon() { }

	// RVA: 0x3EB2E58 Offset: 0x3EB2E58 VA: 0x3EB2E58
	private void RefreshAvatarSkill() { }

	// RVA: 0x3EB49F0 Offset: 0x3EB49F0 VA: 0x3EB49F0
	private void RefreshMainSkill() { }

	// RVA: 0x3EB4C38 Offset: 0x3EB4C38 VA: 0x3EB4C38
	private void RefreshAvatarIcon(uint avatarId) { }

	// RVA: 0x3EB3238 Offset: 0x3EB3238 VA: 0x3EB3238
	private void RefreshPetSkill() { }

	// RVA: 0x3EB356C Offset: 0x3EB356C VA: 0x3EB356C
	private void RefreshLoadout() { }

	// RVA: 0x3EB3758 Offset: 0x3EB3758 VA: 0x3EB3758
	private void RefreshPlanDesc() { }

	// RVA: 0x3EB3C24 Offset: 0x3EB3C24 VA: 0x3EB3C24
	private void RefreshApplyBtnState() { }

	// RVA: 0x3EB2DF4 Offset: 0x3EB2DF4 VA: 0x3EB2DF4
	private void ClearOwnFlag() { }

	// RVA: 0x3EB4DF4 Offset: 0x3EB4DF4 VA: 0x3EB4DF4 Slot: 65
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3EB4F10 Offset: 0x3EB4F10 VA: 0x3EB4F10 Slot: 64
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3EB5108 Offset: 0x3EB5108 VA: 0x3EB5108
	public void .ctor() { }

	// RVA: 0x3EB51F4 Offset: 0x3EB51F4 VA: 0x3EB51F4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3EB51FC Offset: 0x3EB51FC VA: 0x3EB51FC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 23237
{

	// Fields
	public static readonly UIRecPresetItemController.<>c <>9; // 0x0
	public static Action<string> <>9__51_0; // 0x8

	// Methods

	// RVA: 0x3EB5204 Offset: 0x3EB5204 VA: 0x3EB5204
	private static void .cctor() { }

	// RVA: 0x3EB5268 Offset: 0x3EB5268 VA: 0x3EB5268
	public void .ctor() { }

	// RVA: 0x3EB5270 Offset: 0x3EB5270 VA: 0x3EB5270
	internal void <BuyPet>b__51_0(string st) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass49_0 // TypeDefIndex: 23238
{

	// Fields
	public int slotId; // 0x10
	public UIRecPresetItemController <>4__this; // 0x18

	// Methods

	// RVA: 0x3EB2594 Offset: 0x3EB2594 VA: 0x3EB2594
	public void .ctor() { }

	// RVA: 0x3EB5308 Offset: 0x3EB5308 VA: 0x3EB5308
	internal void <InitUI>b__0() { }

	// RVA: 0x3EB5328 Offset: 0x3EB5328 VA: 0x3EB5328
	internal void <InitUI>b__1() { }
}
