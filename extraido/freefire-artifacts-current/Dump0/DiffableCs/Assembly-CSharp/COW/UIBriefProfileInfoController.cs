// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIBriefProfileInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 19905
{

	// Fields
	private UIBriefProfileInfoView m_View; // 0xB0
	private BaseItemInfo m_PinItemInfo; // 0xB8
	private bool m_isSelf; // 0xC0
	private string m_NickName; // 0xC8
	private ulong m_AccountID; // 0xD0
	private uint m_RankLimitVFXDelayCall; // 0xD8
	private UIGroupMemberVoiceInfoController m_Voice; // 0xE0
	private UIPrivilegeIconController m_PrivilegeIconController; // 0xE8

	// Methods

	// RVA: 0x2E254A0 Offset: 0x2E254A0 VA: 0x2E254A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E2554C Offset: 0x2E2554C VA: 0x2E2554C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E25C60 Offset: 0x2E25C60 VA: 0x2E25C60 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2E25F40 Offset: 0x2E25F40 VA: 0x2E25F40
	private bool OnEscapeClick() { }

	// RVA: 0x2E26084 Offset: 0x2E26084 VA: 0x2E26084
	public void SetUIData(BaseProfileInfo info, uint showState = 0) { }

	// RVA: 0x2E26D94 Offset: 0x2E26D94 VA: 0x2E26D94
	public void UpdatePin(uint pinId) { }

	// RVA: 0x2E26F14 Offset: 0x2E26F14 VA: 0x2E26F14
	public UISprite GetPinIcon() { }

	// RVA: 0x2E26F94 Offset: 0x2E26F94 VA: 0x2E26F94
	public void SetBgSprite(bool isActive) { }

	// RVA: 0x2E27010 Offset: 0x2E27010 VA: 0x2E27010
	public void SetNickNameLeftAlignment() { }

	// RVA: 0x2E25FC4 Offset: 0x2E25FC4 VA: 0x2E25FC4
	private void OnBtnCloseClick() { }

	// RVA: 0x2E27084 Offset: 0x2E27084 VA: 0x2E27084
	private void OnMicBtnClick() { }

	// RVA: 0x2E2741C Offset: 0x2E2741C VA: 0x2E2741C
	private void OnSpeackerBtnClick() { }

	// RVA: 0x2E269C4 Offset: 0x2E269C4 VA: 0x2E269C4
	public void RefreshGameVoiceBtnView() { }

	// RVA: 0x2E276E4 Offset: 0x2E276E4 VA: 0x2E276E4
	private void OnMicrophoneListenModeChange(int mode) { }

	// RVA: 0x2E277F8 Offset: 0x2E277F8 VA: 0x2E277F8
	private void OnHighlightRankLimited() { }

	// RVA: 0x2E27990 Offset: 0x2E27990 VA: 0x2E27990
	private void OnSpeakerListnModeChange(int mode) { }

	// RVA: 0x2E27AA4 Offset: 0x2E27AA4 VA: 0x2E27AA4
	private void OnJoinedGameVoiceRoom() { }

	// RVA: 0x2E27B1C Offset: 0x2E27B1C VA: 0x2E27B1C
	private void OnLeavedGameVoiceRoom() { }

	// RVA: 0x2E27BC4 Offset: 0x2E27BC4 VA: 0x2E27BC4
	private void OnRoomHangup() { }

	// RVA: 0x2E27C44 Offset: 0x2E27C44 VA: 0x2E27C44
	private void OnRoomHangupEnd() { }

	// RVA: 0x2E27CC4 Offset: 0x2E27CC4 VA: 0x2E27CC4
	private void OnMicrophoneChanged(bool flag) { }

	// RVA: 0x2E27E24 Offset: 0x2E27E24 VA: 0x2E27E24
	private void UpdateNickNameAndAlias() { }

	// RVA: 0x2E27FD8 Offset: 0x2E27FD8 VA: 0x2E27FD8 Slot: 57
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2E280C4 Offset: 0x2E280C4 VA: 0x2E280C4 Slot: 56
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2E26634 Offset: 0x2E26634 VA: 0x2E26634
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x2E28310 Offset: 0x2E28310 VA: 0x2E28310
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2E283B8 Offset: 0x2E283B8 VA: 0x2E283B8
	private void <SetUIData>b__12_0() { }

	[CompilerGenerated]
	// RVA: 0x2E283F8 Offset: 0x2E283F8 VA: 0x2E283F8
	private void <OnHighlightRankLimited>b__22_0() { }

	// RVA: 0x2E28438 Offset: 0x2E28438 VA: 0x2E28438
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E28440 Offset: 0x2E28440 VA: 0x2E28440
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
