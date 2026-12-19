// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelRoomRuleShare : UIBaseModel // TypeDefIndex: 26985
{

	// Fields
	private const float RequestTimeout = 20;
	private readonly WaitingResponseHandler m_WaitingHandler; // 0x20
	private Action m_CancelRequests; // 0x28
	private RoomPresetRecord m_ReceivedPreset; // 0x30
	[CompilerGenerated]
	private RoomRuleShareCardData <GeneratedCard>k__BackingField; // 0x38

	// Properties
	public RoomRuleShareCardData GeneratedCard { get; set; }
	public bool IsPending { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x4CCE188 Offset: 0x4CCE188 VA: 0x4CCE188
	public RoomRuleShareCardData get_GeneratedCard() { }

	[CompilerGenerated]
	// RVA: 0x4CCE190 Offset: 0x4CCE190 VA: 0x4CCE190
	private void set_GeneratedCard(RoomRuleShareCardData value) { }

	// RVA: 0x4CCE198 Offset: 0x4CCE198 VA: 0x4CCE198
	public bool get_IsPending() { }

	// RVA: 0x4CCE2C0 Offset: 0x4CCE2C0 VA: 0x4CCE2C0 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4CCE320 Offset: 0x4CCE320 VA: 0x4CCE320 Slot: 9
	public override void Logout(object[] data) { }

	// RVA: 0x4CCE398 Offset: 0x4CCE398 VA: 0x4CCE398
	public void CancelRequests() { }

	// RVA: 0x4CCE428 Offset: 0x4CCE428 VA: 0x4CCE428
	public static RoomRuleShareCardData CreateRoomCard(RoomInfo room) { }

	// RVA: 0x4CCE8A8 Offset: 0x4CCE8A8 VA: 0x4CCE8A8
	public bool RequestGeneratePresetShare(ulong presetId, Action<RoomRuleShareCardData> callback) { }

	// RVA: 0x4CCEBE8 Offset: 0x4CCEBE8 VA: 0x4CCEBE8
	public bool RequestResolvePresetShare(string shareCode, Action<bool> callback) { }

	// RVA: 0x4CCEE30 Offset: 0x4CCEE30 VA: 0x4CCEE30
	private static RoomPresetRecord ReadSharedPreset(RoomPresetSetting setting) { }

	// RVA: 0x4CCF3C4 Offset: 0x4CCF3C4 VA: 0x4CCF3C4
	public RoomPresetShareImport PrepareReceivedPreset() { }

	// RVA: 0x4CCF69C Offset: 0x4CCF69C VA: 0x4CCF69C
	private static RoomPresetRecord FindDuplicate(IList<RoomPresetRecord> records, RoomPresetRecord candidate) { }

	// RVA: 0x4CCFA44 Offset: 0x4CCFA44 VA: 0x4CCFA44
	private static bool HasSameEffectiveRules(RoomCreateReq left, RoomCreateReq right) { }

	// RVA: 0x4CCFAE0 Offset: 0x4CCFAE0 VA: 0x4CCFAE0
	private static RoomCreateReq GetEffectiveRules(RoomCreateReq source) { }

	// RVA: -1 Offset: -1
	private bool SendRequest<T>(ServiceMessageTypeHTTP command, object data, Action<HttpErrorCode, object> finished) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79E1370 Offset: 0x79E1370 VA: 0x79E1370
	|-UIModelRoomRuleShare.SendRequest<object>
	|
	|-RVA: 0x79E191C Offset: 0x79E191C VA: 0x79E191C
	|-UIModelRoomRuleShare.SendRequest<__Il2CppFullySharedGenericType>
	*/

	// RVA: 0x4CCFD34 Offset: 0x4CCFD34 VA: 0x4CCFD34
	public void .ctor() { }

	// RVA: 0x4CCFDAC Offset: 0x4CCFDAC VA: 0x4CCFDAC
	public void <>iFixBaseProxy_Logout(object[] P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 26982
{

	// Fields
	public UIModelRoomPreset presets; // 0x10
	public ulong presetId; // 0x18
	public RoomPresetRecord saved; // 0x20
	public UIModelRoomRuleShare <>4__this; // 0x28
	public Action<RoomRuleShareCardData> callback; // 0x30

	// Methods

	// RVA: 0x4CCEBE0 Offset: 0x4CCEBE0 VA: 0x4CCEBE0
	public void .ctor() { }

	// RVA: 0x4CCFDB4 Offset: 0x4CCFDB4 VA: 0x4CCFDB4
	internal void <RequestGeneratePresetShare>b__0(HttpErrorCode error, object response) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 26983
{

	// Fields
	public UIModelRoomRuleShare <>4__this; // 0x10
	public Action<bool> callback; // 0x18

	// Methods

	// RVA: 0x4CCEE28 Offset: 0x4CCEE28 VA: 0x4CCEE28
	public void .ctor() { }

	// RVA: 0x4CD01B8 Offset: 0x4CD01B8 VA: 0x4CD01B8
	internal void <RequestResolvePresetShare>b__0(HttpErrorCode error, object response) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass21_0<T> // TypeDefIndex: 26984
{

	// Fields
	public uint timeoutId; // 0x0
	public UIModelRoomRuleShare <>4__this; // 0x0
	public string cmd; // 0x0
	public Action cancel; // 0x0
	public bool completed; // 0x0
	public HttpRequest request; // 0x0
	public Action cleanup; // 0x0
	public Action<HttpErrorCode, object> finished; // 0x0
	public Action<HttpErrorCode, object> complete; // 0x0

	// Methods

	// RVA: -1 Offset: -1
	public void .ctor() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B32A7C Offset: 0x7B32A7C VA: 0x7B32A7C
	|-UIModelRoomRuleShare.<>c__DisplayClass21_0<object>..ctor
	|
	|-RVA: 0x7B32CF8 Offset: 0x7B32CF8 VA: 0x7B32CF8
	|-UIModelRoomRuleShare.<>c__DisplayClass21_0<__Il2CppFullySharedGenericType>..ctor
	*/

	// RVA: -1 Offset: -1
	internal void <SendRequest>b__0() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B32A84 Offset: 0x7B32A84 VA: 0x7B32A84
	|-UIModelRoomRuleShare.<>c__DisplayClass21_0<object>.<SendRequest>b__0
	|
	|-RVA: 0x7B32D00 Offset: 0x7B32D00 VA: 0x7B32D00
	|-UIModelRoomRuleShare.<>c__DisplayClass21_0<__Il2CppFullySharedGenericType>.<SendRequest>b__0
	*/

	// RVA: -1 Offset: -1
	internal void <SendRequest>b__1() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B32B98 Offset: 0x7B32B98 VA: 0x7B32B98
	|-UIModelRoomRuleShare.<>c__DisplayClass21_0<object>.<SendRequest>b__1
	|
	|-RVA: 0x7B32E14 Offset: 0x7B32E14 VA: 0x7B32E14
	|-UIModelRoomRuleShare.<>c__DisplayClass21_0<__Il2CppFullySharedGenericType>.<SendRequest>b__1
	*/

	// RVA: -1 Offset: -1
	internal void <SendRequest>b__2(HttpErrorCode error, object response) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B32BF8 Offset: 0x7B32BF8 VA: 0x7B32BF8
	|-UIModelRoomRuleShare.<>c__DisplayClass21_0<object>.<SendRequest>b__2
	|
	|-RVA: 0x7B32E74 Offset: 0x7B32E74 VA: 0x7B32E74
	|-UIModelRoomRuleShare.<>c__DisplayClass21_0<__Il2CppFullySharedGenericType>.<SendRequest>b__2
	*/

	// RVA: -1 Offset: -1
	internal void <SendRequest>b__3() { }
	/* GenericInstMethod :
	|
	|-RVA: 0x7B32C7C Offset: 0x7B32C7C VA: 0x7B32C7C
	|-UIModelRoomRuleShare.<>c__DisplayClass21_0<object>.<SendRequest>b__3
	|
	|-RVA: 0x7B32EF8 Offset: 0x7B32EF8 VA: 0x7B32EF8
	|-UIModelRoomRuleShare.<>c__DisplayClass21_0<__Il2CppFullySharedGenericType>.<SendRequest>b__3
	*/
}
