// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIQRCodeShareWindowController : UIPopupWindowController // TypeDefIndex: 23173
{

	// Fields
	private UIQRCodeShareWindowView m_View; // 0xF0
	private UIModelUser m_ModelUser; // 0xF8
	private UIModelProfile m_ModelProfile; // 0x100
	private UIModelGroup m_ModelGroup; // 0x108
	private UIModelCustomRoom m_ModelCustomRoom; // 0x110
	private UIModelClan m_ModelClan; // 0x118
	private UIModelLeaderBoard m_ModelLeaderBoard; // 0x120
	private UIModelQRCode m_ModelQRCode; // 0x128
	private UIInvitePlatformCommonGridController m_InvitePlatformCommonGridCtrl; // 0x130
	private UIInvitePlatformCommonGridController m_RoomInvitePlatformCommonGridCtrl; // 0x138
	private UIQRCodeController m_QRCodeCtrl; // 0x140

	// Methods

	// RVA: 0x3E6B700 Offset: 0x3E6B700 VA: 0x3E6B700
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E6B7AC Offset: 0x3E6B7AC VA: 0x3E6B7AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E6BBD8 Offset: 0x3E6BBD8 VA: 0x3E6BBD8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3E6BC3C Offset: 0x3E6BC3C VA: 0x3E6BC3C
	public void SetUIData(QRCodeType type) { }

	// RVA: 0x3E6BEC4 Offset: 0x3E6BEC4 VA: 0x3E6BEC4
	private void SetProfileData() { }

	// RVA: 0x3E6C220 Offset: 0x3E6C220 VA: 0x3E6C220
	private void SetTeamData() { }

	// RVA: 0x3E6C540 Offset: 0x3E6C540 VA: 0x3E6C540
	private void SetRoomData() { }

	// RVA: 0x3E6D250 Offset: 0x3E6D250 VA: 0x3E6D250
	private void SetRoomInviteState() { }

	// RVA: 0x3E6CA00 Offset: 0x3E6CA00 VA: 0x3E6CA00
	private void SetClanData() { }

	// RVA: 0x3E6D580 Offset: 0x3E6D580 VA: 0x3E6D580
	private void SetClanInviteState() { }

	// RVA: 0x3E6BDE0 Offset: 0x3E6BDE0 VA: 0x3E6BDE0
	private void ClearInit() { }

	// RVA: 0x3E6D0E8 Offset: 0x3E6D0E8 VA: 0x3E6D0E8
	private void CreateQRCode(Transform transform, Texture2D texture) { }

	// RVA: 0x3E6D994 Offset: 0x3E6D994 VA: 0x3E6D994
	private void OnClickScanButton() { }

	// RVA: 0x3E6DA00 Offset: 0x3E6DA00 VA: 0x3E6DA00
	public void .ctor() { }

	// RVA: 0x3E6DA08 Offset: 0x3E6DA08 VA: 0x3E6DA08
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3E6DA10 Offset: 0x3E6DA10 VA: 0x3E6DA10
	public void <>iFixBaseProxy_OnUIDestory() { }
}
