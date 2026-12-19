// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudOBCountController : UIBaseController // TypeDefIndex: 21724
{

	// Fields
	private UIHudOBCountView m_View; // 0xB0
	private int m_NormalCount; // 0xB8
	private int m_FriendCount; // 0xBC
	private bool m_HasAdminObserver; // 0xC0
	private int m_TotalCount; // 0xC4
	private bool m_IsNameListDirty; // 0xC8
	private bool m_IsBtnPressed; // 0xC9
	private Queue<UIHudOBCountController.LikeDisplayData>[] m_LikeDisplayQueues; // 0xD0
	private float playTimeStamp; // 0xD8
	private float interval; // 0xDC
	private bool m_NeedReposition; // 0xE0
	private UIAtlas m_LikeIconOriginAtlas; // 0xE8
	private string m_LikeIconOriginSpriteName; // 0xF0
	private Color m_LikeIconOriginColor; // 0xF8
	private ResourceID InGameOBIcon; // 0x108
	private ResourceID MixOBIcon; // 0x10C
	private ResourceID FriendOBIcon; // 0x110
	private ResourceID InGameOBBg; // 0x114
	private ResourceID AdminOBBg; // 0x118
	private string FRIEND_OB_COUNT_FORMAT; // 0x120
	private List<GameObject> m_NameGo; // 0x128
	private List<UILabel> m_NameLabels; // 0x130
	private List<UISprite> m_NameIcons; // 0x138
	private List<UILabel> m_TeamIndexs; // 0x140
	private List<GameObject> m_FriendNameGo; // 0x148
	private List<UILabel> m_FriendNameLabels; // 0x150
	private int m_TeamCount; // 0x158
	private int m_NotTeamCount; // 0x15C
	private List<EMEHGFCJAEN> m_TeamList; // 0x160
	private List<EMEHGFCJAEN> m_NotTeamList; // 0x168
	private List<EMEHGFCJAEN> m_FriendList; // 0x170
	private Color BlueColor; // 0x178
	private const int NORMAL_MAXSHOW = 5;
	private const int FRIEND_MAXSHOW = 3;
	private const int BORDER_UP_PADDING = 0;
	private const int BORDER_BOTTOM_PADDING = 8;
	private const int NORMALE_TITLE_HEIGHT = 32;
	private const int NORMALE_ITEM_HEIGHT = 30;
	private const int FRIEND_TITLE_HEIGHT = 32;
	private const int FRIEND_ITEM_HEIGHT = 30;
	private const int OMIT_ITEM_HEIGHT = 16;
	private const int LINE_HEIGHT = 16;
	private const int TEAM_INDEX_OFFSET = -61;
	private int m_NormalIndex; // 0x188
	private int m_FriendIndex; // 0x18C
	private UIClickMask m_ClickMask; // 0x190

	// Methods

	// RVA: 0x3731674 Offset: 0x3731674 VA: 0x3731674
	public static ResourceID GetResourceID() { }

	// RVA: 0x3731720 Offset: 0x3731720 VA: 0x3731720 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x3731780 Offset: 0x3731780 VA: 0x3731780
	public static bool DontDestroy() { }

	// RVA: 0x37317CC Offset: 0x37317CC VA: 0x37317CC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3731948 Offset: 0x3731948 VA: 0x3731948 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x373337C Offset: 0x373337C VA: 0x373337C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3733480 Offset: 0x3733480 VA: 0x3733480
	private void UpdateCount() { }

	// RVA: 0x373360C Offset: 0x373360C VA: 0x373360C
	private void UpdateOBIcon() { }

	// RVA: 0x373378C Offset: 0x373378C VA: 0x373378C
	private void OnOBCountChange(UiHudObcountChangeContext ctx) { }

	// RVA: 0x3733820 Offset: 0x3733820 VA: 0x3733820
	private void OnFriendOBCountChange(int data) { }

	// RVA: 0x3733CB8 Offset: 0x3733CB8 VA: 0x3733CB8
	private void OnOBTargetChange(StartObserveTargetContext ctx) { }

	// RVA: 0x3733A34 Offset: 0x3733A34 VA: 0x3733A34
	private bool CanShowFriendCount(Player beTrackedPlayer) { }

	// RVA: 0x37338CC Offset: 0x37338CC VA: 0x37338CC
	private Player GetBeTrackedPlayer() { }

	// RVA: 0x3733DFC Offset: 0x3733DFC VA: 0x3733DFC
	private bool BeTrackedPlayerHasTeammateOB(Player beTrackedPlayer) { }

	// RVA: 0x3733FFC Offset: 0x3733FFC VA: 0x3733FFC
	private void OnLikeCountChanged() { }

	// RVA: 0x3734134 Offset: 0x3734134 VA: 0x3734134
	private void OnLikeCountChangedValue(uint newValue) { }

	// RVA: 0x37341E0 Offset: 0x37341E0 VA: 0x37341E0
	private void OnFriendLikeCountChanged(string curFriendLikeName, uint id1) { }

	// RVA: 0x3734064 Offset: 0x3734064 VA: 0x3734064
	private void EnqueueLikeDisplayData(UIHudOBCountController.LikeDisplayData likeDisplayData) { }

	// RVA: 0x37342A8 Offset: 0x37342A8 VA: 0x37342A8
	private bool TryDequeueLikeDisplayData(out UIHudOBCountController.LikeDisplayData likeDisplayData) { }

	// RVA: 0x37343C8 Offset: 0x37343C8 VA: 0x37343C8
	private void ShowLike() { }

	// RVA: 0x3731FE4 Offset: 0x3731FE4 VA: 0x3731FE4
	private void PlayInitState() { }

	// RVA: 0x3731E78 Offset: 0x3731E78 VA: 0x3731E78
	private void CacheOriginLikeIcon() { }

	// RVA: 0x3734F68 Offset: 0x3734F68 VA: 0x3734F68
	private void SetLikeIconShadowActive(bool active) { }

	// RVA: 0x3734A60 Offset: 0x3734A60 VA: 0x3734A60
	private void RestoreOriginLikeIcon() { }

	// RVA: 0x3734854 Offset: 0x3734854 VA: 0x3734854
	private void ApplyObserverLikeSkinIcon() { }

	// RVA: 0x3734C08 Offset: 0x3734C08 VA: 0x3734C08
	private void PlayLikeVfx() { }

	// RVA: 0x3735094 Offset: 0x3735094 VA: 0x3735094
	private void Update() { }

	// RVA: 0x37350F4 Offset: 0x37350F4 VA: 0x37350F4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x37320EC Offset: 0x37320EC VA: 0x37320EC
	private void InitPlayerNameList() { }

	// RVA: 0x3735844 Offset: 0x3735844 VA: 0x3735844
	private void OnOBCountPressed(GameObject go) { }

	// RVA: 0x3735ED0 Offset: 0x3735ED0 VA: 0x3735ED0
	private void LocalTest() { }

	// RVA: 0x3735C0C Offset: 0x3735C0C VA: 0x3735C0C
	private void TryRepositionPlayerNameTable() { }

	// RVA: 0x3735A54 Offset: 0x3735A54 VA: 0x3735A54
	private void RequestObserverNames() { }

	// RVA: 0x3738218 Offset: 0x3738218 VA: 0x3738218
	private void OnUpdateOBPlayerNameList(UihudUpdateObplayernamelistContext ctx) { }

	// RVA: 0x37384B8 Offset: 0x37384B8 VA: 0x37384B8
	private string GetPlayerNameByID(HMGPJFPFGNN pid) { }

	// RVA: 0x37387A8 Offset: 0x37387A8 VA: 0x37387A8
	private EMEHGFCJAEN GetAdminObserver() { }

	// RVA: 0x3736C0C Offset: 0x3736C0C VA: 0x3736C0C
	private void RefreshNameLabel() { }

	// RVA: 0x3738B38 Offset: 0x3738B38 VA: 0x3738B38
	private void OnUpdateOBObserverNameList(UihudUpdateObobservernamelistContext ctx) { }

	// RVA: 0x3736378 Offset: 0x3736378 VA: 0x3736378
	private void RefreshOBObserverNameLists(List<EMEHGFCJAEN> teamList, List<EMEHGFCJAEN> notTeamList, List<EMEHGFCJAEN> friendList) { }

	// RVA: 0x37369D8 Offset: 0x37369D8 VA: 0x37369D8
	private void BubbleSort(List<EMEHGFCJAEN> list) { }

	// RVA: 0x3735D14 Offset: 0x3735D14 VA: 0x3735D14
	private void AddMask() { }

	// RVA: 0x37357C0 Offset: 0x37357C0 VA: 0x37357C0
	private void RemoveMask() { }

	// RVA: 0x373895C Offset: 0x373895C VA: 0x373895C
	private bool CheckOBPlayerIsSelf(HMGPJFPFGNN playerID) { }

	// RVA: 0x3738CF4 Offset: 0x3738CF4 VA: 0x3738CF4
	public void .ctor() { }

	// RVA: 0x373933C Offset: 0x373933C VA: 0x373933C
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x3739344 Offset: 0x3739344 VA: 0x3739344
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x373934C Offset: 0x373934C VA: 0x373934C
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x3739354 Offset: 0x3739354 VA: 0x3739354
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x373935C Offset: 0x373935C VA: 0x373935C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ELikeDisplayType // TypeDefIndex: 21722
{

	// Fields
	public int value__; // 0x0
	public const UIHudOBCountController.ELikeDisplayType Normal = 0;
	public const UIHudOBCountController.ELikeDisplayType Friend = 1;
	public const UIHudOBCountController.ELikeDisplayType Teammate = 2;
	public const UIHudOBCountController.ELikeDisplayType Admin = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private struct LikeDisplayData // TypeDefIndex: 21723
{

	// Fields
	public UIHudOBCountController.ELikeDisplayType Type; // 0x0
	public byte TeamIndex; // 0x4
	public string FriendName; // 0x8
}
