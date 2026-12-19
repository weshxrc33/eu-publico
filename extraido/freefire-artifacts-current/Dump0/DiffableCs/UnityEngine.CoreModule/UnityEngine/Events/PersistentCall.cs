// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Events
[Serializable]
internal class PersistentCall : ISerializationCallbackReceiver // TypeDefIndex: 42519
{

	// Fields
	[SerializeField]
	[FormerlySerializedAs("instance")]
	private Object m_Target; // 0x10
	[SerializeField]
	private string m_TargetAssemblyTypeName; // 0x18
	[FormerlySerializedAs("methodName")]
	[SerializeField]
	private string m_MethodName; // 0x20
	[FormerlySerializedAs("mode")]
	[SerializeField]
	private PersistentListenerMode m_Mode; // 0x28
	[FormerlySerializedAs("arguments")]
	[SerializeField]
	private ArgumentCache m_Arguments; // 0x30
	[SerializeField]
	[FormerlySerializedAs("m_Enabled")]
	[FormerlySerializedAs("enabled")]
	private UnityEventCallState m_CallState; // 0x38

	// Properties
	public Object target { get; }
	public string targetAssemblyTypeName { get; }
	public string methodName { get; }
	public PersistentListenerMode mode { get; }
	public ArgumentCache arguments { get; }

	// Methods

	// RVA: 0x8DB11D0 Offset: 0x8DB11D0 VA: 0x8DB11D0
	public Object get_target() { }

	// RVA: 0x8DB11D8 Offset: 0x8DB11D8 VA: 0x8DB11D8
	public string get_targetAssemblyTypeName() { }

	// RVA: 0x8DB1360 Offset: 0x8DB1360 VA: 0x8DB1360
	public string get_methodName() { }

	// RVA: 0x8DB1368 Offset: 0x8DB1368 VA: 0x8DB1368
	public PersistentListenerMode get_mode() { }

	// RVA: 0x8DB1370 Offset: 0x8DB1370 VA: 0x8DB1370
	public ArgumentCache get_arguments() { }

	// RVA: 0x8DB1378 Offset: 0x8DB1378 VA: 0x8DB1378
	public bool IsValid() { }

	// RVA: 0x8DB13C4 Offset: 0x8DB13C4 VA: 0x8DB13C4
	public BaseInvokableCall GetRuntimeCall(UnityEventBase theEvent) { }

	// RVA: 0x8DB1A88 Offset: 0x8DB1A88 VA: 0x8DB1A88
	private static BaseInvokableCall GetObjectCall(Object target, MethodInfo method, ArgumentCache arguments) { }

	// RVA: 0x8DB1FEC Offset: 0x8DB1FEC VA: 0x8DB1FEC Slot: 4
	public void OnBeforeSerialize() { }

	// RVA: 0x8DB201C Offset: 0x8DB201C VA: 0x8DB201C Slot: 5
	public void OnAfterDeserialize() { }

	// RVA: 0x8DB204C Offset: 0x8DB204C VA: 0x8DB204C
	public void .ctor() { }
}
