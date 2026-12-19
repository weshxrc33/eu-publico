// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine.Playables
[UsedByNativeCode]
[NativeHeader("Runtime/Director/Core/HPlayableGraph.h")]
[NativeHeader("Runtime/Export/Director/PlayableGraph.bindings.h")]
[NativeHeader("Runtime/Director/Core/HPlayableOutput.h")]
[NativeHeader("Runtime/Director/Core/HPlayable.h")]
public struct PlayableGraph // TypeDefIndex: 42806
{

	// Fields
	internal IntPtr m_Handle; // 0x0
	internal uint m_Version; // 0x8

	// Methods

	// RVA: 0x8DC36FC Offset: 0x8DC36FC VA: 0x8DC36FC
	public Playable GetRootPlayable(int index) { }

	// RVA: -1 Offset: -1
	public bool Connect<U, V>(U source, int sourceOutputPort, V destination, int destinationInputPort) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7982538 Offset: 0x7982538 VA: 0x7982538
	|-PlayableGraph.Connect<AnimationClipPlayable, AnimationMixerPlayable>
	|
	|-RVA: 0x798264C Offset: 0x798264C VA: 0x798264C
	|-PlayableGraph.Connect<AnimationLayerMixerPlayable, Playable>
	|
	|-RVA: 0x798279C Offset: 0x798279C VA: 0x798279C
	|-PlayableGraph.Connect<AnimationMixerPlayable, Playable>
	|
	|-RVA: 0x79828EC Offset: 0x79828EC VA: 0x79828EC
	|-PlayableGraph.Connect<Playable, ScriptPlayable<object>>
	|
	|-RVA: 0x7982A4C Offset: 0x7982A4C VA: 0x7982A4C
	|-PlayableGraph.Connect<Playable, AnimationLayerMixerPlayable>
	|
	|-RVA: 0x7982B9C Offset: 0x7982B9C VA: 0x7982B9C
	|-PlayableGraph.Connect<Playable, AnimationMixerPlayable>
	|
	|-RVA: 0x7982CEC Offset: 0x7982CEC VA: 0x7982CEC
	|-PlayableGraph.Connect<Playable, AnimationMotionXToDeltaPlayable>
	|
	|-RVA: 0x7982E3C Offset: 0x7982E3C VA: 0x7982E3C
	|-PlayableGraph.Connect<Playable, AnimationOffsetPlayable>
	|
	|-RVA: 0x7982F8C Offset: 0x7982F8C VA: 0x7982F8C
	|-PlayableGraph.Connect<Playable, AnimationRemoveScalePlayable>
	|
	|-RVA: 0x79830DC Offset: 0x79830DC VA: 0x79830DC
	|-PlayableGraph.Connect<Playable, AudioMixerPlayable>
	|
	|-RVA: 0x79831F8 Offset: 0x79831F8 VA: 0x79831F8
	|-PlayableGraph.Connect<Playable, Playable>
	|
	|-RVA: 0x7983314 Offset: 0x7983314 VA: 0x7983314
	|-PlayableGraph.Connect<__Il2CppFullySharedGenericStructType, __Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	public void Disconnect<U>(U input, int inputPort) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79837BC Offset: 0x79837BC VA: 0x79837BC
	|-PlayableGraph.Disconnect<AnimationLayerMixerPlayable>
	|
	|-RVA: 0x798389C Offset: 0x798389C VA: 0x798389C
	|-PlayableGraph.Disconnect<AnimationMixerPlayable>
	|
	|-RVA: 0x798397C Offset: 0x798397C VA: 0x798397C
	|-PlayableGraph.Disconnect<Playable>
	|
	|-RVA: 0x7983A5C Offset: 0x7983A5C VA: 0x7983A5C
	|-PlayableGraph.Disconnect<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: -1 Offset: -1
	public void DestroyPlayable<U>(U playable) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x798357C Offset: 0x798357C VA: 0x798357C
	|-PlayableGraph.DestroyPlayable<Playable>
	|
	|-RVA: 0x798364C Offset: 0x798364C VA: 0x798364C
	|-PlayableGraph.DestroyPlayable<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: 0x8DC383C Offset: 0x8DC383C VA: 0x8DC383C
	public PlayableOutput GetOutput(int index) { }

	// RVA: -1 Offset: -1
	public PlayableOutput GetOutputByType<T>(int index) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7983BD4 Offset: 0x7983BD4 VA: 0x7983BD4
	|-PlayableGraph.GetOutputByType<AnimationPlayableOutput>
	|
	|-RVA: 0x7983CF8 Offset: 0x7983CF8 VA: 0x7983CF8
	|-PlayableGraph.GetOutputByType<__Il2CppFullySharedGenericStructType>
	*/

	// RVA: 0x8DC39F4 Offset: 0x8DC39F4 VA: 0x8DC39F4
	public void Evaluate() { }

	// RVA: 0x8DC3B08 Offset: 0x8DC3B08 VA: 0x8DC3B08
	public static PlayableGraph Create() { }

	// RVA: 0x8DC3B5C Offset: 0x8DC3B5C VA: 0x8DC3B5C
	public static PlayableGraph Create(string name) { }

