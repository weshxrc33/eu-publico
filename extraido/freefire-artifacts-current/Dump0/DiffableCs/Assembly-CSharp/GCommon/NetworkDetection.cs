// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class NetworkDetection : MonoBehaviour // TypeDefIndex: 39090
{

	// Fields
	private const float PING_TIMEOUT = 3;
	private const int PING_COUNT = 5;
	public const int LOBBY_PING_COUNT = 5;
	public const float LOBBY_PING_TIMEOUT = 3;
	private const string ERROR_CODE_START = "ErrorCode:";
	private const int UDP_PING_MAXVALUE = 1000;
	private static NetworkDetection m_Instance; // 0x0
	private float m_StartTime; // 0x20
	private LinkedList<NetworkDetection.TaskInfo> m_PendingTaskList; // 0x28
	private NetworkDetection.TaskInfo m_RunningTask; // 0x30
	private NetworkDetectionClient m_UdpClient; // 0x38
	private LobbyUdpPinger m_LobbyUdpPinger; // 0x40

	// Properties
	public static NetworkDetection Instance { get; }

	// Methods

	// RVA: 0x71DD338 Offset: 0x71DD338 VA: 0x71DD338
	public static NetworkDetection get_Instance() { }

	// RVA: 0x71DD4FC Offset: 0x71DD4FC VA: 0x71DD4FC
	private void Init() { }

	// RVA: 0x71DD55C Offset: 0x71DD55C VA: 0x71DD55C
	private void OnDestroy() { }

	// RVA: 0x71DD5E0 Offset: 0x71DD5E0 VA: 0x71DD5E0
	private void AbortLobbyUdpPing() { }

	// RVA: 0x71DD624 Offset: 0x71DD624 VA: 0x71DD624
	public void Clear(uint include_task = 520618241) { }

	// RVA: 0x71DD924 Offset: 0x71DD924 VA: 0x71DD924
	public void UDPPing(ETaskType type, string[] address_list, NetworkDetection.MultiTaskComplete call_back, object extra_data) { }

	[IteratorStateMachine]
	// RVA: 0x71DDBEC Offset: 0x71DDBEC VA: 0x71DDBEC
	private IEnumerator MultiUDPPing(NetworkDetection.TaskInfo task_info) { }

	// RVA: 0x71DDCA4 Offset: 0x71DDCA4 VA: 0x71DDCA4
	public void Ping(ETaskType type, string[] address_list, NetworkDetection.MultiTaskComplete call_back, object extra_data, string idc_name) { }

	// RVA: 0x71DDD6C Offset: 0x71DDD6C VA: 0x71DDD6C
	public void LobbyPing(ETaskType type, string[] address_list, NetworkDetection.MultiTaskComplete call_back, object extra_data, string[] idc_name, ETaskFunction eTaskFunction = 4, int[] udp_port, bool[] udp_is_proxy) { }

	[IteratorStateMachine]
	// RVA: 0x71DDF18 Offset: 0x71DDF18 VA: 0x71DDF18
	private IEnumerator MultiPing(string address, List<NetworkDetection.PingInfo> infos, NetworkDetection.TaskInfo task_info) { }

	[IteratorStateMachine]
	// RVA: 0x71DE000 Offset: 0x71DE000 VA: 0x71DE000
	private IEnumerator LobbyUDPPingTask(NetworkDetection.TaskInfo task_info) { }

	[IteratorStateMachine]
	// RVA: 0x71DE0B8 Offset: 0x71DE0B8 VA: 0x71DE0B8
	private IEnumerator LobbyMultiplePingTask(List<NetworkDetection.PingInfo> infos, NetworkDetection.TaskInfo task_info) { }

	[IteratorStateMachine]
	// RVA: 0x71DE18C Offset: 0x71DE18C VA: 0x71DE18C
	private IEnumerator LobbyPingTask(string address, string idcName, List<NetworkDetection.PingInfo> infos, NetworkDetection.TaskInfo task_info, bool needAverageResult = true) { }

	[IteratorStateMachine]
	// RVA: 0x71DE290 Offset: 0x71DE290 VA: 0x71DE290
	private IEnumerator LobbyPingInternal(string address, string idcName, List<NetworkDetection.PingInfo> infos, NetworkDetection.TaskInfo task_info, bool oneTargetIp = true) { }

	// RVA: 0x71DE39C Offset: 0x71DE39C VA: 0x71DE39C
	private void TryOnPingCompleted(List<NetworkDetection.PingInfo> infos, NetworkDetection.TaskInfo task_info, bool oneTargetIp = true) { }

	// RVA: 0x71DE984 Offset: 0x71DE984 VA: 0x71DE984
	private void OnPingCompleted(string address, List<NetworkDetection.PingInfo> infos, NetworkDetection.TaskInfo task_info) { }

	// RVA: 0x71DEE58 Offset: 0x71DEE58 VA: 0x71DEE58
	public void TraceRoute(ETaskType type, string[] address_list, uint thread_count, NetworkDetection.MultiTaskComplete call_back, object extra_data, bool need_add_first = false) { }

	// RVA: 0x71DEEF8 Offset: 0x71DEEF8 VA: 0x71DEEF8
	private void TraceRoute(string address, int thread_count) { }

	// RVA: 0x71DEFEC Offset: 0x71DEFEC VA: 0x71DEFEC
	private void OnTraceRouteTaskComplete(TracerouteResult result) { }

	// RVA: 0x71DF1BC Offset: 0x71DF1BC VA: 0x71DF1BC
	public void OnTraceRouteCompleted(string data) { }

	// RVA: 0x71DF528 Offset: 0x71DF528 VA: 0x71DF528
	public void CDNDownload(string url, NetworkDetection.MultiTaskComplete call_back) { }

	[IteratorStateMachine]
	// RVA: 0x71DF624 Offset: 0x71DF624 VA: 0x71DF624
	private IEnumerator TestCDN(string url) { }

	// RVA: 0x71DE930 Offset: 0x71DE930 VA: 0x71DE930
	private void OnTaskComplete(NetworkDetection.TaskInfo task_info) { }

	// RVA: 0x71DF700 Offset: 0x71DF700 VA: 0x71DF700
	private void Update() { }

	// RVA: 0x71DFA3C Offset: 0x71DFA3C VA: 0x71DFA3C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class MultiTaskComplete : MulticastDelegate // TypeDefIndex: 39079
{

	// Methods

	// RVA: 0x71DFD74 Offset: 0x71DFD74 VA: 0x71DFD74
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x71DFE88 Offset: 0x71DFE88 VA: 0x71DFE88 Slot: 13
	public virtual void Invoke(List<NetDetectionResult> results, object extra_data);

	// RVA: 0x71DFE9C Offset: 0x71DFE9C VA: 0x71DFE9C Slot: 14
	public virtual IAsyncResult BeginInvoke(List<NetDetectionResult> results, object extra_data, AsyncCallback callback, object object);

	// RVA: 0x71DFEF8 Offset: 0x71DFEF8 VA: 0x71DFEF8 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PingInfo // TypeDefIndex: 39080
{

	// Fields
	public float PingTime; // 0x10
	public bool IsTimeOut; // 0x14
	public string Address; // 0x18
	public string IDCName; // 0x20

	// Methods

	// RVA: 0x71DFF04 Offset: 0x71DFF04 VA: 0x71DFF04
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class TaskInfo // TypeDefIndex: 39081
{

	// Fields
	public List<string> TargetIPList; // 0x10
	public List<NetDetectionResult> Results; // 0x18
	public int IPCount; // 0x20
	public ETaskType TaskType; // 0x24
	public ETaskFunction TaskFunc; // 0x28
	public uint ThreadCount; // 0x2C
	public object ExtraData; // 0x30
	public string[] IDCNames; // 0x38
	public int PingCount; // 0x40
	public int[] UdpPingPort; // 0x48
	public bool[] UdpPingIsProxy; // 0x50
	private NetworkDetection.MultiTaskComplete call_back; // 0x58

	// Methods

	// RVA: 0x71DD9EC Offset: 0x71DD9EC VA: 0x71DD9EC
	public void .ctor(string[] target_ip_list, ETaskType type, ETaskFunction func, NetworkDetection.MultiTaskComplete complete_callback, uint thread_count = 1, object extra_data, string[] idc_name) { }

	// RVA: 0x71DEDB0 Offset: 0x71DEDB0 VA: 0x71DEDB0
	public string GetNextPingAddress() { }

	// RVA: 0x71DF6DC Offset: 0x71DF6DC VA: 0x71DF6DC
	public void InvokeComplete() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass35_0 // TypeDefIndex: 39082
{

	// Fields
	public TracerouteResult result; // 0x10

	// Methods

	// RVA: 0x71DF520 Offset: 0x71DF520 VA: 0x71DF520
	public void .ctor() { }

	// RVA: 0x71DFF0C Offset: 0x71DFF0C VA: 0x71DFF0C
	internal void <OnTraceRouteCompleted>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LobbyMultiplePingTask>d__27 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 39083
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NetworkDetection <>4__this; // 0x20
	public NetworkDetection.TaskInfo task_info; // 0x28
	public List<NetworkDetection.PingInfo> infos; // 0x30
	private int <i>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x71DE160 Offset: 0x71DE160 VA: 0x71DE160
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x71DFF38 Offset: 0x71DFF38 VA: 0x71DFF38 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x71DFF3C Offset: 0x71DFF3C VA: 0x71DFF3C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x71E00C0 Offset: 0x71E00C0 VA: 0x71E00C0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x71E00C8 Offset: 0x71E00C8 VA: 0x71E00C8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x71E0108 Offset: 0x71E0108 VA: 0x71E0108 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LobbyPingInternal>d__29 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 39084
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string address; // 0x20
	public string idcName; // 0x28
	public List<NetworkDetection.PingInfo> infos; // 0x30
	public NetworkDetection <>4__this; // 0x38
	public NetworkDetection.TaskInfo task_info; // 0x40
	public bool oneTargetIp; // 0x48
	private Ping <ping>5__2; // 0x50
	private float <used_time>5__3; // 0x58

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x71DE370 Offset: 0x71DE370 VA: 0x71DE370
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x71E0110 Offset: 0x71E0110 VA: 0x71E0110 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x71E0114 Offset: 0x71E0114 VA: 0x71E0114 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x71E03A4 Offset: 0x71E03A4 VA: 0x71E03A4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x71E03AC Offset: 0x71E03AC VA: 0x71E03AC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x71E03EC Offset: 0x71E03EC VA: 0x71E03EC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LobbyPingTask>d__28 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 39085
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NetworkDetection <>4__this; // 0x20
	public string address; // 0x28
	public string idcName; // 0x30
	public List<NetworkDetection.PingInfo> infos; // 0x38
	public NetworkDetection.TaskInfo task_info; // 0x40
	private int <i>5__2; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x71DE264 Offset: 0x71DE264 VA: 0x71DE264
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x71E03F4 Offset: 0x71E03F4 VA: 0x71E03F4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x71E03F8 Offset: 0x71E03F8 VA: 0x71E03F8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x71E0520 Offset: 0x71E0520 VA: 0x71E0520 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x71E0528 Offset: 0x71E0528 VA: 0x71E0528 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x71E0568 Offset: 0x71E0568 VA: 0x71E0568 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <LobbyUDPPingTask>d__26 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 39086
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NetworkDetection.TaskInfo task_info; // 0x20
	public NetworkDetection <>4__this; // 0x28
	private bool <isMultiple>5__2; // 0x30
	private LobbyUdpPinger <pinger>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x71DE08C Offset: 0x71DE08C VA: 0x71DE08C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x71E0570 Offset: 0x71E0570 VA: 0x71E0570 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x71E0574 Offset: 0x71E0574 VA: 0x71E0574 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x71E0C68 Offset: 0x71E0C68 VA: 0x71E0C68 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x71E0C70 Offset: 0x71E0C70 VA: 0x71E0C70 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x71E0CB0 Offset: 0x71E0CB0 VA: 0x71E0CB0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <MultiPing>d__25 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 39087
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string address; // 0x20
	public List<NetworkDetection.PingInfo> infos; // 0x28
	public NetworkDetection <>4__this; // 0x30
	public NetworkDetection.TaskInfo task_info; // 0x38
	private Ping <ping>5__2; // 0x40
	private float <used_time>5__3; // 0x48

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x71DDFD4 Offset: 0x71DDFD4 VA: 0x71DDFD4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x71E0CB8 Offset: 0x71E0CB8 VA: 0x71E0CB8 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x71E0CBC Offset: 0x71E0CBC VA: 0x71E0CBC Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x71E1064 Offset: 0x71E1064 VA: 0x71E1064 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x71E106C Offset: 0x71E106C VA: 0x71E106C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x71E10AC Offset: 0x71E10AC VA: 0x71E10AC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <MultiUDPPing>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 39088
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NetworkDetection.TaskInfo task_info; // 0x20
	public NetworkDetection <>4__this; // 0x28
	private string <ping_address>5__2; // 0x30
	private float <start_time>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x71DDC78 Offset: 0x71DDC78 VA: 0x71DDC78
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x71E10B4 Offset: 0x71E10B4 VA: 0x71E10B4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x71E10B8 Offset: 0x71E10B8 VA: 0x71E10B8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x71E1F24 Offset: 0x71E1F24 VA: 0x71E1F24 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x71E1F2C Offset: 0x71E1F2C VA: 0x71E1F2C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x71E1F6C Offset: 0x71E1F6C VA: 0x71E1F6C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <TestCDN>d__37 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 39089
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public NetworkDetection <>4__this; // 0x20
	public string url; // 0x28
	private UnityWebRequest <webRequest>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x71DF6B0 Offset: 0x71DF6B0 VA: 0x71DF6B0
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x71E1F74 Offset: 0x71E1F74 VA: 0x71E1F74 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x71E1F78 Offset: 0x71E1F78 VA: 0x71E1F78 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x71E21D0 Offset: 0x71E21D0 VA: 0x71E21D0 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x71E21D8 Offset: 0x71E21D8 VA: 0x71E21D8 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x71E2218 Offset: 0x71E2218 VA: 0x71E2218 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
