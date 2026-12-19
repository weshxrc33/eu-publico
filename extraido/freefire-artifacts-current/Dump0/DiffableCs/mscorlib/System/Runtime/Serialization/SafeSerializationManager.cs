// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
[Serializable]
internal sealed class SafeSerializationManager : IObjectReference, ISerializable // TypeDefIndex: 40756
{

	// Fields
	private IList<object> m_serializedStates; // 0x10
	private SerializationInfo m_savedSerializationInfo; // 0x18
	private object m_realObject; // 0x20
	private RuntimeType m_realType; // 0x28
	[CompilerGenerated]
	private EventHandler<SafeSerializationEventArgs> SerializeObjectState; // 0x30
	private const string RealTypeSerializationName = "CLR_SafeSerializationManager_RealType";

	// Properties
	internal bool IsActive { get; }

	// Methods

	// RVA: 0x8A38124 Offset: 0x8A38124 VA: 0x8A38124
	internal void .ctor() { }

	// RVA: 0x8A3812C Offset: 0x8A3812C VA: 0x8A3812C
	private void .ctor(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A38754 Offset: 0x8A38754 VA: 0x8A38754
	internal bool get_IsActive() { }

	// RVA: 0x8A38764 Offset: 0x8A38764 VA: 0x8A38764
	internal void CompleteSerialization(object serializedObject, SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A38B68 Offset: 0x8A38B68 VA: 0x8A38B68
	internal void CompleteDeserialization(object deserializedObject) { }

	// RVA: 0x8A38F14 Offset: 0x8A38F14 VA: 0x8A38F14 Slot: 5
	private void System.Runtime.Serialization.ISerializable.GetObjectData(SerializationInfo info, StreamingContext context) { }

	// RVA: 0x8A38FF4 Offset: 0x8A38FF4 VA: 0x8A38FF4 Slot: 4
	private object System.Runtime.Serialization.IObjectReference.GetRealObject(StreamingContext context) { }

	[OnDeserialized]
	// RVA: 0x8A3933C Offset: 0x8A3933C VA: 0x8A3933C
	private void OnDeserialized(StreamingContext context) { }
}
