// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AssistTipsInfo : IGameAssistItemData // TypeDefIndex: 16753
{

	// Fields
	private ELobbyAssistDataType m_SubType; // 0x10
	private ulong m_AssistId; // 0x18
	public ClientMemberShipCardData MemberShipCardData; // 0x20
	public CSGetMembershipInfoRes EvoPassData; // 0x28
	public WorkshopVipInfo WorkshopVipInfo; // 0x30
	private bool m_HasRead; // 0x38
	private bool m_NeedHideLine; // 0x39
	private string m_Title; // 0x40
	private ulong m_CountDownTime; // 0x48
	private GameAssistSystemRuleInfo m_RuleCdnInfo; // 0x50

	// Properties
	public bool HasRead { get; set; }
	public bool NeedHideLine { get; set; }
	public ELobbyAssistDataType SubType { get; set; }
	public ulong Assist_Id { get; set; }
	public string Title { get; set; }
	public ulong CountDownTime { get; set; }
	public GameAssistSystemRuleInfo RuleCdnInfo { get; set; }

	// Methods

	// RVA: 0x1F1FE94 Offset: 0x1F1FE94 VA: 0x1F1FE94 Slot: 10
	public bool get_HasRead() { }

	// RVA: 0x1F1FEF4 Offset: 0x1F1FEF4 VA: 0x1F1FEF4 Slot: 11
	public void set_HasRead(bool value) { }

	// RVA: 0x1F1FF54 Offset: 0x1F1FF54 VA: 0x1F1FF54 Slot: 8
	public bool get_NeedHideLine() { }

	// RVA: 0x1F1FFB4 Offset: 0x1F1FFB4 VA: 0x1F1FFB4 Slot: 9
	public void set_NeedHideLine(bool value) { }

	// RVA: 0x1F2001C Offset: 0x1F2001C VA: 0x1F2001C Slot: 6
	public ELobbyAssistDataType get_SubType() { }

	// RVA: 0x1F2007C Offset: 0x1F2007C VA: 0x1F2007C Slot: 7
	public void set_SubType(ELobbyAssistDataType value) { }

	// RVA: 0x1F200E4 Offset: 0x1F200E4 VA: 0x1F200E4 Slot: 4
	public ulong get_Assist_Id() { }

	// RVA: 0x1F20174 Offset: 0x1F20174 VA: 0x1F20174 Slot: 5
	public void set_Assist_Id(ulong value) { }

	// RVA: 0x1F201D4 Offset: 0x1F201D4 VA: 0x1F201D4
	public string get_Title() { }

	// RVA: 0x1F20234 Offset: 0x1F20234 VA: 0x1F20234
	public void set_Title(string value) { }

	// RVA: 0x1F202A4 Offset: 0x1F202A4 VA: 0x1F202A4
	public ulong get_CountDownTime() { }

	// RVA: 0x1F20304 Offset: 0x1F20304 VA: 0x1F20304
	public void set_CountDownTime(ulong value) { }

	// RVA: 0x1F2036C Offset: 0x1F2036C VA: 0x1F2036C
	public GameAssistSystemRuleInfo get_RuleCdnInfo() { }

	// RVA: 0x1F203CC Offset: 0x1F203CC VA: 0x1F203CC
	public void set_RuleCdnInfo(GameAssistSystemRuleInfo value) { }

	// RVA: 0x1F2043C Offset: 0x1F2043C VA: 0x1F2043C Slot: 13
	public bool CheckAssistStateIsFit(bool checkNewMessage) { }

	// RVA: 0x1F2051C Offset: 0x1F2051C VA: 0x1F2051C Slot: 12
	public bool CheckCanAddToList() { }

	// RVA: 0x1F207FC Offset: 0x1F207FC VA: 0x1F207FC Slot: 14
	public void AddDataToViewList(uint index, List<IGameAssistItemData> list) { }

	// RVA: 0x1F20AF4 Offset: 0x1F20AF4 VA: 0x1F20AF4
	public void .ctor() { }
}
