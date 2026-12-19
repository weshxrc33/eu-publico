// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWorkshopAchievementController : UIBaseController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 23898
{

	// Fields
	private UIWorkshopAchievementsListView m_View; // 0xB0
	private UIPopMenuSmallControler m_StatusFilterPopMenuCtrl; // 0xB8
	private SceneEditSlotInfo m_SceneEditSlotInfo; // 0xC0
	private UIModelWorkshopAchievement m_Model; // 0xC8
	private string m_WorkshopCode; // 0xD0
	private string m_Language; // 0xD8
	private int m_StatusFilter; // 0xE0
	private WorkshopAchievementInfo m_SelectedAchievement; // 0xE8
	private readonly List<WorkshopAchievementInfo> m_AllAchievements; // 0xF0
	private readonly List<WorkshopAchievementInfo> m_FilteredAchievements; // 0xF8
	private static readonly string[] StatusKeys; // 0x0

	// Methods

	// RVA: 0x4191DB0 Offset: 0x4191DB0 VA: 0x4191DB0
	public static ResourceID GetResourceID() { }

	// RVA: 0x4191E64 Offset: 0x4191E64 VA: 0x4191E64 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x41925F4 Offset: 0x41925F4 VA: 0x41925F4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x41926AC Offset: 0x41926AC VA: 0x41926AC
	public void MarkAchievementsViewed() { }

	// RVA: 0x419271C Offset: 0x419271C VA: 0x419271C
	private void InjectStatusFilter() { }

	// RVA: 0x4192A3C Offset: 0x4192A3C VA: 0x4192A3C
	private void OnStatusFilterChanged(object data) { }

	// RVA: 0x4192B08 Offset: 0x4192B08 VA: 0x4192B08
	private void RefreshAchievements() { }

	// RVA: 0x41933A8 Offset: 0x41933A8 VA: 0x41933A8 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4193644 Offset: 0x4193644 VA: 0x4193644 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x41936B8 Offset: 0x41936B8 VA: 0x41936B8 Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x4193808 Offset: 0x4193808 VA: 0x4193808
	private void ShowAchievementDetails(int index) { }

	// RVA: 0x419442C Offset: 0x419442C VA: 0x419442C
	private void OnDetailsIconLoaded() { }

	// RVA: 0x4193DC0 Offset: 0x4193DC0 VA: 0x4193DC0
	private void PositionAchievementDetails() { }

	// RVA: 0x4192558 Offset: 0x4192558 VA: 0x4192558
	private void HideAchievementDetails() { }

	// RVA: 0x41944A8 Offset: 0x41944A8 VA: 0x41944A8
	private void OnAchievementShareBtnClick() { }

	// RVA: 0x4194778 Offset: 0x4194778 VA: 0x4194778 Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x41947E8 Offset: 0x41947E8 VA: 0x41947E8
	private void OnShareAchievementsListBtnClick() { }

	// RVA: 0x41948E0 Offset: 0x41948E0 VA: 0x41948E0
	private int GetFirstVisibleAchievementIndex() { }

	[IDTag(0)]
	// RVA: 0x4194B38 Offset: 0x4194B38 VA: 0x4194B38
	private void OpenAchievementsShare(IList<WorkshopAchievementInfo> achievements) { }

	[IDTag(1)]
	// RVA: 0x4194524 Offset: 0x4194524 VA: 0x4194524
	private void OpenAchievementsShare(WorkshopAchievementInfo achievement) { }

	// RVA: 0x4194D8C Offset: 0x4194D8C VA: 0x4194D8C
	public void SetSceneEditSlotInfo(SceneEditSlotInfo info) { }

	// RVA: 0x419354C Offset: 0x419354C VA: 0x419354C
	private void RequestAchievements() { }

	// RVA: 0x4194FC8 Offset: 0x4194FC8 VA: 0x4194FC8
	public void .ctor() { }

	// RVA: 0x41950A4 Offset: 0x41950A4 VA: 0x41950A4
	private static void .cctor() { }

	// RVA: 0x41951B8 Offset: 0x41951B8 VA: 0x41951B8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x41951C0 Offset: 0x41951C0 VA: 0x41951C0
	public void <>iFixBaseProxy_OnUIClose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass17_0 // TypeDefIndex: 23897
{

	// Fields
	public HashSet<ulong> newAchievementIDs; // 0x10
	public Dictionary<WorkshopAchievementInfo, int> originalOrder; // 0x18

	// Methods

	// RVA: 0x4193360 Offset: 0x4193360 VA: 0x4193360
	public void .ctor() { }

	// RVA: 0x41951C8 Offset: 0x41951C8 VA: 0x41951C8
	internal int <RefreshAchievements>b__0(WorkshopAchievementInfo left, WorkshopAchievementInfo right) { }
}
