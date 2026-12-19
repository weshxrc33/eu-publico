// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Playables
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
[NativeHeader("Runtime/Director/Core/HPlayableOutput.h")]
[NativeHeader("Runtime/Export/Director/PlayableOutputHandle.bindings.h")]
[UsedByNativeCode]
public struct PlayableOutputHandle : IEquatable<PlayableOutputHandle> // TypeDefIndex: 42811
{

	// Fields
	internal IntPtr m_Handle; // 0x0
	internal uint m_Version; // 0x8
	private static readonly PlayableOutputHandle m_Null; // 0x0

	// Properties
	public static PlayableOutputHandle Null { get; }

	// Methods

	// RVA: 0x8DC90EC Offset: 0x8DC90EC VA: 0x8DC90EC
	public static PlayableOutputHandle get_Null() { }

	[VisibleToOtherModules]
	// RVA: -1 Offset: -1
	internal bool IsPlayableOutputOfType<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7987298 Offset: 0x7987298 VA: 0x7987298
	|-PlayableOutputHandle.IsPlayableOutputOfType<AnimationPlayableOutput>
	|
	|-RVA: 0x7987380 Offset: 0x7987380 VA: 0x7987380
	|-PlayableOutputHandle.IsPlayableOutputOfType<AudioPlayableOutput>
	|
	|-RVA: 0x7987468 Offset: 0x7987468 VA: 0x7987468
	|-PlayableOutputHandle.IsPlayableOutputOfType<ScriptPlayableOutput>
	|
	|-RVA: 0x7987550 Offset: 0x7987550 VA: 0x7987550
	|-PlayableOutputHandle.IsPlayableOutputOfType<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8DC9168 Offset: 0x8DC9168 VA: 0x8DC9168 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8DC8F80 Offset: 0x8DC8F80 VA: 0x8DC8F80
	public static bool op_Equality(PlayableOutputHandle lhs, PlayableOutputHandle rhs) { }

	// RVA: 0x8DC9210 Offset: 0x8DC9210 VA: 0x8DC9210 Slot: 0
	public override bool Equals(object p) { }

	// RVA: 0x8DC9318 Offset: 0x8DC9318 VA: 0x8DC9318 Slot: 4
	public bool Equals(PlayableOutputHandle other) { }

	// RVA: 0x8DC91DC Offset: 0x8DC91DC VA: 0x8DC91DC
	internal static bool CompareVersion(PlayableOutputHandle lhs, PlayableOutputHandle rhs) { }

	[VisibleToOtherModules]
	// RVA: 0x8DC9430 Offset: 0x8DC9430 VA: 0x8DC9430
	internal bool IsValid() { }

	[FreeFunction("PlayableOutputHandleBindings::GetPlayableOutputType", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC95D8 Offset: 0x8DC95D8 VA: 0x8DC95D8
	internal Type GetPlayableOutputType() { }

	[FreeFunction("PlayableOutputHandleBindings::GetReferenceObject", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC9780 Offset: 0x8DC9780 VA: 0x8DC9780
	internal Object GetReferenceObject() { }

	[FreeFunction("PlayableOutputHandleBindings::SetReferenceObject", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC9928 Offset: 0x8DC9928 VA: 0x8DC9928
	internal void SetReferenceObject(Object target) { }

	[FreeFunction("PlayableOutputHandleBindings::SetUserData", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC9AFC Offset: 0x8DC9AFC VA: 0x8DC9AFC
	internal void SetUserData(Object target) { }

	[FreeFunction("PlayableOutputHandleBindings::GetSourcePlayable", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC9CD0 Offset: 0x8DC9CD0 VA: 0x8DC9CD0
	internal PlayableHandle GetSourcePlayable() { }

	[FreeFunction("PlayableOutputHandleBindings::SetSourcePlayable", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC9EA4 Offset: 0x8DC9EA4 VA: 0x8DC9EA4
	internal void SetSourcePlayable(PlayableHandle target, int port) { }

	[FreeFunction("PlayableOutputHandleBindings::GetSourceOutputPort", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DCA080 Offset: 0x8DCA080 VA: 0x8DCA080
	internal int GetSourceOutputPort() { }

	[FreeFunction("PlayableOutputHandleBindings::SetWeight", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DCA228 Offset: 0x8DCA228 VA: 0x8DCA228
	internal void SetWeight(float weight) { }

	[FreeFunction("PlayableOutputHandleBindings::PushNotification", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DCA3E4 Offset: 0x8DCA3E4 VA: 0x8DCA3E4
	internal void PushNotification(PlayableHandle origin, INotification notification, object context) { }

	[FreeFunction("PlayableOutputHandleBindings::AddNotificationReceiver", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DCA5F4 Offset: 0x8DCA5F4 VA: 0x8DCA5F4
	internal void AddNotificationReceiver(INotificationReceiver receiver) { }

	// RVA: 0x8DCA7C8 Offset: 0x8DCA7C8 VA: 0x8DCA7C8
	private static void .cctor() { }

	// RVA: 0x8DC94DC Offset: 0x8DC94DC VA: 0x8DC94DC
	private static bool IsValid_Injected(ref PlayableOutputHandle _unity_self) { }

	// RVA: 0x8DC9684 Offset: 0x8DC9684 VA: 0x8DC9684
	private static Type GetPlayableOutputType_Injected(ref PlayableOutputHandle _unity_self) { }

	// RVA: 0x8DC982C Offset: 0x8DC982C VA: 0x8DC982C
	private static Object GetReferenceObject_Injected(ref PlayableOutputHandle _unity_self) { }

	// RVA: 0x8DC99E0 Offset: 0x8DC99E0 VA: 0x8DC99E0
	private static void SetReferenceObject_Injected(ref PlayableOutputHandle _unity_self, Object target) { }

	// RVA: 0x8DC9BB4 Offset: 0x8DC9BB4 VA: 0x8DC9BB4
	private static void SetUserData_Injected(ref PlayableOutputHandle _unity_self, Object target) { }

	// RVA: 0x8DC9D88 Offset: 0x8DC9D88 VA: 0x8DC9D88
	private static void GetSourcePlayable_Injected(ref PlayableOutputHandle _unity_self, out PlayableHandle ret) { }

	// RVA: 0x8DC9F5C Offset: 0x8DC9F5C VA: 0x8DC9F5C
	private static void SetSourcePlayable_Injected(ref PlayableOutputHandle _unity_self, ref PlayableHandle target, int port) { }

	// RVA: 0x8DCA12C Offset: 0x8DCA12C VA: 0x8DCA12C
	private static int GetSourceOutputPort_Injected(ref PlayableOutputHandle _unity_self) { }

	// RVA: 0x8DCA2D4 Offset: 0x8DCA2D4 VA: 0x8DCA2D4
	private static void SetWeight_Injected(ref PlayableOutputHandle _unity_self, float weight) { }

	// RVA: 0x8DCA4AC Offset: 0x8DCA4AC VA: 0x8DCA4AC
	private static void PushNotification_Injected(ref PlayableOutputHandle _unity_self, ref PlayableHandle origin, INotification notification, object context) { }

	// RVA: 0x8DCA6AC Offset: 0x8DCA6AC VA: 0x8DCA6AC
	private static void AddNotificationReceiver_Injected(ref PlayableOutputHandle _unity_self, INotificationReceiver receiver) { }
}
