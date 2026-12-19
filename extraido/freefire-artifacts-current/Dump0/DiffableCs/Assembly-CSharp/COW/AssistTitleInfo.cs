// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AssistTitleInfo : IGameAssistItemData // TypeDefIndex: 16754
{

	// Fields
	private ELobbyAssistDataType m_SubType; // 0x10
	private ulong m_AssistId; // 0x18
	private ELobbyAssistDataType m_ChileNodeType; // 0x20
	private bool m_HasRead; // 0x24
	private bool m_NeedHideLine; // 0x25
	private string m_Title; // 0x28
	private ulong m_CountDownTime; // 0x30
	private GameAssistSystemRuleInfo m_RuleCdnInfo; // 0x38

	// Properties
	public bool HasRead { get; set; }
	public bool NeedHideLine { get; set; }
	public ELobbyAssistDataType ChileNodeType { get; set; }
	public ELobbyAssistDataType SubType { get; set; }
	public ulong Assist_Id { get; set; }
	public string Title { get; set; }
	public ulong CountDownTime { get; set; }
	public GameAssistSystemRuleInfo RuleCdnInfo { get; set; }

	// Methods

	// RVA: 0x1F20AFC Offset: 0x1F20AFC VA: 0x1F20AFC Slot: 10
	public bool get_HasRead() { }

	// RVA: 0x1F20B5C Offset: 0x1F20B5C VA: 0x1F20B5C Slot: 11
	public void set_HasRead(bool value) { }

	// RVA: 0x1F20BC4 Offset: 0x1F20BC4 VA: 0x1F20BC4 Slot: 8
	public bool get_NeedHideLine() { }

	// RVA: 0x1F20C24 Offset: 0x1F20C24 VA: 0x1F20C24 Slot: 9
	public void set_NeedHideLine(bool value) { }

	// RVA: 0x1F20C8C Offset: 0x1F20C8C VA: 0x1F20C8C
	public ELobbyAssistDataType get_ChileNodeType() { }

	// RVA: 0x1F1A6C0 Offset: 0x1F1A6C0 VA: 0x1F1A6C0
	public void set_ChileNodeType(ELobbyAssistDataType value) { }

	// RVA: 0x1F20CE4 Offset: 0x1F20CE4 VA: 0x1F20CE4 Slot: 6
	public ELobbyAssistDataType get_SubType() { }

	// RVA: 0x1F20D44 Offset: 0x1F20D44 VA: 0x1F20D44 Slot: 7
	public void set_SubType(ELobbyAssistDataType value) { }

	// RVA: 0x1F20DA4 Offset: 0x1F20DA4 VA: 0x1F20DA4 Slot: 4
	public ulong get_Assist_Id() { }

	// RVA: 0x1F20E04 Offset: 0x1F20E04 VA: 0x1F20E04 Slot: 5
	public void set_Assist_Id(ulong value) { }

	// RVA: 0x1F20E6C Offset: 0x1F20E6C VA: 0x1F20E6C
	public string get_Title() { }

	// RVA: 0x1F20ECC Offset: 0x1F20ECC VA: 0x1F20ECC
	public void set_Title(string value) { }

	// RVA: 0x1F20F3C Offset: 0x1F20F3C VA: 0x1F20F3C
	public ulong get_CountDownTime() { }

	// RVA: 0x1F20F9C Offset: 0x1F20F9C VA: 0x1F20F9C
	public void set_CountDownTime(ulong value) { }

	// RVA: 0x1F21004 Offset: 0x1F21004 VA: 0x1F21004
	public GameAssistSystemRuleInfo get_RuleCdnInfo() { }

	// RVA: 0x1F1F784 Offset: 0x1F1F784 VA: 0x1F1F784
	public void set_RuleCdnInfo(GameAssistSystemRuleInfo value) { }

	// RVA: 0x1F21064 Offset: 0x1F21064 VA: 0x1F21064 Slot: 13
	public bool CheckAssistStateIsFit(bool checkNewMessage) { }

	// RVA: 0x1F210C8 Offset: 0x1F210C8 VA: 0x1F210C8 Slot: 12
	public bool CheckCanAddToList() { }

	// RVA: 0x1F1A720 Offset: 0x1F1A720 VA: 0x1F1A720 Slot: 14
	public void AddDataToViewList(uint index, List<IGameAssistItemData> list) { }

	// RVA: 0x1F1A6B8 Offset: 0x1F1A6B8 VA: 0x1F1A6B8
	public void .ctor() { }
}
