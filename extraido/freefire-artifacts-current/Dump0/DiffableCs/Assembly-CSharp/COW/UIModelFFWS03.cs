// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelFFWS03 : UIBaseModel, IBigEventModel // TypeDefIndex: 14925
{

	// Fields
	private FFWSMiscSettingDesc m_FFWSSetting; // 0x20
	public const uint PropID_GetMiscSetting = 2;

	// Methods

	// RVA: 0x17A8438 Offset: 0x17A8438 VA: 0x17A8438 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x17A8490 Offset: 0x17A8490 VA: 0x17A8490 Slot: 15
	public UIABigEventLobbyEnterWndControler GetBigEventLobbyEnterWnd() { }

	// RVA: 0x17A85FC Offset: 0x17A85FC VA: 0x17A85FC Slot: 16
	public UIBigEventLobbyIconWndController GetBigEventLobbyIconWnd() { }

	// RVA: 0x17A8654 Offset: 0x17A8654 VA: 0x17A8654 Slot: 18
	public bool IgnoreCheckOptionalDownload() { }

	// RVA: 0x17A86A8 Offset: 0x17A86A8 VA: 0x17A86A8 Slot: 20
	public bool CheckOpenedActivityView() { }

	// RVA: 0x17A86FC Offset: 0x17A86FC VA: 0x17A86FC Slot: 22
	public bool CanGotoWhenBigEventClosed() { }

	// RVA: 0x17A8750 Offset: 0x17A8750 VA: 0x17A8750 Slot: 23
	public bool CanIngoreDownloadRes(UIModelBigEvent.EBigEventEntranceID entranceId) { }

	// RVA: 0x17A87AC Offset: 0x17A87AC VA: 0x17A87AC Slot: 19
	public bool OptionalResNeedDownload() { }

	// RVA: 0x17A8880 Offset: 0x17A8880 VA: 0x17A8880 Slot: 21
	public void GotoBigEvent(string from, UIModelBigEvent.EBigEventEntranceID entranceId, ELimitedEvent.EventState activityState, string param, ulong subType3, object extra) { }

	// RVA: 0x17A8B48 Offset: 0x17A8B48 VA: 0x17A8B48 Slot: 14
	public void OnProcessEventOpenInfo() { }

	// RVA: 0x17A8C30 Offset: 0x17A8C30 VA: 0x17A8C30 Slot: 17
	public Type GetLobbyEntranceType() { }

	// RVA: 0x17A49E4 Offset: 0x17A49E4 VA: 0x17A49E4
	public FFWSMiscSettingDesc GetMiscSetting() { }

	// RVA: 0x17A31E4 Offset: 0x17A31E4 VA: 0x17A31E4
	public void RequestMiscSetting() { }

	// RVA: 0x17A6D94 Offset: 0x17A6D94 VA: 0x17A6D94
	public bool IsExchangeStoreLocked(uint storeId) { }

	// RVA: 0x17A4A3C Offset: 0x17A4A3C VA: 0x17A4A3C
	public bool IsInMatchLive() { }

	// RVA: 0x17A4B08 Offset: 0x17A4B08 VA: 0x17A4B08
	public bool IsInMatchTeamShow() { }

	// RVA: 0x17A8C88 Offset: 0x17A8C88 VA: 0x17A8C88 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x17A8D00 Offset: 0x17A8D00 VA: 0x17A8D00
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x17A8D08 Offset: 0x17A8D08 VA: 0x17A8D08
	private void <RequestMiscSetting>b__14_0(HttpErrorCode errorCode, object res) { }

	// RVA: 0x17A8E00 Offset: 0x17A8E00 VA: 0x17A8E00
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}
