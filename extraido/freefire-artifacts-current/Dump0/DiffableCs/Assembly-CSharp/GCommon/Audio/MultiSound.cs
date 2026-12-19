// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
public abstract class MultiSound : ScriptableObject // TypeDefIndex: 39532
{

	// Fields
	public string[] childSounds; // 0x18
	protected List<ResourceID> m_ChildSounds; // 0x20
	protected int m_LastChoiceGlobal; // 0x28
	protected readonly Dictionary<int, int> m_LastChoiceByEmitter; // 0x30

	// Properties
	public ResourceID DefaultResource { get; }

	// Methods

	// RVA: 0x73294F4 Offset: 0x73294F4 VA: 0x73294F4 Slot: 4
	public virtual void OnLoaded() { }

	// RVA: 0x7329718 Offset: 0x7329718 VA: 0x7329718 Slot: 5
	protected virtual bool IsValid() { }

	// RVA: 0x7329790 Offset: 0x7329790 VA: 0x7329790
	public ResourceID get_DefaultResource() { }

	//  Slot: 6
	public abstract ResourceID ChooseResource(GameObject emitter, bool isLowMemory = false);

	//  Slot: 7
	public abstract void ResetChoice(GameObject emitter);

	// RVA: 0x7329850 Offset: 0x7329850 VA: 0x7329850
	protected ResourceID CheckChoice(int choice, GameObject emitter, bool isLowMemory) { }

	// RVA: 0x7329B68 Offset: 0x7329B68 VA: 0x7329B68
	protected void .ctor() { }
}
