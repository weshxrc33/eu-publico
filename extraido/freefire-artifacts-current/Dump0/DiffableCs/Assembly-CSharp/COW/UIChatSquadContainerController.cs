// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChatSquadContainerController : UIChatBaseContainerController, IEasyList // TypeDefIndex: 20000
{

	// Fields
	private UIChatSquadContainerView m_View; // 0xB0
	private List<ChatChannelInfo> m_ChannelList; // 0xB8
	private UIModelChat m_ModelChat; // 0xC0
	private ChatChannelInfo m_CurrenChannel; // 0xC8

	// Methods

	// RVA: 0x2EA7970 Offset: 0x2EA7970 VA: 0x2EA7970
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EA7A1C Offset: 0x2EA7A1C VA: 0x2EA7A1C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EA8060 Offset: 0x2EA8060 VA: 0x2EA8060 Slot: 60
	public override void InitWidget(Transform parent) { }

	// RVA: 0x2EA8110 Offset: 0x2EA8110 VA: 0x2EA8110 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2EA7D28 Offset: 0x2EA7D28 VA: 0x2EA7D28
	private void InitChannelList() { }

	// RVA: 0x2EA7F88 Offset: 0x2EA7F88 VA: 0x2EA7F88
	private void CreateTab() { }

	// RVA: 0x2EA829C Offset: 0x2EA829C VA: 0x2EA829C
	private void OnSquadItemClick(ChatChannelInfo ctx) { }

	// RVA: 0x2EA83B8 Offset: 0x2EA83B8 VA: 0x2EA83B8 Slot: 56
	public override GameObject GetContentNode() { }

	// RVA: 0x2EA8420 Offset: 0x2EA8420 VA: 0x2EA8420 Slot: 57
	public override GameObject GetEmptyNode() { }

	// RVA: 0x2EA8488 Offset: 0x2EA8488 VA: 0x2EA8488 Slot: 58
	public override UIScrollView GetMessageList() { }

	// RVA: 0x2EA84F0 Offset: 0x2EA84F0 VA: 0x2EA84F0 Slot: 59
	public override UITable2 GetMessageListTable2() { }

	// RVA: 0x2EA8558 Offset: 0x2EA8558 VA: 0x2EA8558 Slot: 61
	public override void RefreshContentNode() { }

	// RVA: 0x2EA8668 Offset: 0x2EA8668 VA: 0x2EA8668
	public void GoToSquadChannel(EChannel.ChannelType type, ulong channelID) { }

	// RVA: 0x2EA87D0 Offset: 0x2EA87D0 VA: 0x2EA87D0 Slot: 62
	private UIEasyListItemController GCommon.IEasyList.OpenItemController(Transform parent) { }

	// RVA: 0x2EA88B0 Offset: 0x2EA88B0 VA: 0x2EA88B0 Slot: 63
	private void GCommon.IEasyList.CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x2EA8920 Offset: 0x2EA8920 VA: 0x2EA8920
	public void .ctor() { }

	// RVA: 0x2EA89AC Offset: 0x2EA89AC VA: 0x2EA89AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EA89B4 Offset: 0x2EA89B4 VA: 0x2EA89B4
	public void <>iFixBaseProxy_InitWidget(Transform P0) { }

	// RVA: 0x2EA89BC Offset: 0x2EA89BC VA: 0x2EA89BC
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 19999
{

	// Fields
	public EChannel.ChannelType type; // 0x10
	public ulong channelID; // 0x18

	// Methods

	// RVA: 0x2EA87C8 Offset: 0x2EA87C8 VA: 0x2EA87C8
	public void .ctor() { }

	// RVA: 0x2EA89C4 Offset: 0x2EA89C4 VA: 0x2EA89C4
	internal bool <GoToSquadChannel>b__0(ChatChannelInfo channelInfo) { }
}
