// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIClanTrendMemberTrendController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 20098
{

	// Fields
	private UIClanTrendMemberTrendView m_View; // 0xB0
	private ClanTrendMsgInfo m_TrendInfo; // 0xB8
	private UIModelClan m_ModelClan; // 0xC0
	private UIModelClanTrend m_ModelClanTrend; // 0xC8
	private List<UIClanTrendMemberReactItemController> m_replyCtrl; // 0xD0

	// Methods

	// RVA: 0x2F2F9DC Offset: 0x2F2F9DC VA: 0x2F2F9DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x2F2FA88 Offset: 0x2F2FA88 VA: 0x2F2FA88 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2F2FDB4 Offset: 0x2F2FDB4 VA: 0x2F2FDB4
	public void SetViewData(object data, int index = 0) { }

	// RVA: 0x2F312D4 Offset: 0x2F312D4 VA: 0x2F312D4
	private void InitReactEmoteBtnShowState() { }

	// RVA: 0x2F30CFC Offset: 0x2F30CFC VA: 0x2F30CFC
	private void RefreshEmoteReactShowState() { }

	// RVA: 0x2F30B64 Offset: 0x2F30B64 VA: 0x2F30B64
	private void InitReasonShowState() { }

	// RVA: 0x2F30994 Offset: 0x2F30994 VA: 0x2F30994
	private void SetLadderSprite(ClanMember memberInfo) { }

	// RVA: 0x2F31460 Offset: 0x2F31460 VA: 0x2F31460
	private void OnInfoLikeClickBtnClick() { }

	// RVA: 0x2F31530 Offset: 0x2F31530 VA: 0x2F31530 Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x2F31684 Offset: 0x2F31684 VA: 0x2F31684 Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x2F31710 Offset: 0x2F31710 VA: 0x2F31710
	public void .ctor() { }

	// RVA: 0x2F317C8 Offset: 0x2F317C8 VA: 0x2F317C8
	public void <>iFixBaseProxy_OnUIInit() { }
}
