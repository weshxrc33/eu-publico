// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Playables
[NativeHeader("Runtime/Director/Core/HPlayableGraph.h")]
[UsedByNativeCode]
[NativeHeader("Runtime/Export/Director/PlayableHandle.bindings.h")]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
public struct PlayableHandle : IEquatable<PlayableHandle> // TypeDefIndex: 42808
{

	// Fields
	internal IntPtr m_Handle; // 0x0
	internal uint m_Version; // 0x8
	private static readonly PlayableHandle m_Null; // 0x0

	// Properties
	public static PlayableHandle Null { get; }

	// Methods

	// RVA: -1 Offset: -1
	internal T GetObject<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7983E1C Offset: 0x7983E1C VA: 0x7983E1C
	|-PlayableHandle.GetObject<object>
	*/

	[VisibleToOtherModules]
	// RVA: -1 Offset: -1
	internal bool IsPlayableOfType<T>() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7983F74 Offset: 0x7983F74 VA: 0x7983F74
	|-PlayableHandle.IsPlayableOfType<AnimationClipPlayable>
	|
	|-RVA: 0x798405C Offset: 0x798405C VA: 0x798405C
	|-PlayableHandle.IsPlayableOfType<AnimationLayerMixerPlayable>
	|
	|-RVA: 0x7984144 Offset: 0x7984144 VA: 0x7984144
	|-PlayableHandle.IsPlayableOfType<AnimationMixerPlayable>
	|
	|-RVA: 0x798422C Offset: 0x798422C VA: 0x798422C
	|-PlayableHandle.IsPlayableOfType<AnimationMotionXToDeltaPlayable>
	|
	|-RVA: 0x7984314 Offset: 0x7984314 VA: 0x7984314
	|-PlayableHandle.IsPlayableOfType<AnimationOffsetPlayable>
	|
	|-RVA: 0x79843FC Offset: 0x79843FC VA: 0x79843FC
	|-PlayableHandle.IsPlayableOfType<AnimationPosePlayable>
	|
	|-RVA: 0x79844E4 Offset: 0x79844E4 VA: 0x79844E4
	|-PlayableHandle.IsPlayableOfType<AnimationRemoveScalePlayable>
	|
	|-RVA: 0x79845CC Offset: 0x79845CC VA: 0x79845CC
	|-PlayableHandle.IsPlayableOfType<AnimationScriptPlayable>
	|
	|-RVA: 0x79846B4 Offset: 0x79846B4 VA: 0x79846B4
	|-PlayableHandle.IsPlayableOfType<AnimatorControllerPlayable>
	|
	|-RVA: 0x798479C Offset: 0x798479C VA: 0x798479C
	|-PlayableHandle.IsPlayableOfType<AudioClipPlayable>
	|
	|-RVA: 0x7984884 Offset: 0x7984884 VA: 0x7984884
	|-PlayableHandle.IsPlayableOfType<AudioMixerPlayable>
	|
	|-RVA: 0x798496C Offset: 0x798496C VA: 0x798496C
	|-PlayableHandle.IsPlayableOfType<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x8DC2EE4 Offset: 0x8DC2EE4 VA: 0x8DC2EE4
	public static PlayableHandle get_Null() { }

	// RVA: 0x8DC53DC Offset: 0x8DC53DC VA: 0x8DC53DC
	internal Playable GetInput(int inputPort) { }

	// RVA: 0x8DC55AC Offset: 0x8DC55AC VA: 0x8DC55AC
	internal bool SetInputWeight(int inputIndex, float weight) { }

	// RVA: 0x8DC5860 Offset: 0x8DC5860 VA: 0x8DC5860
	internal float GetInputWeight(int inputIndex) { }

	// RVA: 0x8DC5A8C Offset: 0x8DC5A8C VA: 0x8DC5A8C
	internal void Destroy() { }

	// RVA: 0x8DC2D78 Offset: 0x8DC2D78 VA: 0x8DC2D78
	public static bool op_Equality(PlayableHandle x, PlayableHandle y) { }

	// RVA: 0x8DC5CB0 Offset: 0x8DC5CB0 VA: 0x8DC5CB0 Slot: 0
	public override bool Equals(object p) { }

