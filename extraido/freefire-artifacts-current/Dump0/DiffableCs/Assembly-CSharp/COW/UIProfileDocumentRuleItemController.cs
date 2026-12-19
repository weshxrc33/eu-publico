// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIProfileDocumentRuleItemController : UIBaseController // TypeDefIndex: 23109
{

	// Fields
	public int AdIndex; // 0xAC
	private UIProfileDocumentRuleItemController.ProfileDocumentRuleType m_RuleType; // 0xB0
	private UIProfileDocumentRuleItemView m_View; // 0xB8

	// Methods

	// RVA: 0x3E073DC Offset: 0x3E073DC VA: 0x3E073DC
	public static ResourceID GetResourceID() { }

	// RVA: 0x3E07488 Offset: 0x3E07488 VA: 0x3E07488 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3E07674 Offset: 0x3E07674 VA: 0x3E07674
	public void SetType(UIProfileDocumentRuleItemController.ProfileDocumentRuleType ruleType) { }

	// RVA: 0x3E077F8 Offset: 0x3E077F8 VA: 0x3E077F8
	public void .ctor() { }

	// RVA: 0x3E07880 Offset: 0x3E07880 VA: 0x3E07880
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ProfileDocumentRuleType // TypeDefIndex: 23108
{

	// Fields
	public int value__; // 0x0
	public const UIProfileDocumentRuleItemController.ProfileDocumentRuleType BR = 0;
	public const UIProfileDocumentRuleItemController.ProfileDocumentRuleType CS = 1;
}
