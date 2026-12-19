// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudAffixPopupController : UIBaseController // TypeDefIndex: 21100
{

	// Fields
	private UIHudAffixPopupView m_View; // 0xB0
	private uint m_DelayCall; // 0xB8

	// Methods

	// RVA: 0x33E7EF4 Offset: 0x33E7EF4 VA: 0x33E7EF4
	public static ResourceID GetResourceID() { }

	// RVA: 0x33E7FA0 Offset: 0x33E7FA0 VA: 0x33E7FA0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x33E813C Offset: 0x33E813C VA: 0x33E813C Slot: 32
	protected override void OnUIDestory() { }

	[IDTag(2)]
	// RVA: 0x33E81F4 Offset: 0x33E81F4 VA: 0x33E81F4
	public void SetData(float time, string titleKey) { }

	// RVA: 0x33E8440 Offset: 0x33E8440 VA: 0x33E8440
	private void LoadAllGameplayAffixItems(uint[] pickedAffixes) { }

	[IDTag(0)]
	// RVA: 0x33E88C8 Offset: 0x33E88C8 VA: 0x33E88C8
	private void SetData(GameplayAffixConfigData configData) { }

	[IDTag(1)]
	// RVA: 0x33E838C Offset: 0x33E838C VA: 0x33E838C
	public void SetData() { }

	// RVA: 0x33E8A84 Offset: 0x33E8A84 VA: 0x33E8A84
	public void .ctor() { }

	// RVA: 0x33E8B0C Offset: 0x33E8B0C VA: 0x33E8B0C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x33E8B14 Offset: 0x33E8B14 VA: 0x33E8B14
	public void <>iFixBaseProxy_OnUIDestory() { }
}
