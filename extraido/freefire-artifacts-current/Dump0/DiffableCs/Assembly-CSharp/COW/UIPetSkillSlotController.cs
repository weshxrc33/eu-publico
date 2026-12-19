// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIPetSkillSlotController : UIBaseController // TypeDefIndex: 22974
{

	// Fields
	private uint m_PetSkillID; // 0xAC
	private bool m_IsEmpty; // 0xB0
	private UIPetSkillSlotView m_View; // 0xB8
	private Color m_Gray; // 0xC0
	private UIModelPet m_ModelPet; // 0xD0
	private UIModelLoadout m_ModelLoadout; // 0xD8

	// Methods

	// RVA: 0x3D573B4 Offset: 0x3D573B4 VA: 0x3D573B4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D57678 Offset: 0x3D57678 VA: 0x3D57678
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D57724 Offset: 0x3D57724 VA: 0x3D57724
	public void SetData(uint skillID, bool forceShowIcon = false) { }

	// RVA: 0x3D57970 Offset: 0x3D57970 VA: 0x3D57970
	public void InitState() { }

	// RVA: 0x3D57A0C Offset: 0x3D57A0C VA: 0x3D57A0C
	private void SetSkillIcon(uint skillId) { }

	// RVA: 0x3D57C50 Offset: 0x3D57C50 VA: 0x3D57C50
	private void OnSlotClick() { }

	// RVA: 0x3D57E24 Offset: 0x3D57E24 VA: 0x3D57E24
	public void AddSlotClick(Action action, bool needToClear = false) { }

	// RVA: 0x3D57FC8 Offset: 0x3D57FC8 VA: 0x3D57FC8
	public void .ctor() { }

	// RVA: 0x3D58068 Offset: 0x3D58068 VA: 0x3D58068
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 22973
{

	// Fields
	public Action action; // 0x10

	// Methods

	// RVA: 0x3D57FC0 Offset: 0x3D57FC0 VA: 0x3D57FC0
	public void .ctor() { }

	// RVA: 0x3D58070 Offset: 0x3D58070 VA: 0x3D58070
	internal void <AddSlotClick>b__0() { }
}
