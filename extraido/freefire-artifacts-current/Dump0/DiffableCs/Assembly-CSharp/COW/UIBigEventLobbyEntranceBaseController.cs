// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEventLobbyEntranceBaseController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 15449
{

	// Fields
	protected UIBigEventLobbyEntranceBaseView m_View; // 0xB0
	protected ELimitedEvent.EventID m_EventId; // 0xB8
	protected EActivity.SubType m_ActivitySubType; // 0xBC
	private uint m_TipTypeValue; // 0xC0
	protected UITipsNormalController m_TipV2Ctrl; // 0xC8
	protected UICountDownController m_CountDownCtrl; // 0xD0
	protected UIModelBigEvent m_ModelBigEvent; // 0xD8
	protected UIModelLobbyEventBubble m_UIModelLobbyEventBubble; // 0xE0
	protected uint m_WaitOpenTime; // 0xE8
	protected uint m_EntranceCloseTime; // 0xEC
	protected EBigEventIntroTiming m_IntroTimingState; // 0xF0
	protected uint m_OverHintHideKey; // 0xF4
	private UINewDownloadInfoController m_DownloadCtrl; // 0xF8
	private float m_NextCheckTime; // 0x100
	private UIModelOptionalDownload m_ModelDownload; // 0x108
	protected uint m_LobbyOpenAniamtionKey; // 0x110

	// Properties
	public UIBigEventLobbyEntranceBaseView BaseView { get; set; }

	// Methods

	// RVA: 0x19D03D8 Offset: 0x19D03D8 VA: 0x19D03D8
	public static ResourceID GetResourceID() { }

	// RVA: 0x19D047C Offset: 0x19D047C VA: 0x19D047C Slot: 58
	public virtual ELimitedEvent.EventID GetBigEventId() { }

	// RVA: 0x19D04D0 Offset: 0x19D04D0 VA: 0x19D04D0 Slot: 59
	public virtual EActivity.SubType GetActivitySubType() { }

	// RVA: 0x19D0524 Offset: 0x19D0524 VA: 0x19D0524 Slot: 60
	protected virtual UIModelBigEvent.EBigEventEntranceID GetEntranceId() { }

	// RVA: 0x19D0578 Offset: 0x19D0578 VA: 0x19D0578 Slot: 61
	public virtual uint GetTipTypeValue() { }

	// RVA: 0x19D05D0 Offset: 0x19D05D0 VA: 0x19D05D0 Slot: 62
	public virtual bool IsNoWarmUp() { }

	// RVA: 0x19D0624 Offset: 0x19D0624 VA: 0x19D0624 Slot: 63
	public virtual string GetClickSoundId() { }

	// RVA: 0x19D06A4 Offset: 0x19D06A4 VA: 0x19D06A4
	public UIBigEventLobbyEntranceBaseView get_BaseView() { }

	// RVA: 0x19D07B0 Offset: 0x19D07B0 VA: 0x19D07B0
	public void set_BaseView(UIBigEventLobbyEntranceBaseView value) { }

	// RVA: 0x19D0818 Offset: 0x19D0818 VA: 0x19D0818 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19D0D20 Offset: 0x19D0D20 VA: 0x19D0D20 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x19D0E1C Offset: 0x19D0E1C VA: 0x19D0E1C Slot: 64
	public virtual void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x19D1458 Offset: 0x19D1458 VA: 0x19D1458 Slot: 65
	public virtual uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x19D153C Offset: 0x19D153C VA: 0x19D153C Slot: 66
	protected virtual UIBigEventLobbyEntranceBaseView GetUIBigEventLobbyEntranceView() { }

	// RVA: 0x19D15C0 Offset: 0x19D15C0 VA: 0x19D15C0 Slot: 67
	public virtual EV2NavigationPageType GetPageType() { }

	// RVA: 0x19D1618 Offset: 0x19D1618 VA: 0x19D1618 Slot: 68
	public virtual bool NeedShowShowBigEventIntro() { }

	// RVA: 0x19D172C Offset: 0x19D172C VA: 0x19D172C Slot: 69
	protected virtual bool ShowBigEventIntroIfNeed(EBigEventIntroTiming timing) { }

	// RVA: 0x19D1970 Offset: 0x19D1970 VA: 0x19D1970 Slot: 70
	protected virtual bool ShowBigEventIntroOverHintIfNeed(ELimitedEvent.EventState eventState) { }

	// RVA: 0x19D1CFC Offset: 0x19D1CFC VA: 0x19D1CFC Slot: 71
	protected virtual void GotoNavigation() { }

	// RVA: 0x19D1EA4 Offset: 0x19D1EA4 VA: 0x19D1EA4 Slot: 72
	public virtual void OnBtnEntranceClick() { }

	// RVA: 0x19D2644 Offset: 0x19D2644 VA: 0x19D2644 Slot: 73
	protected virtual void LogClick() { }

	// RVA: 0x19D2804 Offset: 0x19D2804 VA: 0x19D2804
	public uint GetNoWarmUpEntranceOpenTime() { }

	// RVA: 0x19D285C Offset: 0x19D285C VA: 0x19D285C
	public uint GetEntranceCloseTime() { }

	// RVA: 0x19D28B4 Offset: 0x19D28B4 VA: 0x19D28B4 Slot: 74
	protected virtual void SetBigEventCountDown(ELimitedEvent.EventState eventState) { }

	// RVA: 0x19D2BB4 Offset: 0x19D2BB4 VA: 0x19D2BB4 Slot: 75
	public virtual ELimitedEvent.EventState RefreshBigEventEntranceState() { }

	// RVA: 0x19D3194 Offset: 0x19D3194 VA: 0x19D3194 Slot: 76
	public virtual void OnEnterWarmUpState() { }

	// RVA: 0x19D3220 Offset: 0x19D3220 VA: 0x19D3220 Slot: 77
	public virtual void OnEnterProcessState() { }

	// RVA: 0x19D32AC Offset: 0x19D32AC VA: 0x19D32AC Slot: 78
	public virtual void OnEnterSettleState() { }

	// RVA: 0x19D3318 Offset: 0x19D3318 VA: 0x19D3318 Slot: 79
	public virtual bool IsShowRedPointTip() { }

	// RVA: 0x19D3500 Offset: 0x19D3500 VA: 0x19D3500
	private void FixedUpdate() { }

	// RVA: 0x19D0F5C Offset: 0x19D0F5C VA: 0x19D0F5C
	private void RefreshDownloadState() { }

	// RVA: 0x19D3674 Offset: 0x19D3674 VA: 0x19D3674
	private void OnDownloadStateChangeCallback() { }

	// RVA: 0x19D0BAC Offset: 0x19D0BAC VA: 0x19D0BAC
	protected void SetDownloadContainerVisable(bool isShow) { }

	// RVA: 0x19D370C Offset: 0x19D370C VA: 0x19D370C Slot: 80
	public virtual void ResetBubble() { }

	// RVA: 0x19D37E0 Offset: 0x19D37E0 VA: 0x19D37E0 Slot: 81
	public virtual void ResetCountdownBubbleContainer(bool isShow) { }

	// RVA: 0x19D3870 Offset: 0x19D3870 VA: 0x19D3870 Slot: 82
	protected virtual bool ShowV2GiftIcon() { }

	// RVA: 0x19D38C4 Offset: 0x19D38C4 VA: 0x19D38C4 Slot: 83
	protected virtual bool ShowV2RedPoint() { }

	// RVA: 0x19D2DC8 Offset: 0x19D2DC8 VA: 0x19D2DC8
	private void RefreshV2RedPoint() { }

	// RVA: 0x19D39E0 Offset: 0x19D39E0 VA: 0x19D39E0 Slot: 84
	protected virtual bool EnableTokenComplementRedPoint() { }

	// RVA: 0x19D3930 Offset: 0x19D3930 VA: 0x19D3930
	protected bool IsShowTokenComplementRedPoint() { }

	// RVA: 0x19D3A34 Offset: 0x19D3A34 VA: 0x19D3A34 Slot: 85
	protected virtual uint GetForcedRedPointTimes() { }

	// RVA: 0x19D2368 Offset: 0x19D2368 VA: 0x19D2368
	protected bool ShowForcedRedPoint() { }

	// RVA: 0x19D3A88 Offset: 0x19D3A88 VA: 0x19D3A88
	public float PlayLobbyOpenAmimation() { }

	// RVA: 0x19D3D04 Offset: 0x19D3D04 VA: 0x19D3D04 Slot: 86
	protected virtual void PlayLobbyOpenSound() { }

	// RVA: 0x19D3D58 Offset: 0x19D3D58 VA: 0x19D3D58 Slot: 87
	protected virtual void OnLobbyOpenAnimationFinished() { }

	// RVA: 0x19D3DD8 Offset: 0x19D3DD8 VA: 0x19D3DD8
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x19D3E70 Offset: 0x19D3E70 VA: 0x19D3E70
	private void <ShowBigEventIntroOverHintIfNeed>b__34_0() { }

	[CompilerGenerated]
	// RVA: 0x19D3F88 Offset: 0x19D3F88 VA: 0x19D3F88
	private void <OnBtnEntranceClick>b__36_0() { }

	[CompilerGenerated]
	// RVA: 0x19D3FBC Offset: 0x19D3FBC VA: 0x19D3FBC
	private void <SetBigEventCountDown>b__40_0() { }

	// RVA: 0x19D403C Offset: 0x19D403C VA: 0x19D403C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19D4044 Offset: 0x19D4044 VA: 0x19D4044
	public void <>iFixBaseProxy_OnUIDestory() { }
}
