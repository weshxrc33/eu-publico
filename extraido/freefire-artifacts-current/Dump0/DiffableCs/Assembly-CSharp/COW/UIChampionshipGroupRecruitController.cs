// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipGroupRecruitController : UIPopupWindowController // TypeDefIndex: 16147
{

	// Fields
	private UIChampionshipChatRecruitView m_View; // 0xF0
	private UIModelChat m_ChatModel; // 0xF8
	private UIModelChampionship m_ModelChampionship; // 0x100
	private StringBuilder m_Builder; // 0x108
	private bool m_LastInCDState; // 0x110
	private uint m_WorldDelayCallID; // 0x114
	private readonly float GREY_ALPHA; // 0x118
	private uint m_ChampionshipType; // 0x11C
	private uint m_ChampionshipID; // 0x120

	// Methods

	// RVA: 0x1C5F8A8 Offset: 0x1C5F8A8 VA: 0x1C5F8A8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C5F94C Offset: 0x1C5F94C VA: 0x1C5F94C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C6050C Offset: 0x1C6050C VA: 0x1C6050C
	public void SetChampionshipInfo(uint type, uint id) { }

	// RVA: 0x1C60638 Offset: 0x1C60638 VA: 0x1C60638 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1C5FEF8 Offset: 0x1C5FEF8 VA: 0x1C5FEF8
	private void DefaultWorldState() { }

	// RVA: 0x1C60030 Offset: 0x1C60030 VA: 0x1C60030
	private void UpdateView() { }

	// RVA: 0x1C606F4 Offset: 0x1C606F4 VA: 0x1C606F4
	private void OnSendClick() { }

	// RVA: 0x1C60380 Offset: 0x1C60380 VA: 0x1C60380
	private void OnChannelToggleChange() { }

	// RVA: 0x1C609D8 Offset: 0x1C609D8 VA: 0x1C609D8
	private bool CheckSendToValid() { }

	// RVA: 0x1C60A6C Offset: 0x1C60A6C VA: 0x1C60A6C
	public void .ctor() { }

	// RVA: 0x1C60AF0 Offset: 0x1C60AF0 VA: 0x1C60AF0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C60AF8 Offset: 0x1C60AF8 VA: 0x1C60AF8
	public void <>iFixBaseProxy_OnUIDestory() { }
}
