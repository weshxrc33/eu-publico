// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Events
internal class InvokableCallList // TypeDefIndex: 42521
{

	// Fields
	private readonly List<BaseInvokableCall> m_PersistentCalls; // 0x10
	private readonly List<BaseInvokableCall> m_RuntimeCalls; // 0x18
	private List<BaseInvokableCall> m_ExecutingCalls; // 0x20
	private bool m_NeedsUpdate; // 0x28

	// Methods

	// RVA: 0x8DB240C Offset: 0x8DB240C VA: 0x8DB240C
	public void AddPersistentInvokableCall(BaseInvokableCall call) { }

	// RVA: 0x8DB2530 Offset: 0x8DB2530 VA: 0x8DB2530
	public void AddListener(BaseInvokableCall call) { }

	// RVA: 0x8DB2614 Offset: 0x8DB2614 VA: 0x8DB2614
	public void RemoveListener(object targetObj, MethodInfo method) { }

	// RVA: 0x8DB2934 Offset: 0x8DB2934 VA: 0x8DB2934
	public void ClearPersistent() { }

	// RVA: 0x8DB2A00 Offset: 0x8DB2A00 VA: 0x8DB2A00
	public List<BaseInvokableCall> PrepareInvoke() { }

	// RVA: 0x8DB2ABC Offset: 0x8DB2ABC VA: 0x8DB2ABC
	public void .ctor() { }
}
