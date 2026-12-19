// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBuildChooseAvatarSkillSideController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 19928
{

	// Fields
	private int m_SlotIndex; // 0xF0
	private bool m_ChooseSkillMenuCreated; // 0xF4
	private bool m_IsFirstTimeOpen; // 0xF5
	private uint m_CurrentTag; // 0xF8
	private int m_LastClickIndex; // 0xFC
	private bool m_IsShowActiveList; // 0x100
	private bool m_IsSearching; // 0x101
	private string m_SearchContent; // 0x108
	private uint m_NewSkillGuideAvatarID; // 0x110
	private UIAvatarNewCharacterGuideController m_NewCharacterGuideCtrl; // 0x118
	private UIBuildChooseAvatarSkillSideView m_View; // 0x120
	private UIAvatarSkillSlotController m_Slotctrl; // 0x128
	private UIAvatarSkillSlotController m_PassiveEquipActiveSkillCtrl; // 0x130
	private UIModelAvatarProfile m_ModelAvatarProfile; // 0x138
	private UIModelLoadout m_ModelLoadout; // 0x140
	private UIModelMall m_ModelMall; // 0x148
	private List<SkillInfo> m_SkillList; // 0x150
	private UITipsNormalController m_PassiveRedTipsCtrl; // 0x158
	private UITipsNormalController m_ActiveRedTipsCtrl; // 0x160
	private bool m_IsActiveRedTipsShowing; // 0x168
	private bool m_IsPassiveRedTipsShowing; // 0x169
	private Coroutine m_AutoScrollCo; // 0x170
	private const float DragScrollDelta = 20;
	private uint m_DelayShowGuideId; // 0x178
	private float m_DelayShowGuideTime; // 0x17C
	private bool m_ShowGuideV2; // 0x180
	private bool m_ForbidEsc; // 0x181
	private bool m_HasNewSkillGuide; // 0x182

	// Properties
	public bool ForbidEsc { get; set; }

	// Methods

	// RVA: 0x2E418FC Offset: 0x2E418FC VA: 0x2E418FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E42AF4 Offset: 0x2E42AF4 VA: 0x2E42AF4 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2E42F3C Offset: 0x2E42F3C VA: 0x2E42F3C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2E42FE4 Offset: 0x2E42FE4 VA: 0x2E42FE4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2E43368 Offset: 0x2E43368 VA: 0x2E43368
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E43414 Offset: 0x2E43414 VA: 0x2E43414 Slot: 14
	protected override void Awake() { }

	// RVA: 0x2E43484 Offset: 0x2E43484 VA: 0x2E43484 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x2E434EC Offset: 0x2E434EC VA: 0x2E434EC
	private void BuildCloseSide() { }

	// RVA: 0x2E436E0 Offset: 0x2E436E0 VA: 0x2E436E0
	private void OnActiveMenuSelected() { }

	// RVA: 0x2E442E4 Offset: 0x2E442E4 VA: 0x2E442E4
	private void OnPassiveMenuSelected() { }

	// RVA: 0x2E423C0 Offset: 0x2E423C0 VA: 0x2E423C0
	private void InitView() { }

	// RVA: 0x2E43C50 Offset: 0x2E43C50 VA: 0x2E43C50
	private void GetSkillList(bool isActiveSkill) { }

	// RVA: 0x2E46188 Offset: 0x2E46188 VA: 0x2E46188
	private void RefreshListDataNotScroll() { }

	// RVA: 0x2E44D70 Offset: 0x2E44D70 VA: 0x2E44D70
	private void AppendAvailableSkills(bool isActiveSkill) { }

	// RVA: 0x2E4529C Offset: 0x2E4529C VA: 0x2E4529C
	private void AppendNotOwnSkills(bool isActiveSkill) { }

	// RVA: 0x2E45A04 Offset: 0x2E45A04 VA: 0x2E45A04
	private void AppendCloseFriendSkills(bool isActiveSkill) { }

	// RVA: 0x2E45F38 Offset: 0x2E45F38 VA: 0x2E45F38
	private void FillSkillEquipInfo() { }

	// RVA: 0x2E46854 Offset: 0x2E46854 VA: 0x2E46854
	private bool IsEquippedSkill(uint skillId, bool isShared) { }

	// RVA: 0x2E467A0 Offset: 0x2E467A0 VA: 0x2E467A0
	private bool IsSelectedSkill(SkillInfo skillInfo, uint skillId, bool isShared) { }

	// RVA: 0x2E42E80 Offset: 0x2E42E80 VA: 0x2E42E80
	private void CancelDelayCall() { }

	// RVA: 0x2E43058 Offset: 0x2E43058 VA: 0x2E43058
	private void InitPassiveSkillTemplate() { }

	// RVA: 0x2E46C4C Offset: 0x2E46C4C VA: 0x2E46C4C
	public void ForceEnableSpring() { }

	// RVA: 0x2E431E0 Offset: 0x2E431E0 VA: 0x2E431E0
	private void InitActiveSkillTemplate() { }

	// RVA: 0x2E46E70 Offset: 0x2E46E70 VA: 0x2E46E70
	private void RefreshEquippedActiveSkill() { }

	// RVA: 0x2E46688 Offset: 0x2E46688 VA: 0x2E46688
	private void GetSelectedSkillInfo(out uint selectedSkillId, out bool isShared) { }

	// RVA: 0x2E47264 Offset: 0x2E47264 VA: 0x2E47264
	private uint GetSelectedSkillId() { }

	// RVA: 0x2E472E8 Offset: 0x2E472E8 VA: 0x2E472E8
	private bool SelectedIsActiveSkill() { }

	// RVA: 0x2E43DA4 Offset: 0x2E43DA4 VA: 0x2E43DA4
	private void RefreshMenuToggle(bool selectActiveMenu) { }

	// RVA: 0x2E47410 Offset: 0x2E47410 VA: 0x2E47410
	public void Refresh() { }

	// RVA: 0x2E44848 Offset: 0x2E44848 VA: 0x2E44848
	private void PassiveListRefresh(List<SkillInfo> skilInfos) { }

	// RVA: 0x2E43EB4 Offset: 0x2E43EB4 VA: 0x2E43EB4
	private void ActiveListRefresh(List<SkillInfo> skillInfos, bool hasEquippedActiveSkill = false) { }

	// RVA: 0x2E46B68 Offset: 0x2E46B68 VA: 0x2E46B68
	private int GetSkillColor(char color) { }

	// RVA: 0x2E47488 Offset: 0x2E47488 VA: 0x2E47488
	private int SkillCompare(SkillInfo a, SkillInfo b) { }

	// RVA: 0x2E47690 Offset: 0x2E47690 VA: 0x2E47690
	private void CreateLeaderBoardMenu() { }

	[IteratorStateMachine]
	// RVA: 0x2E44798 Offset: 0x2E44798 VA: 0x2E44798
	private IEnumerator DisableDragUntilAnimationComplete() { }

	// RVA: 0x2E47720 Offset: 0x2E47720 VA: 0x2E47720
	private int GetInOtherSlotActiveSkillSlotIndex() { }

	// RVA: 0x2E4792C Offset: 0x2E4792C VA: 0x2E4792C
	private void OnTypeSelected(uint popMenuType) { }

	// RVA: 0x2E47A08 Offset: 0x2E47A08 VA: 0x2E47A08
	private void OnEquippedActiveSkillBtnClick() { }

	// RVA: 0x2E47B30 Offset: 0x2E47B30 VA: 0x2E47B30
	private void OnSearchBtnClick() { }

	// RVA: 0x2E47D64 Offset: 0x2E47D64 VA: 0x2E47D64
	private void OnInputChanged() { }

	// RVA: 0x2E47E10 Offset: 0x2E47E10 VA: 0x2E47E10
	private void OnClearBtnClick() { }

	// RVA: 0x2E47F58 Offset: 0x2E47F58 VA: 0x2E47F58
	private void OnSearchQuitBtnClick() { }

	// RVA: 0x2E48048 Offset: 0x2E48048 VA: 0x2E48048
	private void OnSearchEntrenceBtnClick() { }

	// RVA: 0x2E48114 Offset: 0x2E48114 VA: 0x2E48114
	private void OnPresetAgentPinStateChanged(int value, bool show) { }

	[IteratorStateMachine]
	// RVA: 0x2E48210 Offset: 0x2E48210 VA: 0x2E48210
	private IEnumerator AutoScrollCo(int value) { }

	// RVA: 0x2E48304 Offset: 0x2E48304 VA: 0x2E48304
	public void SetData(int slotindex) { }

	// RVA: 0x2E48634 Offset: 0x2E48634 VA: 0x2E48634
	public void SetSlot(int slotindex) { }

	// RVA: 0x2E486A0 Offset: 0x2E486A0 VA: 0x2E486A0 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2E48A84 Offset: 0x2E48A84 VA: 0x2E48A84 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2E48898 Offset: 0x2E48898 VA: 0x2E48898
	public void ScrollToItem(bool isActiveSkill) { }

	// RVA: 0x2E48B70 Offset: 0x2E48B70 VA: 0x2E48B70
	public void SetClickIndex(int index) { }

	// RVA: 0x2E42658 Offset: 0x2E42658 VA: 0x2E42658
	private void InitGuide() { }

	// RVA: 0x2E48BD8 Offset: 0x2E48BD8 VA: 0x2E48BD8
	private void StartNewSkillGuideV2() { }

	// RVA: 0x2E48428 Offset: 0x2E48428 VA: 0x2E48428
	private void DelayShowGuideV2() { }

	// RVA: 0x2E49430 Offset: 0x2E49430 VA: 0x2E49430 Slot: 71
	public override bool IgnoreEsc() { }

	// RVA: 0x2E49490 Offset: 0x2E49490 VA: 0x2E49490
	public bool get_ForbidEsc() { }

	// RVA: 0x2E494F0 Offset: 0x2E494F0 VA: 0x2E494F0
	public void set_ForbidEsc(bool value) { }

	// RVA: 0x2E43B68 Offset: 0x2E43B68 VA: 0x2E43B68
	private void CancelGuide() { }

	// RVA: 0x2E4271C Offset: 0x2E4271C VA: 0x2E4271C
	private void RefreshNewCharacterGuide() { }

	// RVA: 0x2E42790 Offset: 0x2E42790 VA: 0x2E42790
	private void RefreshNewCharacterTips() { }

	// RVA: 0x2E49558 Offset: 0x2E49558 VA: 0x2E49558
	private void onUpdateNewCharacterGuide() { }

	// RVA: 0x2E49A68 Offset: 0x2E49A68 VA: 0x2E49A68
	private bool CheckIsSkillShowing(uint avatarID) { }

	// RVA: 0x2E49844 Offset: 0x2E49844 VA: 0x2E49844
	private int GetSkillItemIndexInTable(uint avatarID) { }

	// RVA: 0x2E49B20 Offset: 0x2E49B20 VA: 0x2E49B20
	public void ScrollToIndexBySkillAvatarID(uint avatarID) { }

	// RVA: 0x2E49CB8 Offset: 0x2E49CB8 VA: 0x2E49CB8
	private void Update() { }

	// RVA: 0x2E49D18 Offset: 0x2E49D18 VA: 0x2E49D18
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2E49DF4 Offset: 0x2E49DF4 VA: 0x2E49DF4
	private void <OnUIInit>b__22_0() { }

	[CompilerGenerated]
	// RVA: 0x2E49DFC Offset: 0x2E49DFC VA: 0x2E49DFC
	private void <OnUIInit>b__22_1() { }

	[CompilerGenerated]
	// RVA: 0x2E49E04 Offset: 0x2E49E04 VA: 0x2E49E04
	private void <OnUIInit>b__22_2() { }

	[CompilerGenerated]
	// RVA: 0x2E49E0C Offset: 0x2E49E0C VA: 0x2E49E0C
	private void <OnUIInit>b__22_3() { }

	[CompilerGenerated]
	// RVA: 0x2E49E14 Offset: 0x2E49E14 VA: 0x2E49E14
	private void <OnUIInit>b__22_4() { }

	[CompilerGenerated]
	// RVA: 0x2E49E1C Offset: 0x2E49E1C VA: 0x2E49E1C
	private UITable2.IUITable2Item <InitPassiveSkillTemplate>b__42_0() { }

	[CompilerGenerated]
	// RVA: 0x2E49F90 Offset: 0x2E49F90 VA: 0x2E49F90
	private UITable2.IUITable2Item <InitPassiveSkillTemplate>b__42_1() { }

	[CompilerGenerated]
	// RVA: 0x2E4A098 Offset: 0x2E4A098 VA: 0x2E4A098
	private UITable2.IUITable2Item <InitPassiveSkillTemplate>b__42_2() { }

	[CompilerGenerated]
	// RVA: 0x2E4A1A0 Offset: 0x2E4A1A0 VA: 0x2E4A1A0
	private UITable2.IUITable2Item <InitActiveSkillTemplate>b__44_0() { }

	[CompilerGenerated]
	// RVA: 0x2E4A27C Offset: 0x2E4A27C VA: 0x2E4A27C
	private UITable2.IUITable2Item <InitActiveSkillTemplate>b__44_1() { }

	[CompilerGenerated]
	// RVA: 0x2E4A384 Offset: 0x2E4A384 VA: 0x2E4A384
	private UITable2.IUITable2Item <InitActiveSkillTemplate>b__44_2() { }

	[CompilerGenerated]
	// RVA: 0x2E4A3A0 Offset: 0x2E4A3A0 VA: 0x2E4A3A0
	private void <DelayShowGuideV2>b__82_0() { }

	// RVA: 0x2E4A3A4 Offset: 0x2E4A3A4 VA: 0x2E4A3A4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E4A3AC Offset: 0x2E4A3AC VA: 0x2E4A3AC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2E4A3B4 Offset: 0x2E4A3B4 VA: 0x2E4A3B4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2E4A3BC Offset: 0x2E4A3BC VA: 0x2E4A3BC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2E4A3C4 Offset: 0x2E4A3C4 VA: 0x2E4A3C4
	public void <>iFixBaseProxy_Awake() { }

	// RVA: 0x2E4A3CC Offset: 0x2E4A3CC VA: 0x2E4A3CC
	public bool <>iFixBaseProxy_ClosedByEsc() { }

	// RVA: 0x2E4A3D4 Offset: 0x2E4A3D4 VA: 0x2E4A3D4
	public bool <>iFixBaseProxy_IgnoreEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum SkillTemplateType // TypeDefIndex: 19924
{

	// Fields
	public int value__; // 0x0
	public const UIBuildChooseAvatarSkillSideController.SkillTemplateType SkillItem = 0;
	public const UIBuildChooseAvatarSkillSideController.SkillTemplateType SplitLine = 1;
	public const UIBuildChooseAvatarSkillSideController.SkillTemplateType RecSplitLine = 2;
	public const UIBuildChooseAvatarSkillSideController.SkillTemplateType ActiveEquipped = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 19925
{

	// Fields
	public UIModelAvatarProfile model; // 0x10

	// Methods

	// RVA: 0x2E46C04 Offset: 0x2E46C04 VA: 0x2E46C04
	public void .ctor() { }

	// RVA: 0x2E4A3DC Offset: 0x2E4A3DC VA: 0x2E4A3DC
	internal bool <AppendNotOwnSkills>b__0(AvatarProfile a) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <AutoScrollCo>d__68 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19926
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBuildChooseAvatarSkillSideController <>4__this; // 0x20
	public int value; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2E482D8 Offset: 0x2E482D8 VA: 0x2E482D8
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2E4A444 Offset: 0x2E4A444 VA: 0x2E4A444 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2E4A448 Offset: 0x2E4A448 VA: 0x2E4A448 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2E4A754 Offset: 0x2E4A754 VA: 0x2E4A754 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2E4A75C Offset: 0x2E4A75C VA: 0x2E4A75C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2E4A79C Offset: 0x2E4A79C VA: 0x2E4A79C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DisableDragUntilAnimationComplete>d__56 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 19927
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBuildChooseAvatarSkillSideController <>4__this; // 0x20
	private UIScrollView <scrollView>5__2; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2E476F4 Offset: 0x2E476F4 VA: 0x2E476F4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2E4A7A4 Offset: 0x2E4A7A4 VA: 0x2E4A7A4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2E4A7A8 Offset: 0x2E4A7A8 VA: 0x2E4A7A8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x2E4A9FC Offset: 0x2E4A9FC VA: 0x2E4A9FC Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2E4AA04 Offset: 0x2E4AA04 VA: 0x2E4AA04 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2E4AA44 Offset: 0x2E4AA44 VA: 0x2E4AA44 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
