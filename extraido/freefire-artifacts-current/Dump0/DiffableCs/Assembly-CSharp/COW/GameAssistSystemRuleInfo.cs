// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GameAssistSystemRuleInfo : IGameAssistItemData // TypeDefIndex: 16751
{

	// Fields
	private HelperMessageDesc m_DescData; // 0x10
	private GameAssistantStatusData m_StatusData; // 0x18
	private ELobbyAssistDataType m_SubType; // 0x20
	private ulong m_AssistId; // 0x28
	private bool m_HasRead; // 0x30
	private bool m_NeedHideLine; // 0x31
	private bool m_NeedShowCdn; // 0x32

	// Properties
	public HelperMessageDesc DescData { get; set; }
	public GameAssistantStatusData StatusData { get; set; }
	public bool HasRead { get; set; }
	public ELobbyAssistDataType SubType { get; set; }
	public ulong Assist_Id { get; set; }
	public bool NeedHideLine { get; set; }
	public bool NeedShowCdn { get; set; }

	// Methods

	// RVA: 0x1F1E88C Offset: 0x1F1E88C VA: 0x1F1E88C
	public HelperMessageDesc get_DescData() { }

	// RVA: 0x1F1E8E4 Offset: 0x1F1E8E4 VA: 0x1F1E8E4
	public void set_DescData(HelperMessageDesc value) { }

	// RVA: 0x1F1E94C Offset: 0x1F1E94C VA: 0x1F1E94C
	public GameAssistantStatusData get_StatusData() { }

	// RVA: 0x1F1E9A4 Offset: 0x1F1E9A4 VA: 0x1F1E9A4
	public void set_StatusData(GameAssistantStatusData value) { }

	// RVA: 0x1F1EA0C Offset: 0x1F1EA0C VA: 0x1F1EA0C Slot: 10
	public bool get_HasRead() { }

	// RVA: 0x1F1EA6C Offset: 0x1F1EA6C VA: 0x1F1EA6C Slot: 11
	public void set_HasRead(bool value) { }

	// RVA: 0x1F1EAD4 Offset: 0x1F1EAD4 VA: 0x1F1EAD4 Slot: 6
	public ELobbyAssistDataType get_SubType() { }

	// RVA: 0x1F1EB34 Offset: 0x1F1EB34 VA: 0x1F1EB34 Slot: 7
	public void set_SubType(ELobbyAssistDataType value) { }

	// RVA: 0x1F1EB9C Offset: 0x1F1EB9C VA: 0x1F1EB9C Slot: 4
	public ulong get_Assist_Id() { }

	// RVA: 0x1F1EC74 Offset: 0x1F1EC74 VA: 0x1F1EC74 Slot: 5
	public void set_Assist_Id(ulong value) { }

	// RVA: 0x1F1ECD4 Offset: 0x1F1ECD4 VA: 0x1F1ECD4 Slot: 8
	public bool get_NeedHideLine() { }

	// RVA: 0x1F1ED34 Offset: 0x1F1ED34 VA: 0x1F1ED34 Slot: 9
	public void set_NeedHideLine(bool value) { }

	// RVA: 0x1F1ED9C Offset: 0x1F1ED9C VA: 0x1F1ED9C
	public bool get_NeedShowCdn() { }

	// RVA: 0x1F1EDFC Offset: 0x1F1EDFC VA: 0x1F1EDFC
	public void set_NeedShowCdn(bool value) { }

	// RVA: 0x1F1EE5C Offset: 0x1F1EE5C VA: 0x1F1EE5C Slot: 13
	public bool CheckAssistStateIsFit(bool checkNewMessage) { }

	// RVA: 0x1F1F190 Offset: 0x1F1F190 VA: 0x1F1F190 Slot: 12
	public bool CheckCanAddToList() { }

	// RVA: 0x1F1F2FC Offset: 0x1F1F2FC VA: 0x1F1F2FC Slot: 14
	public void AddDataToViewList(uint index, List<IGameAssistItemData> list) { }

	// RVA: 0x1F1F7F4 Offset: 0x1F1F7F4 VA: 0x1F1F7F4
	public void .ctor() { }
}
