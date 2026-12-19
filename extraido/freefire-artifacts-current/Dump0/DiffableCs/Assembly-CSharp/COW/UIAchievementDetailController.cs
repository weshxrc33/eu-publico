// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIAchievementDetailController : UIBaseController // TypeDefIndex: 14718
{

	// Fields
	private UIAchievementDetailView m_View; // 0xB0
	private const int MAX_ITEM_COUNT = 3;
	private const float FRIEND_ACHIEVEMENT_LABEL_POS_Y = -297;
	private const float FRIEND_ACHIEVEMENT_LABEL_TENTH_EGG_POS_Y = -255;
	private UIAchievementDetailItemController[] itemCtrls; // 0xB8
	private UIAchievementDetailBigEventItemController m_BigEventDetailCtrl; // 0xC0
	private List<uint> m_SortedIds; // 0xC8
	private List<AchievementEntryInfo> m_SortedInfos; // 0xD0
	private int m_CurAchievementIdSortedIndex; // 0xD8
	private UIModelAchievement m_Model; // 0xE0
	private Coroutine m_AnimCor; // 0xE8
	private uint m_AchievementId; // 0xF0
	private EAchievement.Type m_CurType; // 0xF4
	private UIAnniversaryRemindWndController m_AnniversaryRemindWndCtrl; // 0xF8
	private bool m_IsOther; // 0x100
	private int m_BaseDepth; // 0x104
	private bool m_SkipUncompletedTailEgg; // 0x108

	// Properties
	public uint AchievementId { get; }

	// Methods

	// RVA: 0x16E4014 Offset: 0x16E4014 VA: 0x16E4014
	public uint get_AchievementId() { }

	// RVA: 0x16E406C Offset: 0x16E406C VA: 0x16E406C
	public static ResourceID GetResourceID() { }

	// RVA: 0x16E4110 Offset: 0x16E4110 VA: 0x16E4110 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x16E451C Offset: 0x16E451C VA: 0x16E451C
	private void InitChildCtrls() { }

	// RVA: 0x16E4854 Offset: 0x16E4854 VA: 0x16E4854
	public void SetViewData(uint achievementId, List<uint> sortedIds, EAchievement.Type curType, bool skipUncompletedTailEgg = true) { }

	// RVA: 0x16E4AAC Offset: 0x16E4AAC VA: 0x16E4AAC
	public void SetPopupViewData(uint achievementId, List<uint> sortedIds, List<AchievementEntryInfo> sortedInfos, EAchievement.Type curType) { }

	// RVA: 0x16E4DCC Offset: 0x16E4DCC VA: 0x16E4DCC
	private void SetViewDataBySortedIndex(int sortedIndex, bool isPre) { }

	// RVA: 0x16E49C4 Offset: 0x16E49C4 VA: 0x16E49C4
	private void RefreshMainUI() { }

	// RVA: 0x16E598C Offset: 0x16E598C VA: 0x16E598C
	private bool IsCurrentSeasonYearAchievement() { }

	// RVA: 0x16E4F78 Offset: 0x16E4F78 VA: 0x16E4F78
	private void RefreshDetailBg() { }

	// RVA: 0x16E5C54 Offset: 0x16E5C54 VA: 0x16E5C54
	private void RefreshDetailBgNodes(bool useTenthEggBg) { }

	// RVA: 0x16E4C30 Offset: 0x16E4C30 VA: 0x16E4C30
	private void RefreshPopupMainUI() { }

	// RVA: 0x16E5144 Offset: 0x16E5144 VA: 0x16E5144
	private void RefreshMainUIInternal(AchievementEntryInfo entryInfo, List<AchievementEntryDesc> entryDescList, uint curLevel, bool isCompleted, bool isBigEvent, bool isPopup) { }

	// RVA: 0x16E5DBC Offset: 0x16E5DBC VA: 0x16E5DBC
	private void InitView() { }

	// RVA: 0x16E76D8 Offset: 0x16E76D8 VA: 0x16E76D8
	public void RefreshFriendAchievementLabel(uint achId) { }

	[IteratorStateMachine]
	// RVA: 0x16E7630 Offset: 0x16E7630 VA: 0x16E7630
	private IEnumerator PlayAllItemAnim() { }

	// RVA: 0x16E77A8 Offset: 0x16E77A8 VA: 0x16E77A8
	private void SetScreenshotObjActive(bool isBefore) { }

	// RVA: 0x16E6064 Offset: 0x16E6064 VA: 0x16E6064
	private void RefreshAnniversaryEntrance() { }

	// RVA: 0x16E7A8C Offset: 0x16E7A8C VA: 0x16E7A8C
	private void OnBtnPreAchievementClick() { }

	// RVA: 0x16E7AF0 Offset: 0x16E7AF0 VA: 0x16E7AF0
	private void OnBtnNextAchievementClick() { }

	// RVA: 0x16E7B54 Offset: 0x16E7B54 VA: 0x16E7B54
	private void OnBtnAnniversaryClick() { }

	// RVA: 0x16E7E10 Offset: 0x16E7E10 VA: 0x16E7E10
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x16E7ECC Offset: 0x16E7ECC VA: 0x16E7ECC
	private bool <RefreshPopupMainUI>b__29_0(AchievementEntryInfo info) { }

	// RVA: 0x16E7EF0 Offset: 0x16E7EF0 VA: 0x16E7EF0
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass22_0 // TypeDefIndex: 14715
{

	// Fields
	public uint achievementId; // 0x10

	// Methods

	// RVA: 0x16E49BC Offset: 0x16E49BC VA: 0x16E49BC
	public void .ctor() { }

	// RVA: 0x16E7EF8 Offset: 0x16E7EF8 VA: 0x16E7EF8
	internal bool <SetViewData>b__0(uint value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass23_0 // TypeDefIndex: 14716
{

	// Fields
	public uint achievementId; // 0x10

	// Methods

	// RVA: 0x16E4C28 Offset: 0x16E4C28 VA: 0x16E4C28
	public void .ctor() { }

	// RVA: 0x16E7F08 Offset: 0x16E7F08 VA: 0x16E7F08
	internal bool <SetPopupViewData>b__0(uint value) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAllItemAnim>d__33 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14717
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIAchievementDetailController <>4__this; // 0x20
	private WaitForSeconds <waitSecond>5__2; // 0x28
	private int <i>5__3; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x16E777C Offset: 0x16E777C VA: 0x16E777C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x16E7F18 Offset: 0x16E7F18 VA: 0x16E7F18 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x16E7F1C Offset: 0x16E7F1C VA: 0x16E7F1C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x16E8320 Offset: 0x16E8320 VA: 0x16E8320 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x16E8328 Offset: 0x16E8328 VA: 0x16E8328 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x16E8368 Offset: 0x16E8368 VA: 0x16E8368 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
