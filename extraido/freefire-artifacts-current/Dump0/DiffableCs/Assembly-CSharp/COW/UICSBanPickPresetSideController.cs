// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICSBanPickPresetSideController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 20317
{

	// Fields
	private UICSBanPickPresetSideView m_View; // 0xF0
	private Transform[] m_SlotCommonList; // 0xF8
	private List<UIAvatarSkillSlotController> m_SlotCommonCtrlList; // 0x100
	private List<UICountDownLabel> m_SkillCountDownLabel; // 0x108
	private List<UISprite> m_AvatarIconList; // 0x110
	private List<GameObject> m_DefaultAvatarIconList; // 0x118
	private List<GameObject> m_HighLightList; // 0x120
	private List<UIButton> m_AvatarSkillBtnList; // 0x128
	private List<GameObject> m_LockIconList; // 0x130
	private List<GameObject> m_PreselectTextList; // 0x138
	private UIModelLoadout m_ModelLoadout; // 0x140
	private UIModelPet m_ModelPet; // 0x148
	private UIModelCustomRoom m_ModelCustomRoom; // 0x150
	private UIModelAvatarProfile m_AvatarProfileModel; // 0x158
	private UIModelUser m_ModelUser; // 0x160
	private UIModelBanPick m_ModelBanPick; // 0x168
	private UIPresetSideLoadoutItemController m_LoadoutItemCtrl; // 0x170
	private UILockController m_LockCtrl; // 0x178
	private BuildCtrlComponent m_BuildCtrlComponent; // 0x180
	private AvatarProfile m_MainAvatarProfile; // 0x188
	private const int PetHighLightIndex = 4;
	private const int LoadoutHighLightIndex = 5;
	private uint m_CurrentShowAvatarID; // 0x190
	private int m_ActiveSkillSlotIndex; // 0x194
	private UICSBanPickPlayerItemController m_ChangeBubblePlayerItem; // 0x198

	// Methods

	// RVA: 0x300A7FC Offset: 0x300A7FC VA: 0x300A7FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x300A8B0 Offset: 0x300A8B0 VA: 0x300A8B0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x300C46C Offset: 0x300C46C VA: 0x300C46C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x300C680 Offset: 0x300C680 VA: 0x300C680 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x300C708 Offset: 0x300C708 VA: 0x300C708 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x300C768 Offset: 0x300C768 VA: 0x300C768 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x300C950 Offset: 0x300C950 VA: 0x300C950
	private void OnMaskClick() { }

	// RVA: 0x300CA30 Offset: 0x300CA30 VA: 0x300CA30
	private void OnCountDownStart() { }

	// RVA: 0x300C9B0 Offset: 0x300C9B0 VA: 0x300C9B0
	public void CloseAllPresetSide() { }

	// RVA: 0x300CC70 Offset: 0x300CC70 VA: 0x300CC70
	public bool IsPresetLeftSideOpen() { }

	// RVA: 0x300CCE8 Offset: 0x300CCE8 VA: 0x300CCE8
	private void OnBtnCloseClick() { }

	// RVA: 0x300CD64 Offset: 0x300CD64 VA: 0x300CD64
	public void RefreshChangeBubblePlayerItem(uint skillID, ulong RequestplayerID, ulong AnswerplayerID, ulong answerCd, uint targetSkillID) { }

	// RVA: 0x300CF70 Offset: 0x300CF70 VA: 0x300CF70
	public void CloseChangeBubblePlayerItem() { }

	// RVA: 0x300D078 Offset: 0x300D078 VA: 0x300D078
	private void RefreshPetSkill() { }

	// RVA: 0x300D56C Offset: 0x300D56C VA: 0x300D56C
	private void OnPetBtnClick() { }

	// RVA: 0x300D4A0 Offset: 0x300D4A0 VA: 0x300D4A0
	private void SetPetSkillState(bool state) { }

	// RVA: 0x300D6FC Offset: 0x300D6FC VA: 0x300D6FC
	private void OnPetMaskBtnClick() { }

	// RVA: 0x300AF68 Offset: 0x300AF68 VA: 0x300AF68
	private void InitSkillContent() { }

	// RVA: 0x300D934 Offset: 0x300D934 VA: 0x300D934
	private void OnSkillSlotClick(int slotIndex) { }

	// RVA: 0x300D7AC Offset: 0x300D7AC VA: 0x300D7AC
	private void RefreshActiveSkillUI() { }

	// RVA: 0x300DA14 Offset: 0x300DA14 VA: 0x300DA14
	private void UpdateActiveSkillBPState() { }

	// RVA: 0x300C4D8 Offset: 0x300C4D8 VA: 0x300C4D8
	private void RefreshPlan() { }

	// RVA: 0x300DF70 Offset: 0x300DF70 VA: 0x300DF70
	private void RefreshSkillData() { }

	// RVA: 0x300E950 Offset: 0x300E950 VA: 0x300E950
	private void CloseCountDownLabel(int index) { }

	// RVA: 0x300EAF8 Offset: 0x300EAF8 VA: 0x300EAF8
	private void OnOpenSkillList(int slot) { }

	// RVA: 0x300EC10 Offset: 0x300EC10 VA: 0x300EC10
	private void OnEquipSkill(UiAvatarprofileEquipskillContext ctx) { }

	// RVA: 0x300E738 Offset: 0x300E738 VA: 0x300E738
	private void RefreshLoadout() { }

	// RVA: 0x300F014 Offset: 0x300F014 VA: 0x300F014 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x300F60C Offset: 0x300F60C VA: 0x300F60C Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x300CAF4 Offset: 0x300CAF4 VA: 0x300CAF4
	private void OnCloseHighLight() { }

	// RVA: 0x300C860 Offset: 0x300C860 VA: 0x300C860
	private void ApplyCSBPPresetPlan() { }

	// RVA: 0x300F354 Offset: 0x300F354 VA: 0x300F354
	private void OnBPPresetErrorCodeChange(uint errorCode) { }

	// RVA: 0x300F6FC Offset: 0x300F6FC VA: 0x300F6FC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x300F820 Offset: 0x300F820 VA: 0x300F820
	private void <RefreshLoadout>b__51_0() { }

	// RVA: 0x300F8A0 Offset: 0x300F8A0 VA: 0x300F8A0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x300F8A8 Offset: 0x300F8A8 VA: 0x300F8A8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x300F8B0 Offset: 0x300F8B0 VA: 0x300F8B0
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x300F8B8 Offset: 0x300F8B8 VA: 0x300F8B8
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x300F8C0 Offset: 0x300F8C0 VA: 0x300F8C0
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass42_0 // TypeDefIndex: 20315
{

	// Fields
	public int slotIndex; // 0x10
	public UICSBanPickPresetSideController <>4__this; // 0x18

	// Methods

	// RVA: 0x302D148 Offset: 0x302D148 VA: 0x302D148
	public void .ctor() { }

	// RVA: 0x302D150 Offset: 0x302D150 VA: 0x302D150
	internal void <InitSkillContent>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass47_0 // TypeDefIndex: 20316
{

	// Fields
	public int indexId; // 0x10
	public UICSBanPickPresetSideController <>4__this; // 0x18

	// Methods

	// RVA: 0x302D174 Offset: 0x302D174 VA: 0x302D174
	public void .ctor() { }

	// RVA: 0x302D17C Offset: 0x302D17C VA: 0x302D17C
	internal void <RefreshSkillData>b__0() { }
}
