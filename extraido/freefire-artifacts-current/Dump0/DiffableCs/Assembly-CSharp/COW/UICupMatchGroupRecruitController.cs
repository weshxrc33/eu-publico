// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchGroupRecruitController : UIPopupWindowController // TypeDefIndex: 16351
{

	// Fields
	private UIChampionshipChatRecruitView m_View; // 0xF0
	private UIModelChat m_ChatModel; // 0xF8
	private UIModelCupMatch m_ModelCupMatch; // 0x100
	private StringBuilder m_Builder; // 0x108
	private bool m_LastInCDState; // 0x110
	private uint m_WorldDelayCallID; // 0x114
	private readonly float GREY_ALPHA; // 0x118
	private uint m_CupMatchType; // 0x11C
	private uint m_CupMatchID; // 0x120

	// Methods

	// RVA: 0x1D57870 Offset: 0x1D57870 VA: 0x1D57870
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D57914 Offset: 0x1D57914 VA: 0x1D57914 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D584D4 Offset: 0x1D584D4 VA: 0x1D584D4 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x1D58530 Offset: 0x1D58530 VA: 0x1D58530
	public void SetCupMatchInfo(uint type, uint id) { }

	// RVA: 0x1D5866C Offset: 0x1D5866C VA: 0x1D5866C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D57EC0 Offset: 0x1D57EC0 VA: 0x1D57EC0
	private void DefaultWorldState() { }

	// RVA: 0x1D57FF8 Offset: 0x1D57FF8 VA: 0x1D57FF8
	private void UpdateView() { }

	// RVA: 0x1D58728 Offset: 0x1D58728 VA: 0x1D58728
	private void OnSendClick() { }

	// RVA: 0x1D58348 Offset: 0x1D58348 VA: 0x1D58348
	private void OnChannelToggleChange() { }

	// RVA: 0x1D58A0C Offset: 0x1D58A0C VA: 0x1D58A0C
	private bool CheckSendToValid() { }

	// RVA: 0x1D58AA0 Offset: 0x1D58AA0 VA: 0x1D58AA0
	public void .ctor() { }

	// RVA: 0x1D58B24 Offset: 0x1D58B24 VA: 0x1D58B24
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D58B2C Offset: 0x1D58B2C VA: 0x1D58B2C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x1D58B34 Offset: 0x1D58B34 VA: 0x1D58B34
	public void <>iFixBaseProxy_OnUIDestory() { }
}
