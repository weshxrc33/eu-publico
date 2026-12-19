// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ConditionActionManager // TypeDefIndex: 38861
{

	// Fields
	private ObjectPool<ConditionAction> m_conditionActionPool; // 0x10
	private List<ConditionAction> m_condtionActions; // 0x18

	// Methods

	// RVA: 0x7174E3C Offset: 0x7174E3C VA: 0x7174E3C
	public void .ctor() { }

	// RVA: 0x7174F1C Offset: 0x7174F1C VA: 0x7174F1C
	public ConditionAction Add() { }

	// RVA: 0x7175010 Offset: 0x7175010 VA: 0x7175010
	public void CancelConditionAction(int guid) { }

	// RVA: 0x71750D8 Offset: 0x71750D8 VA: 0x71750D8
	public void RunOneFrame() { }

	// RVA: 0x7175204 Offset: 0x7175204 VA: 0x7175204
	public void Clear() { }
}
