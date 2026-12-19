// Dll : Assembly-CSharp.dll
// Namespace: COW
public abstract class StatedTaggedTriggerDelegator : TriggerDelegator // TypeDefIndex: 13743
{

	// Fields
	private List<int> m_WithinTriggers; // 0x38
	public Action OnEnterState; // 0x40
	public Action OnExitState; // 0x48

	// Properties
	public bool IsInTriggers { get; }

	// Methods

	// RVA: 0x68F6908 Offset: 0x68F6908 VA: 0x68F6908
	public bool get_IsInTriggers() { }

	// RVA: 0x68F6990 Offset: 0x68F6990 VA: 0x68F6990 Slot: 5
	protected override void OnEnterTriggerChecked(Collider other) { }

	// RVA: 0x68F6BA0 Offset: 0x68F6BA0 VA: 0x68F6BA0 Slot: 6
	protected override void OnExitTriggerChecked(Collider other) { }

	// RVA: 0x68F6ADC Offset: 0x68F6ADC VA: 0x68F6ADC
	private void CallActionForCount(Action a, int i) { }

	// RVA: 0x68F6C94 Offset: 0x68F6C94 VA: 0x68F6C94
	public void Clear() { }

	// RVA: 0x68F60A4 Offset: 0x68F60A4 VA: 0x68F60A4
	protected void .ctor() { }

	// RVA: 0x68F6D1C Offset: 0x68F6D1C VA: 0x68F6D1C
	public void <>iFixBaseProxy_OnEnterTriggerChecked(Collider P0) { }

	// RVA: 0x68F6D20 Offset: 0x68F6D20 VA: 0x68F6D20
	public void <>iFixBaseProxy_OnExitTriggerChecked(Collider P0) { }
}
