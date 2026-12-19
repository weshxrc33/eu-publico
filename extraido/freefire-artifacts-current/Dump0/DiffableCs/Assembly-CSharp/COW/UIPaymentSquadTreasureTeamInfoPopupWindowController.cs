// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIPaymentSquadTreasureTeamInfoPopupWindowController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 16827
{

	// Fields
	private UIPaymentSquadTreasureTeamInfoPopupWindowView m_View; // 0xF0
	private UIModelSquadTreasure m_ModelSquadTreasure; // 0xF8
	private List<UIPaymentSquadTreasureTeammateItemController> m_MemberItemList; // 0x100
	private TopUpTeam m_TopUpTeam; // 0x108
	private TopUpTeamInvitation m_TopUpTeamInvitation; // 0x110
	private ulong m_TeamId; // 0x118
	private string m_QRCodeToken; // 0x120
	private ESquadTreasureTeamInfoPopupWindowType m_ItemType; // 0x128
	private uint m_SettingSquadNumber; // 0x12C

	// Methods

	// RVA: 0x1F56040 Offset: 0x1F56040 VA: 0x1F56040
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F560F4 Offset: 0x1F560F4 VA: 0x1F560F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F56768 Offset: 0x1F56768 VA: 0x1F56768 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1F56EC0 Offset: 0x1F56EC0 VA: 0x1F56EC0 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	[IDTag(1)]
	// RVA: 0x1F56F4C Offset: 0x1F56F4C VA: 0x1F56F4C
	public void SetViewData(TopUpTeam topUpTeam, ESquadTreasureTeamInfoPopupWindowType itemType) { }

	[IDTag(0)]
	// RVA: 0x1F56FEC Offset: 0x1F56FEC VA: 0x1F56FEC
	public void SetViewData(TopUpTeamInvitation topUpTeamInvitation, ESquadTreasureTeamInfoPopupWindowType itemType) { }

	[IDTag(2)]
	// RVA: 0x1F570A4 Offset: 0x1F570A4 VA: 0x1F570A4
	public void SetViewData(ulong groupId, ESquadTreasureTeamInfoPopupWindowType itemType) { }

	// RVA: 0x1F5736C Offset: 0x1F5736C VA: 0x1F5736C
	public void SetQRCodeViewData(ulong groupId, string qrCodeToken) { }

	// RVA: 0x1F5745C Offset: 0x1F5745C VA: 0x1F5745C
	private void OnBtnCheckClick() { }

	// RVA: 0x1F57580 Offset: 0x1F57580 VA: 0x1F57580
	private void OnBtnJoinClick() { }

	// RVA: 0x1F5644C Offset: 0x1F5644C VA: 0x1F5644C
	private void InitView() { }

	// RVA: 0x1F576CC Offset: 0x1F576CC VA: 0x1F576CC
	private void InitTeammateItem(uint teammateNum) { }

	// RVA: 0x1F56850 Offset: 0x1F56850 VA: 0x1F56850
	private void RefreshTeamInfo() { }

	// RVA: 0x1F572EC Offset: 0x1F572EC VA: 0x1F572EC
	private void RequestTeamInfo() { }

	// RVA: 0x1F579A0 Offset: 0x1F579A0 VA: 0x1F579A0
	public void .ctor() { }

	// RVA: 0x1F57A2C Offset: 0x1F57A2C VA: 0x1F57A2C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 16826
{

	// Fields
	public static readonly UIPaymentSquadTreasureTeamInfoPopupWindowController.<>c <>9; // 0x0
	public static Comparison<TopUpMember> <>9__21_0; // 0x8

	// Methods

	// RVA: 0x1F57A34 Offset: 0x1F57A34 VA: 0x1F57A34
	private static void .cctor() { }

	// RVA: 0x1F57A98 Offset: 0x1F57A98 VA: 0x1F57A98
	public void .ctor() { }

	// RVA: 0x1F57AA0 Offset: 0x1F57AA0 VA: 0x1F57AA0
	internal int <RefreshTeamInfo>b__21_0(TopUpMember a, TopUpMember b) { }
}
