// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AssistRelayMartCodeInfo : IGameAssistItemData // TypeDefIndex: 16747
{

	// Fields
	private const ELobbyAssistDataType RELAY_MART_TITLE_TYPE = 13;
	private bool m_NeedHideLine; // 0x10
	private RelayMartSharedDiscountCode m_RelayMartSharedDiscountCode; // 0x18
	[CompilerGenerated]
	private ulong <Assist_Id>k__BackingField; // 0x20
	[CompilerGenerated]
	private ELobbyAssistDataType <SubType>k__BackingField; // 0x28
	[CompilerGenerated]
	private bool <HasRead>k__BackingField; // 0x2C

	// Properties
	public RelayMartSharedDiscountCode RelayMartSharedDiscountCode { get; }
	public ulong Assist_Id { get; set; }
	public ELobbyAssistDataType SubType { get; set; }
	public bool NeedHideLine { get; set; }
	public bool HasRead { get; set; }

	// Methods

	// RVA: 0x1F1D60C Offset: 0x1F1D60C VA: 0x1F1D60C
	public RelayMartSharedDiscountCode get_RelayMartSharedDiscountCode() { }

	// RVA: 0x1F1D66C Offset: 0x1F1D66C VA: 0x1F1D66C
	public void SetData(RelayMartSharedDiscountCode relayMartSharedDiscountCode) { }

	[CompilerGenerated]
	// RVA: 0x1F1D6F0 Offset: 0x1F1D6F0 VA: 0x1F1D6F0 Slot: 4
	public ulong get_Assist_Id() { }

	[CompilerGenerated]
	// RVA: 0x1F1D6F8 Offset: 0x1F1D6F8 VA: 0x1F1D6F8 Slot: 5
	public void set_Assist_Id(ulong value) { }

	[CompilerGenerated]
	// RVA: 0x1F1D700 Offset: 0x1F1D700 VA: 0x1F1D700 Slot: 6
	public ELobbyAssistDataType get_SubType() { }

	[CompilerGenerated]
	// RVA: 0x1F1D708 Offset: 0x1F1D708 VA: 0x1F1D708 Slot: 7
	public void set_SubType(ELobbyAssistDataType value) { }

	// RVA: 0x1F1D710 Offset: 0x1F1D710 VA: 0x1F1D710 Slot: 8
	public bool get_NeedHideLine() { }

	// RVA: 0x1F1D770 Offset: 0x1F1D770 VA: 0x1F1D770 Slot: 9
	public void set_NeedHideLine(bool value) { }

	[CompilerGenerated]
	// RVA: 0x1F1D7D8 Offset: 0x1F1D7D8 VA: 0x1F1D7D8 Slot: 10
	public bool get_HasRead() { }

	[CompilerGenerated]
	// RVA: 0x1F1D7E0 Offset: 0x1F1D7E0 VA: 0x1F1D7E0 Slot: 11
	public void set_HasRead(bool value) { }

	// RVA: 0x1F1D7E8 Offset: 0x1F1D7E8 VA: 0x1F1D7E8 Slot: 12
	public bool CheckCanAddToList() { }

	// RVA: 0x1F1D908 Offset: 0x1F1D908 VA: 0x1F1D908 Slot: 13
	public bool CheckAssistStateIsFit(bool checkNewMessage) { }

	// RVA: 0x1F1D984 Offset: 0x1F1D984 VA: 0x1F1D984 Slot: 14
	public void AddDataToViewList(uint index, List<IGameAssistItemData> list) { }

	// RVA: 0x1F1DB9C Offset: 0x1F1DB9C VA: 0x1F1DB9C
	public void .ctor() { }
}
