// Dll : mscorlib.dll
// Namespace: System.Runtime.Serialization
internal static class SerializationEventsCache // TypeDefIndex: 40739
{

	// Fields
	private static readonly ConcurrentDictionary<Type, SerializationEvents> s_cache; // 0x0

	// Methods

	// RVA: 0x8A2ECB4 Offset: 0x8A2ECB4 VA: 0x8A2ECB4
	internal static SerializationEvents GetSerializationEventsForType(Type t) { }

	// RVA: 0x8A2EE2C Offset: 0x8A2EE2C VA: 0x8A2EE2C
	private static void .cctor() { }
}

// Dll : mscorlib.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 40738
{

	// Fields
	public static readonly SerializationEventsCache.<>c <>9; // 0x0
	public static Func<Type, SerializationEvents> <>9__1_0; // 0x8

	// Methods

	// RVA: 0x8A2EEC0 Offset: 0x8A2EEC0 VA: 0x8A2EEC0
	private static void .cctor() { }

	// RVA: 0x8A2EF24 Offset: 0x8A2EF24 VA: 0x8A2EF24
	public void .ctor() { }

	// RVA: 0x8A2EF2C Offset: 0x8A2EF2C VA: 0x8A2EF2C
	internal SerializationEvents <GetSerializationEventsForType>b__1_0(Type type) { }
}
