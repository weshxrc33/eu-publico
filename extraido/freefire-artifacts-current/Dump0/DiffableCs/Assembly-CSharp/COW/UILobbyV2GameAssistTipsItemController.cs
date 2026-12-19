// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UILobbyV2GameAssistTipsItemController : UILobbyV2GameAssistNormalItemController // TypeDefIndex: 22595
{

	// Fields
	private UILobbyV2GameAssistTipsItemController.ETipsState m_TipState; // 0xD0
	private UILobbyV2GameAssistTipsItemView m_View; // 0xD8
	private AssistTipsInfo m_Info; // 0xE0
	private UIModelGameAssistantIntroduction m_ModelGameAssistantIntroduction; // 0xE8
	private UIModelEvoPass m_ModelEvoPass; // 0xF0

	// Methods

	// RVA: 0x3B85D88 Offset: 0x3B85D88 VA: 0x3B85D88
	public static ResourceID GetResourceID() { }

	// RVA: 0x3B85E34 Offset: 0x3B85E34 VA: 0x3B85E34 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3B860F8 Offset: 0x3B860F8 VA: 0x3B860F8 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x3B8615C Offset: 0x3B8615C VA: 0x3B8615C Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x3B861C0 Offset: 0x3B861C0 VA: 0x3B861C0 Slot: 33
	protected override void OnUIDestroy() { }

	[IDTag(0)]
	// RVA: 0x3B86224 Offset: 0x3B86224 VA: 0x3B86224
	public void SetViewData() { }

	// RVA: 0x3B86280 Offset: 0x3B86280 VA: 0x3B86280
	private void OnarrowClick() { }

	// RVA: 0x3B86440 Offset: 0x3B86440 VA: 0x3B86440 Slot: 60
	protected override void SetRead() { }

	// RVA: 0x3B86760 Offset: 0x3B86760 VA: 0x3B86760
	private string GetTipsTypeLog() { }

	// RVA: 0x3B86A08 Offset: 0x3B86A08 VA: 0x3B86A08
	private void InitState() { }

	[IDTag(1)]
	// RVA: 0x3B86AC4 Offset: 0x3B86AC4 VA: 0x3B86AC4 Slot: 59
	protected override void SetViewData(object data, int index) { }

	// RVA: 0x3B86D84 Offset: 0x3B86D84 VA: 0x3B86D84
	private void RefreshCountDownView() { }

	// RVA: 0x3B87198 Offset: 0x3B87198 VA: 0x3B87198
	private void RefreshIconView() { }

	// RVA: 0x3B86D1C Offset: 0x3B86D1C VA: 0x3B86D1C
	private void RefreshView() { }

	// RVA: 0x3B8735C Offset: 0x3B8735C VA: 0x3B8735C
	public void .ctor() { }

	// RVA: 0x3B873E4 Offset: 0x3B873E4 VA: 0x3B873E4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3B873EC Offset: 0x3B873EC VA: 0x3B873EC
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x3B873F4 Offset: 0x3B873F4 VA: 0x3B873F4
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x3B873FC Offset: 0x3B873FC VA: 0x3B873FC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x3B87404 Offset: 0x3B87404 VA: 0x3B87404
	public void <>iFixBaseProxy_SetRead() { }

	// RVA: 0x3B87460 Offset: 0x3B87460 VA: 0x3B87460
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ETipsState // TypeDefIndex: 22594
{

	// Fields
	public int value__; // 0x0
	public const UILobbyV2GameAssistTipsItemController.ETipsState None = 0;
	public const UILobbyV2GameAssistTipsItemController.ETipsState EvoPass = 1;
	public const UILobbyV2GameAssistTipsItemController.ETipsState Membership = 2;
	public const UILobbyV2GameAssistTipsItemController.ETipsState UGCPremium = 3;
}
