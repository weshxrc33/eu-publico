// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
[ComVisible(true)]
[IsReadOnly]
[Serializable]
public struct StreamingContext // TypeDefIndex: 40764
{

	// Fields
	internal readonly object m_additionalContext; // 0x0
	internal readonly StreamingContextStates m_state; // 0x8

	// Properties
	public StreamingContextStates State { get; }

	// Methods

	// RVA: 0x8A3B488 Offset: 0x8A3B488 VA: 0x8A3B488
	public void .ctor(StreamingContextStates state) { }

	// RVA: 0x8A3B498 Offset: 0x8A3B498 VA: 0x8A3B498
	public void .ctor(StreamingContextStates state, object additional) { }

	// RVA: 0x8A3B4C8 Offset: 0x8A3B4C8 VA: 0x8A3B4C8 Slot: 0
	public override bool Equals(object obj) { }

	// RVA: 0x8A3B5AC Offset: 0x8A3B5AC VA: 0x8A3B5AC Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8A3B5BC Offset: 0x8A3B5BC VA: 0x8A3B5BC
	public StreamingContextStates get_State() { }
}
