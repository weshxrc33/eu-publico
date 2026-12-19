// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SkillCallObjectConfigManager : SingletonModule<SkillCallObjectConfigManager> // TypeDefIndex: 25051
{

	// Fields
	private CSVAsyncDataMap<uint, SkillCallObject> m_SkillCallObjectDataDict; // 0x18

	// Methods

	// RVA: 0x458F68C Offset: 0x458F68C VA: 0x458F68C Slot: 7
	protected override void OnInit() { }

	// RVA: 0x458F794 Offset: 0x458F794 VA: 0x458F794 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x458F824 Offset: 0x458F824 VA: 0x458F824
	public SkillCallObject GetSkillCallObjectData(uint objectID) { }

	// RVA: 0x458F8E8 Offset: 0x458F8E8 VA: 0x458F8E8
	public void .ctor() { }
}
