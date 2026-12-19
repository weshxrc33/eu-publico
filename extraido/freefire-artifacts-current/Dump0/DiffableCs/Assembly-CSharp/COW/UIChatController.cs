// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIChatController : UIBaseChatController // TypeDefIndex: 19973
{

	// Fields
	private UIChatView m_View; // 0x138
	private List<ChatChannelInfo> m_ShowChannelList; // 0x140
	private uint m_WorldCDCallID; // 0x148
	private StringBuilder m_WorldCDText; // 0x150
	private Dictionary<int, UIChatBaseContainerController> m_ChannelType2Container; // 0x158
	private ulong m_StartShowTime; // 0x160
	private uint m_BubbleVFXDelayCallId; // 0x168
	private ulong m_LastWorldVFXPlayTs; // 0x170
	private ParticleSystem[] SloganVFXs; // 0x178
	private UIModelWeaponPower m_ModelWeaponPower; // 0x180
	private UIModelAreaLeaderBoard m_ModelAreaLeaderBoard; // 0x188
	private UIModelUser m_ModelUser; // 0x190

	// Properties
	public ulong StartShowTime { get; set; }

	// Methods

	// RVA: 0x2E83FE4 Offset: 0x2E83FE4 VA: 0x2E83FE4
	public ulong get_StartShowTime() { }

	// RVA: 0x2E84044 Offset: 0x2E84044 VA: 0x2E84044
	public void set_StartShowTime(ulong value) { }

	// RVA: 0x2E840AC Offset: 0x2E840AC VA: 0x2E840AC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E84158 Offset: 0x2E84158 VA: 0x2E84158 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E844D0 Offset: 0x2E844D0 VA: 0x2E844D0 Slot: 61
	protected override void AfterInit() { }

	// RVA: 0x2E84CC4 Offset: 0x2E84CC4 VA: 0x2E84CC4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2E84E64 Offset: 0x2E84E64 VA: 0x2E84E64
	public int GetMessageListDepth() { }

	// RVA: 0x2E84ED4 Offset: 0x2E84ED4 VA: 0x2E84ED4
	public float GetMessageListPanelWidth() { }

	// RVA: 0x2E84F44 Offset: 0x2E84F44 VA: 0x2E84F44 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2E84FF0 Offset: 0x2E84FF0 VA: 0x2E84FF0 Slot: 60
	protected override ChatChannelInfo GetCurShowChannel() { }

	// RVA: 0x2E850DC Offset: 0x2E850DC VA: 0x2E850DC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2E85404 Offset: 0x2E85404 VA: 0x2E85404 Slot: 63
	protected override void OnChatDataChanged(uint propID, object[] param) { }

	// RVA: 0x2E85528 Offset: 0x2E85528 VA: 0x2E85528
	private void RefreshChannelList() { }

	// RVA: 0x2E85FC0 Offset: 0x2E85FC0 VA: 0x2E85FC0 Slot: 66
	public override void RefreshContentNode() { }

	// RVA: 0x2E8620C Offset: 0x2E8620C VA: 0x2E8620C
	private UIChatBaseContainerController GetOrCreateContainerCtrl(EChannel.ChannelType m_ChannelType) { }

	// RVA: 0x2E859D0 Offset: 0x2E859D0 VA: 0x2E859D0
	public void GotoChannel(EChannel.ChannelType type, ulong roomid = 0, bool forceToFriendTab = true) { }

	// RVA: 0x2E867C0 Offset: 0x2E867C0 VA: 0x2E867C0
	private void OnSwitchChannel(ChatChannelInfo ctx) { }

	// RVA: 0x2E866DC Offset: 0x2E866DC VA: 0x2E866DC
	private UIChatBaseContainerController GetContainerCtrl(EChannel.ChannelType m_ChannelType) { }

	// RVA: 0x2E86B58 Offset: 0x2E86B58 VA: 0x2E86B58
	public UIChatBaseContainerController GetCurContainerCtrl() { }

	// RVA: 0x2E86BC4 Offset: 0x2E86BC4 VA: 0x2E86BC4
	private void OnBaseProfileUpdate() { }

	// RVA: 0x2E86C28 Offset: 0x2E86C28 VA: 0x2E86C28 Slot: 65
	protected override uint GetChatInterestedPropID() { }

	// RVA: 0x2E86C8C Offset: 0x2E86C8C VA: 0x2E86C8C Slot: 62
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2E86EFC Offset: 0x2E86EFC VA: 0x2E86EFC Slot: 64
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2E86FA0 Offset: 0x2E86FA0 VA: 0x2E86FA0 Slot: 67
	public override void AfterSendSuccess() { }

	// RVA: 0x2E8700C Offset: 0x2E8700C VA: 0x2E8700C
	private bool IsLikeWorldChannel(EChannel.ChannelType type) { }

	// RVA: 0x2E8707C Offset: 0x2E8707C VA: 0x2E8707C
	private ulong GetCurrentChannelLastSendTs() { }

	// RVA: 0x2E8710C Offset: 0x2E8710C VA: 0x2E8710C
	private bool IsCurrentChannelInCD() { }

	// RVA: 0x2E85348 Offset: 0x2E85348 VA: 0x2E85348
	private void StopInputCDTick() { }

	// RVA: 0x2E87288 Offset: 0x2E87288 VA: 0x2E87288
	private void ApplyInputDefaultText() { }

	// RVA: 0x2E84D30 Offset: 0x2E84D30 VA: 0x2E84D30
	private void RefreshCurrentChannelInputState() { }

	// RVA: 0x2E87388 Offset: 0x2E87388 VA: 0x2E87388
	private void RefreshDefaultInputValue() { }

	// RVA: 0x2E875FC Offset: 0x2E875FC VA: 0x2E875FC
	private void ResetDefaultInputValue() { }

	// RVA: 0x2E84C4C Offset: 0x2E84C4C VA: 0x2E84C4C
	private bool CanShowClanChannel() { }

	// RVA: 0x2E87B18 Offset: 0x2E87B18 VA: 0x2E87B18
	private void PlayAllVFX() { }

	// RVA: 0x2E87BD8 Offset: 0x2E87BD8 VA: 0x2E87BD8
	public void PlayBubbleVFX(bool isImmediately) { }

	// RVA: 0x2E86DE4 Offset: 0x2E86DE4 VA: 0x2E86DE4
	private void ChangeActivityInfoState(uint id) { }

	// RVA: 0x2E87FB8 Offset: 0x2E87FB8 VA: 0x2E87FB8
	public void .ctor() { }

	// RVA: 0x2E88098 Offset: 0x2E88098 VA: 0x2E88098
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2E880A0 Offset: 0x2E880A0 VA: 0x2E880A0
	public void <>iFixBaseProxy_AfterInit() { }

	// RVA: 0x2E880A8 Offset: 0x2E880A8 VA: 0x2E880A8
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2E880B0 Offset: 0x2E880B0 VA: 0x2E880B0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2E880B8 Offset: 0x2E880B8 VA: 0x2E880B8
	public ChatChannelInfo <>iFixBaseProxy_GetCurShowChannel() { }

	// RVA: 0x2E880C0 Offset: 0x2E880C0 VA: 0x2E880C0
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2E880C8 Offset: 0x2E880C8 VA: 0x2E880C8
	public void <>iFixBaseProxy_OnChatDataChanged(uint P0, object[] P1) { }

	// RVA: 0x2E880D0 Offset: 0x2E880D0 VA: 0x2E880D0
	public void <>iFixBaseProxy_RefreshContentNode() { }

	// RVA: 0x2E880D8 Offset: 0x2E880D8 VA: 0x2E880D8
	public uint <>iFixBaseProxy_GetChatInterestedPropID() { }

	// RVA: 0x2E880E0 Offset: 0x2E880E0 VA: 0x2E880E0
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x2E880E8 Offset: 0x2E880E8 VA: 0x2E880E8
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }

	// RVA: 0x2E880F0 Offset: 0x2E880F0 VA: 0x2E880F0
	public void <>iFixBaseProxy_AfterSendSuccess() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 19971
{

	// Fields
	public static readonly UIChatController.<>c <>9; // 0x0
	public static Predicate<ChatChannelInfo> <>9__28_1; // 0x8

	// Methods

	// RVA: 0x2E880F8 Offset: 0x2E880F8 VA: 0x2E880F8
	private static void .cctor() { }

	// RVA: 0x2E8815C Offset: 0x2E8815C VA: 0x2E8815C
	public void .ctor() { }

	// RVA: 0x2E88164 Offset: 0x2E88164 VA: 0x2E88164
	internal bool <GotoChannel>b__28_1(ChatChannelInfo x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass28_0 // TypeDefIndex: 19972
{

	// Fields
	public EChannel.ChannelType type; // 0x10

	// Methods

	// RVA: 0x2E867B8 Offset: 0x2E867B8 VA: 0x2E867B8
	public void .ctor() { }

	// RVA: 0x2E88184 Offset: 0x2E88184 VA: 0x2E88184
	internal bool <GotoChannel>b__0(ChatChannelInfo x) { }
}
