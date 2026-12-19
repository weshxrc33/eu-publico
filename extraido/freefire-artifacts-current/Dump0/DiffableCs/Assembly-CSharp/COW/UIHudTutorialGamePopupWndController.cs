// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudTutorialGamePopupWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 22170
{

	// Fields
	private UIHudTutorialGamePopupWndView m_View; // 0xF0
	private ANFFLNNNPCM.JBKFGOHBKGG m_TutorialPopUpType; // 0xF8
	private UIPopupGlassBG m_Glass; // 0x100
	private const int COUNTDOWN = 15;
	private UIModelForceTutorial m_ModelForceTutorial; // 0x108
	private EAccount.NewbieChoice m_NewBieChoice; // 0x110
	private float m_Time; // 0x114
	private UIHudTutorialGamePopupWndController.PopWndState m_PopWndState; // 0x118

	// Methods

	// RVA: 0x3990810 Offset: 0x3990810 VA: 0x3990810
	public static ResourceID GetResourceID() { }

	// RVA: 0x39908BC Offset: 0x39908BC VA: 0x39908BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3990BB0 Offset: 0x3990BB0 VA: 0x3990BB0 Slot: 40
	public override void Hide() { }

	// RVA: 0x3990C7C Offset: 0x3990C7C VA: 0x3990C7C Slot: 39
	public override void Show() { }

	// RVA: 0x3990CE0 Offset: 0x3990CE0 VA: 0x3990CE0 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x3990D44 Offset: 0x3990D44 VA: 0x3990D44
	private void Update() { }

	// RVA: 0x3990F44 Offset: 0x3990F44 VA: 0x3990F44 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3991444 Offset: 0x3991444 VA: 0x3991444 Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x39914F8 Offset: 0x39914F8 VA: 0x39914F8
	private void OnContinueClick() { }

	// RVA: 0x3990E3C Offset: 0x3990E3C VA: 0x3990E3C
	private void ReturnToLobby() { }

	// RVA: 0x399168C Offset: 0x399168C VA: 0x399168C
	private void StartBRTutorialMatch() { }

	// RVA: 0x3991994 Offset: 0x3991994 VA: 0x3991994
	public void UpdateBGBlur() { }

	// RVA: 0x3991040 Offset: 0x3991040 VA: 0x3991040
	public void ShowEndContent(EAccount.NewbieChoice newBieChoice) { }

	// RVA: 0x3991A6C Offset: 0x3991A6C VA: 0x3991A6C
	public void .ctor() { }

	// RVA: 0x3991A74 Offset: 0x3991A74 VA: 0x3991A74
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3991A7C Offset: 0x3991A7C VA: 0x3991A7C
	public void <>iFixBaseProxy_Hide() { }

	// RVA: 0x3991A84 Offset: 0x3991A84 VA: 0x3991A84
	public void <>iFixBaseProxy_Show() { }

	// RVA: 0x3991A8C Offset: 0x3991A8C VA: 0x3991A8C
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum PopWndState // TypeDefIndex: 22169
{

	// Fields
	public int value__; // 0x0
	public const UIHudTutorialGamePopupWndController.PopWndState Open = 0;
	public const UIHudTutorialGamePopupWndController.PopWndState CountDownStart = 1;
	public const UIHudTutorialGamePopupWndController.PopWndState CountDownEnd = 2;
}
