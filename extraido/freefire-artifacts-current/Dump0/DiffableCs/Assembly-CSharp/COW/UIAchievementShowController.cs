// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIAchievementShowController : UIBaseController, IEasyList, IGuideQueueContainer // TypeDefIndex: 19722
{

	// Fields
	private UIAchievementShowView m_View; // 0xB0
	private readonly int m_MaxAchievementShowNum; // 0xB8
	private List<UIAchievementCommonController> m_UIAchievementCommonCtrlList; // 0xC0
	private UIModelAchievement m_ModelAchievement; // 0xC8
	private List<AchievementProfileItemData> m_AchievementProfileItemList; // 0xD0
	private List<uint> m_CompletedAchievement; // 0xD8
	private uint m_SelectedAchievementId; // 0xE0
	private AchievementProfileItemData m_SelectedInfo; // 0xE8
	private bool m_HasPreInfo; // 0xF0
	private bool m_HasAchChanged; // 0xF1
	private List<AchievementProfileItemData> m_CurSelectAchievementList; // 0xF8
	private const string GUIDE_STEP1_KEY = "AchievementShow_Step1_Account{0}";
	private const string GUIDE_STEP2_KEY = "AchievementShow_Step2_Account{0}";
	private const string GUIDE_STEP3_KEY = "AchievementShow_Step3_Account{0}";
	private const string GUIDE_STEP4_KEY = "AchievementShow_Step4_Account{0}";
	private GuideQueue m_GuideQueue; // 0x100
	private bool m_HasDoneGuide; // 0x108

	// Properties
	public AchievementProfileItemData SelectedInfo { get; }
	public List<AchievementProfileItemData> CurSelectAchievementList { get; }

	// Methods

	// RVA: 0x2D04D30 Offset: 0x2D04D30 VA: 0x2D04D30
	public AchievementProfileItemData get_SelectedInfo() { }

	// RVA: 0x2D04D88 Offset: 0x2D04D88 VA: 0x2D04D88
	public List<AchievementProfileItemData> get_CurSelectAchievementList() { }

	// RVA: 0x2D04DE0 Offset: 0x2D04DE0 VA: 0x2D04DE0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D04E8C Offset: 0x2D04E8C VA: 0x2D04E8C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D060A4 Offset: 0x2D060A4 VA: 0x2D060A4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2D065F8 Offset: 0x2D065F8 VA: 0x2D065F8 Slot: 56
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2D066D8 Offset: 0x2D066D8 VA: 0x2D066D8 Slot: 57
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2D050F8 Offset: 0x2D050F8 VA: 0x2D050F8
	private void InitAchievementDisplayContainer() { }

	// RVA: 0x2D053C0 Offset: 0x2D053C0 VA: 0x2D053C0
	private void InitAchievementSelectContainer() { }

	// RVA: 0x2D05854 Offset: 0x2D05854 VA: 0x2D05854
	private void InitEventDelegate() { }

	// RVA: 0x2D068E8 Offset: 0x2D068E8 VA: 0x2D068E8
	public void UnSelectAllAchievement() { }

	// RVA: 0x2D06AB8 Offset: 0x2D06AB8 VA: 0x2D06AB8
	public void UnSelectEasyListItem() { }

	// RVA: 0x2D06BD0 Offset: 0x2D06BD0 VA: 0x2D06BD0
	public void SelectAndScrollToEasyListItem() { }

	// RVA: 0x2D06CF8 Offset: 0x2D06CF8 VA: 0x2D06CF8
	private void ComputeScrollViewPosition(UIEasyList grid) { }

	// RVA: 0x2D06DD0 Offset: 0x2D06DD0 VA: 0x2D06DD0
	private int GetSelectedController() { }

	// RVA: 0x2D06EC8 Offset: 0x2D06EC8 VA: 0x2D06EC8
	public void OnAchievementItemClick(AchievementProfileItemData info) { }

	// RVA: 0x2D06F54 Offset: 0x2D06F54 VA: 0x2D06F54
	public void RefreshAchievementDesc(uint achievementId) { }

	// RVA: 0x2D05A5C Offset: 0x2D05A5C VA: 0x2D05A5C
	public void RefreshAchievementBtnState(EAchievementBtnState state) { }

	// RVA: 0x2D06748 Offset: 0x2D06748 VA: 0x2D06748
	public void RefreshAchievementDisplay() { }

	// RVA: 0x2D0721C Offset: 0x2D0721C VA: 0x2D0721C
	private void OnAchievementBtnClick() { }

	// RVA: 0x2D06120 Offset: 0x2D06120 VA: 0x2D06120
	private void UpdateEquippedAchievement() { }

	// RVA: 0x2D05D90 Offset: 0x2D05D90 VA: 0x2D05D90
	private void HighLightItem(int itemIndex) { }

	// RVA: 0x2D05EE4 Offset: 0x2D05EE4 VA: 0x2D05EE4
	private void InitGuideQueue() { }

	// RVA: 0x2D05F74 Offset: 0x2D05F74 VA: 0x2D05F74
	private void StartAchievementShowGuide() { }

	// RVA: 0x2D07668 Offset: 0x2D07668 VA: 0x2D07668
	private void AddGuideQueueSteps() { }

	// RVA: 0x2D07C5C Offset: 0x2D07C5C VA: 0x2D07C5C Slot: 58
	public bool IsAvailable() { }

	// RVA: 0x2D07D14 Offset: 0x2D07D14 VA: 0x2D07D14 Slot: 59
	public bool IsStepAvailable(string stepKey, out UIWidget targetWidget, out UIButton finishButton) { }

	// RVA: 0x2D080AC Offset: 0x2D080AC VA: 0x2D080AC Slot: 60
	public GameObject GetGuideMask() { }

	// RVA: 0x2D0811C Offset: 0x2D0811C VA: 0x2D0811C Slot: 61
	public UICommonGuideController OpenGuideController(string stepKey) { }

	// RVA: 0x2D08244 Offset: 0x2D08244 VA: 0x2D08244
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2D08334 Offset: 0x2D08334 VA: 0x2D08334
	private bool <SelectAndScrollToEasyListItem>b__25_0(uint id) { }

	[CompilerGenerated]
	// RVA: 0x2D08354 Offset: 0x2D08354 VA: 0x2D08354
	private bool <OnAchievementBtnClick>b__32_0(AchievementProfileItemData info) { }

	[CompilerGenerated]
	// RVA: 0x2D08384 Offset: 0x2D08384 VA: 0x2D08384
	private bool <OnAchievementBtnClick>b__32_1(AchievementProfileItemData info) { }

	// RVA: 0x2D083B4 Offset: 0x2D083B4 VA: 0x2D083B4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D083BC Offset: 0x2D083BC VA: 0x2D083BC
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19719
{

	// Fields
	public static readonly UIAchievementShowController.<>c <>9; // 0x0
	public static EventDelegate.Callback <>9__22_0; // 0x8

	// Methods

	// RVA: 0x2D083C4 Offset: 0x2D083C4 VA: 0x2D083C4
	private static void .cctor() { }

	// RVA: 0x2D08428 Offset: 0x2D08428 VA: 0x2D08428
	public void .ctor() { }

	// RVA: 0x2D08430 Offset: 0x2D08430 VA: 0x2D08430
	internal void <InitEventDelegate>b__22_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0 // TypeDefIndex: 19720
{

	// Fields
	public uint id; // 0x10

	// Methods

	// RVA: 0x2D068E0 Offset: 0x2D068E0 VA: 0x2D068E0
	public void .ctor() { }

	// RVA: 0x2D084AC Offset: 0x2D084AC VA: 0x2D084AC
	internal bool <InitAchievementSelectContainer>b__0(AchievementProfileItemData info) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass33_0 // TypeDefIndex: 19721
{

	// Fields
	public AchievementProfileItemData item; // 0x10

	// Methods

	// RVA: 0x2D07620 Offset: 0x2D07620 VA: 0x2D07620
	public void .ctor() { }

	// RVA: 0x2D084D0 Offset: 0x2D084D0 VA: 0x2D084D0
	internal bool <UpdateEquippedAchievement>b__0(EquipAchInfo e) { }
}
