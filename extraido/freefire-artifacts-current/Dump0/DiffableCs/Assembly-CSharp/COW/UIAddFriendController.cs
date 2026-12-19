// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAddFriendController : UIBaseController, IUIModelDataChangeObserver, IEasyList // TypeDefIndex: 19725
{

	// Fields
	private UIAddFriendView m_View; // 0xB0
	private bool m_HasSearch; // 0xB8
	private int m_scrollWidth; // 0xBC
	private UIModelQRCode m_ModelQRCode; // 0xC0
	private UIPopMenuSmallControler m_TimeActivePopMenuController; // 0xC8
	private UIPopMenuSmallControler m_ModePreferPopMenuController; // 0xD0
	private UIPopMenuSmallControler m_GenderPopMenuController; // 0xD8
	private UISelectLanguageController m_UISelectLanguageController; // 0xE0
	private List<PlayerSocialTagsData> m_GenderList; // 0xE8
	private List<PlayerSocialTagsData> m_TimeActiveList; // 0xF0
	private List<PlayerSocialTagsData> m_ModePreferList; // 0xF8
	private List<PopMenuData> m_LanguageDataList; // 0x100
	private const int TOGGLE_GROUP_ID = 117;
	private string ADD_FRIEND_FILTER; // 0x108
	private ESocial.Language m_SelectedLanguage; // 0x110
	private ESocial.Gender m_SelectedGender; // 0x114
	private ESocial.TimeActive m_SelectedTimeActive; // 0x118
	private ESocial.ModePrefer m_SelectedModePrefer; // 0x11C
	private Vector4 m_ExpandRegion; // 0x120
	private Vector3 m_ExpandPos; // 0x130
	private Vector4 m_ShrinkRegion; // 0x13C
	private Vector3 m_ShrinkPos; // 0x14C
	private bool m_IsExpand; // 0x158
	private UIFriendController.EFriendSearchType m_SearchType; // 0x15C
	[CompilerGenerated]
	private uint <RefreshState>k__BackingField; // 0x160

	// Properties
	public UIFriendController.EFriendSearchType SearchType { get; }
	public uint RefreshState { get; set; }
	public EFriendTabType CurrentTabType { get; }

	// Methods

	// RVA: 0x2D0AC80 Offset: 0x2D0AC80 VA: 0x2D0AC80
	public UIFriendController.EFriendSearchType get_SearchType() { }

	[CompilerGenerated]
	// RVA: 0x2D0ACE0 Offset: 0x2D0ACE0 VA: 0x2D0ACE0
	public uint get_RefreshState() { }

	[CompilerGenerated]
	// RVA: 0x2D0ACE8 Offset: 0x2D0ACE8 VA: 0x2D0ACE8
	private void set_RefreshState(uint value) { }

	// RVA: 0x2D0ACF0 Offset: 0x2D0ACF0 VA: 0x2D0ACF0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2D0AD9C Offset: 0x2D0AD9C VA: 0x2D0AD9C
	public EFriendTabType get_CurrentTabType() { }

	// RVA: 0x2D0ADFC Offset: 0x2D0ADFC VA: 0x2D0ADFC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2D0AE84 Offset: 0x2D0AE84 VA: 0x2D0AE84 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2D0BFC8 Offset: 0x2D0BFC8 VA: 0x2D0BFC8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2D0B890 Offset: 0x2D0B890 VA: 0x2D0B890
	private void InitPopMenus() { }

	// RVA: 0x2D0C08C Offset: 0x2D0C08C VA: 0x2D0C08C
	public void SetViewData(int width) { }

	// RVA: 0x2D0C20C Offset: 0x2D0C20C VA: 0x2D0C20C
	private void OnSearchBtnClick() { }

	// RVA: 0x2D0C598 Offset: 0x2D0C598 VA: 0x2D0C598
	private void OnInputSubmit() { }

	// RVA: 0x2D0C464 Offset: 0x2D0C464 VA: 0x2D0C464
	public bool IsDefaultSearch() { }

	// RVA: 0x2D0C868 Offset: 0x2D0C868 VA: 0x2D0C868
	public bool IsLanguageDefault() { }

	// RVA: 0x2D0C8D0 Offset: 0x2D0C8D0 VA: 0x2D0C8D0
	public bool IsModePreferDefault() { }

	// RVA: 0x2D0C938 Offset: 0x2D0C938 VA: 0x2D0C938
	public bool isTimeActiveDefault() { }

	// RVA: 0x2D0C9A0 Offset: 0x2D0C9A0 VA: 0x2D0C9A0
	private void OnRefreshBtnClick() { }

	// RVA: 0x2D0CD34 Offset: 0x2D0CD34 VA: 0x2D0CD34
	public void OnRefreshSelectBtnClick() { }

	// RVA: 0x2D0D198 Offset: 0x2D0D198 VA: 0x2D0D198
	private void OnLanguageBtnClick() { }

	// RVA: 0x2D0D898 Offset: 0x2D0D898 VA: 0x2D0D898
	private void OnSearchInputChange() { }

	// RVA: 0x2D0D91C Offset: 0x2D0D91C VA: 0x2D0D91C
	private void RefreshShrinkView() { }

	// RVA: 0x2D0DC8C Offset: 0x2D0DC8C VA: 0x2D0DC8C
	private void RefreshExpandView() { }

	// RVA: 0x2D0BF0C Offset: 0x2D0BF0C VA: 0x2D0BF0C
	private void RefreshTopView() { }

	// RVA: 0x2D0DFB8 Offset: 0x2D0DFB8 VA: 0x2D0DFB8
	private void OnExpandBtnOnClick() { }

	// RVA: 0x2D0E154 Offset: 0x2D0E154 VA: 0x2D0E154
	private void OnClearButtonClicked() { }

	// RVA: 0x2D0E44C Offset: 0x2D0E44C VA: 0x2D0E44C
	private void OnQRCodeBtnClick() { }

	// RVA: 0x2D0E640 Offset: 0x2D0E640 VA: 0x2D0E640
	private void OnQRCodeScanBtnClick() { }

	// RVA: 0x2D0E764 Offset: 0x2D0E764 VA: 0x2D0E764
	private void OnSearchInputGetFocus() { }

	// RVA: 0x2D0E828 Offset: 0x2D0E828 VA: 0x2D0E828 Slot: 58
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x2D0E924 Offset: 0x2D0E924 VA: 0x2D0E924 Slot: 59
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2D0E994 Offset: 0x2D0E994 VA: 0x2D0E994 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2D0EF78 Offset: 0x2D0EF78 VA: 0x2D0EF78 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2D0ED40 Offset: 0x2D0ED40 VA: 0x2D0ED40
	private void RefreshList(List<FriendAccountInfo> accountList, bool keep_page = false) { }

	// RVA: 0x2D0D4E8 Offset: 0x2D0D4E8 VA: 0x2D0D4E8
	private void InitLanguageList() { }

	// RVA: 0x2D0F004 Offset: 0x2D0F004 VA: 0x2D0F004
	private void GenerateGenderMenuData() { }

	// RVA: 0x2D0F458 Offset: 0x2D0F458 VA: 0x2D0F458
	private void GenerateTimeActiveMenuData() { }

	// RVA: 0x2D0F8D8 Offset: 0x2D0F8D8 VA: 0x2D0F8D8
	private void GenerateModePreferMenuData() { }

	// RVA: 0x2D0FD58 Offset: 0x2D0FD58 VA: 0x2D0FD58
	private void OnGenderSelected(object obj) { }

	// RVA: 0x2D0FF5C Offset: 0x2D0FF5C VA: 0x2D0FF5C
	private void OnTimeActiveSelected(object obj) { }

	// RVA: 0x2D10160 Offset: 0x2D10160 VA: 0x2D10160
	private void OnModeHobbySelected(object obj) { }

	// RVA: 0x2D10364 Offset: 0x2D10364 VA: 0x2D10364
	private void OnLocLanguageSelect(object obj) { }

	// RVA: 0x2D105B8 Offset: 0x2D105B8 VA: 0x2D105B8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2D10778 Offset: 0x2D10778 VA: 0x2D10778
	private bool <InitPopMenus>b__37_0(PlayerSocialTagsData x) { }

	[CompilerGenerated]
	// RVA: 0x2D1079C Offset: 0x2D1079C VA: 0x2D1079C
	private bool <InitPopMenus>b__37_1(PlayerSocialTagsData x) { }

	[CompilerGenerated]
	// RVA: 0x2D107C0 Offset: 0x2D107C0 VA: 0x2D107C0
	private bool <InitPopMenus>b__37_2(PlayerSocialTagsData x) { }

	[CompilerGenerated]
	// RVA: 0x2D107E4 Offset: 0x2D107E4 VA: 0x2D107E4
	private bool <OnRefreshSelectBtnClick>b__46_0(PlayerSocialTagsData x) { }

	[CompilerGenerated]
	// RVA: 0x2D10808 Offset: 0x2D10808 VA: 0x2D10808
	private bool <OnRefreshSelectBtnClick>b__46_1(PlayerSocialTagsData x) { }

	[CompilerGenerated]
	// RVA: 0x2D1082C Offset: 0x2D1082C VA: 0x2D1082C
	private bool <OnRefreshSelectBtnClick>b__46_2(PlayerSocialTagsData x) { }

	[CompilerGenerated]
	// RVA: 0x2D10850 Offset: 0x2D10850 VA: 0x2D10850
	private bool <OnGenderSelected>b__66_0(PlayerSocialTagsData x) { }

	[CompilerGenerated]
	// RVA: 0x2D10874 Offset: 0x2D10874 VA: 0x2D10874
	private bool <OnTimeActiveSelected>b__67_0(PlayerSocialTagsData x) { }

	[CompilerGenerated]
	// RVA: 0x2D10898 Offset: 0x2D10898 VA: 0x2D10898
	private bool <OnModeHobbySelected>b__68_0(PlayerSocialTagsData x) { }

	// RVA: 0x2D108BC Offset: 0x2D108BC VA: 0x2D108BC
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2D108C4 Offset: 0x2D108C4 VA: 0x2D108C4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2D108CC Offset: 0x2D108CC VA: 0x2D108CC
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EPlayerSocialType // TypeDefIndex: 19724
{

	// Fields
	public int value__; // 0x0
	public const UIAddFriendController.EPlayerSocialType Gender = 1;
	public const UIAddFriendController.EPlayerSocialType TimeActive = 4;
	public const UIAddFriendController.EPlayerSocialType ModePrefer = 5;
}
