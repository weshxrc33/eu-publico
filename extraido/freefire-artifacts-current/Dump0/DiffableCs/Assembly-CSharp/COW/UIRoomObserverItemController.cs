// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRoomObserverItemController : UIBaseController // TypeDefIndex: 23329
{

	// Fields
	private static Color NAME_NORMAL; // 0x0
	private static Color NAME_WARNING; // 0x10
	private UIWidget m_ItemWidget; // 0xB0
	private UIRoomObserverItemView m_View; // 0xB8
	private RoomPlayerInfo m_info; // 0xC0
	private bool m_IsEmptySeat; // 0xC8
	private UIModelCustomRoom m_Model; // 0xD0
	private UIPrivilegeIconController m_PrivilegeIconController; // 0xD8
	private const float NAME_OFFSET = 15;

	// Methods

	// RVA: 0x3F2244C Offset: 0x3F2244C VA: 0x3F2244C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3F224F8 Offset: 0x3F224F8 VA: 0x3F224F8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3F22904 Offset: 0x3F22904 VA: 0x3F22904
	private void ResetWidgetWidth() { }

	// RVA: 0x3F22A2C Offset: 0x3F22A2C VA: 0x3F22A2C
	private void OnItemClick() { }

	// RVA: 0x3F231B8 Offset: 0x3F231B8 VA: 0x3F231B8
	private void OnGotoSeat(object data) { }

	// RVA: 0x3F233B0 Offset: 0x3F233B0 VA: 0x3F233B0
	public void SetUIData(RoomPlayerInfo info, int id) { }

	// RVA: 0x3F23DE0 Offset: 0x3F23DE0 VA: 0x3F23DE0
	private void UpdateOwnerUI() { }

	// RVA: 0x3F242C0 Offset: 0x3F242C0 VA: 0x3F242C0
	private void OnMuteClick() { }

	// RVA: 0x3F2442C Offset: 0x3F2442C VA: 0x3F2442C
	private void SetVoiceMuteVisible(bool b) { }

	// RVA: 0x3F23ECC Offset: 0x3F23ECC VA: 0x3F23ECC
	private void InfoGridReposition() { }

	// RVA: 0x3F244F8 Offset: 0x3F244F8 VA: 0x3F244F8
	private void SetVoiceVisible(bool b) { }

	// RVA: 0x3F245E0 Offset: 0x3F245E0 VA: 0x3F245E0
	public void SetEmptyUIData() { }

	// RVA: 0x3F2483C Offset: 0x3F2483C VA: 0x3F2483C
	private void OnVoiceStateChange(string accountID_str, bool b) { }

	// RVA: 0x3F24938 Offset: 0x3F24938 VA: 0x3F24938
	private void OnMutePlayerStateChange(string accountID_str, bool b) { }

	// RVA: 0x3F24AB0 Offset: 0x3F24AB0 VA: 0x3F24AB0
	private void OnSpeakerChange(int value) { }

	// RVA: 0x3F23F40 Offset: 0x3F23F40 VA: 0x3F23F40
	private void SetPrivilegeIcon(uint mainType, uint subType) { }

	// RVA: 0x3F24BEC Offset: 0x3F24BEC VA: 0x3F24BEC
	public void .ctor() { }

	// RVA: 0x3F24C74 Offset: 0x3F24C74 VA: 0x3F24C74
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x3F24CF4 Offset: 0x3F24CF4 VA: 0x3F24CF4
	private void <OnItemClick>b__12_0() { }

	// RVA: 0x3F24CFC Offset: 0x3F24CFC VA: 0x3F24CFC
	public void <>iFixBaseProxy_OnUIInit() { }
}
