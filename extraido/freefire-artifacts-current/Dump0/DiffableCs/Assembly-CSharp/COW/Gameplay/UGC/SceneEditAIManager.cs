// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class SceneEditAIManager : SingletonModule<SceneEditAIManager> // TypeDefIndex: 32828
{

	// Fields
	public List<AICmd> AllAILog; // 0x18
	public List<AICmd> LastSaveAICmdLog; // 0x20
	public static readonly float DeltaMgn; // 0x0
	public ExportAILogAll ExportAILogs; // 0x28
	public float GameTime; // 0x30
	public string LastSelectEntityID; // 0x38
	public uint TemplateID; // 0x40
	public uint AreaID; // 0x44
	public uint MapID; // 0x48
	public string WorkShopCode; // 0x50
	private bool m_Enable; // 0x58
	public Dictionary<long, List<AICmd>> LastDeltaTimeAllSetProperty; // 0x60
	private bool m_ThisFrameHasAddLog; // 0x68
	private Dictionary<long, UnityHttpRequest> m_RunningRequest; // 0x70
	private MonoBehaviour m_CorObject; // 0x78
	private List<AICmd> m_ProcessTempList; // 0x80
	private string m_lastUploadError; // 0x88
	private static CSGIProxyReq m_reqCache; // 0x8
	[CompilerGenerated]
	private static long <CurrentRequestID>k__BackingField; // 0x10
	public const long INVALID_REQUEST_ID = -1;
	private StringBuilder m_sbContent; // 0x90
	private StringBuilder m_sbAudio; // 0x98
	private MutableString m_stringBuffer; // 0xA0
	private Dictionary<string, string> m_CustomHeadersCache; // 0xA8
	private byte[] m_remainingProtobufData; // 0xB0
	private int m_remainingProtobufLength; // 0xB8
	private StringBuilder m_pendingMarkdownBuffer; // 0xC0
	private SceneEditAIManager.MarkdownImageState m_markdownState; // 0xC8
	private int m_bracketDepth; // 0xCC
	private int m_parenDepth; // 0xD0

	// Properties
	public bool Enable { get; }
	public static long CurrentRequestID { get; set; }

	// Methods

	// RVA: 0x5747380 Offset: 0x5747380 VA: 0x5747380
	public bool get_Enable() { }

	// RVA: 0x57473E0 Offset: 0x57473E0 VA: 0x57473E0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x57474DC Offset: 0x57474DC VA: 0x57474DC Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x57475DC Offset: 0x57475DC VA: 0x57475DC
	public void Init(MonoBehaviour coroutinueRoot) { }

	// RVA: 0x574764C Offset: 0x574764C VA: 0x574764C
	private void InternalAddLog(AICmd log) { }

	// RVA: 0x5747818 Offset: 0x5747818 VA: 0x5747818
	private void InternalRemoveLog() { }

	// RVA: 0x57478CC Offset: 0x57478CC VA: 0x57478CC
	public void CheckAndAddSelectLog(string EntityID) { }

	// RVA: 0x5748094 Offset: 0x5748094 VA: 0x5748094
	public void AddSetPropertyLog(string EntityID, long propertyID, string value) { }

	// RVA: 0x574887C Offset: 0x574887C VA: 0x574887C
	public void OnGameInit() { }

	// RVA: 0x5748B00 Offset: 0x5748B00 VA: 0x5748B00
	public void OnAgentDestroy() { }

	// RVA: 0x5748D48 Offset: 0x5748D48 VA: 0x5748D48
	public void OnLogicSetAttrEvt(GEvent evt) { }

	// RVA: 0x5748734 Offset: 0x5748734 VA: 0x5748734
	public SceneEditAIManager.ExportQuaternion ConvertToQuaternionFromString(string value) { }

	// RVA: 0x5748608 Offset: 0x5748608 VA: 0x5748608
	public SceneEditAIManager.ExportVector3 ConvertToVector3FromString(string value) { }

	// RVA: 0x57484F4 Offset: 0x57484F4 VA: 0x57484F4
	public SceneEditAIManager.ExportVector2 ConvertToVector2FromString(string value) { }

	// RVA: 0x5747A28 Offset: 0x5747A28 VA: 0x5747A28
	private void ProcessPropertySet() { }

	// RVA: 0x5748ED0 Offset: 0x5748ED0 VA: 0x5748ED0
	public void OnSave() { }

	// RVA: 0x574906C Offset: 0x574906C VA: 0x574906C
	public void OnUpdate() { }

	// RVA: 0x57490F8 Offset: 0x57490F8 VA: 0x57490F8
	public void SetInitParams(uint templateID = 0, uint mapID = 0, uint areaID = 0, string workshopCode = "") { }

	// RVA: 0x5749198 Offset: 0x5749198 VA: 0x5749198
	private string ExportAllLogCmdsString() { }

	// RVA: 0x5749784 Offset: 0x5749784 VA: 0x5749784
	private byte[] ExportAllLogCmdBytesInternal() { }

	// RVA: 0x5749B0C Offset: 0x5749B0C VA: 0x5749B0C
	public void ExportAndUploadAllLogCmdBytes() { }

	// RVA: 0x5749D64 Offset: 0x5749D64 VA: 0x5749D64
	public void UploadAllAILog(string url, byte[] data) { }

	[IteratorStateMachine]
	// RVA: 0x5749E74 Offset: 0x5749E74 VA: 0x5749E74
	private IEnumerator UploadAllAILogInternal(string url, byte[] data) { }

	[CompilerGenerated]
	// RVA: 0x5749F8C Offset: 0x5749F8C VA: 0x5749F8C
	public static long get_CurrentRequestID() { }

	[CompilerGenerated]
	// RVA: 0x574A008 Offset: 0x574A008 VA: 0x574A008
	private static void set_CurrentRequestID(long value) { }

	// RVA: 0x574A094 Offset: 0x574A094 VA: 0x574A094
	public void ResetRequestID() { }

	// RVA: 0x574A190 Offset: 0x574A190 VA: 0x574A190
	public static void SendHoudiniReq(EUGCGICMDID cmdID, byte[] data, Action<HttpErrorCode, object> onFinished) { }

	// RVA: 0x574A400 Offset: 0x574A400 VA: 0x574A400
	public long SendRequestToGI(EUGCGICMDID cmdID, EUGCGIPROTOCOL protocol, byte[] req, float reqTimeout, Action<NNMNFMPCOIH, NDJMBMCHIBL, byte[]> onFinished) { }

	[IDTag(1)]
	// RVA: 0x574AB4C Offset: 0x574AB4C VA: 0x574AB4C
	public long SendRequestToGIForPersona(EUGCGICMDID cmdID, EUGCGIPROTOCOL protocol, byte[] data, float reqTimeout, string personaID, Action<LLMResponse> onFinished) { }

	[IDTag(0)]
	// RVA: 0x574ACD0 Offset: 0x574ACD0 VA: 0x574ACD0
	public long SendRequestToGIForPersona(EUGCGICMDID cmdID, EUGCGIPROTOCOL protocol, byte[] req, int reqTimeOut, string personaID, bool sendImmediately, Action<LLMStreamResponseBase> onFinished, Action<LLMStreamResponseBase> onUpdate) { }

	// RVA: 0x574B494 Offset: 0x574B494 VA: 0x574B494
	public UnityHttpRequest SendRequestToGIForAssistant(EUGCGICMDID cmdID, byte[] data, int reqTimeOut, Action<AIAssistantResponse> onFinished, Action<AIAssistantResponse> onUpdate) { }

	// RVA: 0x574B8D0 Offset: 0x574B8D0 VA: 0x574B8D0
	public UnityHttpRequest SendRequestToGIForASR(EUGCGICMDID cmdID, byte[] data, int reqTimeOut, Action<AIAssistantResponse> onFinished) { }

	// RVA: 0x574BCA4 Offset: 0x574BCA4 VA: 0x574BCA4
	public long SendRequestToGIForBotAgent(long ticketID, byte[] data, int reqTimeOut, string personaID, bool sendImmediately, Action<long, LLMStreamResponseForJson> onFinished, Action<long, LLMStreamResponseForJson> onUpdate) { }

	// RVA: 0x574BE5C Offset: 0x574BE5C VA: 0x574BE5C
	private string ProcessContentChunk(string newContent) { }

	// RVA: 0x574C268 Offset: 0x574C268 VA: 0x574C268
	private bool ProcessMarkdownCharacter(char c, bool isEscaped) { }

	// RVA: 0x574C44C Offset: 0x574C44C VA: 0x574C44C
	private void ResetMarkdownState() { }

	// RVA: 0x574C4BC Offset: 0x574C4BC VA: 0x574C4BC
	private void ResetFilteringState() { }

	// RVA: 0x574A894 Offset: 0x574A894 VA: 0x574A894
	private bool PackGIRequest(EUGCGIPROTOCOL protocol, byte[] req, out byte[] outBytes) { }

	// RVA: 0x574C550 Offset: 0x574C550 VA: 0x574C550
	private string GetContentType(EUGCGIPROTOCOL protocol) { }

	// RVA: 0x574A9C8 Offset: 0x574A9C8 VA: 0x574A9C8
	private string GenerateTraceIDAndUpdateHeader(EUGCGIPROTOCOL protocol) { }

	[IDTag(0)]
	// RVA: 0x574C640 Offset: 0x574C640 VA: 0x574C640
	public void GetContentDelta(string jsonString, ref AIAssistantResponse result) { }

	// RVA: 0x574CB20 Offset: 0x574CB20 VA: 0x574CB20
	public void GetContentDeltaForASR(string jsonString, ref AIAssistantResponse result) { }

	[IDTag(1)]
	// RVA: 0x574CD48 Offset: 0x574CD48 VA: 0x574CD48
	public void GetContentDelta(string jsonString, ref LLMStreamResponseBase result) { }

	[IDTag(2)]
	// RVA: 0x574D3F0 Offset: 0x574D3F0 VA: 0x574D3F0
	public void GetContentDelta(byte[] unreadDataBuffer, int startIndex, int unreadDataLength, ref LLMStreamResponseBase result) { }

	// RVA: 0x574DDB4 Offset: 0x574DDB4 VA: 0x574DDB4
	private void RemoveRunningRequest(long requestID) { }

	// RVA: 0x574DF0C Offset: 0x574DF0C VA: 0x574DF0C
	public void ClearRunningRequest() { }

	// RVA: 0x574E100 Offset: 0x574E100 VA: 0x574E100
	public void .ctor() { }

	// RVA: 0x574E41C Offset: 0x574E41C VA: 0x574E41C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ExportQuaternion // TypeDefIndex: 32815
{

	// Fields
	public string X; // 0x10
	public string Y; // 0x18
	public string Z; // 0x20
	public string W; // 0x28

	// Methods

	// RVA: 0x5748E38 Offset: 0x5748E38 VA: 0x5748E38
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ExportVector3 // TypeDefIndex: 32816
{

	// Fields
	public string X; // 0x10
	public string Y; // 0x18
	public string Z; // 0x20

	// Methods

	// RVA: 0x5748E40 Offset: 0x5748E40 VA: 0x5748E40
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ExportVector2 // TypeDefIndex: 32817
{

	// Fields
	public string X; // 0x10
	public string Y; // 0x18

	// Methods

	// RVA: 0x5748E48 Offset: 0x5748E48 VA: 0x5748E48
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum MarkdownImageState // TypeDefIndex: 32818
{

	// Fields
	public int value__; // 0x0
	public const SceneEditAIManager.MarkdownImageState Normal = 0;
	public const SceneEditAIManager.MarkdownImageState FoundExclamation = 1;
	public const SceneEditAIManager.MarkdownImageState FoundOpenBracket = 2;
	public const SceneEditAIManager.MarkdownImageState InAltText = 3;
	public const SceneEditAIManager.MarkdownImageState FoundCloseBracket = 4;
	public const SceneEditAIManager.MarkdownImageState FoundOpenParen = 5;
	public const SceneEditAIManager.MarkdownImageState InImagePath = 6;
	public const SceneEditAIManager.MarkdownImageState Complete = 7;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32819
{

	// Fields
	public static readonly SceneEditAIManager.<>c <>9; // 0x0
	public static Comparison<AICmd> <>9__31_0; // 0x8

	// Methods

	// RVA: 0x574E4B0 Offset: 0x574E4B0 VA: 0x574E4B0
	private static void .cctor() { }

	// RVA: 0x574E514 Offset: 0x574E514 VA: 0x574E514
	public void .ctor() { }

	// RVA: 0x574E51C Offset: 0x574E51C VA: 0x574E51C
	internal int <ProcessPropertySet>b__31_0(AICmd a, AICmd b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0 // TypeDefIndex: 32820
{

	// Fields
	public byte[] bytes; // 0x10

	// Methods

	// RVA: 0x5749D5C Offset: 0x5749D5C VA: 0x5749D5C
	public void .ctor() { }

	// RVA: 0x574E544 Offset: 0x574E544 VA: 0x574E544
	internal void <ExportAndUploadAllLogCmdBytes>b__0(HttpErrorCode errorCode, object res) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass52_0 // TypeDefIndex: 32821
{

	// Fields
	public EUGCGICMDID cmdID; // 0x10
	public string traceID; // 0x18
	public Action<NNMNFMPCOIH, NDJMBMCHIBL, byte[]> onFinished; // 0x20

	// Methods

	// RVA: 0x574A88C Offset: 0x574A88C VA: 0x574A88C
	public void .ctor() { }

	// RVA: 0x574E608 Offset: 0x574E608 VA: 0x574E608
	internal void <SendRequestToGI>b__0(HttpErrorCode httpError, object respObj) { }

	// RVA: 0x574ECE8 Offset: 0x574ECE8 VA: 0x574ECE8
	internal void <SendRequestToGI>b__1(HttpErrorCode httpError, object respObj) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0 // TypeDefIndex: 32822
{

	// Fields
	public string personaID; // 0x10
	public EUGCGIPROTOCOL protocol; // 0x18
	public Action<LLMResponse> onFinished; // 0x20

	// Methods

	// RVA: 0x574ACC8 Offset: 0x574ACC8 VA: 0x574ACC8
	public void .ctor() { }

	// RVA: 0x574F0E0 Offset: 0x574F0E0 VA: 0x574F0E0
	internal void <SendRequestToGIForPersona>b__0(NNMNFMPCOIH giError, NDJMBMCHIBL giWarning, byte[] respData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass54_0 // TypeDefIndex: 32823
{

	// Fields
	public LLMStreamResponseBase result; // 0x10
	public EUGCGICMDID cmdID; // 0x18
	public string traceID; // 0x20
	public Action<LLMStreamResponseBase> onFinished; // 0x28
	public SceneEditAIManager <>4__this; // 0x30
	public bool hasRecordLatency; // 0x38
	public double startTimeMs; // 0x40
	public string personaID; // 0x48
	public string remainingJsonString; // 0x50
	public Action<LLMStreamResponseBase> onUpdate; // 0x58

	// Methods

	// RVA: 0x574B48C Offset: 0x574B48C VA: 0x574B48C
	public void .ctor() { }

	// RVA: 0x574F580 Offset: 0x574F580 VA: 0x574F580
	internal void <SendRequestToGIForPersona>b__0(HttpErrorCode httpError, byte[] allData, int dataLength) { }

	// RVA: 0x574FB98 Offset: 0x574FB98 VA: 0x574FB98
	internal void <SendRequestToGIForPersona>b__1(HttpErrorCode httpError, byte[] allData, int dataLength) { }

	// RVA: 0x5750250 Offset: 0x5750250 VA: 0x5750250
	internal void <SendRequestToGIForPersona>b__2(byte[] unreadDataBuffer, int startIndex, int unreadDataLength) { }

	// RVA: 0x5750540 Offset: 0x5750540 VA: 0x5750540
	internal void <SendRequestToGIForPersona>b__3(byte[] unreadDataBuffer, int startIndex, int unreadDataLength) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass55_0 // TypeDefIndex: 32824
{

	// Fields
	public AIAssistantResponse result; // 0x10
	public EUGCGICMDID cmdID; // 0x18
	public string traceID; // 0x20
	public Action<AIAssistantResponse> onFinished; // 0x28
	public SceneEditAIManager <>4__this; // 0x30
	public Action<AIAssistantResponse> onUpdate; // 0x38

	// Methods

	// RVA: 0x574B8C8 Offset: 0x574B8C8 VA: 0x574B8C8
	public void .ctor() { }

	// RVA: 0x5750650 Offset: 0x5750650 VA: 0x5750650
	internal void <SendRequestToGIForAssistant>b__0(HttpErrorCode httpError, byte[] allData, int dataLength) { }

	// RVA: 0x5750C6C Offset: 0x5750C6C VA: 0x5750C6C
	internal void <SendRequestToGIForAssistant>b__1(byte[] dataBytes, int start, int count) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass56_0 // TypeDefIndex: 32825
{

	// Fields
	public SceneEditAIManager <>4__this; // 0x10
	public AIAssistantResponse result; // 0x18
	public EUGCGICMDID cmdID; // 0x20
	public string traceID; // 0x28
	public Action<AIAssistantResponse> onFinished; // 0x30

	// Methods

	// RVA: 0x574BC9C Offset: 0x574BC9C VA: 0x574BC9C
	public void .ctor() { }

	// RVA: 0x5750D5C Offset: 0x5750D5C VA: 0x5750D5C
	internal void <SendRequestToGIForASR>b__0(HttpErrorCode httpError, byte[] allData, int dataLength) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass57_0 // TypeDefIndex: 32826
{

	// Fields
	public Action<long, LLMStreamResponseForJson> onFinished; // 0x10
	public long ticketID; // 0x18
	public Action<long, LLMStreamResponseForJson> onUpdate; // 0x20

	// Methods

	// RVA: 0x574BE54 Offset: 0x574BE54 VA: 0x574BE54
	public void .ctor() { }

	// RVA: 0x5751254 Offset: 0x5751254 VA: 0x5751254
	internal void <SendRequestToGIForBotAgent>b__0(LLMStreamResponseBase result) { }

	// RVA: 0x5751368 Offset: 0x5751368 VA: 0x5751368
	internal void <SendRequestToGIForBotAgent>b__1(LLMStreamResponseBase result) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <UploadAllAILogInternal>d__43 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 32827
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string url; // 0x20
	public byte[] data; // 0x28
	public SceneEditAIManager <>4__this; // 0x30
	private UnityWebRequest <www>5__2; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x5749F60 Offset: 0x5749F60 VA: 0x5749F60
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x575147C Offset: 0x575147C VA: 0x575147C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x5751574 Offset: 0x5751574 VA: 0x5751574 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x57519D4 Offset: 0x57519D4 VA: 0x57519D4
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x5751AE8 Offset: 0x5751AE8 VA: 0x5751AE8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x5751AF0 Offset: 0x5751AF0 VA: 0x5751AF0 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x5751B30 Offset: 0x5751B30 VA: 0x5751B30 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
