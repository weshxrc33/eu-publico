// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChatRoomRecruitItemController : UIEasyListItemController // TypeDefIndex: 18484
{

	// Fields
	private UIChatRoomRecruitItemView m_View; // 0xC8
	private bool m_CanClick; // 0xD0
	private RecruitRoomInfo m_RoomInfo; // 0xD8

	// Methods

	// RVA: 0x27B2C9C Offset: 0x27B2C9C VA: 0x27B2C9C
	public static ResourceID GetResourceID() { }

	// RVA: 0x27B2D50 Offset: 0x27B2D50 VA: 0x27B2D50 Slot: 26
	protected override void OnUIInit() { }

	[IDTag(0)]
	// RVA: 0x27B2F84 Offset: 0x27B2F84 VA: 0x27B2F84
	public void SetViewData(uint mapId, uint gameMode, uint groupMode, uint maxGroupNum, uint currentGroupNum, bool canClick = false) { }

	[IDTag(1)]
	// RVA: 0x27B3134 Offset: 0x27B3134 VA: 0x27B3134 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x27B32B4 Offset: 0x27B32B4 VA: 0x27B32B4
	private void OnRoomJoinBtnClick() { }

	// RVA: 0x27B3534 Offset: 0x27B3534 VA: 0x27B3534
	private void OnRoomJoinSecondConfirmSuccess() { }

	// RVA: 0x27B36B0 Offset: 0x27B36B0 VA: 0x27B36B0
	public void .ctor() { }

	// RVA: 0x27B36C0 Offset: 0x27B36C0 VA: 0x27B36C0
	public void <>iFixBaseProxy_OnUIInit() { }
}
