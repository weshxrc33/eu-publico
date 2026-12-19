// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelIPCollab : UIBaseModel // TypeDefIndex: 26271
{

	// Fields
	private const bool IgnoreItemChannelForSellStartTimeTest = false;
	private bool m_InitedIPCollabDesc; // 0x1C
	private bool m_InitedIPCollabItemChannel; // 0x1D
	private bool m_InitedIPCollabLikeState; // 0x1E
	private bool m_IsSortDirty; // 0x1F
	private Dictionary<uint, CollabDesc> m_IPCollabDescDict; // 0x20
	private Dictionary<uint, IPLikeState> m_IPLikeStateDict; // 0x28
	private Dictionary<uint, List<CollabItemDesc>> m_IPCollabAvatarItemDescDict; // 0x30
	private Dictionary<uint, List<CollabItemDesc>> m_IPCollabWeaponItemDescDict; // 0x38
	private Dictionary<uint, List<CollabItemDesc>> m_IPCollabAnimationItemDescDict; // 0x40
	private Dictionary<uint, List<CollabItemDesc>> m_IPCollabOtherItemDescDict; // 0x48
	private Dictionary<uint, CollabItemDesc> m_IPCollabAllItemDescDict; // 0x50
	private Dictionary<uint, CollabItemDesc> m_IPCollabBundleItemDescDict; // 0x58
	private Dictionary<uint, List<CollabItemDesc>> m_ExtraBundleDict; // 0x60
	private Dictionary<string, int> m_BundleChangeSetCache; // 0x68
	private Dictionary<uint, bool> m_PosterChangeTipsSeenCache; // 0x70
	private Dictionary<uint, bool> m_DetailChangeSetTipsSeenCache; // 0x78
	private List<IPCollabTabData> m_IPCollabTabDataList; // 0x80
	private Dictionary<uint, IPCollabTabData> m_IPCollabTabDataDict; // 0x88
	private Dictionary<uint, IPCollabNewItemRedPotDesc> m_IPCollabNewItemRedPotDescDict; // 0x90
	private HashSet<uint> m_IPCollabNewIPHashSet; // 0x98
	public Dictionary<uint, List<Vector3>> m_IPCollabAvatarSweepPosDict; // 0xA0
	public static Dictionary<uint, Vector3> m_IPCollabFullScreenCameraPosDict; // 0x0
	public const uint AvatarTipsHight = 0;
	private UIModelInventory m_ModelInventory; // 0xA8
	private UIModelUser m_ModelUser; // 0xB0
	private UIModelStoreBox m_ModelStoreBox; // 0xB8
	public const uint PropID_IPCollabDescUpdate = 2;
	public const uint PropID_IPCollabWishlistUpdate = 4;
	public const uint PropID_IPCollabNewItemsUpdate = 8;
	public const uint PropID_IPCollabRedPointUpdate = 16;
	public const string IPCollabNewIPKey = "IPCollabNewIP_";
	public const string IPCollabChangeSetKey = "IPCollabChangeSet_IPID{0}_Index{1}_AccountID{2}";
	private const string POSTER_CHANGE_TIPS_KEY = "IPCollab_PosterChangeTips_{0}";
	private const string DETAIL_CHANGESET_TIPS_KEY = "IPCollab_DetailChangeSetTips_{0}";
	private bool m_HasRequestDesc; // 0xC0

	// Properties
	public bool IsSortDirty { get; set; }

	// Methods

	// RVA: 0x4967C34 Offset: 0x4967C34 VA: 0x4967C34
	public bool get_IsSortDirty() { }

	// RVA: 0x4967C94 Offset: 0x4967C94 VA: 0x4967C94
	public void set_IsSortDirty(bool value) { }

	// RVA: 0x4967CFC Offset: 0x4967CFC VA: 0x4967CFC Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4967D5C Offset: 0x4967D5C VA: 0x4967D5C Slot: 4
	public override void Init() { }

	// RVA: 0x4967E90 Offset: 0x4967E90 VA: 0x4967E90 Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x4967EF4 Offset: 0x4967EF4 VA: 0x4967EF4 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4968134 Offset: 0x4968134 VA: 0x4968134
	public List<IPCollabTabData> GetIPLeftTabSetting() { }

	// RVA: 0x4968204 Offset: 0x4968204 VA: 0x4968204
	public void GetTabIndexAndSubIndexByIPID(int IPCollabID, ref int tabIndex, ref int subTabIndex) { }

	// RVA: 0x4968454 Offset: 0x4968454 VA: 0x4968454
	public List<uint> GetIPCollabDataByIPCollabIDAndType(uint IPCollabID, EIPCollabItemType itemType) { }

	// RVA: 0x4968CF8 Offset: 0x4968CF8 VA: 0x4968CF8
	public List<CollabItemDesc> GetIPCollabAvatarDescList(uint IPCollabID) { }

	// RVA: 0x49685A8 Offset: 0x49685A8 VA: 0x49685A8
	public List<uint> GetIPCollabAvatarDataByIPCollabID(uint IPCollabID) { }

	// RVA: 0x496877C Offset: 0x496877C VA: 0x496877C
	public List<uint> GetIPCollabWeaponDataByIPCollabID(uint IPCollabID) { }

	// RVA: 0x4968950 Offset: 0x4968950 VA: 0x4968950
	public List<uint> GetIPCollabAnimationDataByIPCollabID(uint IPCollabID) { }

	// RVA: 0x4968B24 Offset: 0x4968B24 VA: 0x4968B24
	public List<uint> GetIPCollabOtherDataByIPCollabID(uint IPCollabID) { }

	// RVA: 0x4968E00 Offset: 0x4968E00 VA: 0x4968E00
	public CollabDesc GetIPCollabDescByIPCollabID(uint IPCollabID) { }

	// RVA: 0x4968ECC Offset: 0x4968ECC VA: 0x4968ECC
	public IPLikeState GetIPCollabLikeStateByIPCollabID(uint IPCollabID) { }

	// RVA: 0x4968F98 Offset: 0x4968F98 VA: 0x4968F98
	public List<Vector3> GetIPCollabAvatarSweepPosByIPCollabID(uint number) { }

	// RVA: 0x49690A0 Offset: 0x49690A0 VA: 0x49690A0
	public Nullable<Vector3> GetIPCollabAvatarSweepPosByItemID(uint itemId) { }

	// RVA: 0x49691CC Offset: 0x49691CC VA: 0x49691CC
	public uint GetIPCollabAvatarSweepTypeByIPCollabID(uint itemId) { }

	// RVA: 0x496929C Offset: 0x496929C VA: 0x496929C
	public Vector3 GetIPCollabFullScreenCameraPosByNumber(uint number) { }

	// RVA: 0x49693D0 Offset: 0x49693D0 VA: 0x49693D0
	public bool CheckIsIpCollabItem(uint itemId) { }

	// RVA: 0x49694C4 Offset: 0x49694C4 VA: 0x49694C4
	public void OnInventoryNewItemsNtf(InventoryChangeMessage message) { }

	// RVA: 0x4969BBC Offset: 0x4969BBC VA: 0x4969BBC
	public IPCollabNewItemRedPotDesc GetIPCollabNewItemRedPotDesc(uint detailed_type) { }

	// RVA: 0x4969C88 Offset: 0x4969C88 VA: 0x4969C88
	public CollabItemDesc GetIPCollabItemDescByItemID(uint itemID) { }

	// RVA: 0x4969D54 Offset: 0x4969D54 VA: 0x4969D54
	public CollabItemDesc GetIPCollabAllItemDescByItemID(uint itemID) { }

	// RVA: 0x4969E4C Offset: 0x4969E4C VA: 0x4969E4C
	public IPCollabItemDisplayInfo GetIPCollabItemDisplayInfo(uint itemID) { }

	// RVA: 0x496A160 Offset: 0x496A160 VA: 0x496A160
	public string GetSellStartTimeText(DateTime sellStartTime, bool multiline) { }

	// RVA: 0x496A378 Offset: 0x496A378 VA: 0x496A378
	public bool CheckIsIPCollabNewIP(uint IPCollabID) { }

	// RVA: 0x496A420 Offset: 0x496A420 VA: 0x496A420
	public bool CheckIPItemIsAllOwnByItemType(uint IPCollabID, EIPCollabItemType type) { }

	// RVA: 0x496AB00 Offset: 0x496AB00 VA: 0x496AB00
	public void ClearIPCollabNewItemRedPotDesc(uint IPCollabID, EIPCollabItemType itemType) { }

	// RVA: 0x496ADC4 Offset: 0x496ADC4 VA: 0x496ADC4
	private void CheckCanRemoveNewItem(uint IPCollabID) { }

	// RVA: 0x496AEF4 Offset: 0x496AEF4 VA: 0x496AEF4
	public void ClearIPCollabNewIP(uint IPCollabID) { }

	// RVA: 0x496B154 Offset: 0x496B154 VA: 0x496B154
	public List<CollabItemDesc> GetExtraBundles(uint baseItemId) { }

	// RVA: 0x496B220 Offset: 0x496B220 VA: 0x496B220
	public bool HasExtraBundles(uint baseItemId) { }

	// RVA: 0x496B304 Offset: 0x496B304 VA: 0x496B304
	public CollabItemDesc GetCurrentDisplayBundle(uint ipCollabID, int avatarIndex, CollabItemDesc defaultDesc) { }

	// RVA: 0x496B59C Offset: 0x496B59C VA: 0x496B59C
	public CollabItemDesc CycleBundleSet(uint ipCollabID, int avatarIndex, CollabItemDesc defaultDesc) { }

	// RVA: 0x496B458 Offset: 0x496B458 VA: 0x496B458
	private string GetBundleSetPrefsKey(uint ipCollabID, int avatarIndex) { }

	// RVA: 0x496B748 Offset: 0x496B748 VA: 0x496B748
	public void LoadBundleChangeSetFromPrefs(uint ipCollabID) { }

	// RVA: 0x496B96C Offset: 0x496B96C VA: 0x496B96C
	public void SaveAllBundleChangeSetToPrefs() { }

	// RVA: 0x496BB3C Offset: 0x496BB3C VA: 0x496BB3C
	public bool CheckNeedShowPosterChangeTips(uint ipCollabID) { }

	// RVA: 0x496BCC0 Offset: 0x496BCC0 VA: 0x496BCC0
	public void MarkPosterChangeTipsSeen(uint ipCollabID) { }

	// RVA: 0x496BE04 Offset: 0x496BE04 VA: 0x496BE04
	public bool CheckNeedShowDetailChangeSetTips(uint ipCollabID) { }

	// RVA: 0x496BF88 Offset: 0x496BF88 VA: 0x496BF88
	public void MarkDetailChangeSetTipsSeen(uint ipCollabID) { }

	// RVA: 0x496A6D4 Offset: 0x496A6D4 VA: 0x496A6D4
	public List<uint> GetIPCollabAvatarDataWithExtrasByIPCollabID(uint IPCollabID) { }

	// RVA: 0x496C0CC Offset: 0x496C0CC VA: 0x496C0CC
	private void SortIPCollabData() { }

	// RVA: 0x496CCE8 Offset: 0x496CCE8 VA: 0x496CCE8
	public void SortIpCollabByNewItem() { }

	// RVA: 0x496C8A8 Offset: 0x496C8A8 VA: 0x496C8A8
	private void SortIPCollabItem(EIPCollabItemType itemType) { }

	// RVA: 0x496CD64 Offset: 0x496CD64 VA: 0x496CD64
	private int SortIPCollabItemByOwnState(CollabItemDesc a, CollabItemDesc b) { }

	// RVA: 0x496CFD4 Offset: 0x496CFD4 VA: 0x496CFD4
	private void RefreshIPCollabRedPoint() { }

	// RVA: 0x496D34C Offset: 0x496D34C VA: 0x496D34C
	private void RefreshIPCollabBundleItemDesc() { }

	// RVA: 0x496D91C Offset: 0x496D91C VA: 0x496D91C
	private void SetIPCollabBundleItem(CollabItemDesc item) { }

	// RVA: 0x496DB34 Offset: 0x496DB34 VA: 0x496DB34
	public void RequestIPCollabSetting(bool silence, LoadingType loadingType = 0, bool isLogin = false, HttpManager.EHttpChannel channel = 0) { }

	// RVA: 0x496DD44 Offset: 0x496DD44 VA: 0x496DD44
	public void RequestIPCollabWishlist() { }

	// RVA: 0x496E1C4 Offset: 0x496E1C4 VA: 0x496E1C4
	public void RequestAddNonWishListItemsWish(uint ipCollabID, uint itemIds) { }

	// RVA: 0x496E44C Offset: 0x496E44C VA: 0x496E44C
	public void RequestIPCollabItemChannel() { }

	// RVA: 0x496E77C Offset: 0x496E77C VA: 0x496E77C
	public void .ctor() { }

	// RVA: 0x496F654 Offset: 0x496F654 VA: 0x496F654
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x496F76C Offset: 0x496F76C VA: 0x496F76C
	private void <RequestIPCollabSetting>b__88_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x49706FC Offset: 0x49706FC VA: 0x49706FC
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x4970704 Offset: 0x4970704 VA: 0x4970704
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x497070C Offset: 0x497070C VA: 0x497070C
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 26268
{

	// Fields
	public static readonly UIModelIPCollab.<>c <>9; // 0x0
	public static Func<CollabItemDesc, uint> <>9__44_0; // 0x8
	public static Func<CollabItemDesc, uint> <>9__45_0; // 0x10
	public static Func<CollabItemDesc, uint> <>9__46_0; // 0x18
	public static Func<CollabItemDesc, uint> <>9__47_0; // 0x20
	public static Comparison<IPCollabTabData> <>9__80_0; // 0x28
	public static Comparison<CollabDesc> <>9__80_1; // 0x30
	public static Comparison<CollabItemDesc> <>9__80_2; // 0x38
	public static Comparison<CollabItemDesc> <>9__80_3; // 0x40

	// Methods

	// RVA: 0x4970714 Offset: 0x4970714 VA: 0x4970714
	private static void .cctor() { }

	// RVA: 0x4970778 Offset: 0x4970778 VA: 0x4970778
	public void .ctor() { }

	// RVA: 0x4970780 Offset: 0x4970780 VA: 0x4970780
	internal uint <GetIPCollabAvatarDataByIPCollabID>b__44_0(CollabItemDesc item) { }

	// RVA: 0x4970798 Offset: 0x4970798 VA: 0x4970798
	internal uint <GetIPCollabWeaponDataByIPCollabID>b__45_0(CollabItemDesc item) { }

	// RVA: 0x49707B0 Offset: 0x49707B0 VA: 0x49707B0
	internal uint <GetIPCollabAnimationDataByIPCollabID>b__46_0(CollabItemDesc item) { }

	// RVA: 0x49707C8 Offset: 0x49707C8 VA: 0x49707C8
	internal uint <GetIPCollabOtherDataByIPCollabID>b__47_0(CollabItemDesc item) { }

	// RVA: 0x49707E0 Offset: 0x49707E0 VA: 0x49707E0
	internal int <SortIPCollabData>b__80_0(IPCollabTabData a, IPCollabTabData b) { }

	// RVA: 0x497080C Offset: 0x497080C VA: 0x497080C
	internal int <SortIPCollabData>b__80_1(CollabDesc a, CollabDesc b) { }

	// RVA: 0x4970838 Offset: 0x4970838 VA: 0x4970838
	internal int <SortIPCollabData>b__80_2(CollabItemDesc a, CollabItemDesc b) { }

	// RVA: 0x4970864 Offset: 0x4970864 VA: 0x4970864
	internal int <SortIPCollabData>b__80_3(CollabItemDesc a, CollabItemDesc b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass89_0 // TypeDefIndex: 26269
{

	// Fields
	public UIModelIPCollab <>4__this; // 0x10
	public List<uint> itemIds; // 0x18

	// Methods

	// RVA: 0x496E1BC Offset: 0x496E1BC VA: 0x496E1BC
	public void .ctor() { }

	// RVA: 0x4970890 Offset: 0x4970890 VA: 0x4970890
	internal void <RequestIPCollabWishlist>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass90_0 // TypeDefIndex: 26270
{

	// Fields
	public UIModelIPCollab <>4__this; // 0x10
	public uint ipCollabID; // 0x18

	// Methods

	// RVA: 0x496E444 Offset: 0x496E444 VA: 0x496E444
	public void .ctor() { }

	// RVA: 0x4970B04 Offset: 0x4970B04 VA: 0x4970B04
	internal void <RequestAddNonWishListItemsWish>b__0(HttpErrorCode errorCode, object res) { }
}
