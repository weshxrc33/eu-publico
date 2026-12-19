// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPrimeSettingPopUpController : UIPopupWindowController // TypeDefIndex: 18310
{

	// Fields
	private UIPrimeSettingPopUpView m_View; // 0xF0
	private UIModelPrime m_ModelPrime; // 0xF8

	// Methods

	// RVA: 0x2706548 Offset: 0x2706548 VA: 0x2706548
	public static ResourceID GetResourceID() { }

	// RVA: 0x27065F4 Offset: 0x27065F4 VA: 0x27065F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2707098 Offset: 0x2707098 VA: 0x2707098 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x2706930 Offset: 0x2706930 VA: 0x2706930
	public void SetViewData() { }

	// RVA: 0x27067FC Offset: 0x27067FC VA: 0x27067FC
	private void InitTemplate() { }

	// RVA: 0x270712C Offset: 0x270712C VA: 0x270712C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2707134 Offset: 0x2707134 VA: 0x2707134
	private UITable2.IUITable2Item <InitTemplate>b__7_0() { }

	[CompilerGenerated]
	// RVA: 0x27071E8 Offset: 0x27071E8 VA: 0x27071E8
	private UITable2.IUITable2Item <InitTemplate>b__7_1() { }

	// RVA: 0x2707310 Offset: 0x2707310 VA: 0x2707310
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2707318 Offset: 0x2707318 VA: 0x2707318
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum PrimeSettingUIType // TypeDefIndex: 18309
{

	// Fields
	public int value__; // 0x0
	public const UIPrimeSettingPopUpController.PrimeSettingUIType SettingItem = 0;
	public const UIPrimeSettingPopUpController.PrimeSettingUIType Line = 1;
}
