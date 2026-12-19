// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBigEventMainBaseController : UIBigEventNaviPopBaseController, IUIModelDataChangeObserver // TypeDefIndex: 15461
{

	// Fields
	protected UIModelBigEvent m_ModelBigEvent; // 0x130
	protected UIModelActivity m_ModelActivity; // 0x138
	private uint m_DelayCallId; // 0x140
	protected UIButton m_BtnPeakDay; // 0x148
	protected UILabel m_PeakDayLabel; // 0x150
	protected GameObject m_PeakDayIconUIFX; // 0x158
	protected GameObject m_PeakDayRedPoint; // 0x160
	protected UIBigEventPeakDayWndBaseController m_PeakDayCtrl; // 0x168
	protected bool m_HasPeakDayOpened; // 0x170
	protected float m_PeakDayDelayLength; // 0x174
	public Dictionary<int, UIBigEventMainBaseController.BigEventEntranceView> m_EntranceViewDict; // 0x178
	protected Dictionary<int, UIBigEventMainBaseController.BigEventEntranceViewData> m_EntranceViewDataDict; // 0x180
	private Coroutine m_NaviCoroutine; // 0x188
	public bool EnableAutoPeakday; // 0x190
	protected const int MAIN_AUTO_POPUP_PRIORITY_TOKEN_COMPLEMENT = 100;
	protected const int MAIN_AUTO_POPUP_PRIORITY_PEAK_DAY = 200;
	private List<UIBigEventMainBaseController.MainAutoPopupItem> m_MainAutoPopupList; // 0x198
	private bool m_MainAutoPopupRunning; // 0x1A0
	private uint m_MainAutoPopupStartKey; // 0x1A4
	private bool m_MainAutoPopupRefreshing; // 0x1A8
	private bool m_MainAutoPopupDirty; // 0x1A9
	private bool m_PeakDayAutoPopupHandled; // 0x1AA
	private float m_PeakDayAutoPopupTime; // 0x1AC
	protected GameObject m_MissionRedDot; // 0x1B0
	protected GameObject m_MissionTokenGo; // 0x1B8
	protected GameObject m_MissionPromtGo; // 0x1C0
	protected UILabel m_MissionTokenValLabel; // 0x1C8
	protected UILabel m_MissionPromtValLabel; // 0x1D0
	protected BigEventMissionManager m_MissionManager; // 0x1D8
	private bool m_IsQueryTokenInfoInGame; // 0x1E0
	private float m_LastMissionBubbleShowTime; // 0x1E4
	private uint m_MissionBubbleKey; // 0x1E8
	private int m_CurrentPromptHashCode; // 0x1EC
	private const float TOKEN_COMPLEMENT_ROLL_TIME = 0.6;
	private const float TOKEN_COMPLEMENT_FLY_TIME = 0.8;
	private const float TOKEN_COMPLEMENT_FLY_ARRIVE_DELAY = 0.2;
	private const float TOKEN_COMPLEMENT_FLY_MIN_CURVATURE = 8;
	private const float TOKEN_COMPLEMENT_FLY_MAX_CURVATURE = 25;
	private const float TOKEN_COMPLEMENT_ADD_TIP_SHOW_TIME = 0.5;
	private const string TOKEN_COMPLEMENT_ADD_TIP_FORMAT = "+{0}";
	private bool m_TokenComplementInfoReady; // 0x1F0
	private bool m_TokenComplementWndOpened; // 0x1F1
	private bool m_TokenComplementPlaying; // 0x1F2
	private bool m_TokenComplementWndInvalid; // 0x1F3
	private uint m_TokenComplementWatchKey; // 0x1F4
	private uint m_TokenCountRollKey; // 0x1F8
	private float m_TokenCountRollStartTime; // 0x1FC
	private int m_TokenCountRollFrom; // 0x200
	private int m_TokenCountRollTo; // 0x204
	private uint m_TokenComplementFlyKey; // 0x208
	private GameObject m_TokenComplementFlyEffect; // 0x210
	private Transform m_TokenComplementFlyTarget; // 0x218
	private Transform m_TokenComplementFlyStart; // 0x220
	private Transform m_TokenComplementFlyEffectParent; // 0x228
	private UILabel m_TokenComplementCountLabel; // 0x230
	private ResourceID m_TokenComplementFlyEffectRes; // 0x238
	private ResourceID m_TokenComplementFlySound; // 0x23C
	private float m_TokenComplementFlyDuration; // 0x240
	private GameObject m_TokenComplementAddTip; // 0x248
	private UILabel m_TokenComplementAddTipLabel; // 0x250
	private uint m_TokenComplementAddTipKey; // 0x258

	// Properties
	protected string BigEventPeakDayKey { get; }
	protected virtual uint TokenId { get; }
	protected virtual bool EnableTokenComplement { get; }
	private bool IsTokenComplementActive { get; }
	protected bool IsTokenComplementPlaying { get; }

	// Methods

	// RVA: 0x19D4C7C Offset: 0x19D4C7C VA: 0x19D4C7C Slot: 80
	public override UIModelBigEvent.EBigEventEntranceID GetEntranceId() { }

	// RVA: 0x19D4CD0 Offset: 0x19D4CD0 VA: 0x19D4CD0 Slot: 83
	public virtual string GetEntranceOverStateTipKey() { }

	// RVA: 0x19D4D50 Offset: 0x19D4D50 VA: 0x19D4D50 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x19D5090 Offset: 0x19D5090 VA: 0x19D5090 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x19D5424 Offset: 0x19D5424 VA: 0x19D5424 Slot: 84
	protected virtual bool AutoOpenPeakDayWndEnabled() { }

	// RVA: 0x19D547C Offset: 0x19D547C VA: 0x19D547C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19D57B0 Offset: 0x19D57B0 VA: 0x19D57B0 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19D5B68 Offset: 0x19D5B68 VA: 0x19D5B68
	protected void RegisterMainAutoPopup(int priority, Func<bool> tryShow) { }

	// RVA: 0x19D56A0 Offset: 0x19D56A0 VA: 0x19D56A0
	private void InitMainAutoPopup() { }

	// RVA: 0x19D4F5C Offset: 0x19D4F5C VA: 0x19D4F5C
	private void StartMainAutoPopup() { }

	// RVA: 0x19D5168 Offset: 0x19D5168 VA: 0x19D5168
	private void StopMainAutoPopup() { }

	// RVA: 0x19D5CF4 Offset: 0x19D5CF4 VA: 0x19D5CF4
	protected void RefreshMainAutoPopup() { }

	// RVA: 0x19D5EB0 Offset: 0x19D5EB0 VA: 0x19D5EB0
	private bool TryShowTokenComplementAutoPopup() { }

	// RVA: 0x19D6378 Offset: 0x19D6378 VA: 0x19D6378
	private bool TryShowPeakDayAutoPopup() { }

	// RVA: 0x19D65D0 Offset: 0x19D65D0 VA: 0x19D65D0
	private bool IsPeakDayWndShowing() { }

	// RVA: 0x19D688C Offset: 0x19D688C VA: 0x19D688C Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x19D68F0 Offset: 0x19D68F0 VA: 0x19D68F0 Slot: 85
	public virtual UIBigEventPeakDayWndBaseController GetPeakDayWndCtrl() { }

	// RVA: 0x19D6A5C Offset: 0x19D6A5C VA: 0x19D6A5C
	protected string get_BigEventPeakDayKey() { }

	// RVA: 0x19D6BA4 Offset: 0x19D6BA4 VA: 0x19D6BA4 Slot: 86
	public virtual bool NeedRefreshPeakDayBtn() { }

	// RVA: 0x19D6BFC Offset: 0x19D6BFC VA: 0x19D6BFC
	public string GetPeakDayTitleKey() { }

	// RVA: 0x19D6C7C Offset: 0x19D6C7C VA: 0x19D6C7C Slot: 87
	public virtual void RefreshView() { }

	// RVA: 0x19D7D7C Offset: 0x19D7D7C VA: 0x19D7D7C
	public bool IsOpeningPeakDay() { }

	// RVA: 0x19D7E48 Offset: 0x19D7E48 VA: 0x19D7E48
	public void InitBtnPeakDay(UIButton btnPeakDay, UILabel peakDayLabel, GameObject peakDayRedPoint, GameObject peakdayIconUIFX) { }

	// RVA: 0x19D7FA4 Offset: 0x19D7FA4 VA: 0x19D7FA4 Slot: 88
	protected virtual void OnWebViewClose(int value) { }

	// RVA: 0x19D8018 Offset: 0x19D8018 VA: 0x19D8018 Slot: 89
	protected virtual void OnBtnPeakDayClick() { }

	// RVA: 0x19D850C Offset: 0x19D850C VA: 0x19D850C Slot: 90
	protected virtual void RefreshPeakDayBtnView() { }

	// RVA: 0x19D8A24 Offset: 0x19D8A24 VA: 0x19D8A24 Slot: 91
	protected virtual void AutoOpenPeakDayWnd(float time, bool autoOpenEnabled = true, bool needDelayShowPeakDay = true) { }

	// RVA: 0x19D66B8 Offset: 0x19D66B8 VA: 0x19D66B8
	private bool CanAutoOpenPeakDayWnd(bool autoOpenEnabled) { }

	// RVA: 0x19D8BBC Offset: 0x19D8BBC VA: 0x19D8BBC Slot: 92
	protected virtual void OpenPeakDayWnd() { }

	// RVA: 0x19D6E48 Offset: 0x19D6E48 VA: 0x19D6E48
	public void RefreshBigEventBtnEntrance(UIBigEventMainBaseController.BigEventEntranceView entranceView) { }

	// RVA: 0x19D9230 Offset: 0x19D9230 VA: 0x19D9230 Slot: 93
	protected virtual void OnEntranceViewBubbleCompleteCallback(UIModelBigEvent.EBigEventEntranceID entranceID) { }

	// RVA: 0x19D8CF0 Offset: 0x19D8CF0 VA: 0x19D8CF0
	public void LoadEntranceEffect(UIBigEventMainBaseController.BigEventEntranceView entranceView) { }

	// RVA: 0x19D9330 Offset: 0x19D9330 VA: 0x19D9330
	public UIBigEventMainBaseController.BigEventEntranceView GetEntranceViewById(UIModelBigEvent.EBigEventEntranceID entranceID) { }

	// RVA: 0x19D8F5C Offset: 0x19D8F5C VA: 0x19D8F5C
	protected UIBigEventMainBaseController.BigEventEntranceViewData GetEntranceViewDataById(UIModelBigEvent.EBigEventEntranceID entranceID) { }

	// RVA: 0x19D93EC Offset: 0x19D93EC VA: 0x19D93EC
	public void AddBigEventBtnEntranceCDN(UIModelBigEvent.EBigEventEntranceID entranceID, UINetworkTexture cdnIcon, GameObject defaultIcon) { }

	// RVA: 0x19D94B4 Offset: 0x19D94B4 VA: 0x19D94B4
	public void AddBigEventBtnEntranceBubbleObj(UIModelBigEvent.EBigEventEntranceID entranceID, GameObject bubbleObj, GameObject bubbleBGObj, UINetworkTexture bubbleCdn, UILabel bubbleLabel) { }

	[IteratorStateMachine]
	// RVA: 0x19D95BC Offset: 0x19D95BC VA: 0x19D95BC
	private IEnumerator NaviCoroutine(List<EventDelegate> actionList, float effectTime) { }

	// RVA: 0x19D96BC Offset: 0x19D96BC VA: 0x19D96BC
	public void InitBigEventBtnEntrance(UIModelBigEvent.EBigEventEntranceID entranceID, UIButton btnEntrance, GameObject openObj, GameObject greyObj, GameObject onceRedPoint, UILabel labelIntroduce, GameObject uifxObj, uint uifxResID = 533580876, EventDelegate.Callback onBtnClick) { }

	// RVA: 0x19D5924 Offset: 0x19D5924 VA: 0x19D5924
	protected void ClearAllEntranceViewData() { }

	// RVA: 0x19D9C9C Offset: 0x19D9C9C VA: 0x19D9C9C
	protected bool CheckEntranceState(UIModelBigEvent.EBigEventEntranceID entranceID) { }

	// RVA: 0x19D9E68 Offset: 0x19D9E68 VA: 0x19D9E68 Slot: 94
	protected virtual void OnGoToNavigation(UIModelBigEvent.EBigEventEntranceID entranceID) { }

	// RVA: 0x19DA308 Offset: 0x19DA308 VA: 0x19DA308 Slot: 95
	protected virtual bool IsShowEntranceRedDot(UIModelBigEvent.EBigEventEntranceID entranceID) { }

	// RVA: 0x19DA4D4 Offset: 0x19DA4D4 VA: 0x19DA4D4 Slot: 96
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x19DA7EC Offset: 0x19DA7EC VA: 0x19DA7EC Slot: 97
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x19DA8A0 Offset: 0x19DA8A0 VA: 0x19DA8A0
	public void SetTitelView(UILabel labelDate, UINetworkTextureExt cdnTexture, int cdnType) { }

	// RVA: 0x19D8C84 Offset: 0x19D8C84 VA: 0x19D8C84
	public string GetGetBigEventParamStrByLangeFormat(string paramStr) { }

	// RVA: 0x19DAA94 Offset: 0x19DAA94 VA: 0x19DAA94
	protected bool CheckEventOpenInfo() { }

	// RVA: 0x19DAC90 Offset: 0x19DAC90 VA: 0x19DAC90 Slot: 98
	protected virtual uint get_TokenId() { }

	// RVA: 0x19DACE4 Offset: 0x19DACE4 VA: 0x19DACE4
	protected void InitMissionView(GameObject missionRedDot, GameObject missionTokenGo, GameObject missionPromtGo, UILabel missionTokenValLabel, UILabel missionPromtValLabel) { }

	// RVA: 0x19DADD0 Offset: 0x19DADD0 VA: 0x19DADD0
	private void QueryTokenInfoInGame() { }

	// RVA: 0x19DAE90 Offset: 0x19DAE90 VA: 0x19DAE90 Slot: 99
	protected virtual bool IsTokenEnough() { }

	// RVA: 0x19DAEE8 Offset: 0x19DAEE8 VA: 0x19DAEE8 Slot: 100
	protected virtual string GetMissionTokenValLocKey() { }

	// RVA: 0x19DAF68 Offset: 0x19DAF68 VA: 0x19DAF68 Slot: 101
	protected virtual void MissionRedDotVisible(bool redDot) { }

	// RVA: 0x19DAFD0 Offset: 0x19DAFD0 VA: 0x19DAFD0 Slot: 102
	protected virtual void OnTokenChangedCallback() { }

	// RVA: 0x19DB028 Offset: 0x19DB028 VA: 0x19DB028 Slot: 103
	protected virtual void OnTokenInfoInGameCallback() { }

	// RVA: 0x19DB080 Offset: 0x19DB080 VA: 0x19DB080
	private void InitMissionManager() { }

	// RVA: 0x19D5358 Offset: 0x19D5358 VA: 0x19D5358
	private void ResetBubbleStatus() { }

	// RVA: 0x19D7844 Offset: 0x19D7844 VA: 0x19D7844
	protected void RefershMissionView() { }

	// RVA: 0x19DB1DC Offset: 0x19DB1DC VA: 0x19DB1DC
	protected void RefershMissionPromptView() { }

	// RVA: 0x19DB4A0 Offset: 0x19DB4A0 VA: 0x19DB4A0 Slot: 104
	protected virtual bool get_EnableTokenComplement() { }

	// RVA: 0x19D5FFC Offset: 0x19D5FFC VA: 0x19D5FFC
	private bool get_IsTokenComplementActive() { }

	// RVA: 0x19DB4F4 Offset: 0x19DB4F4 VA: 0x19DB4F4 Slot: 105
	protected virtual Type GetTokenComplementWndType() { }

	// RVA: 0x19DB54C Offset: 0x19DB54C VA: 0x19DB54C Slot: 106
	protected virtual bool CanShowTokenComplementWnd() { }

	// RVA: 0x19DB5A4 Offset: 0x19DB5A4 VA: 0x19DB5A4
	protected void InitTokenComplementView(Transform flyTarget, UILabel countLabel, ResourceID flyEffectRes, Transform flyStart, ResourceID flySound, float flyDuration = 0.8, Transform flyEffectParent, GameObject addTip, UILabel addTipLabel) { }

	// RVA: 0x19DB700 Offset: 0x19DB700 VA: 0x19DB700 Slot: 107
	protected virtual Vector3 GetTokenComplementFlyControlPoint(Vector3 localStart, Vector3 localEnd) { }

	// RVA: 0x19DB828 Offset: 0x19DB828 VA: 0x19DB828 Slot: 108
	protected virtual bool PlayTokenComplementFly(Vector3 startWorldPos, Action onArrive) { }

	// RVA: 0x19DBE2C Offset: 0x19DBE2C VA: 0x19DBE2C Slot: 109
	protected virtual void CancelTokenComplementFly() { }

	// RVA: 0x19DBF24 Offset: 0x19DBF24 VA: 0x19DBF24
	private void DestroyTokenComplementFlyEffect() { }

	// RVA: 0x19DC028 Offset: 0x19DC028 VA: 0x19DC028 Slot: 110
	protected virtual void ShowTokenComplementAddTip(int addNum) { }

	// RVA: 0x19DC3A4 Offset: 0x19DC3A4 VA: 0x19DC3A4
	private void HideTokenComplementAddTip() { }

	// RVA: 0x19DC494 Offset: 0x19DC494 VA: 0x19DC494
	private void SetTokenComplementVisibleCount(int value) { }

	// RVA: 0x19DC5D8 Offset: 0x19DC5D8 VA: 0x19DC5D8 Slot: 111
	protected virtual void OnTokenComplementVisibleCountChanged(int value) { }

	// RVA: 0x19DC634 Offset: 0x19DC634 VA: 0x19DC634 Slot: 112
	protected virtual void OnTokenComplementFinished() { }

	// RVA: 0x19DC6A0 Offset: 0x19DC6A0 VA: 0x19DC6A0
	protected bool get_IsTokenComplementPlaying() { }

	// RVA: 0x19DA690 Offset: 0x19DA690 VA: 0x19DA690
	private void OnTokenComplementChanged(object[] param) { }

	// RVA: 0x19D607C Offset: 0x19D607C VA: 0x19D607C
	private bool IsTokenComplementBusy() { }

	// RVA: 0x19DC6F8 Offset: 0x19DC6F8 VA: 0x19DC6F8
	private bool HasTokenComplementToShow() { }

	// RVA: 0x19DC87C Offset: 0x19DC87C VA: 0x19DC87C
	private uint GetTokenComplementTokenId() { }

	// RVA: 0x19DC7FC Offset: 0x19DC7FC VA: 0x19DC7FC
	private int GetPendingTokenComplementNum() { }

	// RVA: 0x19D6170 Offset: 0x19D6170 VA: 0x19D6170
	protected void TryStartTokenComplementWatch() { }

	// RVA: 0x19D5268 Offset: 0x19D5268 VA: 0x19D5268
	private void StopTokenComplementWatch() { }

	// RVA: 0x19DC960 Offset: 0x19DC960 VA: 0x19DC960
	private void OnTokenComplementWatchTick() { }

	// RVA: 0x19DCEAC Offset: 0x19DCEAC VA: 0x19DCEAC
	private void OnTokenComplementForceClosed() { }

	// RVA: 0x19DCF08 Offset: 0x19DCF08 VA: 0x19DCF08
	private void OnTokenComplementConfirmed(Vector3 startWorldPos) { }

	// RVA: 0x19DD180 Offset: 0x19DD180 VA: 0x19DD180
	private void OnTokenComplementFlyArrive(int fromNum, int toNum) { }

	// RVA: 0x19DD238 Offset: 0x19DD238 VA: 0x19DD238
	private void BeginTokenCountRoll(int fromNum, int toNum) { }

	// RVA: 0x19DD550 Offset: 0x19DD550 VA: 0x19DD550
	private void OnTokenCountRollTick() { }

	// RVA: 0x19DD3D4 Offset: 0x19DD3D4 VA: 0x19DD3D4
	private void CancelTokenCountRoll() { }

	// RVA: 0x19DD4C4 Offset: 0x19DD4C4 VA: 0x19DD4C4
	private void FinishTokenCountRoll(int toNum) { }

	// RVA: 0x19D5AB8 Offset: 0x19D5AB8 VA: 0x19D5AB8
	private void ClearTokenComplement() { }

	// RVA: 0x19DD758 Offset: 0x19DD758 VA: 0x19DD758
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x19DD8F0 Offset: 0x19DD8F0 VA: 0x19DD8F0
	private void <StartMainAutoPopup>b__35_0() { }

	[CompilerGenerated]
	// RVA: 0x19DD900 Offset: 0x19DD900 VA: 0x19DD900
	private void <TryShowPeakDayAutoPopup>b__39_0() { }

	[CompilerGenerated]
	// RVA: 0x19DD908 Offset: 0x19DD908 VA: 0x19DD908
	private void <AutoOpenPeakDayWnd>b__53_0() { }

	[CompilerGenerated]
	// RVA: 0x19DD940 Offset: 0x19DD940 VA: 0x19DD940
	private void <RefershMissionPromptView>b__96_0() { }

	[CompilerGenerated]
	// RVA: 0x19DD944 Offset: 0x19DD944 VA: 0x19DD944
	private void <ShowTokenComplementAddTip>b__136_0() { }

	// RVA: 0x19DD958 Offset: 0x19DD958 VA: 0x19DD958
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19DD960 Offset: 0x19DD960 VA: 0x19DD960
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x19DD964 Offset: 0x19DD964 VA: 0x19DD964
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x19DD96C Offset: 0x19DD96C VA: 0x19DD96C
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x19DD974 Offset: 0x19DD974 VA: 0x19DD974
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x19DD97C Offset: 0x19DD97C VA: 0x19DD97C
	public UIModelBigEvent.EBigEventEntranceID <>iFixBaseProxy_GetEntranceId() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class BigEventEntranceView // TypeDefIndex: 15454
{

	// Fields
	public UIModelBigEvent.EBigEventEntranceID EntranceID; // 0x10
	public UIButton BtnObj; // 0x18
	public GameObject OpenObj; // 0x20
	public GameObject GreyObj; // 0x28
	public GameObject RedPoint; // 0x30
	public UINetworkTexture CDNIcon; // 0x38
	public GameObject DefaultIcon; // 0x40
	public UILabel LabelIntroduce; // 0x48
	public GameObject UIFXObj; // 0x50
	public ResourceID UIFXResID; // 0x58
	public GameObject BubbleObj; // 0x60
	public GameObject BubbleBGObj; // 0x68
	public UINetworkTexture BubbleCDN; // 0x70
	public UILabel BubbleLabel; // 0x78

	// Methods

	// RVA: 0x19D9B90 Offset: 0x19D9B90 VA: 0x19D9B90
	public void .ctor(UIModelBigEvent.EBigEventEntranceID entranceID, UIButton btnObj, GameObject openObj, GameObject greyObj, GameObject redPoint, UILabel labelInroduce, GameObject uifxObj, ResourceID uifxResID) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class BigEventEntranceViewData // TypeDefIndex: 15455
{

	// Fields
	public UIModelBigEvent.EBigEventEntranceID EntranceID; // 0x10
	public bool IsLoadUIFX; // 0x14
	private bool isShowBubble; // 0x15
	private uint bubbleKey; // 0x18
	private Action<UIModelBigEvent.EBigEventEntranceID> onBubbleCallback; // 0x20

	// Methods

	// RVA: 0x19D9B5C Offset: 0x19D9B5C VA: 0x19D9B5C
	public void .ctor(UIModelBigEvent.EBigEventEntranceID entrance_id) { }

	// RVA: 0x19D9018 Offset: 0x19D9018 VA: 0x19D9018
	public bool ShowBubble(BigEventEntranceSettingDesc desc, Action<UIModelBigEvent.EBigEventEntranceID> callback) { }

	// RVA: 0x19D9A98 Offset: 0x19D9A98 VA: 0x19D9A98
	public void Clear() { }

	[CompilerGenerated]
	// RVA: 0x19DDA24 Offset: 0x19DDA24 VA: 0x19DDA24
	private void <ShowBubble>b__6_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class MainAutoPopupItem // TypeDefIndex: 15456
{

	// Fields
	public int Priority; // 0x10
	public Func<bool> TryShow; // 0x18

	// Methods

	// RVA: 0x19D5CEC Offset: 0x19D5CEC VA: 0x19D5CEC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass133_0 // TypeDefIndex: 15457
{

	// Fields
	public UIBigEventMainBaseController <>4__this; // 0x10
	public Action onArrive; // 0x18

	// Methods

	// RVA: 0x19DBE24 Offset: 0x19DBE24 VA: 0x19DBE24
	public void .ctor() { }

	// RVA: 0x19DDA6C Offset: 0x19DDA6C VA: 0x19DDA6C
	internal void <PlayTokenComplementFly>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass152_0 // TypeDefIndex: 15458
{

	// Fields
	public UIBigEventMainBaseController <>4__this; // 0x10
	public int fromNum; // 0x18
	public int toNum; // 0x1C

	// Methods

	// RVA: 0x19DD178 Offset: 0x19DD178 VA: 0x19DD178
	public void .ctor() { }

	// RVA: 0x19DDABC Offset: 0x19DDABC VA: 0x19DDABC
	internal void <OnTokenComplementConfirmed>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass64_0 // TypeDefIndex: 15459
{

	// Fields
	public UIBigEventMainBaseController <>4__this; // 0x10
	public UIModelBigEvent.EBigEventEntranceID entranceID; // 0x18

	// Methods

	// RVA: 0x19D9A90 Offset: 0x19D9A90 VA: 0x19D9A90
	public void .ctor() { }

	// RVA: 0x19DDADC Offset: 0x19DDADC VA: 0x19DDADC
	internal void <InitBigEventBtnEntrance>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <NaviCoroutine>d__63 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 15460
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public float effectTime; // 0x20
	public List<EventDelegate> actionList; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x19D9690 Offset: 0x19D9690 VA: 0x19D9690
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x19DDB20 Offset: 0x19DDB20 VA: 0x19DDB20 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x19DDB24 Offset: 0x19DDB24 VA: 0x19DDB24 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x19DDC0C Offset: 0x19DDC0C VA: 0x19DDC0C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x19DDC14 Offset: 0x19DDC14 VA: 0x19DDC14 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x19DDC54 Offset: 0x19DDC54 VA: 0x19DDC54 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
