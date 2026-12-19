// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class AssistSquadTreasureInfo : IGameAssistItemData // TypeDefIndex: 16752
{

	// Fields
	private TopUpTeamInvitation m_Invitation; // 0x10
	[CompilerGenerated]
	private ulong <Assist_Id>k__BackingField; // 0x18
	[CompilerGenerated]
	private ELobbyAssistDataType <SubType>k__BackingField; // 0x20
	[CompilerGenerated]
	private bool <NeedHideLine>k__BackingField; // 0x24

	// Properties
	public ulong Assist_Id { get; set; }
	public ELobbyAssistDataType SubType { get; set; }
	public bool NeedHideLine { get; set; }
	public bool HasRead { get; set; }

	// Methods

	// RVA: 0x1F1F7FC Offset: 0x1F1F7FC VA: 0x1F1F7FC
	public void SetData(ulong senderAccountId) { }

	[CompilerGenerated]
	// RVA: 0x1F1F8D4 Offset: 0x1F1F8D4 VA: 0x1F1F8D4 Slot: 4
	public ulong get_Assist_Id() { }

	[CompilerGenerated]
	// RVA: 0x1F1F8DC Offset: 0x1F1F8DC VA: 0x1F1F8DC Slot: 5
	public void set_Assist_Id(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x1F1F8E4 Offset: 0x1F1F8E4 VA: 0x1F1F8E4 Slot: 6
	public ELobbyAssistDataType get_SubType() { }

	[CompilerGenerated]
	// RVA: 0x1F1F8EC Offset: 0x1F1F8EC VA: 0x1F1F8EC Slot: 7
	public void set_SubType(ELobbyAssistDataType value) { }

	[CompilerGenerated]
	// RVA: 0x1F1F8F4 Offset: 0x1F1F8F4 VA: 0x1F1F8F4 Slot: 8
	public bool get_NeedHideLine() { }

	[CompilerGenerated]
	// RVA: 0x1F1F8FC Offset: 0x1F1F8FC VA: 0x1F1F8FC Slot: 9
	public void set_NeedHideLine(bool value) { }

	// RVA: 0x1F1F904 Offset: 0x1F1F904 VA: 0x1F1F904 Slot: 10
	public bool get_HasRead() { }

	// RVA: 0x1F1F9A8 Offset: 0x1F1F9A8 VA: 0x1F1F9A8 Slot: 11
	public void set_HasRead(bool value) { }

	// RVA: 0x1F1FA58 Offset: 0x1F1FA58 VA: 0x1F1FA58 Slot: 12
	public bool CheckCanAddToList() { }

	// RVA: 0x1F1FBF0 Offset: 0x1F1FBF0 VA: 0x1F1FBF0 Slot: 13
	public bool CheckAssistStateIsFit(bool checkNewMessage) { }

	// RVA: 0x1F1FC60 Offset: 0x1F1FC60 VA: 0x1F1FC60 Slot: 14
	public void AddDataToViewList(uint index, List<IGameAssistItemData> list) { }

	// RVA: 0x1F1FE8C Offset: 0x1F1FE8C VA: 0x1F1FE8C
	public void .ctor() { }
}
