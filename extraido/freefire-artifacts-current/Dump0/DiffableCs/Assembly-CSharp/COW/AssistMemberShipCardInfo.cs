// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AssistMemberShipCardInfo : IGameAssistItemData // TypeDefIndex: 16745
{

	// Fields
	private ELobbyAssistDataType m_SubType; // 0x10
	private ulong m_AssistId; // 0x18
	public uint TodayGemReward; // 0x20
	private List<ClientMemberShipCardData> m_MemberShipCardList; // 0x28
	private bool m_AssistShowClaimAll; // 0x30
	private bool m_HasRead; // 0x31
	private bool m_NeedHideLine; // 0x32

	// Properties
	public bool HasRead { get; set; }
	public bool AssistShowClaimAll { get; set; }
	public List<ClientMemberShipCardData> MemberShipCardList { get; set; }
	public ELobbyAssistDataType SubType { get; set; }
	public ulong Assist_Id { get; set; }
	public bool NeedHideLine { get; set; }

	// Methods

	// RVA: 0x1F1C270 Offset: 0x1F1C270 VA: 0x1F1C270 Slot: 10
	public bool get_HasRead() { }

	// RVA: 0x1F1C2D0 Offset: 0x1F1C2D0 VA: 0x1F1C2D0 Slot: 11
	public void set_HasRead(bool value) { }

	// RVA: 0x1F1C330 Offset: 0x1F1C330 VA: 0x1F1C330
	public bool get_AssistShowClaimAll() { }

	// RVA: 0x1F1C390 Offset: 0x1F1C390 VA: 0x1F1C390
	public void set_AssistShowClaimAll(bool value) { }

	// RVA: 0x1F1C3F8 Offset: 0x1F1C3F8 VA: 0x1F1C3F8
	public List<ClientMemberShipCardData> get_MemberShipCardList() { }

	// RVA: 0x1F1C450 Offset: 0x1F1C450 VA: 0x1F1C450
	public void set_MemberShipCardList(List<ClientMemberShipCardData> value) { }

	// RVA: 0x1F1C4C0 Offset: 0x1F1C4C0 VA: 0x1F1C4C0 Slot: 6
	public ELobbyAssistDataType get_SubType() { }

	// RVA: 0x1F1C520 Offset: 0x1F1C520 VA: 0x1F1C520 Slot: 7
	public void set_SubType(ELobbyAssistDataType value) { }

	// RVA: 0x1F1C588 Offset: 0x1F1C588 VA: 0x1F1C588 Slot: 4
	public ulong get_Assist_Id() { }

	// RVA: 0x1F1C5E8 Offset: 0x1F1C5E8 VA: 0x1F1C5E8 Slot: 5
	public void set_Assist_Id(ulong value) { }

	// RVA: 0x1F1C650 Offset: 0x1F1C650 VA: 0x1F1C650 Slot: 8
	public bool get_NeedHideLine() { }

	// RVA: 0x1F1C6B0 Offset: 0x1F1C6B0 VA: 0x1F1C6B0 Slot: 9
	public void set_NeedHideLine(bool value) { }

	// RVA: 0x1F1C718 Offset: 0x1F1C718 VA: 0x1F1C718 Slot: 13
	public bool CheckAssistStateIsFit(bool checkNewMessage) { }

	// RVA: 0x1F1C814 Offset: 0x1F1C814 VA: 0x1F1C814 Slot: 12
	public bool CheckCanAddToList() { }

	// RVA: 0x1F1C874 Offset: 0x1F1C874 VA: 0x1F1C874 Slot: 14
	public void AddDataToViewList(uint index, List<IGameAssistItemData> list) { }

	// RVA: 0x1F1CC0C Offset: 0x1F1CC0C VA: 0x1F1CC0C
	public void .ctor() { }
}
