// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMetropolisNotificationController : UIBaseController // TypeDefIndex: 17978
{

	// Fields
	private UIHudMetropolisNotificationView m_View; // 0xB0
	private List<UIHudMetropolisNotificationController.FMessageData> m_MessageList; // 0xB8
	private List<UIHudMetropolisCommonItemController> m_ItemList; // 0xC0
	private string CASH_ITEM_NAME; // 0xC8

	// Methods

	// RVA: 0x2538C3C Offset: 0x2538C3C VA: 0x2538C3C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2538CE8 Offset: 0x2538CE8 VA: 0x2538CE8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2539394 Offset: 0x2539394 VA: 0x2539394
	public Vector3 GetTokenFlyPlayerMsgStartPos() { }

	// RVA: 0x2539410 Offset: 0x2539410 VA: 0x2539410
	public Vector3 GetTokenFlyMissionMsgStartPos() { }

	// RVA: 0x253948C Offset: 0x253948C VA: 0x253948C
	public Vector3 GetTokenFlySettleMsgStartPos() { }

	// RVA: 0x2539508 Offset: 0x2539508 VA: 0x2539508
	public void Update() { }

	// RVA: 0x2539894 Offset: 0x2539894 VA: 0x2539894
	private void OnBroadCastMessage(GEvent data) { }

	// RVA: 0x253A334 Offset: 0x253A334 VA: 0x253A334
	private void OnPlayerMessage(GEvent data) { }

	// RVA: 0x253A4B4 Offset: 0x253A4B4 VA: 0x253A4B4
	private void OnScoreChanged(PlayerScoreChangedContext ctx) { }

	// RVA: 0x253A60C Offset: 0x253A60C VA: 0x253A60C
	private void OnCurCoinAdd(int delta) { }

	// RVA: 0x2539A34 Offset: 0x2539A34 VA: 0x2539A34
	private void AddMessage(JBDJCKBNFFE data) { }

	// RVA: 0x253A9E8 Offset: 0x253A9E8 VA: 0x253A9E8
	private void UpdateRewardMessageItemReward(List<MLKLICIFOCP> list) { }

	// RVA: 0x253A858 Offset: 0x253A858 VA: 0x253A858
	private void ClearAllMessage() { }

	// RVA: 0x2539674 Offset: 0x2539674 VA: 0x2539674
	private void ClearMessage(HOLCFFMBHOI type) { }

	// RVA: 0x253A8E0 Offset: 0x253A8E0 VA: 0x253A8E0
	private UIHudMetropolisNotificationController.FMessageData GetMessage(HOLCFFMBHOI type) { }

	// RVA: 0x253AD5C Offset: 0x253AD5C VA: 0x253AD5C
	public void .ctor() { }

	// RVA: 0x253AE8C Offset: 0x253AE8C VA: 0x253AE8C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class FMessageData // TypeDefIndex: 17977
{

	// Fields
	public HOLCFFMBHOI type; // 0x10
	public float endtime; // 0x14

	// Methods

	// RVA: 0x253AE94 Offset: 0x253AE94 VA: 0x253AE94
	public void .ctor(HOLCFFMBHOI type) { }
}
