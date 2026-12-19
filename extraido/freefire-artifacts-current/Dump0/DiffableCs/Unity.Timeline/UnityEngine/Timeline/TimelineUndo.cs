// Dll : Unity.Timeline.dll
// Namespace: UnityEngine.Timeline
internal static class TimelineUndo // TypeDefIndex: 43690
{

	// Properties
	internal static bool undoEnabled { get; }

	// Methods

	// RVA: 0x8D04654 Offset: 0x8D04654 VA: 0x8D04654
	internal static bool get_undoEnabled() { }

	// RVA: 0x8D0465C Offset: 0x8D0465C VA: 0x8D0465C
	public static void PushDestroyUndo(TimelineAsset timeline, Object thingToDirty, Object objectToDestroy) { }

	[Conditional("UNITY_EDITOR")]
	// RVA: 0x8D0472C Offset: 0x8D0472C VA: 0x8D0472C
	public static void PushUndo(Object[] thingsToDirty, string operation) { }

	[Conditional("UNITY_EDITOR")]
	// RVA: 0x8D04730 Offset: 0x8D04730 VA: 0x8D04730
	public static void PushUndo(Object thingToDirty, string operation) { }

	[Conditional("UNITY_EDITOR")]
	// RVA: 0x8D04734 Offset: 0x8D04734 VA: 0x8D04734
	public static void RegisterCreatedObjectUndo(Object thingCreated, string operation) { }

	// RVA: 0x8D04738 Offset: 0x8D04738 VA: 0x8D04738
	internal static string UndoName(string name) { }
}
