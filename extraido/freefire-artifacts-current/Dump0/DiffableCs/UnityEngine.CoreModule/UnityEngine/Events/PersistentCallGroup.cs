// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Events
[Serializable]
internal class PersistentCallGroup // TypeDefIndex: 42520
{

	// Fields
	[FormerlySerializedAs("m_Listeners")]
	[SerializeField]
	private List<PersistentCall> m_Calls; // 0x10

	// Properties
	public int Count { get; }

	// Methods

	// RVA: 0x8DB20D0 Offset: 0x8DB20D0 VA: 0x8DB20D0
	public void .ctor() { }

	// RVA: 0x8DB215C Offset: 0x8DB215C VA: 0x8DB215C
	public int get_Count() { }

	// RVA: 0x8DB21A8 Offset: 0x8DB21A8 VA: 0x8DB21A8
	public PersistentCall GetListener(int index) { }

	// RVA: 0x8DB220C Offset: 0x8DB220C VA: 0x8DB220C
	public void Initialize(InvokableCallList invokableList, UnityEventBase unityEventBase) { }
}
