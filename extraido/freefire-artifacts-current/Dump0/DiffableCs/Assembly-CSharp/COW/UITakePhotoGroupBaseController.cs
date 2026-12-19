// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UITakePhotoGroupBaseController : UINavigationController // TypeDefIndex: 23533
{

	// Fields
	protected Camera m_CurTempalteCamera; // 0x128
	protected Camera GhostCamera; // 0x130
	protected UITakePhotoFilterController m_FilterCtrl; // 0x138
	protected UIButton FilterBtn; // 0x140
	protected UILabel FilterBtnLabel; // 0x148
	protected GameObject FilterBtnIsOpen; // 0x150
	protected Transform FilterListContainer; // 0x158
	protected UIWidget FilterGuideWidget; // 0x160
	protected UIWidget FilterBtnWidget; // 0x168
	protected bool IsShow2DObject; // 0x170
	protected bool BgTextureInitialActive; // 0x171
	protected uint TemplateType; // 0x174
	protected ResourceID BgDefaultTextureResId; // 0x178
	private Nullable<bool> m_backgroundTextureWasActive; // 0x17C
	private UITakePhotoGroupBaseController.PhotoBackgroundState m_BackgroundBeforeExclusive; // 0x180
	private PhotoBackGroundData m_SelectedPhotoBackground; // 0x188
	protected UIButton CloseFriendListBtn; // 0x190
	private bool IsFirstEnter; // 0x198
	private bool m_SocialAreaBgForcedActive; // 0x199
	protected SortedDictionary<uint, GroupPhotoAvatar> PosToAvatarDic; // 0x1A0
	protected SortedDictionary<uint, string> PosToLayerMask; // 0x1A8
	protected Dictionary<uint, List<GameObject>> PosToModelList; // 0x1B0
	private SortedDictionary<uint, GroupPhotoAvatar> m_BackupAvatarData; // 0x1B8
	private Dictionary<uint, GameObject> TemplatCameraDic; // 0x1C0
	private GameObject m_CurrentCamerObj; // 0x1C8
	protected GroupPhotoTemplateData m_CurSelectTemplate; // 0x1D0
	private Dictionary<uint, UITakePhotoGroupNameController> m_NameCtrlsDic; // 0x1D8
	protected bool m_IsShowName; // 0x1E0
	protected int m_SelectedPosId; // 0x1E4
	protected Transform[] NamePosArray; // 0x1E8
	protected UIModelTakePhoto m_ModelPhoto; // 0x1F0
	protected UIModelAvatarProfile m_ModelAvatarProfile; // 0x1F8
	protected UIModelFriends m_ModelFriend; // 0x200
	protected UIModelCollectionCustom m_ModelCollectionCustom; // 0x208
	protected UILabel SelectNumLabel; // 0x210
	protected List<TakePhotoGroupFriendInfo> m_Friends; // 0x218
	protected List<GroupPhotoTemplateData> m_TemplateDataList; // 0x220
	protected bool IsVertical; // 0x228
	protected UIEasyList FriendEasyList; // 0x230
	protected GameObject FriendContainer; // 0x238
	protected UIButton ExpandBtn; // 0x240
	protected UISprite IsExpandIcon; // 0x248
	protected UISprite UnExpandIcon; // 0x250
	protected UILabel IntimacyLabel; // 0x258
	protected GameObject Line; // 0x260
	protected bool IsExpand; // 0x268
	private List<TakePhotoGroupFriendInfo> SpecialFriends; // 0x270
	protected List<UITakePhotoGroupFriendItemController> m_FriendItemCtrls; // 0x278
	protected Animation FriendsListAnim; // 0x280
	protected bool IsSeasonReplay; // 0x288
	protected bool IsSeasonReplayBR; // 0x289
	protected bool IsSquadTreasure; // 0x28A
	protected bool IsLadderMatchPhoto; // 0x28B
	protected JAOINJHFCPM LadderMatchMode; // 0x28C
	protected uint SeasonReplayTab; // 0x290
	protected uint SelectedTemplateId; // 0x294
	protected List<ulong> SelectedFriendIds; // 0x298
	protected Dictionary<ulong, List<SeasonReplayFriendData>> m_AccountId2SocialReplayDataDic; // 0x2A0
	protected List<UIEditableIconBaseController> m_EditableBackGroundList; // 0x2A8
	protected List<GameObject> m_TemplateModelList; // 0x2B0
	protected TakePhotoGroupExtraData m_ExtraData; // 0x2B8
	protected uint m_PreviewBackGroundId; // 0x2C0
	protected Vector3 m_PreviewBackGroundOffectPosition; // 0x2C4
	protected Vector2 m_PreviewBackGroundSize; // 0x2D0
	protected UINetworkTexture m_SceneBgNetWorkTexture; // 0x2D8

	// Properties
	protected Dictionary<uint, UITakePhotoGroupNameController> NameCtrlsDic { get; }

	// Methods

	// RVA: 0x40084B4 Offset: 0x40084B4 VA: 0x40084B4
	protected Dictionary<uint, UITakePhotoGroupNameController> get_NameCtrlsDic() { }

	// RVA: 0x4008514 Offset: 0x4008514 VA: 0x4008514 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4008FE0 Offset: 0x4008FE0 VA: 0x4008FE0 Slot: 77
	protected virtual void OnTakePhotoBtnClick() { }

	// RVA: 0x40097B0 Offset: 0x40097B0 VA: 0x40097B0 Slot: 78
	protected virtual int GetPyroSettingTypeForLog() { }

	// RVA: 0x400980C Offset: 0x400980C VA: 0x400980C Slot: 79
	public virtual void OnExpandBtn() { }

	// RVA: 0x400988C Offset: 0x400988C VA: 0x400988C
	public void ExpandFriendList(bool isIn, bool isSkip = false) { }

	//  Slot: 80
	protected abstract string GetExpandFriendAnim(bool isIn);

	// RVA: 0x4008E2C Offset: 0x4008E2C VA: 0x4008E2C
	public void RefreshExpandIcon() { }

	// RVA: 0x4009A64 Offset: 0x4009A64 VA: 0x4009A64
	protected void AddFriendItemCtrl(UITakePhotoGroupFriendItemController ctrl) { }

	// RVA: 0x4009B74 Offset: 0x4009B74 VA: 0x4009B74
	protected void RefreshFriendIsSelectNext() { }

	// RVA: 0x4009E08 Offset: 0x4009E08 VA: 0x4009E08
	public bool IsShadowCloneLockedPos(uint pos_id) { }

	// RVA: 0x4009E78 Offset: 0x4009E78 VA: 0x4009E78
	private void RestoreShadowCloneAvatarData() { }

	// RVA: 0x400A644 Offset: 0x400A644 VA: 0x400A644
	private bool IsShadowCloneAvatarDataApplied(GroupPhotoTemplateData templateData) { }

	// RVA: 0x400A6C8 Offset: 0x400A6C8 VA: 0x400A6C8
	private void ApplyShadowCloneTemplateAvatarData() { }

	// RVA: 0x400AA00 Offset: 0x400AA00 VA: 0x400AA00
	private bool SyncShadowCloneAvatarData(uint pos_id) { }

	// RVA: 0x400ABE0 Offset: 0x400ABE0 VA: 0x400ABE0 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x400B9EC Offset: 0x400B9EC VA: 0x400B9EC Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x400B1F0 Offset: 0x400B1F0 VA: 0x400B1F0
	private void ShowHideAvatarCamera(bool show) { }

	// RVA: 0x400CC60 Offset: 0x400CC60 VA: 0x400CC60
	public void Refresh() { }

	// RVA: 0x400ED18 Offset: 0x400ED18 VA: 0x400ED18
	protected void RefreshExpand(bool isShow) { }

	// RVA: 0x400EDB0 Offset: 0x400EDB0 VA: 0x400EDB0 Slot: 81
	protected virtual void ShowFriendList() { }

	// RVA: 0x400EE58 Offset: 0x400EE58 VA: 0x400EE58 Slot: 82
	protected virtual void HideFriendList() { }

	//  Slot: 83
	protected abstract void InitView();

	// RVA: 0x400EF04 Offset: 0x400EF04 VA: 0x400EF04
	public void RefreshFriends(bool show) { }

	// RVA: 0x400DA60 Offset: 0x400DA60 VA: 0x400DA60
	protected void RefreshNameCtrlPos() { }

	// RVA: 0x400CB6C Offset: 0x400CB6C VA: 0x400CB6C
	public void SaveSelectedFriendData(ulong accountId, List<SeasonReplayFriendData> dataList) { }

	// RVA: 0x400F7EC Offset: 0x400F7EC VA: 0x400F7EC
	public List<SeasonReplayFriendData> GetSelectedFriendData(ulong accountId) { }

	// RVA: 0x400F3F4 Offset: 0x400F3F4 VA: 0x400F3F4
	private void RefreshNameCtrlsSelect() { }

	// RVA: 0x400F164 Offset: 0x400F164 VA: 0x400F164
	private UITakePhotoGroupNameController GetNameCtrl(uint pos_id) { }

	// RVA: 0x400F8F0 Offset: 0x400F8F0 VA: 0x400F8F0
	public void RefreshCloths() { }

	// RVA: 0x400FB94 Offset: 0x400FB94 VA: 0x400FB94 Slot: 84
	public virtual void OnSelectBackGround(PhotoEditBackgroundData backGroundData) { }

	// RVA: 0x400FBF8 Offset: 0x400FBF8 VA: 0x400FBF8 Slot: 85
	public virtual void OnSelectTemplate(GroupPhotoTemplateData templateData) { }

	// RVA: 0x4010D44 Offset: 0x4010D44 VA: 0x4010D44
	public void RecycleAvatar(uint pos_id) { }

	// RVA: 0x40115E4 Offset: 0x40115E4 VA: 0x40115E4
	public bool CheckIsSelelct(ulong account_id, ref uint pos_id) { }

	// RVA: 0x400CFDC Offset: 0x400CFDC VA: 0x400CFDC
	public void RefreshCamera() { }

	// RVA: 0x400D9BC Offset: 0x400D9BC VA: 0x400D9BC
	public void RefreshAllAvatar(bool isFromAvatarProfileGot = false) { }

	// RVA: 0x4011BE4 Offset: 0x4011BE4 VA: 0x4011BE4
	public void RefreshAvatar(uint pos_id, bool isFromAvatarProfileGot = false) { }

	// RVA: 0x401282C Offset: 0x401282C VA: 0x401282C
	private void TryApplyLocalAvatarTransformer(GroupPhotoAvatar target, uint pos_id) { }

	[IteratorStateMachine]
	// RVA: 0x4012B00 Offset: 0x4012B00 VA: 0x4012B00
	private IEnumerator ApplyLocalAvatarTransformerAfterBuilt(GroupPhotoAvatar target, uint pos_id, TransformData transformData) { }

	// RVA: 0x4012C04 Offset: 0x4012C04 VA: 0x4012C04
	private void ApplyLocalAvatarTransformer(GroupPhotoAvatar target, uint pos_id, TransformData transformData) { }

	// RVA: 0x4012DC8 Offset: 0x4012DC8 VA: 0x4012DC8 Slot: 86
	public virtual void OnSelectFriend(ulong account_id) { }

	// RVA: 0x40111C8 Offset: 0x40111C8 VA: 0x40111C8
	private int GetNextSelectPosId(int curPosId) { }

	// RVA: 0x400DD6C Offset: 0x400DD6C VA: 0x400DD6C
	protected void RefreshSelectNum() { }

	// RVA: 0x40138D8 Offset: 0x40138D8 VA: 0x40138D8 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x4013944 Offset: 0x4013944 VA: 0x4013944
	protected void RecycleAll() { }

	// RVA: 0x400A460 Offset: 0x400A460 VA: 0x400A460
	public void RecycleAllAvatars() { }

	// RVA: 0x4014178 Offset: 0x4014178 VA: 0x4014178
	public void OnHideNameCtrlsBtn(bool show) { }

	// RVA: 0x4014368 Offset: 0x4014368 VA: 0x4014368
	public void OnExChangeBtn(uint pos_id) { }

	// RVA: 0x4014988 Offset: 0x4014988 VA: 0x4014988
	public uint GetSelfPosId() { }

	// RVA: 0x4014B88 Offset: 0x4014B88 VA: 0x4014B88
	public void OnPlusBtn(uint pos_id) { }

	// RVA: 0x4014E34 Offset: 0x4014E34 VA: 0x4014E34
	public void OnSwitchBtn(uint pos_id) { }

	// RVA: 0x4011570 Offset: 0x4011570 VA: 0x4011570
	private void UpdateSelectedPosId(int pos_id) { }

	// RVA: 0x40150E0 Offset: 0x40150E0 VA: 0x40150E0
	public void OnDeleteBtn(uint pos_id) { }

	// RVA: 0x401544C Offset: 0x401544C VA: 0x401544C Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x401570C Offset: 0x401570C VA: 0x401570C Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x4015944 Offset: 0x4015944 VA: 0x4015944
	public string GetGoposFromStr() { }

	// RVA: 0x4015A1C Offset: 0x4015A1C VA: 0x4015A1C
	public List<uint> GetSocialRelationList() { }

	// RVA: 0x4015D54 Offset: 0x4015D54 VA: 0x4015D54
	public uint GetCurrentTemplateId() { }

	// RVA: 0x4015DC4 Offset: 0x4015DC4 VA: 0x4015DC4
	public List<ulong> GetGroupPhotoAccountIds() { }

	// RVA: 0x400F5FC Offset: 0x400F5FC VA: 0x400F5FC
	public void HideAllNamePos() { }

	// RVA: 0x401607C Offset: 0x401607C VA: 0x401607C
	protected void ClearSelectedTemplate() { }

	// RVA: 0x40160EC Offset: 0x40160EC VA: 0x40160EC Slot: 87
	protected virtual void RefreshPhotoBackgroundForeground(PhotoBackGroundData backgroundData) { }

	// RVA: 0x40104B8 Offset: 0x40104B8 VA: 0x40104B8
	private void RefreshTemplateBackground() { }

	// RVA: 0x400ADE4 Offset: 0x400ADE4 VA: 0x400ADE4
	private void RestoreBackgroundBeforeExclusive(bool reloadSource = true) { }

	// RVA: 0x40166B8 Offset: 0x40166B8 VA: 0x40166B8 Slot: 88
	public virtual void OnSelectBigEventBackGround(PhotoBackGroundData backGroundData) { }

	// RVA: 0x401671C Offset: 0x401671C VA: 0x401671C Slot: 89
	public virtual uint GetCurrentBigEventBackGroundId() { }

	// RVA: 0x4016150 Offset: 0x4016150 VA: 0x4016150
	public void ApplyBigEventBackGroundTexture(PhotoBackGroundData backgroundData) { }

	// RVA: 0x400CA00 Offset: 0x400CA00 VA: 0x400CA00
	private void ApplyLadderMatchPhotoBackground() { }

	// RVA: 0x4010B90 Offset: 0x4010B90 VA: 0x4010B90
	public void CreateDefaultFemaleAvatarsForNotOwnedTemplate(uint start, uint end) { }

	// RVA: 0x40108A8 Offset: 0x40108A8 VA: 0x40108A8
	private void BackupCurrentAvatarData() { }

	// RVA: 0x4010ED0 Offset: 0x4010ED0 VA: 0x4010ED0
	private void RestoreBackupAvatarData() { }

	// RVA: 0x4016784 Offset: 0x4016784 VA: 0x4016784
	private void OnPhotoGroupTabClick(uint tabType) { }

	// RVA: 0x40167EC Offset: 0x40167EC VA: 0x40167EC
	private void DestroyTemplateModel() { }

	// RVA: 0x400E12C Offset: 0x400E12C VA: 0x400E12C
	protected void RefreshTemplateModel() { }

	// RVA: 0x4016A3C Offset: 0x4016A3C VA: 0x4016A3C
	private void DestroyPosModel(uint posId) { }

	// RVA: 0x400E54C Offset: 0x400E54C VA: 0x400E54C
	protected void RefreshPosModelWhenAvatarChange() { }

	// RVA: 0x4013D60 Offset: 0x4013D60 VA: 0x4013D60
	private void DestroyAllModel() { }

	// RVA: 0x400B5C8 Offset: 0x400B5C8 VA: 0x400B5C8
	private void ShowAllModel(bool show) { }

	// RVA: 0x4016D00 Offset: 0x4016D00 VA: 0x4016D00 Slot: 50
	public override void OnShare(bool success, int platform) { }

	// RVA: 0x4016D88 Offset: 0x4016D88 VA: 0x4016D88 Slot: 90
	protected virtual void OnFilterBtnClickGroup() { }

	// RVA: 0x40170E8 Offset: 0x40170E8 VA: 0x40170E8 Slot: 91
	protected virtual void ShowFilterWnd() { }

	// RVA: 0x401753C Offset: 0x401753C VA: 0x401753C
	public void HideFilterBtn() { }

	// RVA: 0x4011800 Offset: 0x4011800 VA: 0x4011800
	public void TryInitCameraForFilter(Camera camera) { }

	// RVA: 0x40175E4 Offset: 0x40175E4 VA: 0x40175E4 Slot: 92
	public virtual void HideFilterIsOpen() { }

	// RVA: 0x4008C84 Offset: 0x4008C84 VA: 0x4008C84
	private void ShowFilterGuide() { }

	// RVA: 0x401768C Offset: 0x401768C VA: 0x401768C
	protected void .ctor() { }

	// RVA: 0x4017A38 Offset: 0x4017A38 VA: 0x4017A38
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4017A40 Offset: 0x4017A40 VA: 0x4017A40
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x4017A48 Offset: 0x4017A48 VA: 0x4017A48
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x4017A50 Offset: 0x4017A50 VA: 0x4017A50
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x4017A58 Offset: 0x4017A58 VA: 0x4017A58
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x4017A60 Offset: 0x4017A60 VA: 0x4017A60
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x4017A68 Offset: 0x4017A68 VA: 0x4017A68
	public void <>iFixBaseProxy_OnShare(bool P0, int P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PhotoBackgroundState // TypeDefIndex: 23528
{

	// Fields
	public UINavigationController.BGInfo info; // 0x10
	public Texture texture; // 0x18
	public Vector3 position; // 0x20
	public Vector3 scale; // 0x2C
	public int width; // 0x38
	public int height; // 0x3C
	public UIBasicSprite.Flip flip; // 0x40
	public bool active; // 0x44

	// Methods

	// RVA: 0x40166B0 Offset: 0x40166B0 VA: 0x40166B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass103_0 // TypeDefIndex: 23529
{

	// Fields
	public ulong account_id; // 0x10

	// Methods

	// RVA: 0x40138D0 Offset: 0x40138D0 VA: 0x40138D0
	public void .ctor() { }

	// RVA: 0x4017A70 Offset: 0x4017A70 VA: 0x4017A70
	internal bool <OnSelectFriend>b__0(TakePhotoGroupFriendInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass133_0 // TypeDefIndex: 23530
{

	// Fields
	public UITakePhotoGroupBaseController <>4__this; // 0x10
	public UIFrontEndScene scene; // 0x18

	// Methods

	// RVA: 0x401677C Offset: 0x401677C VA: 0x401677C
	public void .ctor() { }

	// RVA: 0x4017A98 Offset: 0x4017A98 VA: 0x4017A98
	internal void <ApplyBigEventBackGroundTexture>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass94_0 // TypeDefIndex: 23531
{

	// Fields
	public UITakePhotoGroupBaseController <>4__this; // 0x10
	public int i; // 0x18
	public Predicate<TakePhotoGroupFriendInfo> <>9__0; // 0x20

	// Methods

	// RVA: 0x40104B0 Offset: 0x40104B0 VA: 0x40104B0
	public void .ctor() { }

	// RVA: 0x4017C70 Offset: 0x4017C70 VA: 0x4017C70
	internal bool <OnSelectTemplate>b__0(TakePhotoGroupFriendInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ApplyLocalAvatarTransformerAfterBuilt>d__101 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23532
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public GroupPhotoAvatar target; // 0x20
	public UITakePhotoGroupBaseController <>4__this; // 0x28
	public uint pos_id; // 0x30
	public TransformData transformData; // 0x38
	private UIMaleAvatar <avatar>5__2; // 0x40

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4012D9C Offset: 0x4012D9C VA: 0x4012D9C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4017D0C Offset: 0x4017D0C VA: 0x4017D0C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4017D10 Offset: 0x4017D10 VA: 0x4017D10 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4017F78 Offset: 0x4017F78 VA: 0x4017F78 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4017F80 Offset: 0x4017F80 VA: 0x4017F80 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4017FC0 Offset: 0x4017FC0 VA: 0x4017FC0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
