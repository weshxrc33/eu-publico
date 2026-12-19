// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICSBPBuildChooseAvatarSkillSideController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 20320
{

	// Fields
	private int m_SlotIndex; // 0xF0
	private uint m_CurrentTag; // 0xF4
	private bool m_IsShowActiveList; // 0xF8
	private bool m_IsSearching; // 0xF9
	private string m_SearchContent; // 0x100
	private UICSBPBuildChooseAvatarSkillSideView m_View; // 0x108
	private UIAvatarSkillSlotController m_Slotctrl; // 0x110
	private UIAvatarSkillSlotController m_PassiveEquipActiveSkillCtrl; // 0x118
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0x120
	private UIModelLoadout m_ModelLoadout; // 0x128
	private UIModelMall m_ModelMall; // 0x130
	private List<SkillInfo> m_SkillList; // 0x138

	// Methods

	// RVA: 0x302D1A0 Offset: 0x302D1A0 VA: 0x302D1A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x302D254 Offset: 0x302D254 VA: 0x302D254 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x302DC48 Offset: 0x302DC48 VA: 0x302DC48 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x302DFA0 Offset: 0x302DFA0 VA: 0x302DFA0 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x302E048 Offset: 0x302E048 VA: 0x302E048 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x302E3CC Offset: 0x302E3CC VA: 0x302E3CC Slot: 14
	protected override void Awake() { }

	// RVA: 0x302E43C Offset: 0x302E43C VA: 0x302E43C Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x302E49C Offset: 0x302E49C VA: 0x302E49C Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x302E504 Offset: 0x302E504 VA: 0x302E504
	private void BuildCloseSide() { }

	// RVA: 0x302E5D4 Offset: 0x302E5D4 VA: 0x302E5D4
	private void OnTypeSelected(uint tag) { }

	// RVA: 0x302D9CC Offset: 0x302D9CC VA: 0x302D9CC
	private void InitView() { }

	// RVA: 0x302E720 Offset: 0x302E720 VA: 0x302E720
	private void GetSkillList(bool isActiveSkill) { }

	// RVA: 0x302EDF0 Offset: 0x302EDF0 VA: 0x302EDF0
	private void AppendAvailableSkills(bool isActiveSkill) { }

	// RVA: 0x302F31C Offset: 0x302F31C VA: 0x302F31C
	private void AppendNotOwnSkills(bool isActiveSkill) { }

	// RVA: 0x302FA84 Offset: 0x302FA84 VA: 0x302FA84
	private void AppendCloseFriendSkills(bool isActiveSkill) { }

	// RVA: 0x302FFB8 Offset: 0x302FFB8 VA: 0x302FFB8
	private void FillSkillEquipInfo() { }

	// RVA: 0x30302EC Offset: 0x30302EC VA: 0x30302EC
	private bool IsEquippedSkill(uint skillId, bool isShared) { }

	// RVA: 0x303047C Offset: 0x303047C VA: 0x303047C
	private bool IsSelectedSkill(SkillInfo skillInfo, uint skillId, bool isShared) { }

	// RVA: 0x30303CC Offset: 0x30303CC VA: 0x30303CC
	private void GetSelectedSkillInfo(out uint skillId, out bool isShared) { }

	// RVA: 0x3030530 Offset: 0x3030530 VA: 0x3030530
	private int SkillCompare(SkillInfo a, SkillInfo b) { }

	// RVA: 0x3030208 Offset: 0x3030208 VA: 0x3030208
	private int GetSkillColor(char color) { }

	// RVA: 0x302E0BC Offset: 0x302E0BC VA: 0x302E0BC
	private void InitPassiveSkillTemplate() { }

	// RVA: 0x302E244 Offset: 0x302E244 VA: 0x302E244
	private void InitActiveSkillTemplate() { }

	// RVA: 0x302EB6C Offset: 0x302EB6C VA: 0x302EB6C
	private void PassiveListRefresh(List<SkillInfo> skillList) { }

	// RVA: 0x302E874 Offset: 0x302E874 VA: 0x302E874
	private void ActiveListRefresh(List<SkillInfo> skillList, bool showEquipped = false) { }

	// RVA: 0x30305B4 Offset: 0x30305B4 VA: 0x30305B4
	private void OnPresetAgentPinStateChanged(int value, bool flag1) { }

	// RVA: 0x303062C Offset: 0x303062C VA: 0x303062C Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3030BCC Offset: 0x3030BCC VA: 0x3030BCC Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x30306F8 Offset: 0x30306F8 VA: 0x30306F8
	private void RefreshListDataNotScroll() { }

	// RVA: 0x3030C58 Offset: 0x3030C58 VA: 0x3030C58
	public void SetData(int slotIndex) { }

	// RVA: 0x3030CC8 Offset: 0x3030CC8 VA: 0x3030CC8
	public void SetSlot(int slotIndex) { }

	// RVA: 0x3030E9C Offset: 0x3030E9C VA: 0x3030E9C
	public void Show() { }

	// RVA: 0x3030F10 Offset: 0x3030F10 VA: 0x3030F10
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3030FD0 Offset: 0x3030FD0 VA: 0x3030FD0
	private void <OnUIInit>b__14_0() { }

	[CompilerGenerated]
	// RVA: 0x3030FD8 Offset: 0x3030FD8 VA: 0x3030FD8
	private void <OnUIInit>b__14_1() { }

	[CompilerGenerated]
	// RVA: 0x3030FE0 Offset: 0x3030FE0 VA: 0x3030FE0
	private void <OnUIInit>b__14_2() { }

	[CompilerGenerated]
	// RVA: 0x3030FE8 Offset: 0x3030FE8 VA: 0x3030FE8
	private void <OnUIInit>b__14_3() { }

	[CompilerGenerated]
	// RVA: 0x3030FF0 Offset: 0x3030FF0 VA: 0x3030FF0
	private void <OnUIInit>b__14_4() { }

	[CompilerGenerated]
	// RVA: 0x3030FF8 Offset: 0x3030FF8 VA: 0x3030FF8
	private UITable2.IUITable2Item <InitPassiveSkillTemplate>b__34_0() { }

	[CompilerGenerated]
	// RVA: 0x30310E8 Offset: 0x30310E8 VA: 0x30310E8
	private UITable2.IUITable2Item <InitPassiveSkillTemplate>b__34_1() { }

	[CompilerGenerated]
	// RVA: 0x30311F0 Offset: 0x30311F0 VA: 0x30311F0
	private UITable2.IUITable2Item <InitPassiveSkillTemplate>b__34_2() { }

	[CompilerGenerated]
	// RVA: 0x30312F8 Offset: 0x30312F8 VA: 0x30312F8
	private UITable2.IUITable2Item <InitActiveSkillTemplate>b__35_0() { }

	[CompilerGenerated]
	// RVA: 0x30313E8 Offset: 0x30313E8 VA: 0x30313E8
	private UITable2.IUITable2Item <InitActiveSkillTemplate>b__35_1() { }

	[CompilerGenerated]
	// RVA: 0x30314F0 Offset: 0x30314F0 VA: 0x30314F0
	private UITable2.IUITable2Item <InitActiveSkillTemplate>b__35_2() { }

	// RVA: 0x30315F8 Offset: 0x30315F8 VA: 0x30315F8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3031600 Offset: 0x3031600 VA: 0x3031600
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3031608 Offset: 0x3031608 VA: 0x3031608
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3031610 Offset: 0x3031610 VA: 0x3031610
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3031618 Offset: 0x3031618 VA: 0x3031618
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x3031620 Offset: 0x3031620 VA: 0x3031620
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x3031628 Offset: 0x3031628 VA: 0x3031628
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SkillTemplateType // TypeDefIndex: 20318
{

	// Fields
	public int value__; // 0x0
	public const UICSBPBuildChooseAvatarSkillSideController.SkillTemplateType SkillItem = 0;
	public const UICSBPBuildChooseAvatarSkillSideController.SkillTemplateType SplitLine = 1;
	public const UICSBPBuildChooseAvatarSkillSideController.SkillTemplateType RecSplitLine = 2;
	public const UICSBPBuildChooseAvatarSkillSideController.SkillTemplateType ActiveEquipped = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass26_0 // TypeDefIndex: 20319
{

	// Fields
	public UIModelAvatarProfile model; // 0x10

	// Methods

	// RVA: 0x30302A4 Offset: 0x30302A4 VA: 0x30302A4
	public void .ctor() { }

	// RVA: 0x3031630 Offset: 0x3031630 VA: 0x3031630
	internal bool <AppendNotOwnSkills>b__0(AvatarProfile a) { }
}
