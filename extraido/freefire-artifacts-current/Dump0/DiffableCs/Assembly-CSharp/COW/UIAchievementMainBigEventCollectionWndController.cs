// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAchievementMainBigEventCollectionWndController : UIPopupWindowController, IEasyList // TypeDefIndex: 14726
{

	// Fields
	private UIAchievementMainBigEventCollectionWndView m_View; // 0xF0
	private List<Transform> m_ItemTransList; // 0xF8
	private List<UIAchievementMainBigEventItemController> m_ItemCtrlList; // 0x100
	protected List<AchievementEntryInfo> m_Data; // 0x108
	private UIModelProfileCustom m_ModelProfileCustom; // 0x110
	private UIModelAchievement m_ModelAchivement; // 0x118
	protected EBigEventCollectionWndType m_Type; // 0x120
	private GameObject m_PrimeAvatarFrame; // 0x128
	private ResourceID m_AvatarFrameRes; // 0x130
	private int m_CurrentPage; // 0x134
	private int m_TotalPage; // 0x138
	private int m_CurrentSelectIndex; // 0x13C
	private uint m_CurrentCoverId; // 0x140
	private bool m_IsSelf; // 0x144
	private bool m_InEdit; // 0x145
	private const int PAGE_NUM = 8;
	private const int PROFILE_CUSTOM_OFFSET = 20;
	protected bool m_IsCDNReady; // 0x146
	protected bool m_IsGlassBGReady; // 0x147

	// Methods

	// RVA: 0x16EB4F8 Offset: 0x16EB4F8 VA: 0x16EB4F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x16EB59C Offset: 0x16EB59C VA: 0x16EB59C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x16EBCE0 Offset: 0x16EBCE0 VA: 0x16EBCE0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x16EBE58 Offset: 0x16EBE58 VA: 0x16EBE58 Slot: 78
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x16EC0AC Offset: 0x16EC0AC VA: 0x16EC0AC Slot: 79
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x16EC114 Offset: 0x16EC114 VA: 0x16EC114
	public void SetViewData(List<AchievementEntryInfo> data, uint coverId, bool isSelf, bool isInEdit, EBigEventCollectionWndType type) { }

	// RVA: 0x16EC848 Offset: 0x16EC848 VA: 0x16EC848
	public void SetCurrentSelectIndex(uint bigEventId) { }

	// RVA: 0x16EC930 Offset: 0x16EC930 VA: 0x16EC930
	public UIAchievementMainBigEventCollectionWndView GetView() { }

	// RVA: 0x16EC988 Offset: 0x16EC988 VA: 0x16EC988
	public void ShowDetailPopupWindow(uint bigEventId) { }

	// RVA: 0x16EC304 Offset: 0x16EC304 VA: 0x16EC304
	protected void RefreshInfo(string key = "", uint completedNum = 0, uint allNum = 0) { }

	// RVA: 0x16ECC74 Offset: 0x16ECC74 VA: 0x16ECC74
	private void RefreshPreviewCDN() { }

	// RVA: 0x16ED150 Offset: 0x16ED150 VA: 0x16ED150
	protected void RefreshBigEventView() { }

	// RVA: 0x16EC778 Offset: 0x16EC778 VA: 0x16EC778
	private void RefreshBigEventScrollView() { }

	// RVA: 0x16ED58C Offset: 0x16ED58C VA: 0x16ED58C
	private void OnButtonCloseClick() { }

	// RVA: 0x16ECE14 Offset: 0x16ECE14 VA: 0x16ECE14
	private void UpdatePlayerBasicInfo() { }

	[IDTag(1)]
	// RVA: 0x16EDA94 Offset: 0x16EDA94 VA: 0x16EDA94
	private void UpdateBanner(uint bannerId) { }

	[IDTag(0)]
	// RVA: 0x16EDB98 Offset: 0x16EDB98 VA: 0x16EDB98
	public void UpdateBanner(BannerData bannerdata) { }

	// RVA: 0x16ED5E8 Offset: 0x16ED5E8 VA: 0x16ED5E8
	private void RefreshPrimeAvatarFrame(BaseProfileInfo data) { }

	// RVA: 0x16EBD5C Offset: 0x16EBD5C VA: 0x16EBD5C
	private void SetBigEventCollectionCover() { }

	// RVA: 0x16EDD38 Offset: 0x16EDD38 VA: 0x16EDD38
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x16EDDC4 Offset: 0x16EDDC4 VA: 0x16EDDC4
	private void <RefreshPreviewCDN>b__29_0() { }

	// RVA: 0x16EDE6C Offset: 0x16EDE6C VA: 0x16EDE6C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x16EDE74 Offset: 0x16EDE74 VA: 0x16EDE74
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14725
{

	// Fields
	public static readonly UIAchievementMainBigEventCollectionWndController.<>c <>9; // 0x0
	public static Converter<AchievementEntryInfo, uint> <>9__27_0; // 0x8

	// Methods

	// RVA: 0x16EDE7C Offset: 0x16EDE7C VA: 0x16EDE7C
	private static void .cctor() { }

	// RVA: 0x16EDEE0 Offset: 0x16EDEE0 VA: 0x16EDEE0
	public void .ctor() { }

	// RVA: 0x16EDEE8 Offset: 0x16EDEE8 VA: 0x16EDEE8
	internal uint <ShowDetailPopupWindow>b__27_0(AchievementEntryInfo info) { }
}
