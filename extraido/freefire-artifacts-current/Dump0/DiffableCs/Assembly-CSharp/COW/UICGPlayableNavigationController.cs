// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class UICGPlayableNavigationController : UIPreviewNavigationController // TypeDefIndex: 24126
{

	// Fields
	protected uint m_UINavigationPageType; // 0x14C

	// Methods

	//  Slot: 119
	protected abstract uint GetUINavigationPageType();

	// RVA: 0x4283D68 Offset: 0x4283D68 VA: 0x4283D68 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4283DEC Offset: 0x4283DEC VA: 0x4283DEC Slot: 120
	protected virtual void PlayCG(ResourceID cgResourceID, bool showFuncBtn = true, bool isHas = false) { }

	// RVA: 0x4283EF0 Offset: 0x4283EF0 VA: 0x4283EF0 Slot: 121
	protected virtual void PlaySkinAnimCG(uint Type, ResourceID cgResourceID) { }

	// RVA: 0x4283FD4 Offset: 0x4283FD4 VA: 0x4283FD4
	protected void .ctor() { }

	// RVA: 0x428406C Offset: 0x428406C VA: 0x428406C
	public void <>iFixBaseProxy_OnUIInit() { }
}
