// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEventVideoRulesWndController : UIPopupWindowController // TypeDefIndex: 15478
{

	// Fields
	private UIBigEventVideoRulesWndView m_View; // 0xF0
	private UIModelBigEvent m_ModelBigEvent; // 0xF8

	// Methods

	// RVA: 0x19E6118 Offset: 0x19E6118 VA: 0x19E6118 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x19E639C Offset: 0x19E639C VA: 0x19E639C Slot: 78
	public virtual ELimitedEvent.EventID GetEventID() { }

	// RVA: 0x19E63F0 Offset: 0x19E63F0 VA: 0x19E63F0 Slot: 79
	public virtual UIModelBigEvent.EBigEventEntranceID GetEntranceID() { }

	// RVA: 0x19E6448 Offset: 0x19E6448 VA: 0x19E6448 Slot: 64
	protected override bool UseCustomizedAnimation() { }

	// RVA: 0x19E64A0 Offset: 0x19E64A0 VA: 0x19E64A0 Slot: 58
	public override string CustomTitle() { }

	// RVA: 0x19E6520 Offset: 0x19E6520 VA: 0x19E6520
	public void SetData(string ruleKey, string cdn) { }

	// RVA: 0x19E6618 Offset: 0x19E6618 VA: 0x19E6618 Slot: 80
	protected virtual void OnVideoClose(ulong startTime) { }

	// RVA: 0x19E6674 Offset: 0x19E6674 VA: 0x19E6674
	private void OnWebVideoBtn() { }

	// RVA: 0x19E6A08 Offset: 0x19E6A08 VA: 0x19E6A08
	protected bool CheckEntranceState(UIModelBigEvent.EBigEventEntranceID entranceID) { }

	// RVA: 0x19E6BA4 Offset: 0x19E6BA4 VA: 0x19E6BA4
	public void .ctor() { }

	// RVA: 0x19E6BAC Offset: 0x19E6BAC VA: 0x19E6BAC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x19E6BB4 Offset: 0x19E6BB4 VA: 0x19E6BB4
	public bool <>iFixBaseProxy_UseCustomizedAnimation() { }

	// RVA: 0x19E6BBC Offset: 0x19E6BBC VA: 0x19E6BBC
	public string <>iFixBaseProxy_CustomTitle() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 15477
{

	// Fields
	public UIBigEventVideoRulesWndController <>4__this; // 0x10
	public ulong startTime; // 0x18

	// Methods

	// RVA: 0x19E6A00 Offset: 0x19E6A00 VA: 0x19E6A00
	public void .ctor() { }

	// RVA: 0x19E6C08 Offset: 0x19E6C08 VA: 0x19E6C08
	internal void <OnWebVideoBtn>b__0() { }
}
