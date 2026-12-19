// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIClanTrendPageController : UIBaseChatController // TypeDefIndex: 20099
{

	// Fields
	private UIClanTrendPageView m_View; // 0x138
	private ChatChannelInfo m_ChatChannelInfo; // 0x140
	private UIModelClanTrend m_ModelClanTrend; // 0x148
	private UIModelClan m_ModelClan; // 0x150
	private UIModelChat m_ModelChat; // 0x158
	private UICenterOnChild m_WrapCenter; // 0x160
	private List<UIClanTrendHLContainerController> m_HLContainerList; // 0x168
	private List<UIClanTrendMemberTrendController> m_MemberTrendList; // 0x170
	private List<UIClanTrendHLDotController> m_DotsCtrl; // 0x178
	private UIClanTrendReactEmoteConatinerController m_EmoteContainerCtrl; // 0x180
	private int m_LastIndex; // 0x188
	private uint m_AutoScrollDelayCallID; // 0x18C
	private const uint AUTOSCROLLTIME = 5;
	private string m_DefaultClanNotice; // 0x190

	// Methods

	// RVA: 0x2F317D0 Offset: 0x2F317D0 VA: 0x2F317D0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F3187C Offset: 0x2F3187C VA: 0x2F3187C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F32C30 Offset: 0x2F32C30 VA: 0x2F32C30 Slot: 40
	public override void Hide() { }

	// RVA: 0x2F32E0C Offset: 0x2F32E0C VA: 0x2F32E0C Slot: 39
	public override void Show() { }

	// RVA: 0x2F32EA8 Offset: 0x2F32EA8 VA: 0x2F32EA8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2F32F70 Offset: 0x2F32F70 VA: 0x2F32F70 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2F32FD4 Offset: 0x2F32FD4 VA: 0x2F32FD4 Slot: 66
	public override void RefreshContentNode() { }

	// RVA: 0x2F331CC Offset: 0x2F331CC VA: 0x2F331CC Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x2F33284 Offset: 0x2F33284 VA: 0x2F33284 Slot: 60
	protected override ChatChannelInfo GetCurShowChannel() { }

	// RVA: 0x2F333A0 Offset: 0x2F333A0 VA: 0x2F333A0 Slot: 69
	public override void GetMessageList() { }

	// RVA: 0x2F33418 Offset: 0x2F33418 VA: 0x2F33418 Slot: 68
	protected override void InitView() { }

	// RVA: 0x2F33844 Offset: 0x2F33844 VA: 0x2F33844
	private void OnBaseProfileUpdate() { }

	// RVA: 0x2F338A8 Offset: 0x2F338A8 VA: 0x2F338A8
	private void OnInputFieldOnFocus() { }

	// RVA: 0x2F33978 Offset: 0x2F33978 VA: 0x2F33978
	private void OnInputFieldLostFocus() { }

	// RVA: 0x2F31B88 Offset: 0x2F31B88 VA: 0x2F31B88
	private void RefreshClanBasicInfo() { }

	// RVA: 0x2F321A4 Offset: 0x2F321A4 VA: 0x2F321A4
	private void RefreshClanHLMember() { }

	// RVA: 0x2F33B34 Offset: 0x2F33B34 VA: 0x2F33B34
	private void GetCenterItem(GameObject centerGo) { }

	// RVA: 0x2F33D08 Offset: 0x2F33D08 VA: 0x2F33D08
	private void OnAutoScrollHLItem() { }

	// RVA: 0x2F32B70 Offset: 0x2F32B70 VA: 0x2F32B70
	private void RefreshMemberTrendInfo() { }

	// RVA: 0x2F33E4C Offset: 0x2F33E4C VA: 0x2F33E4C
	public void RefreshViewData() { }

	// RVA: 0x2F33FC0 Offset: 0x2F33FC0 VA: 0x2F33FC0
	public void ShowReactEmoteContainer(ulong msgId) { }

	// RVA: 0x2F33154 Offset: 0x2F33154 VA: 0x2F33154
	public int GetMessageListDepth() { }

	// RVA: 0x2F34224 Offset: 0x2F34224 VA: 0x2F34224
	public float GetMessageListPanelWidth() { }

	// RVA: 0x2F34294 Offset: 0x2F34294 VA: 0x2F34294
	public Transform GetBriefboxPosition() { }

	// RVA: 0x2F34304 Offset: 0x2F34304 VA: 0x2F34304 Slot: 62
	public override void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2F34450 Offset: 0x2F34450 VA: 0x2F34450 Slot: 64
	public override uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2F34524 Offset: 0x2F34524 VA: 0x2F34524
	public void .ctor() { }

	// RVA: 0x2F34660 Offset: 0x2F34660 VA: 0x2F34660
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2F34668 Offset: 0x2F34668 VA: 0x2F34668
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x2F34670 Offset: 0x2F34670 VA: 0x2F34670
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x2F34678 Offset: 0x2F34678 VA: 0x2F34678
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x2F34680 Offset: 0x2F34680 VA: 0x2F34680
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2F34688 Offset: 0x2F34688 VA: 0x2F34688
	public void <>iFixBaseProxy_RefreshContentNode() { }

	// RVA: 0x2F34690 Offset: 0x2F34690 VA: 0x2F34690
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x2F34698 Offset: 0x2F34698 VA: 0x2F34698
	public ChatChannelInfo <>iFixBaseProxy_GetCurShowChannel() { }

	// RVA: 0x2F346A0 Offset: 0x2F346A0 VA: 0x2F346A0
	public void <>iFixBaseProxy_GetMessageList() { }

	// RVA: 0x2F346A8 Offset: 0x2F346A8 VA: 0x2F346A8
	public void <>iFixBaseProxy_InitView() { }

	// RVA: 0x2F346B0 Offset: 0x2F346B0 VA: 0x2F346B0
	public void <>iFixBaseProxy_OnDataChanged(UIBaseModel P0, uint P1, object[] P2) { }

	// RVA: 0x2F346B8 Offset: 0x2F346B8 VA: 0x2F346B8
	public uint <>iFixBaseProxy_GetInterestedPropID(UIBaseModel P0) { }
}
