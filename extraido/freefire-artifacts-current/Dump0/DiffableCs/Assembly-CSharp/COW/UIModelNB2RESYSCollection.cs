// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelNB2RESYSCollection : UIBaseModel, IUIModelDataChangeObserver // TypeDefIndex: 15053
{

	// Fields
	public const string NOTIFY_ANNIVERSARY_COLLECTION = "NB2RE_COLLECT_DESC_{0}";
	public const string NOTIFY_PUSH_TITLE = "T_47_LQ_NB_COLLECTION_NTF_PUSHTITLE";
	public const string ACTIVITY_START_TIME = "T_47_LQ_NB_SYS_OUTFITOPEN";
	public const string GOPOS_PROGRESS_VALUE = "T_47_LQ_NB_SYS_GOPOSPROGRESS";
	public const string GOPOS_SELLING = "T_47_LQ_NB_SYS_SELLING";
	public const string PROGRESS_VAL = "T_47_LQ_NB_COLLECTION_PROGRESS_VAL";
	public const string COLLECTION_RULE = "T_50_R_2NBSYS_OUTFITRULE";
	public const string RESERVE_TIPS = "T_47_LQ_NB_SYS_RESERVE_TIPS";
	public const string COLLECTION_TIPS = "T_56_WYH_NB2RESYS_CLOTHESTIPS";
	public const uint PropID_Setting = 2;
	public const uint PropID_Info = 4;
	public const uint PropID_Red = 8;
	public const uint PropID_Reward = 16;
	public const uint PropID_Progress = 32;
	public const uint PropID_TitleClaimState = 64;
	private bool m_SettingFetched; // 0x1C
	private bool m_CollectionInfoProcessed; // 0x1D
	private bool m_TitleInfoProcessed; // 0x1E
	private readonly List<UIModelNB2RESYSCollection.EEntranceLog> m_PendingEntranceLogs; // 0x20
	private WaitingResponseHandler m_WaitingHandlerResponse; // 0x28
	private CSGetNB2ReSysCollectionInfoRes m_CacheInfoRes; // 0x30
	private List<UIModelNB2RESYSCollection.CollectionPartnerData> m_CollectionData; // 0x38
	[CompilerGenerated]
	private int <CollectionOwnerCount>k__BackingField; // 0x40
	[CompilerGenerated]
	private uint <UnlockAwardNum>k__BackingField; // 0x44
	private Nullable<bool> m_HasCollectionRedDot; // 0x48
	[CompilerGenerated]
	private NB2ReSysCollectionSettingDesc <SettingDesc>k__BackingField; // 0x50
	[CompilerGenerated]
	private bool <IsClaimedAward>k__BackingField; // 0x58
	[CompilerGenerated]
	private NB2ReSysCollectionSettingDesc <SmallAwardSettingDesc>k__BackingField; // 0x60
	[CompilerGenerated]
	private bool <IsSmallAwardClaimed>k__BackingField; // 0x68
	[CompilerGenerated]
	private uint <SmallAwardUnlockNum>k__BackingField; // 0x6C
	[CompilerGenerated]
	private bool <HasPreSeasonSuperEmote>k__BackingField; // 0x70
	[CompilerGenerated]
	private string <PreSeasonSuperEmoteClaimDate>k__BackingField; // 0x78
	[CompilerGenerated]
	private bool <HasPreSeasonTitle>k__BackingField; // 0x80
	[CompilerGenerated]
	private string <PreSeasonTitleClaimDate>k__BackingField; // 0x88
	private ResourceID m_VideoResID; // 0x90
	private int m_TitleKeepsakeCnt; // 0x94
	private Nullable<bool> m_TitleTaskFinished; // 0x98
	private Nullable<bool> m_TitleTaskClaimed; // 0x9A
	private string m_FullScreenBGCDNUrl; // 0xA0

	// Properties
	public int CollectionOwnerCount { get; set; }
	public uint UnlockAwardNum { get; set; }
	public bool HasCollectionRedDot { get; }
	public NB2ReSysCollectionSettingDesc SettingDesc { get; set; }
	public bool HasCollectionInfo { get; }
	public bool IsClaimedAward { get; set; }
	public NB2ReSysCollectionSettingDesc SmallAwardSettingDesc { get; set; }
	public bool IsSmallAwardClaimed { get; set; }
	public bool IsGrandAwardClaimable { get; }
	public uint SmallAwardUnlockNum { get; set; }
	public bool IsSmallAwardClaimable { get; }
	public bool HasPreSeasonSuperEmote { get; set; }
	public string PreSeasonSuperEmoteClaimDate { get; set; }
	public bool HasPreSeasonTitle { get; set; }
	public string PreSeasonTitleClaimDate { get; set; }
	public bool NeedPrompt { get; }
	public ResourceID VideoResID { get; }
	public int TitleKeepsakeCnt { get; }
	public bool TitleTaskFinished { get; }
	public bool TitleTaskClaimed { get; }
	public bool TitleTaskClaimable { get; }
	public string FullScreenBGCDNUrl { get; }

	// Methods

	// RVA: 0x181E7C4 Offset: 0x181E7C4 VA: 0x181E7C4 Slot: 6
	public override uint GetModelType() { }

	[CompilerGenerated]
	// RVA: 0x181E81C Offset: 0x181E81C VA: 0x181E81C
	public int get_CollectionOwnerCount() { }

	[CompilerGenerated]
	// RVA: 0x181E824 Offset: 0x181E824 VA: 0x181E824
	private void set_CollectionOwnerCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x181E82C Offset: 0x181E82C VA: 0x181E82C
	public uint get_UnlockAwardNum() { }

	[CompilerGenerated]
	// RVA: 0x181E834 Offset: 0x181E834 VA: 0x181E834
	private void set_UnlockAwardNum(uint value) { }

	// RVA: 0x181E83C Offset: 0x181E83C VA: 0x181E83C
	public bool get_HasCollectionRedDot() { }

	[CompilerGenerated]
	// RVA: 0x181EBAC Offset: 0x181EBAC VA: 0x181EBAC
	public NB2ReSysCollectionSettingDesc get_SettingDesc() { }

	[CompilerGenerated]
	// RVA: 0x181EBB4 Offset: 0x181EBB4 VA: 0x181EBB4
	private void set_SettingDesc(NB2ReSysCollectionSettingDesc value) { }

	// RVA: 0x181EBBC Offset: 0x181EBBC VA: 0x181EBBC
	public bool get_HasCollectionInfo() { }

	[CompilerGenerated]
	// RVA: 0x181EC14 Offset: 0x181EC14 VA: 0x181EC14
	public bool get_IsClaimedAward() { }

	[CompilerGenerated]
	// RVA: 0x181EC1C Offset: 0x181EC1C VA: 0x181EC1C
	private void set_IsClaimedAward(bool value) { }

	[CompilerGenerated]
	// RVA: 0x181EC24 Offset: 0x181EC24 VA: 0x181EC24
	public NB2ReSysCollectionSettingDesc get_SmallAwardSettingDesc() { }

	[CompilerGenerated]
	// RVA: 0x181EC2C Offset: 0x181EC2C VA: 0x181EC2C
	private void set_SmallAwardSettingDesc(NB2ReSysCollectionSettingDesc value) { }

	[CompilerGenerated]
	// RVA: 0x181EC34 Offset: 0x181EC34 VA: 0x181EC34
	public bool get_IsSmallAwardClaimed() { }

	[CompilerGenerated]
	// RVA: 0x181EC3C Offset: 0x181EC3C VA: 0x181EC3C
	private void set_IsSmallAwardClaimed(bool value) { }

	// RVA: 0x181EC44 Offset: 0x181EC44 VA: 0x181EC44
	public bool get_IsGrandAwardClaimable() { }

	[CompilerGenerated]
	// RVA: 0x181ECCC Offset: 0x181ECCC VA: 0x181ECCC
	public uint get_SmallAwardUnlockNum() { }

	[CompilerGenerated]
	// RVA: 0x181ECD4 Offset: 0x181ECD4 VA: 0x181ECD4
	private void set_SmallAwardUnlockNum(uint value) { }

	// RVA: 0x181ECDC Offset: 0x181ECDC VA: 0x181ECDC
	public bool get_IsSmallAwardClaimable() { }

	[CompilerGenerated]
	// RVA: 0x181ED5C Offset: 0x181ED5C VA: 0x181ED5C
	public bool get_HasPreSeasonSuperEmote() { }

	[CompilerGenerated]
	// RVA: 0x181ED64 Offset: 0x181ED64 VA: 0x181ED64
	private void set_HasPreSeasonSuperEmote(bool value) { }

	[CompilerGenerated]
	// RVA: 0x181ED6C Offset: 0x181ED6C VA: 0x181ED6C
	public string get_PreSeasonSuperEmoteClaimDate() { }

	[CompilerGenerated]
	// RVA: 0x181ED74 Offset: 0x181ED74 VA: 0x181ED74
	private void set_PreSeasonSuperEmoteClaimDate(string value) { }

	[CompilerGenerated]
	// RVA: 0x181ED7C Offset: 0x181ED7C VA: 0x181ED7C
	public bool get_HasPreSeasonTitle() { }

	[CompilerGenerated]
	// RVA: 0x181ED84 Offset: 0x181ED84 VA: 0x181ED84
	private void set_HasPreSeasonTitle(bool value) { }

	[CompilerGenerated]
	// RVA: 0x181ED8C Offset: 0x181ED8C VA: 0x181ED8C
	public string get_PreSeasonTitleClaimDate() { }

	[CompilerGenerated]
	// RVA: 0x181ED94 Offset: 0x181ED94 VA: 0x181ED94
	private void set_PreSeasonTitleClaimDate(string value) { }

	// RVA: 0x181ED9C Offset: 0x181ED9C VA: 0x181ED9C
	public bool get_NeedPrompt() { }

	// RVA: 0x181F118 Offset: 0x181F118 VA: 0x181F118
	public ResourceID get_VideoResID() { }

	// RVA: 0x181F29C Offset: 0x181F29C VA: 0x181F29C
	public int get_TitleKeepsakeCnt() { }

	// RVA: 0x181F2F4 Offset: 0x181F2F4 VA: 0x181F2F4
	public bool get_TitleTaskFinished() { }

	// RVA: 0x181F3A0 Offset: 0x181F3A0 VA: 0x181F3A0
	public bool get_TitleTaskClaimed() { }

	// RVA: 0x181F758 Offset: 0x181F758 VA: 0x181F758
	public bool get_TitleTaskClaimable() { }

	// RVA: 0x181F7DC Offset: 0x181F7DC VA: 0x181F7DC
	public string get_FullScreenBGCDNUrl() { }

	// RVA: 0x181F8B8 Offset: 0x181F8B8 VA: 0x181F8B8
	public UIModelNB2RESYSCollection.CollectionPartnerData GetPartnerData(int type) { }

	// RVA: 0x181FA68 Offset: 0x181FA68 VA: 0x181FA68 Slot: 4
	public override void Init() { }

	// RVA: 0x181FB5C Offset: 0x181FB5C VA: 0x181FB5C Slot: 11
	protected override void OnCleanup() { }

	// RVA: 0x181FC50 Offset: 0x181FC50 VA: 0x181FC50 Slot: 8
	public override void Login(object[] data) { }

	// RVA: 0x181FD5C Offset: 0x181FD5C VA: 0x181FD5C Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x181FF88 Offset: 0x181FF88 VA: 0x181FF88
	public void RequestSetting() { }

	// RVA: 0x1820248 Offset: 0x1820248 VA: 0x1820248
	private bool SplitGrandAndSmallAwardSettings(List<NB2ReSysCollectionSettingDesc> settings) { }

	// RVA: 0x181F450 Offset: 0x181F450 VA: 0x181F450
	public void RequestInfo() { }

	// RVA: 0x181E8EC Offset: 0x181E8EC VA: 0x181E8EC
	public void RequestRedDot() { }

	// RVA: 0x18208B4 Offset: 0x18208B4 VA: 0x18208B4
	public void RequestClaimProgressReward() { }

	// RVA: 0x1820E04 Offset: 0x1820E04 VA: 0x1820E04
	public void RequestClaimTitle() { }

	// RVA: 0x18210E4 Offset: 0x18210E4 VA: 0x18210E4
	private void ProcessInfoData(CSGetNB2ReSysCollectionInfoRes infoRes) { }

	// RVA: 0x182142C Offset: 0x182142C VA: 0x182142C
	private bool RefreshRedDot() { }

	// RVA: 0x1821604 Offset: 0x1821604 VA: 0x1821604
	private static string FormatClaimDate(long timeStamp) { }

	// RVA: 0x18216CC Offset: 0x18216CC VA: 0x18216CC
	private void ProcessTitleAndOwnedData(CSGetNB2ReSysCollectionInfoRes infoRes) { }

	// RVA: 0x1821988 Offset: 0x1821988 VA: 0x1821988
	public void LogEntranceClick(UIModelNB2RESYSCollection.EEntranceLog entrance) { }

	// RVA: 0x1821AB0 Offset: 0x1821AB0 VA: 0x1821AB0
	private bool IsEntranceLogReady() { }

	// RVA: 0x1821884 Offset: 0x1821884 VA: 0x1821884
	private void TryFlushPendingEntranceLogs() { }

	// RVA: 0x1821B78 Offset: 0x1821B78 VA: 0x1821B78
	private void SendEntranceClickLog(UIModelNB2RESYSCollection.EEntranceLog entrance) { }

	// RVA: 0x1821D48 Offset: 0x1821D48 VA: 0x1821D48
	public void UpdateTitleTaskByLocalData(bool finished, int keepsakeCnt) { }

	// RVA: 0x1821EC8 Offset: 0x1821EC8 VA: 0x1821EC8 Slot: 14
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x18221B0 Offset: 0x18221B0 VA: 0x18221B0 Slot: 15
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1822264 Offset: 0x1822264 VA: 0x1822264
	public bool GetLocalNtfStatus(uint descID) { }

	// RVA: 0x182237C Offset: 0x182237C VA: 0x182237C
	public bool SetLocalNtfStatus(bool status, NB2ReSysCollectionGoposDesc desc) { }

	// RVA: 0x18229DC Offset: 0x18229DC VA: 0x18229DC
	public bool TryGetNotifyType(uint challengeId, out LocalNotificationManager.NotifyType notifyType) { }

	// RVA: 0x1822B64 Offset: 0x1822B64 VA: 0x1822B64
	private LocalNotificationManager.NotifyInfo GetNotifyInfo(LocalNotificationManager.NotifyType notifyType, NB2ReSysCollectionGoposDesc desc) { }

	// RVA: 0x1822F8C Offset: 0x1822F8C VA: 0x1822F8C
	public float GetProgressFillAmount(int owner_count) { }

	// RVA: 0x1823024 Offset: 0x1823024 VA: 0x1823024
	public BaseItemInfo GetBigAwardItemItemInfo() { }

	// RVA: 0x1823100 Offset: 0x1823100 VA: 0x1823100
	public BaseItemInfo GetSmallAwardItemInfo() { }

	// RVA: 0x18231DC Offset: 0x18231DC VA: 0x18231DC
	public void .ctor() { }

	// RVA: 0x1823308 Offset: 0x1823308 VA: 0x1823308
	public void <>iFixBaseProxy_Init() { }

	// RVA: 0x1823310 Offset: 0x1823310 VA: 0x1823310
	public void <>iFixBaseProxy_OnCleanup() { }

	// RVA: 0x1823318 Offset: 0x1823318 VA: 0x1823318
	public void <>iFixBaseProxy_Login(object[] P0) { }

	// RVA: 0x1823320 Offset: 0x1823320 VA: 0x1823320
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SimpleGo // TypeDefIndex: 15038
{

	// Fields
	[CompilerGenerated]
	private GameObject <gameObject>k__BackingField; // 0x10
	[CompilerGenerated]
	private Transform <transform>k__BackingField; // 0x18
	protected bool isAsync; // 0x20
	protected uint asyncResultTicket; // 0x24
	[CompilerGenerated]
	private bool <isReady>k__BackingField; // 0x28
	protected Transform parent; // 0x30
	protected bool isLocal; // 0x38
	protected Vector3 m_Position; // 0x3C
	protected ResourceID res_id; // 0x48
	protected float m_Delay; // 0x4C
	protected uint m_DelayLoadKey; // 0x50

	// Properties
	public GameObject gameObject { get; set; }
	public Transform transform { get; set; }
	public bool isReady { get; set; }
	protected bool isDelaying { get; }
	public bool Null { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x1823328 Offset: 0x1823328 VA: 0x1823328
	protected void set_gameObject(GameObject value) { }

	[CompilerGenerated]
	// RVA: 0x1823330 Offset: 0x1823330 VA: 0x1823330
	public GameObject get_gameObject() { }

	[CompilerGenerated]
	// RVA: 0x1823338 Offset: 0x1823338 VA: 0x1823338
	protected void set_transform(Transform value) { }

	[CompilerGenerated]
	// RVA: 0x1823340 Offset: 0x1823340 VA: 0x1823340
	public Transform get_transform() { }

	[CompilerGenerated]
	// RVA: 0x1823348 Offset: 0x1823348 VA: 0x1823348
	protected void set_isReady(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1823350 Offset: 0x1823350 VA: 0x1823350
	public bool get_isReady() { }

	// RVA: 0x1823358 Offset: 0x1823358 VA: 0x1823358
	protected bool get_isDelaying() { }

	// RVA: 0x18233B8 Offset: 0x18233B8 VA: 0x18233B8
	public bool get_Null() { }

	// RVA: 0x1823488 Offset: 0x1823488 VA: 0x1823488
	public void .ctor(bool aSync) { }

	// RVA: 0x18234B8 Offset: 0x18234B8 VA: 0x18234B8
	protected void SetDelay(float time) { }

	[IDTag(0)]
	// RVA: 0x182365C Offset: 0x182365C VA: 0x182365C
	public void SetParent(Transform parent, Vector3 position, bool local) { }

	[IDTag(1)]
	// RVA: 0x1823808 Offset: 0x1823808 VA: 0x1823808
	public void SetParent(Transform parent) { }

	[IDTag(2)]
	// RVA: 0x18238B4 Offset: 0x18238B4 VA: 0x18238B4
	public void SetParent(Transform parent, Vector3 position) { }

	[IDTag(1)]
	// RVA: 0x1823958 Offset: 0x1823958 VA: 0x1823958
	public void Load(ResourceID resId, Transform parent) { }

	[IDTag(2)]
	// RVA: 0x1823D24 Offset: 0x1823D24 VA: 0x1823D24
	public void Load(ResourceID resId, Transform parent, Vector3 position) { }

	[IDTag(3)]
	// RVA: 0x1823DE4 Offset: 0x1823DE4 VA: 0x1823DE4
	public void Load(ResourceID resId, Transform parent, Vector3 position, bool local) { }

	[IDTag(0)]
	// RVA: 0x1823A20 Offset: 0x1823A20 VA: 0x1823A20
	public void Load(ResourceID resId, float delay, Transform parent, Vector3 position, bool local) { }

	// RVA: 0x1823EAC Offset: 0x1823EAC VA: 0x1823EAC Slot: 4
	protected virtual void OnEffectGoLoaded(uint ticket, bool succeeded, Object obj) { }

	// RVA: 0x1824030 Offset: 0x1824030 VA: 0x1824030 Slot: 5
	protected virtual void OnOnEffectGoLoadedCompleteCallback(GameObject go) { }

	// RVA: 0x1824238 Offset: 0x1824238 VA: 0x1824238 Slot: 6
	protected virtual void OnDelayLoadCallback() { }

	// RVA: 0x18244AC Offset: 0x18244AC VA: 0x18244AC Slot: 7
	public virtual void Destroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EffectBaseGo : UIModelNB2RESYSCollection.SimpleGo // TypeDefIndex: 15039
{

	// Methods

	// RVA: 0x1824650 Offset: 0x1824650 VA: 0x1824650
	public void .ctor(bool aSync) { }

	// RVA: 0x1824680 Offset: 0x1824680 VA: 0x1824680 Slot: 8
	public virtual bool Update(float deltaTime) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class EffectGo : UIModelNB2RESYSCollection.EffectBaseGo // TypeDefIndex: 15040
{

	// Fields
	protected float m_Duration; // 0x54
	protected float m_Time; // 0x58

	// Methods

	// RVA: 0x18246EC Offset: 0x18246EC VA: 0x18246EC
	public void .ctor(bool aSync) { }

	[IDTag(1)]
	// RVA: 0x1824720 Offset: 0x1824720 VA: 0x1824720
	public void Play(ResourceID resId, float duration, Transform parent) { }

	[IDTag(2)]
	// RVA: 0x1824968 Offset: 0x1824968 VA: 0x1824968
	public void Play(ResourceID resId, float duration, Transform parent, Vector3 position) { }

	[IDTag(3)]
	// RVA: 0x1824A98 Offset: 0x1824A98 VA: 0x1824A98
	public void Play(ResourceID resId, float duration, Transform parent, Vector3 position, bool local) { }

	[IDTag(4)]
	// RVA: 0x1824BD0 Offset: 0x1824BD0 VA: 0x1824BD0
	public void Play(ResourceID resId, float delay, float duration, Transform parent) { }

	[IDTag(5)]
	// RVA: 0x1824D48 Offset: 0x1824D48 VA: 0x1824D48
	public void Play(ResourceID resId, float delay, float duration, Transform parent, Vector3 position) { }

	[IDTag(0)]
	// RVA: 0x1824880 Offset: 0x1824880 VA: 0x1824880
	public void Play(ResourceID resId, float delay, float duration, Transform parent, Vector3 position, bool local) { }

	[IDTag(0)]
	// RVA: 0x1824E90 Offset: 0x1824E90 VA: 0x1824E90
	public void Reset() { }

	[IDTag(1)]
	// RVA: 0x1824F7C Offset: 0x1824F7C VA: 0x1824F7C
	public void Reset(float duration) { }

	[IDTag(2)]
	// RVA: 0x1825084 Offset: 0x1825084 VA: 0x1825084
	public void Reset(float delay, float duration) { }

	// RVA: 0x1825104 Offset: 0x1825104 VA: 0x1825104 Slot: 8
	public override bool Update(float deltaTime) { }

	// RVA: 0x182522C Offset: 0x182522C VA: 0x182522C
	public bool <>iFixBaseProxy_Update(float P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FlyGo : UIModelNB2RESYSCollection.EffectBaseGo // TypeDefIndex: 15041
{

	// Fields
	private float m_Duration; // 0x54
	private float m_Time; // 0x58
	private Vector3 m_StartPoint; // 0x5C
	private Vector3 m_EndPoint; // 0x68
	private Vector3 m_MiddlePoint; // 0x74
	private bool isLinear; // 0x80
	private Nullable<Vector3> m_InitEulerAngle; // 0x84

	// Methods

	// RVA: 0x1825298 Offset: 0x1825298 VA: 0x1825298
	public void .ctor(bool aSync) { }

	// RVA: 0x18252CC Offset: 0x18252CC VA: 0x18252CC
	public void PlayLinear(ResourceID resId, Vector3 start, Vector3 end, float duration, Transform parent, Nullable<Vector3> initEulerAngle) { }

	// RVA: 0x18253EC Offset: 0x18253EC VA: 0x18253EC
	public void PlayBezier(ResourceID resId, Vector3 start, Vector3 end, Vector3 middle, float duration, Transform parent, Nullable<Vector3> facingEulerOffset) { }

	// RVA: 0x1825520 Offset: 0x1825520 VA: 0x1825520 Slot: 5
	protected override void OnOnEffectGoLoadedCompleteCallback(GameObject go) { }

	// RVA: 0x1825904 Offset: 0x1825904 VA: 0x1825904 Slot: 8
	public override bool Update(float deltaTime) { }

	// RVA: 0x1825A50 Offset: 0x1825A50 VA: 0x1825A50
	private void LinearMotion() { }

	// RVA: 0x1825AFC Offset: 0x1825AFC VA: 0x1825AFC
	private void LinearBezier() { }

	// RVA: 0x1825764 Offset: 0x1825764 VA: 0x1825764
	private void FaceMoveDirection(Vector3 localDelta) { }

	// RVA: 0x1825C24 Offset: 0x1825C24 VA: 0x1825C24
	public void <>iFixBaseProxy_OnOnEffectGoLoadedCompleteCallback(GameObject P0) { }

	// RVA: 0x1825C28 Offset: 0x1825C28 VA: 0x1825C28
	public bool <>iFixBaseProxy_Update(float P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ECollectChallengerID // TypeDefIndex: 15042
{

	// Fields
	public int value__; // 0x0
	public const UIModelNB2RESYSCollection.ECollectChallengerID None = 0;
	public const UIModelNB2RESYSCollection.ECollectChallengerID Role1 = 1;
	public const UIModelNB2RESYSCollection.ECollectChallengerID Role2 = 2;
	public const UIModelNB2RESYSCollection.ECollectChallengerID Role3 = 3;
	public const UIModelNB2RESYSCollection.ECollectChallengerID Role4 = 4;
	public const UIModelNB2RESYSCollection.ECollectChallengerID Role5 = 5;
	public const UIModelNB2RESYSCollection.ECollectChallengerID Role6 = 6;
	public const UIModelNB2RESYSCollection.ECollectChallengerID Role7 = 7;
	public const UIModelNB2RESYSCollection.ECollectChallengerID CAPACITY = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EEntranceLog // TypeDefIndex: 15043
{

	// Fields
	public int value__; // 0x0
	public const UIModelNB2RESYSCollection.EEntranceLog OutfitCollection = 0;
	public const UIModelNB2RESYSCollection.EEntranceLog KeepsakeTitle = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class CollectionPartnerData // TypeDefIndex: 15045
{

	// Fields
	public uint item_id; // 0x10
	public List<NB2ReSysCollectionGoposDesc> descList; // 0x18
	private bool is_bundle; // 0x20
	private bool is_owner; // 0x21
	public BaseItemInfo baseItem; // 0x28
	public uint ChallengerID; // 0x30

	// Properties
	public bool Null { get; }

	// Methods

	// RVA: 0x1825C94 Offset: 0x1825C94 VA: 0x1825C94
	public NB2ReSysCollectionGoposDesc GetCurrentDesc() { }

	// RVA: 0x181EF58 Offset: 0x181EF58 VA: 0x181EF58
	public bool IsOwner(bool result = true) { }

	// RVA: 0x1826100 Offset: 0x1826100 VA: 0x1826100
	public bool IsPlayUnlock() { }

	// RVA: 0x1826028 Offset: 0x1826028 VA: 0x1826028
	public bool get_Null() { }

	// RVA: 0x18262B8 Offset: 0x18262B8 VA: 0x18262B8
	public void .ctor(NB2ReSysCollectionGoposDesc desc) { }

	// RVA: 0x18262F8 Offset: 0x18262F8 VA: 0x18262F8
	public void .ctor(uint partner_type, uint item_id) { }

	// RVA: 0x18264CC Offset: 0x18264CC VA: 0x18264CC
	public void AddDesc(NB2ReSysCollectionGoposDesc desc) { }

	// RVA: 0x1821308 Offset: 0x1821308 VA: 0x1821308
	public bool Check() { }

	// RVA: 0x1826628 Offset: 0x1826628 VA: 0x1826628
	public UIModelNB2RESYSCollection.CollectionPartnerData.PartnerStatus GetStatus() { }

	// RVA: 0x18268E0 Offset: 0x18268E0 VA: 0x18268E0
	public void GetNextTimestamps(out ulong nextStartTimestamp, out ulong nextEndTimestamp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PartnerStatus // TypeDefIndex: 15044
{

	// Fields
	public int value__; // 0x0
	public const UIModelNB2RESYSCollection.CollectionPartnerData.PartnerStatus partner_subscribe = 0;
	public const UIModelNB2RESYSCollection.CollectionPartnerData.PartnerStatus partner_lock = 1;
	public const UIModelNB2RESYSCollection.CollectionPartnerData.PartnerStatus partner_expire = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 15046
{

	// Fields
	public static readonly UIModelNB2RESYSCollection.<>c <>9; // 0x0
	public static Func<string> <>9__127_1; // 0x8
	public static Func<int> <>9__127_3; // 0x10
	public static Func<string> <>9__127_4; // 0x18

	// Methods

	// RVA: 0x1826AE0 Offset: 0x1826AE0 VA: 0x1826AE0
	private static void .cctor() { }

	// RVA: 0x1826B44 Offset: 0x1826B44 VA: 0x1826B44
	public void .ctor() { }

	// RVA: 0x1826B4C Offset: 0x1826B4C VA: 0x1826B4C
	internal string <GetNotifyInfo>b__127_1() { }

	// RVA: 0x1826BB8 Offset: 0x1826BB8 VA: 0x1826BB8
	internal int <GetNotifyInfo>b__127_3() { }

	// RVA: 0x1826C1C Offset: 0x1826C1C VA: 0x1826C1C
	internal string <GetNotifyInfo>b__127_4() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass105_0 // TypeDefIndex: 15047
{

	// Fields
	public UIModelNB2RESYSCollection <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x1820240 Offset: 0x1820240 VA: 0x1820240
	public void .ctor() { }

	// RVA: 0x1826C98 Offset: 0x1826C98 VA: 0x1826C98
	internal void <RequestSetting>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass107_0 // TypeDefIndex: 15048
{

	// Fields
	public UIModelNB2RESYSCollection <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x18208A4 Offset: 0x18208A4 VA: 0x18208A4
	public void .ctor() { }

	// RVA: 0x182719C Offset: 0x182719C VA: 0x182719C
	internal void <RequestInfo>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass108_0 // TypeDefIndex: 15049
{

	// Fields
	public UIModelNB2RESYSCollection <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x18208AC Offset: 0x18208AC VA: 0x18208AC
	public void .ctor() { }

	// RVA: 0x1827308 Offset: 0x1827308 VA: 0x1827308
	internal void <RequestRedDot>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass109_0 // TypeDefIndex: 15050
{

	// Fields
	public UIModelNB2RESYSCollection <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x1820DFC Offset: 0x1820DFC VA: 0x1820DFC
	public void .ctor() { }

	// RVA: 0x182781C Offset: 0x182781C VA: 0x182781C
	internal void <RequestClaimProgressReward>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass110_0 // TypeDefIndex: 15051
{

	// Fields
	public UIModelNB2RESYSCollection <>4__this; // 0x10
	public string cmd; // 0x18

	// Methods

	// RVA: 0x18210DC Offset: 0x18210DC VA: 0x18210DC
	public void .ctor() { }

	// RVA: 0x1827CE8 Offset: 0x1827CE8 VA: 0x1827CE8
	internal void <RequestClaimTitle>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass127_0 // TypeDefIndex: 15052
{

	// Fields
	public NB2ReSysCollectionGoposDesc desc; // 0x10

	// Methods

	// RVA: 0x1822F84 Offset: 0x1822F84 VA: 0x1822F84
	public void .ctor() { }

	// RVA: 0x1827F20 Offset: 0x1827F20 VA: 0x1827F20
	internal string <GetNotifyInfo>b__0(object[] parameters) { }

	// RVA: 0x1827FB8 Offset: 0x1827FB8 VA: 0x1827FB8
	internal string <GetNotifyInfo>b__2() { }
}
