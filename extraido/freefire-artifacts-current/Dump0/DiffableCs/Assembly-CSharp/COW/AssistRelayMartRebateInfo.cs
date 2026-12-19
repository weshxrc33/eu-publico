// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AssistRelayMartRebateInfo : IGameAssistItemData // TypeDefIndex: 16748
{

	// Fields
	private const ELobbyAssistDataType RELAY_MART_TITLE_TYPE = 13;
	private bool m_NeedHideLine; // 0x10
	private ulong m_AccountId; // 0x18
	private uint m_RebateAmount; // 0x20
	[CompilerGenerated]
	private ulong <Assist_Id>k__BackingField; // 0x28
	[CompilerGenerated]
	private ELobbyAssistDataType <SubType>k__BackingField; // 0x30
	[CompilerGenerated]
	private bool <HasRead>k__BackingField; // 0x34

	// Properties
	public uint RebateAmount { get; }
	public ulong Assist_Id { get; set; }
	public ELobbyAssistDataType SubType { get; set; }
	public bool NeedHideLine { get; set; }
	public bool HasRead { get; set; }

	// Methods

	// RVA: 0x1F1DBA4 Offset: 0x1F1DBA4 VA: 0x1F1DBA4
	public uint get_RebateAmount() { }

	// RVA: 0x1F1DC04 Offset: 0x1F1DC04 VA: 0x1F1DC04
	public void SetData(ulong accountId, uint rebateAmount) { }

	[CompilerGenerated]
	// RVA: 0x1F1DC80 Offset: 0x1F1DC80 VA: 0x1F1DC80 Slot: 4
	public ulong get_Assist_Id() { }

	[CompilerGenerated]
	// RVA: 0x1F1DC88 Offset: 0x1F1DC88 VA: 0x1F1DC88 Slot: 5
	public void set_Assist_Id(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x1F1DC90 Offset: 0x1F1DC90 VA: 0x1F1DC90 Slot: 6
	public ELobbyAssistDataType get_SubType() { }

	[CompilerGenerated]
	// RVA: 0x1F1DC98 Offset: 0x1F1DC98 VA: 0x1F1DC98 Slot: 7
	public void set_SubType(ELobbyAssistDataType value) { }

	// RVA: 0x1F1DCA0 Offset: 0x1F1DCA0 VA: 0x1F1DCA0 Slot: 8
	public bool get_NeedHideLine() { }

	// RVA: 0x1F1DD00 Offset: 0x1F1DD00 VA: 0x1F1DD00 Slot: 9
	public void set_NeedHideLine(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1F1DD68 Offset: 0x1F1DD68 VA: 0x1F1DD68 Slot: 10
	public bool get_HasRead() { }

	[CompilerGenerated]
	// RVA: 0x1F1DD70 Offset: 0x1F1DD70 VA: 0x1F1DD70 Slot: 11
	public void set_HasRead(bool value) { }

	// RVA: 0x1F1DD78 Offset: 0x1F1DD78 VA: 0x1F1DD78 Slot: 12
	public bool CheckCanAddToList() { }

	// RVA: 0x1F1DE40 Offset: 0x1F1DE40 VA: 0x1F1DE40 Slot: 13
	public bool CheckAssistStateIsFit(bool checkNewMessage) { }

	// RVA: 0x1F1DEBC Offset: 0x1F1DEBC VA: 0x1F1DEBC Slot: 14
	public void AddDataToViewList(uint index, List<IGameAssistItemData> list) { }

	// RVA: 0x1F1E0D4 Offset: 0x1F1E0D4 VA: 0x1F1E0D4
	public void .ctor() { }
}
