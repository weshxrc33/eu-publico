// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal abstract class UIWeaponExpansionAbilityContentController : UIHudButtonBaseController // TypeDefIndex: 23815
{

	// Fields
	protected uint m_BindInventoryID; // 0xB8

	// Methods

	//  Slot: 60
	protected abstract CLLPJMFFNHG GetTargetAbilityType();

	//  Slot: 61
	protected abstract void OnBindAbility(CCOHCAFDGIB ability);

	//  Slot: 62
	protected abstract void RefreshContentDetail(CCOHCAFDGIB ability);

	// RVA: 0x411EB58 Offset: 0x411EB58 VA: 0x411EB58
	private bool AbilityTypeAssertion(CCOHCAFDGIB ability) { }

	// RVA: 0x411ED48 Offset: 0x411ED48 VA: 0x411ED48
	public uint GetBindInventoryID() { }

	// RVA: 0x411EDA8 Offset: 0x411EDA8 VA: 0x411EDA8
	internal void BindAbility(CCOHCAFDGIB ability) { }

	// RVA: 0x411EF00 Offset: 0x411EF00 VA: 0x411EF00
	internal void RefreshContent(CCOHCAFDGIB ability) { }

	// RVA: 0x411EF9C Offset: 0x411EF9C VA: 0x411EF9C Slot: 63
	public virtual void OnParentChangeVisibility() { }

	// RVA: 0x411F010 Offset: 0x411F010 VA: 0x411F010
	protected void .ctor() { }
}
