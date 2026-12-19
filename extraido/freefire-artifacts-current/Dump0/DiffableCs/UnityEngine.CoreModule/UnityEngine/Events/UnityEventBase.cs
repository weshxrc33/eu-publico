// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Events
[UsedByNativeCode]
[Serializable]
public abstract class UnityEventBase : ISerializationCallbackReceiver // TypeDefIndex: 42522
{

	// Fields
	private InvokableCallList m_Calls; // 0x10
	[SerializeField]
	[FormerlySerializedAs("m_PersistentListeners")]
	private PersistentCallGroup m_PersistentCalls; // 0x18
	private bool m_CallsDirty; // 0x20

	// Methods

	// RVA: 0x8DB2B98 Offset: 0x8DB2B98 VA: 0x8DB2B98
	protected void .ctor() { }

	// RVA: 0x8DB2CB4 Offset: 0x8DB2CB4 VA: 0x8DB2CB4 Slot: 4
	private void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	// RVA: 0x8DB2D1C Offset: 0x8DB2D1C VA: 0x8DB2D1C Slot: 5
	private void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	//  Slot: 6
	protected abstract MethodInfo FindMethod_Impl(string name, Type targetObjType);

	//  Slot: 7
	internal abstract BaseInvokableCall GetDelegate(object target, MethodInfo theFunction);

	// RVA: 0x8DB17C0 Offset: 0x8DB17C0 VA: 0x8DB17C0
	internal MethodInfo FindMethod(PersistentCall call) { }

	// RVA: 0x8DB2D50 Offset: 0x8DB2D50 VA: 0x8DB2D50
	internal MethodInfo FindMethod(string name, Type listenerType, PersistentListenerMode mode, Type argumentType) { }

	// RVA: 0x8DB32A8 Offset: 0x8DB32A8 VA: 0x8DB32A8
	public int GetPersistentEventCount() { }

	// RVA: 0x8DB32F8 Offset: 0x8DB32F8 VA: 0x8DB32F8
	public Object GetPersistentTarget(int index) { }

	// RVA: 0x8DB336C Offset: 0x8DB336C VA: 0x8DB336C
	public string GetPersistentMethodName(int index) { }

	// RVA: 0x8DB2CE8 Offset: 0x8DB2CE8 VA: 0x8DB2CE8
	private void DirtyPersistentCalls() { }

	// RVA: 0x8DB342C Offset: 0x8DB342C VA: 0x8DB342C
	private void RebuildPersistentCallsIfNeeded() { }

	// RVA: 0x8DB3474 Offset: 0x8DB3474 VA: 0x8DB3474
	protected void AddListener(object targetObj, MethodInfo method) { }

	// RVA: 0x8DB34D4 Offset: 0x8DB34D4 VA: 0x8DB34D4
	internal void AddCall(BaseInvokableCall call) { }

	// RVA: 0x8DB34EC Offset: 0x8DB34EC VA: 0x8DB34EC
	protected void RemoveListener(object targetObj, MethodInfo method) { }

	// RVA: 0x8DB3504 Offset: 0x8DB3504 VA: 0x8DB3504
	internal List<BaseInvokableCall> PrepareInvoke() { }

	// RVA: 0x8DB3550 Offset: 0x8DB3550 VA: 0x8DB3550 Slot: 3
	public override string ToString() { }

	// RVA: 0x8DB35F4 Offset: 0x8DB35F4 VA: 0x8DB35F4
	public static MethodInfo GetValidMethodInfo(object obj, string functionName, Type[] argumentTypes) { }

	// RVA: 0x8DB309C Offset: 0x8DB309C VA: 0x8DB309C
	public static MethodInfo GetValidMethodInfo(Type objectType, string functionName, Type[] argumentTypes) { }
}