	// RVA: 0x8DC5DB8 Offset: 0x8DC5DB8 VA: 0x8DC5DB8 Slot: 4
	public bool Equals(PlayableHandle other) { }

	// RVA: 0x8DC5ED0 Offset: 0x8DC5ED0 VA: 0x8DC5ED0 Slot: 2
	public override int GetHashCode() { }

	// RVA: 0x8DC5C7C Offset: 0x8DC5C7C VA: 0x8DC5C7C
	internal static bool CompareVersion(PlayableHandle lhs, PlayableHandle rhs) { }

	// RVA: 0x8DC571C Offset: 0x8DC571C VA: 0x8DC571C
	internal bool CheckInputBounds(int inputIndex) { }

	// RVA: 0x8DC5F44 Offset: 0x8DC5F44 VA: 0x8DC5F44
	internal bool CheckInputBounds(int inputIndex, bool acceptAny) { }

	[VisibleToOtherModules]
	// RVA: 0x8DC6314 Offset: 0x8DC6314 VA: 0x8DC6314
	internal bool IsValid() { }

	[VisibleToOtherModules]
	[FreeFunction("PlayableHandleBindings::GetPlayableType", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC2BA8 Offset: 0x8DC2BA8 VA: 0x8DC2BA8
	internal Type GetPlayableType() { }

	[VisibleToOtherModules]
	[FreeFunction("PlayableHandleBindings::SetScriptInstance", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC65B8 Offset: 0x8DC65B8 VA: 0x8DC65B8
	internal void SetScriptInstance(object scriptInstance) { }

	[FreeFunction("PlayableHandleBindings::GetPlayState", HasExplicitThis = true, ThrowsException = true)]
	[VisibleToOtherModules]
	// RVA: 0x8DC678C Offset: 0x8DC678C VA: 0x8DC678C
	internal PlayState GetPlayState() { }

	[VisibleToOtherModules]
	[FreeFunction("PlayableHandleBindings::Play", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC6934 Offset: 0x8DC6934 VA: 0x8DC6934
	internal void Play() { }

	[VisibleToOtherModules]
	[FreeFunction("PlayableHandleBindings::Pause", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC6ADC Offset: 0x8DC6ADC VA: 0x8DC6ADC
	internal void Pause() { }

	[VisibleToOtherModules]
	[FreeFunction("PlayableHandleBindings::GetSpeed", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC6C84 Offset: 0x8DC6C84 VA: 0x8DC6C84
	internal double GetSpeed() { }

	[VisibleToOtherModules]
	[FreeFunction("PlayableHandleBindings::SetSpeed", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC6E2C Offset: 0x8DC6E2C VA: 0x8DC6E2C
	internal void SetSpeed(double value) { }

	[FreeFunction("PlayableHandleBindings::GetTime", HasExplicitThis = true, ThrowsException = true)]
	[VisibleToOtherModules]
	// RVA: 0x8DC6FE8 Offset: 0x8DC6FE8 VA: 0x8DC6FE8
	internal double GetTime() { }

	[VisibleToOtherModules]
	[FreeFunction("PlayableHandleBindings::SetTime", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC7190 Offset: 0x8DC7190 VA: 0x8DC7190
	internal void SetTime(double value) { }

	[VisibleToOtherModules]
	[FreeFunction("PlayableHandleBindings::IsDone", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC734C Offset: 0x8DC734C VA: 0x8DC734C
	internal bool IsDone() { }

	[FreeFunction("PlayableHandleBindings::SetDone", HasExplicitThis = true, ThrowsException = true)]
	[VisibleToOtherModules]
	// RVA: 0x8DC74F4 Offset: 0x8DC74F4 VA: 0x8DC74F4
	internal void SetDone(bool value) { }

	[VisibleToOtherModules]
	[FreeFunction("PlayableHandleBindings::GetDuration", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC76C8 Offset: 0x8DC76C8 VA: 0x8DC76C8
	internal double GetDuration() { }

	[FreeFunction("PlayableHandleBindings::SetDuration", HasExplicitThis = true, ThrowsException = true)]
	[VisibleToOtherModules]
	// RVA: 0x8DC7870 Offset: 0x8DC7870 VA: 0x8DC7870
	internal void SetDuration(double value) { }

	[FreeFunction("PlayableHandleBindings::SetPropagateSetTime", HasExplicitThis = true, ThrowsException = true)]
	[VisibleToOtherModules]
	// RVA: 0x8DC7A2C Offset: 0x8DC7A2C VA: 0x8DC7A2C
	internal void SetPropagateSetTime(bool value) { }

	[VisibleToOtherModules]
	[FreeFunction("PlayableHandleBindings::GetGraph", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC5BBC Offset: 0x8DC5BBC VA: 0x8DC5BBC
	internal PlayableGraph GetGraph() { }

	[VisibleToOtherModules]
	[FreeFunction("PlayableHandleBindings::GetInputCount", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC624C Offset: 0x8DC624C VA: 0x8DC624C
	internal int GetInputCount() { }

	[VisibleToOtherModules]
	[FreeFunction("PlayableHandleBindings::SetInputCount", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC7E18 Offset: 0x8DC7E18 VA: 0x8DC7E18
	internal void SetInputCount(int value) { }

	[VisibleToOtherModules]
	[FreeFunction("PlayableHandleBindings::SetInputWeight", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC7FEC Offset: 0x8DC7FEC VA: 0x8DC7FEC
	internal void SetInputWeight(PlayableHandle input, float weight) { }

	[FreeFunction("PlayableHandleBindings::GetPreviousTime", HasExplicitThis = true, ThrowsException = true)]
	[VisibleToOtherModules]
	// RVA: 0x8DC81E4 Offset: 0x8DC81E4 VA: 0x8DC81E4
	internal double GetPreviousTime() { }

	[FreeFunction("PlayableHandleBindings::SetTraversalMode", HasExplicitThis = true, ThrowsException = true)]
	[VisibleToOtherModules]
	// RVA: 0x8DC838C Offset: 0x8DC838C VA: 0x8DC838C
	internal void SetTraversalMode(PlayableTraversalMode mode) { }

	[VisibleToOtherModules]
	[FreeFunction("PlayableHandleBindings::GetTimeWrapMode", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC8560 Offset: 0x8DC8560 VA: 0x8DC8560
	internal DirectorWrapMode GetTimeWrapMode() { }

	[VisibleToOtherModules]
	[FreeFunction("PlayableHandleBindings::SetTimeWrapMode", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC8708 Offset: 0x8DC8708 VA: 0x8DC8708
	internal void SetTimeWrapMode(DirectorWrapMode mode) { }

	[FreeFunction("PlayableHandleBindings::GetScriptInstance", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC88DC Offset: 0x8DC88DC VA: 0x8DC88DC
	private object GetScriptInstance() { }

	[FreeFunction("PlayableHandleBindings::GetInputHandle", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC54E4 Offset: 0x8DC54E4 VA: 0x8DC54E4
	private PlayableHandle GetInputHandle(int index) { }

	[FreeFunction("PlayableHandleBindings::SetInputWeightFromIndex", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC5790 Offset: 0x8DC5790 VA: 0x8DC5790
	private void SetInputWeightFromIndex(int index, float weight) { }

	[FreeFunction("PlayableHandleBindings::GetInputWeightFromIndex", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC59CC Offset: 0x8DC59CC VA: 0x8DC59CC
	private float GetInputWeightFromIndex(int index) { }

	// RVA: 0x8DC8DF8 Offset: 0x8DC8DF8 VA: 0x8DC8DF8
	private static void .cctor() { }

	// RVA: 0x8DC63C0 Offset: 0x8DC63C0 VA: 0x8DC63C0
	private static bool IsValid_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x8DC64BC Offset: 0x8DC64BC VA: 0x8DC64BC
	private static Type GetPlayableType_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x8DC6670 Offset: 0x8DC6670 VA: 0x8DC6670
	private static void SetScriptInstance_Injected(ref PlayableHandle _unity_self, object scriptInstance) { }

	// RVA: 0x8DC6838 Offset: 0x8DC6838 VA: 0x8DC6838
	private static PlayState GetPlayState_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x8DC69E0 Offset: 0x8DC69E0 VA: 0x8DC69E0
	private static void Play_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x8DC6B88 Offset: 0x8DC6B88 VA: 0x8DC6B88
	private static void Pause_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x8DC6D30 Offset: 0x8DC6D30 VA: 0x8DC6D30
	private static double GetSpeed_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x8DC6ED8 Offset: 0x8DC6ED8 VA: 0x8DC6ED8
	private static void SetSpeed_Injected(ref PlayableHandle _unity_self, double value) { }

	// RVA: 0x8DC7094 Offset: 0x8DC7094 VA: 0x8DC7094
	private static double GetTime_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x8DC723C Offset: 0x8DC723C VA: 0x8DC723C
	private static void SetTime_Injected(ref PlayableHandle _unity_self, double value) { }

	// RVA: 0x8DC73F8 Offset: 0x8DC73F8 VA: 0x8DC73F8
	private static bool IsDone_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x8DC75AC Offset: 0x8DC75AC VA: 0x8DC75AC
	private static void SetDone_Injected(ref PlayableHandle _unity_self, bool value) { }

	// RVA: 0x8DC7774 Offset: 0x8DC7774 VA: 0x8DC7774
	private static double GetDuration_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x8DC791C Offset: 0x8DC791C VA: 0x8DC791C
	private static void SetDuration_Injected(ref PlayableHandle _unity_self, double value) { }

	// RVA: 0x8DC7AE4 Offset: 0x8DC7AE4 VA: 0x8DC7AE4
	private static void SetPropagateSetTime_Injected(ref PlayableHandle _unity_self, bool value) { }

	// RVA: 0x8DC7C00 Offset: 0x8DC7C00 VA: 0x8DC7C00
	private static void GetGraph_Injected(ref PlayableHandle _unity_self, out PlayableGraph ret) { }

	// RVA: 0x8DC7D1C Offset: 0x8DC7D1C VA: 0x8DC7D1C
	private static int GetInputCount_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x8DC7ED0 Offset: 0x8DC7ED0 VA: 0x8DC7ED0
	private static void SetInputCount_Injected(ref PlayableHandle _unity_self, int value) { }

	// RVA: 0x8DC80AC Offset: 0x8DC80AC VA: 0x8DC80AC
	private static void SetInputWeight_Injected(ref PlayableHandle _unity_self, ref PlayableHandle input, float weight) { }

	// RVA: 0x8DC8290 Offset: 0x8DC8290 VA: 0x8DC8290
	private static double GetPreviousTime_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x8DC8444 Offset: 0x8DC8444 VA: 0x8DC8444
	private static void SetTraversalMode_Injected(ref PlayableHandle _unity_self, PlayableTraversalMode mode) { }

	// RVA: 0x8DC860C Offset: 0x8DC860C VA: 0x8DC860C
	private static DirectorWrapMode GetTimeWrapMode_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x8DC87C0 Offset: 0x8DC87C0 VA: 0x8DC87C0
	private static void SetTimeWrapMode_Injected(ref PlayableHandle _unity_self, DirectorWrapMode mode) { }

	// RVA: 0x8DC8988 Offset: 0x8DC8988 VA: 0x8DC8988
	private static object GetScriptInstance_Injected(ref PlayableHandle _unity_self) { }

	// RVA: 0x8DC8A84 Offset: 0x8DC8A84 VA: 0x8DC8A84
	private static void GetInputHandle_Injected(ref PlayableHandle _unity_self, int index, out PlayableHandle ret) { }

	// RVA: 0x8DC8BB0 Offset: 0x8DC8BB0 VA: 0x8DC8BB0
	private static void SetInputWeightFromIndex_Injected(ref PlayableHandle _unity_self, int index, float weight) { }

	// RVA: 0x8DC8CDC Offset: 0x8DC8CDC VA: 0x8DC8CDC
	private static float GetInputWeightFromIndex_Injected(ref PlayableHandle _unity_self, int index) { }
}
