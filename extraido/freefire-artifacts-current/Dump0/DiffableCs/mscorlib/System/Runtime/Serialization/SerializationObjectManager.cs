// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
public sealed class SerializationObjectManager // TypeDefIndex: 40740
{

	// Fields
	private readonly Dictionary<object, object> _objectSeenTable; // 0x10
	private readonly StreamingContext _context; // 0x18
	private SerializationEventHandler _onSerializedHandler; // 0x28

	// Methods

	// RVA: 0x8A2EF94 Offset: 0x8A2EF94 VA: 0x8A2EF94
	public void .ctor(StreamingContext context) { }

	// RVA: 0x8A2F044 Offset: 0x8A2F044 VA: 0x8A2F044
	public void RegisterObject(object obj) { }

	// RVA: 0x8A2F204 Offset: 0x8A2F204 VA: 0x8A2F204
	public void RaiseOnSerializedEvent() { }

	// RVA: 0x8A2F160 Offset: 0x8A2F160 VA: 0x8A2F160
	private void AddOnSerialized(object obj) { }
}
