// Dll : Assembly-CSharp.dll
// Namespace: 
public static class StreamerFacade // TypeDefIndex: 727
{

	// Fields
	private static IStreamerFunc m_Impl; // 0x0
	private static Dictionary<int, StreamerFacade.VisibleFunc> m_Handler; // 0x8
	private static List<Streamer> m_streamerList; // 0x10
	private static SimulationStreamer m_simulationStreamer; // 0x18
	private static bool mIsStreamingFinished; // 0x20
	[CompilerGenerated]
	private static int <SceneAddFailureCount>k__BackingField; // 0x24
	[CompilerGenerated]
	private static Transform <KeepAliveAnchor>k__BackingField; // 0x28
	private static IEnumerator m_DefaultStaticFCO; // 0x30
	private static Vector3 m_DefaultStaticMin; // 0x38
	private static Vector3 m_DefaultStaticMax; // 0x44
	private static List.Enumerator<StreamerFacade.VisibleHandler> m_DefaultHandlers; // 0x50
	private static int m_ResetTick; // 0x68
	public static FTimer m_Timer; // 0x70
	private static IEnumerator m_LLevelObjectStaticFCO; // 0x78
	private static Vector3 m_LLevelObjectStaticMin; // 0x80
	private static Vector3 m_LLevelObjectStaticMax; // 0x8C
	private static List.Enumerator<StreamerFacade.VisibleHandler> m_LLevelObjectHandlers; // 0x98

	// Properties
	public static bool IsMainStreamFinished { get; set; }
	public static int SceneAddFailureCount { get; set; }
	public static Transform KeepAliveAnchor { get; set; }

	// Methods

	// RVA: 0x62BCE10 Offset: 0x62BCE10 VA: 0x62BCE10
	public static void SetImpl(IStreamerFunc impl) { }

	// RVA: 0x62BCED0 Offset: 0x62BCED0 VA: 0x62BCED0
	public static Transform GetTargetPlayer() { }

	// RVA: 0x62BCFDC Offset: 0x62BCFDC VA: 0x62BCFDC
	public static AsyncOperation LoadSceneAsync(string sourcePath, LoadSceneMode mode, bool forceSync = false) { }

	// RVA: 0x62BD0F8 Offset: 0x62BD0F8 VA: 0x62BD0F8
	public static AssetBundle GetStreamSceneAB() { }

	// RVA: 0x62BD208 Offset: 0x62BD208 VA: 0x62BD208
	public static Dictionary<int, List<KFIECICGKAP>> GetStreamScenePatchAB() { }

	// RVA: 0x62BD318 Offset: 0x62BD318 VA: 0x62BD318
	public static byte[] GetStreamSceneABTexRefInfo() { }

	// RVA: 0x62BD428 Offset: 0x62BD428 VA: 0x62BD428
	public static void OnLoadSceneFinish(bool result, string sourcePath) { }

	// RVA: 0x62BD53C Offset: 0x62BD53C VA: 0x62BD53C
	public static void RepeatAction(float interval, Action action) { }

	// RVA: 0x62BD650 Offset: 0x62BD650 VA: 0x62BD650
	public static void NotifySceneEvent(StreamerType type, string name, GameObject go, bool loaded) { }

	// RVA: 0x62BD77C Offset: 0x62BD77C VA: 0x62BD77C
	public static void set_IsMainStreamFinished(bool value) { }

	// RVA: 0x62BD808 Offset: 0x62BD808 VA: 0x62BD808
	public static bool get_IsMainStreamFinished() { }

	[CompilerGenerated]
	// RVA: 0x62BD884 Offset: 0x62BD884 VA: 0x62BD884
	public static int get_SceneAddFailureCount() { }

	[CompilerGenerated]
	// RVA: 0x62BD900 Offset: 0x62BD900 VA: 0x62BD900
	public static void set_SceneAddFailureCount(int value) { }

	[CompilerGenerated]
	// RVA: 0x62BD98C Offset: 0x62BD98C VA: 0x62BD98C
	public static Transform get_KeepAliveAnchor() { }

	[CompilerGenerated]
	// RVA: 0x62BDA08 Offset: 0x62BDA08 VA: 0x62BDA08
	public static void set_KeepAliveAnchor(Transform value) { }

	// RVA: 0x62BDA74 Offset: 0x62BDA74 VA: 0x62BDA74
	private static Streamer GetStreamer(StreamerType streamerType) { }

	// RVA: 0x62BDC50 Offset: 0x62BDC50 VA: 0x62BDC50
	private static LStreamer GetLStreamer(StreamerType streamerType) { }

	// RVA: 0x62BDDF0 Offset: 0x62BDDF0 VA: 0x62BDDF0
	public static void RegistLEntity(StreamerType streamerType, LEntity lEntity, bool isDynamic) { }

	// RVA: 0x62BDFBC Offset: 0x62BDFBC VA: 0x62BDFBC
	public static void UnRegistLEntity(StreamerType streamerType, LEntity lEntity, bool isDynamic, bool removeLater = false) { }

	// RVA: 0x62BE100 Offset: 0x62BE100 VA: 0x62BE100
	public static void RegistVisibleHandler(StreamerType type, StreamerFacade.VisibleHandler handler, bool isDynamic) { }

