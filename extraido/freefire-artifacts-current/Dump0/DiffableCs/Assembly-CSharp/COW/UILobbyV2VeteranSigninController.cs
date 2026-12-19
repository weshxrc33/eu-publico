// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2VeteranSigninController : UIBaseController, ITipsDelegate // TypeDefIndex: 17594
{

	// Fields
	private UILobbyNewEventVeteranSigninView m_View; // 0xB0
	private UICountDownController m_VeteranCountDownCtrl; // 0xB8
	private UIModelVeteran m_ModelVeteran; // 0xC0
	private UITipsNormalController m_GiftTipsCtrl; // 0xC8
	private UITipsNormalController m_StoreTipsCtrl; // 0xD0

	// Methods

	// RVA: 0x23723A4 Offset: 0x23723A4 VA: 0x23723A4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2372450 Offset: 0x2372450 VA: 0x2372450 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x23727A8 Offset: 0x23727A8 VA: 0x23727A8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x237286C Offset: 0x237286C VA: 0x237286C
	private void OnVeteranSigninClick() { }

	// RVA: 0x2372AD4 Offset: 0x2372AD4 VA: 0x2372AD4
	public void RefreshVeteranBtnState() { }

	// RVA: 0x2372E2C Offset: 0x2372E2C VA: 0x2372E2C
	public void ResetCountdownBubbleContainer(bool isShow) { }

	// RVA: 0x2372ED0 Offset: 0x2372ED0 VA: 0x2372ED0
	public bool ShowVeteranBubble() { }

	// RVA: 0x2373008 Offset: 0x2373008 VA: 0x2373008
	public void ResetVeteranBubble() { }

	// RVA: 0x23731A0 Offset: 0x23731A0 VA: 0x23731A0
	public bool IsVeteranBubbleCanShow() { }

	// RVA: 0x2373324 Offset: 0x2373324 VA: 0x2373324 Slot: 56
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x23735A8 Offset: 0x23735A8 VA: 0x23735A8
	public void .ctor() { }

	// RVA: 0x2373630 Offset: 0x2373630 VA: 0x2373630
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2373638 Offset: 0x2373638 VA: 0x2373638
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17593
{

	// Fields
	public static readonly UILobbyV2VeteranSigninController.<>c <>9; // 0x0
	public static OnFinished <>9__9_0; // 0x8

	// Methods

	// RVA: 0x2373640 Offset: 0x2373640 VA: 0x2373640
	private static void .cctor() { }

	// RVA: 0x23736A4 Offset: 0x23736A4 VA: 0x23736A4
	public void .ctor() { }

	// RVA: 0x23736AC Offset: 0x23736AC VA: 0x23736AC
	internal void <RefreshVeteranBtnState>b__9_0() { }
}
