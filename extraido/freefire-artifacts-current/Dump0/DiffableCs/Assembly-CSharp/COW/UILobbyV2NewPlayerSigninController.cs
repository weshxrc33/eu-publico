// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2NewPlayerSigninController : UIBaseController, ITipsDelegate // TypeDefIndex: 17542
{

	// Fields
	private UILobbyNewEventNewPlayerSigninView m_View; // 0xB0
	private UICountDownController m_NewPlayerCountDownCtrl; // 0xB8
	private UIModelLobbyEventBubble m_ModelLobbyEventBubble; // 0xC0
	private UITipsNormalController m_GiftTipsCtrl; // 0xC8
	private float m_BubbleHideTime; // 0xD0

	// Methods

	// RVA: 0x2302C24 Offset: 0x2302C24 VA: 0x2302C24
	public static ResourceID GetResourceID() { }

	// RVA: 0x2302CD0 Offset: 0x2302CD0 VA: 0x2302CD0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x230308C Offset: 0x230308C VA: 0x230308C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2303134 Offset: 0x2303134 VA: 0x2303134
	private void Update() { }

	// RVA: 0x2303448 Offset: 0x2303448 VA: 0x2303448
	private void OnNewPlayerSigninClick() { }

	// RVA: 0x23035DC Offset: 0x23035DC VA: 0x23035DC
	public void RefreshNewPlayerSigninState() { }

	// RVA: 0x230389C Offset: 0x230389C VA: 0x230389C
	public void ResetCountdownBubbleContainer(bool isShow) { }

	// RVA: 0x23039A8 Offset: 0x23039A8 VA: 0x23039A8
	public bool ShowNewPlayerSigninIntroIfNeed() { }

	// RVA: 0x2303C40 Offset: 0x2303C40 VA: 0x2303C40
	public bool IsNewPlayerBubbleCanShow() { }

	// RVA: 0x2303DD8 Offset: 0x2303DD8 VA: 0x2303DD8
	public void ResetNewPlayerBubble() { }

	// RVA: 0x2303F70 Offset: 0x2303F70 VA: 0x2303F70 Slot: 56
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x23032DC Offset: 0x23032DC VA: 0x23032DC
	private void HideBubble() { }

	// RVA: 0x23040EC Offset: 0x23040EC VA: 0x23040EC
	public void .ctor() { }

	// RVA: 0x2304174 Offset: 0x2304174 VA: 0x2304174
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x230417C Offset: 0x230417C VA: 0x230417C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass10_0 // TypeDefIndex: 17541
{

	// Fields
	public UIModelNewPlayerV3 modelNewPlayer; // 0x10

	// Methods

	// RVA: 0x2303894 Offset: 0x2303894 VA: 0x2303894
	public void .ctor() { }

	// RVA: 0x2304184 Offset: 0x2304184 VA: 0x2304184
	internal void <RefreshNewPlayerSigninState>b__0() { }
}
