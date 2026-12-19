// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
[ComVisible(true)]
public class ObjectManager // TypeDefIndex: 40746
{

	// Fields
	private DeserializationEventHandler m_onDeserializationHandler; // 0x10
	private SerializationEventHandler m_onDeserializedHandler; // 0x18
	internal ObjectHolder[] m_objects; // 0x20
	internal object m_topObject; // 0x28
	internal ObjectHolderList m_specialFixupObjects; // 0x30
	internal long m_fixupCount; // 0x38
	internal ISurrogateSelector m_selector; // 0x40
	internal StreamingContext m_context; // 0x48

	// Properties
	internal object TopObject { get; set; }
	internal ObjectHolderList SpecialFixupObjects { get; }

	// Methods

	// RVA: 0x8A32BC8 Offset: 0x8A32BC8 VA: 0x8A32BC8
	internal void .ctor(ISurrogateSelector selector, StreamingContext context, bool checkSecurity, bool isCrossAppDomain) { }

	// RVA: 0x8A32C6C Offset: 0x8A32C6C VA: 0x8A32C6C
	private bool CanCallGetType(object obj) { }

	// RVA: 0x8A32C74 Offset: 0x8A32C74 VA: 0x8A32C74
	internal void set_TopObject(object value) { }

	// RVA: 0x8A32C7C Offset: 0x8A32C7C VA: 0x8A32C7C
	internal object get_TopObject() { }

	// RVA: 0x8A32C84 Offset: 0x8A32C84 VA: 0x8A32C84
	internal ObjectHolderList get_SpecialFixupObjects() { }

	// RVA: 0x8A32DD8 Offset: 0x8A32DD8 VA: 0x8A32DD8
	internal ObjectHolder FindObjectHolder(long objectID) { }

	// RVA: 0x8A32E40 Offset: 0x8A32E40 VA: 0x8A32E40
	internal ObjectHolder FindOrCreateObjectHolder(long objectID) { }

	// RVA: 0x8A32F58 Offset: 0x8A32F58 VA: 0x8A32F58
	private void AddObjectHolder(ObjectHolder holder) { }

	// RVA: 0x8A33080 Offset: 0x8A33080 VA: 0x8A33080
	private bool GetCompletionInfo(FixupHolder fixup, out ObjectHolder holder, out object member, bool bThrowIfMissing) { }

	// RVA: 0x8A334C0 Offset: 0x8A334C0 VA: 0x8A334C0
	private void FixupSpecialObject(ObjectHolder holder) { }

	// RVA: 0x8A346F4 Offset: 0x8A346F4 VA: 0x8A346F4
	private bool ResolveObjectReference(ObjectHolder holder) { }

	// RVA: 0x8A33D44 Offset: 0x8A33D44 VA: 0x8A33D44
	private bool DoValueTypeFixup(FieldInfo memberToFix, ObjectHolder holder, object value) { }

	// RVA: 0x8A349A4 Offset: 0x8A349A4 VA: 0x8A349A4
	internal void CompleteObject(ObjectHolder holder, bool bObjectFullyComplete) { }

	// RVA: 0x8A3440C Offset: 0x8A3440C VA: 0x8A3440C
	private void DoNewlyRegisteredObjectFixups(ObjectHolder holder) { }

	// RVA: 0x8A354B4 Offset: 0x8A354B4 VA: 0x8A354B4 Slot: 4
	public virtual object GetObject(long objectID) { }

	// RVA: 0x8A355A8 Offset: 0x8A355A8 VA: 0x8A355A8
	internal void RegisterString(string obj, long objectID, SerializationInfo info, long idOfContainingObj, MemberInfo member) { }

	// RVA: 0x8A357D8 Offset: 0x8A357D8 VA: 0x8A357D8
	public void RegisterObject(object obj, long objectID, SerializationInfo info, long idOfContainingObj, MemberInfo member, int[] arrayIndex) { }

	// RVA: 0x8A33A50 Offset: 0x8A33A50 VA: 0x8A33A50
	internal void CompleteISerializableObject(object obj, SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A362F8 Offset: 0x8A362F8 VA: 0x8A362F8
	internal static RuntimeConstructorInfo GetConstructor(RuntimeType t) { }

	// RVA: 0x8A3642C Offset: 0x8A3642C VA: 0x8A3642C Slot: 5
	public virtual void DoFixups() { }

	// RVA: 0x8A36AC4 Offset: 0x8A36AC4 VA: 0x8A36AC4
	private void RegisterFixup(FixupHolder fixup, long objectToBeFixed, long objectRequired) { }

	// RVA: 0x8A36DFC Offset: 0x8A36DFC VA: 0x8A36DFC Slot: 6
	public virtual void RecordFixup(long objectToBeFixed, MemberInfo member, long objectRequired) { }

	// RVA: 0x8A370FC Offset: 0x8A370FC VA: 0x8A370FC Slot: 7
	public virtual void RecordDelayedFixup(long objectToBeFixed, string memberName, long objectRequired) { }

	// RVA: 0x8A3726C Offset: 0x8A3726C VA: 0x8A3726C Slot: 8
	public virtual void RecordArrayElementFixup(long arrayToBeFixed, int[] indices, long objectRequired) { }

	// RVA: 0x8A373DC Offset: 0x8A373DC VA: 0x8A373DC Slot: 9
	public virtual void RaiseDeserializationEvent() { }

	// RVA: 0x8A37438 Offset: 0x8A37438 VA: 0x8A37438 Slot: 10
	internal virtual void AddOnDeserialization(DeserializationEventHandler handler) { }

	// RVA: 0x8A374EC Offset: 0x8A374EC VA: 0x8A374EC Slot: 11
	internal virtual void AddOnDeserialized(object obj) { }

	// RVA: 0x8A37590 Offset: 0x8A37590 VA: 0x8A37590 Slot: 12
	internal virtual void RaiseOnDeserializedEvent(object obj) { }

	// RVA: 0x8A37624 Offset: 0x8A37624 VA: 0x8A37624
	public void RaiseOnDeserializingEvent(object obj) { }
}