	// RVA: 0x62BE2E8 Offset: 0x62BE2E8 VA: 0x62BE2E8
	public static void UnRegistVisibleHandler(StreamerType type, StreamerFacade.VisibleHandler handler, bool isDynamic, bool removeLater = false) { }

	// RVA: 0x62BE540 Offset: 0x62BE540 VA: 0x62BE540
	public static void DispatchVisibleEnvent(StreamerType type, bool isDynamic, Vector3 min, Vector3 max) { }

	// RVA: 0x62BED00 Offset: 0x62BED00 VA: 0x62BED00
	public static void InvokeCallBack(StreamerType streamerType, StreamerFacade.VisibleHandler handler, Vector3 min, Vector3 max) { }

	// RVA: 0x62BEF84 Offset: 0x62BEF84 VA: 0x62BEF84
	public static void ResetTimer() { }

	// RVA: 0x62BF060 Offset: 0x62BF060 VA: 0x62BF060
	public static void DispatchVisibleEnventDefaultStaticTimeLimit(StreamerType type, bool isDynamic, Vector3 min, Vector3 max) { }

	[IteratorStateMachine]
	// RVA: 0x62BF300 Offset: 0x62BF300 VA: 0x62BF300
	public static IEnumerator DispatchVisibleEnventDefaultStaticCo() { }

	// RVA: 0x62BF388 Offset: 0x62BF388 VA: 0x62BF388
	public static void DispatchVisibleEnventLLevelObjectStaticTimeLimit(StreamerType type, bool isDynamic, Vector3 min, Vector3 max) { }

	[IteratorStateMachine]
	// RVA: 0x62BF628 Offset: 0x62BF628 VA: 0x62BF628
	public static IEnumerator DispatchVisibleEnventLLevelObjectCo() { }

	// RVA: 0x62BF6B0 Offset: 0x62BF6B0 VA: 0x62BF6B0
	public static bool RegistStreamer(StreamerType type) { }

	// RVA: 0x62BF99C Offset: 0x62BF99C VA: 0x62BF99C
	public static void UnRegistStreamer(StreamerType type) { }

	// RVA: 0x62BFB30 Offset: 0x62BFB30 VA: 0x62BFB30
	public static void AddStreamer(Streamer streamer) { }

	// RVA: 0x62BFC40 Offset: 0x62BFC40 VA: 0x62BFC40
	public static void StopAllStreamer() { }

	// RVA: 0x62C005C Offset: 0x62C005C VA: 0x62C005C
	public static void ForceUpdatePositionChecker() { }

	// RVA: 0x62C01E4 Offset: 0x62C01E4 VA: 0x62C01E4
	public static bool GetStreamerRange(out Vector3 min, out Vector3 max) { }

	// RVA: 0x62C0338 Offset: 0x62C0338 VA: 0x62C0338
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class VisibleFunc // TypeDefIndex: 723
{

	// Fields
	public List<StreamerFacade.VisibleHandler> StaticHandler; // 0x10
	public List<StreamerFacade.VisibleHandler> DynamicHandler; // 0x18
	public List<StreamerFacade.VisibleHandler> StaticHandlerNeedAdd; // 0x20
	public List<StreamerFacade.VisibleHandler> StaticHandlerNeedRemove; // 0x28
	public List<StreamerFacade.VisibleHandler> DynamicHandlerNeedRemove; // 0x30

	// Methods

	// RVA: 0x62BF880 Offset: 0x62BF880 VA: 0x62BF880
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class VisibleHandler : MulticastDelegate // TypeDefIndex: 724
{

	// Methods

	// RVA: 0x62C06CC Offset: 0x62C06CC VA: 0x62C06CC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x62C0770 Offset: 0x62C0770 VA: 0x62C0770 Slot: 13
	public virtual void Invoke(Vector3 min, Vector3 max);

	// RVA: 0x62C0784 Offset: 0x62C0784 VA: 0x62C0784 Slot: 14
	public virtual IAsyncResult BeginInvoke(Vector3 min, Vector3 max, AsyncCallback callback, object object);

	// RVA: 0x62C085C Offset: 0x62C085C VA: 0x62C085C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DispatchVisibleEnventDefaultStaticCo>d__43 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 725
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private StreamerFacade.VisibleFunc <streamerHandlers>5__2; // 0x20
	private List.Enumerator<StreamerFacade.VisibleHandler> <defaultHandlers>5__3; // 0x28

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x62BF35C Offset: 0x62BF35C VA: 0x62BF35C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x62C0868 Offset: 0x62C0868 VA: 0x62C0868 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x62C086C Offset: 0x62C086C VA: 0x62C086C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x62C10D0 Offset: 0x62C10D0 VA: 0x62C10D0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x62C10D8 Offset: 0x62C10D8 VA: 0x62C10D8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x62C1118 Offset: 0x62C1118 VA: 0x62C1118 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DispatchVisibleEnventLLevelObjectCo>d__49 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 726
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	private StreamerFacade.VisibleFunc <streamerHandlers>5__2; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x62BF684 Offset: 0x62BF684 VA: 0x62BF684
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x62C1120 Offset: 0x62C1120 VA: 0x62C1120 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x62C1124 Offset: 0x62C1124 VA: 0x62C1124 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x62C1750 Offset: 0x62C1750 VA: 0x62C1750 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x62C1758 Offset: 0x62C1758 VA: 0x62C1758 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x62C1798 Offset: 0x62C1798 VA: 0x62C1798 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