	[FreeFunction("PlayableGraphBindings::Destroy", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC3C1C Offset: 0x8DC3C1C VA: 0x8DC3C1C
	public void Destroy() { }

	// RVA: 0x8DC3D0C Offset: 0x8DC3D0C VA: 0x8DC3D0C
	public bool IsValid() { }

	[FreeFunction("PlayableGraphBindings::IsPlaying", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC3DFC Offset: 0x8DC3DFC VA: 0x8DC3DFC
	public bool IsPlaying() { }

	[FreeFunction("PlayableGraphBindings::Play", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC3EEC Offset: 0x8DC3EEC VA: 0x8DC3EEC
	public void Play() { }

	[FreeFunction("PlayableGraphBindings::Stop", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC3FDC Offset: 0x8DC3FDC VA: 0x8DC3FDC
	public void Stop() { }

	[FreeFunction("PlayableGraphBindings::Evaluate", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC3A4C Offset: 0x8DC3A4C VA: 0x8DC3A4C
	public void Evaluate(float deltaTime) { }

	[FreeFunction("PlayableGraphBindings::SetTimeUpdateMode", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC4194 Offset: 0x8DC4194 VA: 0x8DC4194
	public void SetTimeUpdateMode(DirectorUpdateMode value) { }

	[FreeFunction("PlayableGraphBindings::GetResolver", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC42C0 Offset: 0x8DC42C0 VA: 0x8DC42C0
	public IExposedPropertyTable GetResolver() { }

	[FreeFunction("PlayableGraphBindings::SetResolver", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC43B0 Offset: 0x8DC43B0 VA: 0x8DC43B0
	public void SetResolver(IExposedPropertyTable value) { }

	[FreeFunction("PlayableGraphBindings::GetPlayableCount", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC44DC Offset: 0x8DC44DC VA: 0x8DC44DC
	public int GetPlayableCount() { }

	[FreeFunction("PlayableGraphBindings::GetRootPlayableCount", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC45CC Offset: 0x8DC45CC VA: 0x8DC45CC
	public int GetRootPlayableCount() { }

	[FreeFunction("PlayableGraphBindings::SynchronizeEvaluation", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC46BC Offset: 0x8DC46BC VA: 0x8DC46BC
	internal void SynchronizeEvaluation(PlayableGraph playable) { }

	[FreeFunction("PlayableGraphBindings::GetOutputCount", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC47E4 Offset: 0x8DC47E4 VA: 0x8DC47E4
	public int GetOutputCount() { }

	[FreeFunction("PlayableGraphBindings::CreatePlayableHandle", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC29EC Offset: 0x8DC29EC VA: 0x8DC29EC
	internal PlayableHandle CreatePlayableHandle() { }

	[FreeFunction("PlayableGraphBindings::CreateScriptOutputInternal", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC4990 Offset: 0x8DC4990 VA: 0x8DC4990
	internal bool CreateScriptOutputInternal(string name, out PlayableOutputHandle handle) { }

	[FreeFunction("PlayableGraphBindings::GetRootPlayableInternal", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC3768 Offset: 0x8DC3768 VA: 0x8DC3768
	internal PlayableHandle GetRootPlayableInternal(int index) { }

	[FreeFunction("PlayableGraphBindings::IsMatchFrameRateEnabled", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC4BA8 Offset: 0x8DC4BA8 VA: 0x8DC4BA8
	internal bool IsMatchFrameRateEnabled() { }

	[FreeFunction("PlayableGraphBindings::GetFrameRate", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC4C98 Offset: 0x8DC4C98 VA: 0x8DC4C98
	internal FrameRate GetFrameRate() { }

	[FreeFunction("PlayableGraphBindings::GetOutputInternal", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC3978 Offset: 0x8DC3978 VA: 0x8DC3978
	private bool GetOutputInternal(int index, out PlayableOutputHandle handle) { }

	[FreeFunction("PlayableGraphBindings::GetOutputByTypeInternal", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC4E88 Offset: 0x8DC4E88 VA: 0x8DC4E88
	private bool GetOutputByTypeInternal(Type outputType, int index, out PlayableOutputHandle handle) { }

	[FreeFunction("PlayableGraphBindings::ConnectInternal", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC5008 Offset: 0x8DC5008 VA: 0x8DC5008
	private bool ConnectInternal(PlayableHandle source, int sourceOutputPort, PlayableHandle destination, int destinationInputPort) { }

	[FreeFunction("PlayableGraphBindings::DisconnectInternal", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC517C Offset: 0x8DC517C VA: 0x8DC517C
	private void DisconnectInternal(PlayableHandle playable, int inputPort) { }

	[FreeFunction("PlayableGraphBindings::DestroyPlayableInternal", HasExplicitThis = true, ThrowsException = true)]
	// RVA: 0x8DC52B4 Offset: 0x8DC52B4 VA: 0x8DC52B4
	private void DestroyPlayableInternal(PlayableHandle playable) { }

	// RVA: 0x8DC3BB8 Offset: 0x8DC3BB8 VA: 0x8DC3BB8
	private static void Create_Injected(string name, out PlayableGraph ret) { }

	// RVA: 0x8DC3C6C Offset: 0x8DC3C6C VA: 0x8DC3C6C
	private static void Destroy_Injected(ref PlayableGraph _unity_self) { }

	// RVA: 0x8DC3D5C Offset: 0x8DC3D5C VA: 0x8DC3D5C
	private static bool IsValid_Injected(ref PlayableGraph _unity_self) { }

	// RVA: 0x8DC3E4C Offset: 0x8DC3E4C VA: 0x8DC3E4C
	private static bool IsPlaying_Injected(ref PlayableGraph _unity_self) { }

	// RVA: 0x8DC3F3C Offset: 0x8DC3F3C VA: 0x8DC3F3C
	private static void Play_Injected(ref PlayableGraph _unity_self) { }

	// RVA: 0x8DC402C Offset: 0x8DC402C VA: 0x8DC402C
	private static void Stop_Injected(ref PlayableGraph _unity_self) { }

	// RVA: 0x8DC40CC Offset: 0x8DC40CC VA: 0x8DC40CC
	private static void Evaluate_Injected(ref PlayableGraph _unity_self, float deltaTime) { }

	// RVA: 0x8DC41F8 Offset: 0x8DC41F8 VA: 0x8DC41F8
	private static void SetTimeUpdateMode_Injected(ref PlayableGraph _unity_self, DirectorUpdateMode value) { }

	// RVA: 0x8DC4310 Offset: 0x8DC4310 VA: 0x8DC4310
	private static IExposedPropertyTable GetResolver_Injected(ref PlayableGraph _unity_self) { }

	// RVA: 0x8DC4414 Offset: 0x8DC4414 VA: 0x8DC4414
	private static void SetResolver_Injected(ref PlayableGraph _unity_self, IExposedPropertyTable value) { }

	// RVA: 0x8DC452C Offset: 0x8DC452C VA: 0x8DC452C
	private static int GetPlayableCount_Injected(ref PlayableGraph _unity_self) { }

	// RVA: 0x8DC461C Offset: 0x8DC461C VA: 0x8DC461C
	private static int GetRootPlayableCount_Injected(ref PlayableGraph _unity_self) { }

	// RVA: 0x8DC472C Offset: 0x8DC472C VA: 0x8DC472C
	private static void SynchronizeEvaluation_Injected(ref PlayableGraph _unity_self, ref PlayableGraph playable) { }

	// RVA: 0x8DC4834 Offset: 0x8DC4834 VA: 0x8DC4834
	private static int GetOutputCount_Injected(ref PlayableGraph _unity_self) { }

	// RVA: 0x8DC48D4 Offset: 0x8DC48D4 VA: 0x8DC48D4
	private static void CreatePlayableHandle_Injected(ref PlayableGraph _unity_self, out PlayableHandle ret) { }

	// RVA: 0x8DC49FC Offset: 0x8DC49FC VA: 0x8DC49FC
	private static bool CreateScriptOutputInternal_Injected(ref PlayableGraph _unity_self, string name, out PlayableOutputHandle handle) { }

	// RVA: 0x8DC4AD4 Offset: 0x8DC4AD4 VA: 0x8DC4AD4
	private static void GetRootPlayableInternal_Injected(ref PlayableGraph _unity_self, int index, out PlayableHandle ret) { }

	// RVA: 0x8DC4BF8 Offset: 0x8DC4BF8 VA: 0x8DC4BF8
	private static bool IsMatchFrameRateEnabled_Injected(ref PlayableGraph _unity_self) { }

	// RVA: 0x8DC4CF4 Offset: 0x8DC4CF4 VA: 0x8DC4CF4
	private static void GetFrameRate_Injected(ref PlayableGraph _unity_self, out FrameRate ret) { }

	// RVA: 0x8DC4DB0 Offset: 0x8DC4DB0 VA: 0x8DC4DB0
	private static bool GetOutputInternal_Injected(ref PlayableGraph _unity_self, int index, out PlayableOutputHandle handle) { }

	// RVA: 0x8DC4F08 Offset: 0x8DC4F08 VA: 0x8DC4F08
	private static bool GetOutputByTypeInternal_Injected(ref PlayableGraph _unity_self, Type outputType, int index, out PlayableOutputHandle handle) { }

	// RVA: 0x8DC5080 Offset: 0x8DC5080 VA: 0x8DC5080
	private static bool ConnectInternal_Injected(ref PlayableGraph _unity_self, ref PlayableHandle source, int sourceOutputPort, ref PlayableHandle destination, int destinationInputPort) { }

	// RVA: 0x8DC51E4 Offset: 0x8DC51E4 VA: 0x8DC51E4
	private static void DisconnectInternal_Injected(ref PlayableGraph _unity_self, ref PlayableHandle playable, int inputPort) { }

	// RVA: 0x8DC5324 Offset: 0x8DC5324 VA: 0x8DC5324
	private static void DestroyPlayableInternal_Injected(ref PlayableGraph _unity_self, ref PlayableHandle playable) { }
}
