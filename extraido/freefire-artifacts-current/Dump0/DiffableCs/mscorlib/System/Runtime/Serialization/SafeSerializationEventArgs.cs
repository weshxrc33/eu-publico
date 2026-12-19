// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
public sealed class SafeSerializationEventArgs : EventArgs // TypeDefIndex: 40754
{

	// Fields
	private StreamingContext m_streamingContext; // 0x10
	private List<object> m_serializedStates; // 0x20

	// Properties
	internal IList<object> SerializedStates { get; }

	// Methods

	// RVA: 0x8A38044 Offset: 0x8A38044 VA: 0x8A38044
	internal void .ctor(StreamingContext streamingContext) { }

	// RVA: 0x8A3811C Offset: 0x8A3811C VA: 0x8A3811C
	internal IList<object> get_SerializedStates() { }
}
