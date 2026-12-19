// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UILobbyV2PreVeteranController : UIBaseController, ITipsDelegate // TypeDefIndex: 17546
{

	// Fields
	private UILobbyNewEventPreVeteranView m_View; // 0xB0
	private UICountDownController m_PreVeteranCountDownCtrl; // 0xB8
	private UITipsNormalController m_GiftTipsCtrl; // 0xC0
	private UIModelPreVeteran m_ModelPreVeteran; // 0xC8

	// Methods

	// RVA: 0x2306714 Offset: 0x2306714 VA: 0x2306714
	public static ResourceID GetResourceID() { }

	// RVA: 0x23067C0 Offset: 0x23067C0 VA: 0x23067C0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2306B1C Offset: 0x2306B1C VA: 0x2306B1C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2306BC4 Offset: 0x2306BC4 VA: 0x2306BC4
	private void OnBtnPreVeteranClick() { }

	// RVA: 0x23070A0 Offset: 0x23070A0 VA: 0x23070A0
	public void RefreshPreVeteranBtnState(object[] data) { }

	// RVA: 0x2307368 Offset: 0x2307368 VA: 0x2307368
	public void ResetCountdownBubbleContainer(bool isShow) { }

	// RVA: 0x230740C Offset: 0x230740C VA: 0x230740C
	public void SetBubbleLabel() { }

	// RVA: 0x2306F14 Offset: 0x2306F14 VA: 0x2306F14
	private string GetCurrentDate() { }

	// RVA: 0x2307524 Offset: 0x2307524 VA: 0x2307524
	public bool ShowPreVeteranBubble() { }

	// RVA: 0x23077CC Offset: 0x23077CC VA: 0x23077CC
	public void ResetPreVeteranBubble() { }

	// RVA: 0x2307948 Offset: 0x2307948 VA: 0x2307948
	public bool IsPreVeteranBubbleCanShow() { }

	// RVA: 0x2307ACC Offset: 0x2307ACC VA: 0x2307ACC Slot: 56
	public void OnTipsDataChange(ETipsType type, int num) { }

	// RVA: 0x2307C48 Offset: 0x2307C48 VA: 0x2307C48
	public void .ctor() { }

	// RVA: 0x2307CD0 Offset: 0x2307CD0 VA: 0x2307CD0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2307CD8 Offset: 0x2307CD8 VA: 0x2307CD8
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 17545
{

	// Fields
	public static readonly UILobbyV2PreVeteranController.<>c <>9; // 0x0
	public static OnFinished <>9__8_0; // 0x8

	// Methods

	// RVA: 0x2307CE0 Offset: 0x2307CE0 VA: 0x2307CE0
	private static void .cctor() { }

	// RVA: 0x2307D44 Offset: 0x2307D44 VA: 0x2307D44
	public void .ctor() { }

	// RVA: 0x2307D4C Offset: 0x2307D4C VA: 0x2307D4C
	internal void <RefreshPreVeteranBtnState>b__8_0() { }
}
