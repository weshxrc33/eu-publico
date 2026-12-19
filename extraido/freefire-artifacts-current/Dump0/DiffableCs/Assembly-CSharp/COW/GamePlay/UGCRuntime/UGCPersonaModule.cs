// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCPersonaModule : IUGCModule // TypeDefIndex: 38519
{

	// Fields
	public string RoomID; // 0x10
	public string Duration; // 0x18
	private string m_Nickname; // 0x20
	public OODMFHJOHOP PersonaSetting; // 0x28
	public List<UIHudUGC_LLMChatController> AllLLMChatHud; // 0x30
	private StringBuilder m_sb; // 0x38
	private StringBuilder m_currentPart; // 0x40
	private byte[] m_byteBuffer; // 0x48
	private LinkedList<UGCPersonaModule.CacheAudioDataItem> m_CacheAudioDataList; // 0x50
	private Dictionary<long, MemoryStream> m_VoiceRecordDataMap; // 0x58
	private UGCPersonaModule.PlayingAudioContext m_PlayingAudioContext; // 0x60
	private UGCRuntime m_ugcRuntime; // 0x68
	public Dictionary<string, List<string>> ObserverMap; // 0x70
	private bool m_IsSendingCreateRoom; // 0x78
	public bool HasCreateRoom; // 0x79
	private object[] m_EventArgs1; // 0x80
	private object[] m_EventArgs2; // 0x88
	private ulong lastSendTime; // 0x90
	private UserControlHandler userCtrl; // 0x98

	// Properties
	public string Nickname { get; set; }
	public string UserID { get; }
	private UserControlHandler UserCtrl { get; }

	// Methods

	// RVA: 0x7018350 Offset: 0x7018350 VA: 0x7018350
	public string get_Nickname() { }

	// RVA: 0x7018424 Offset: 0x7018424 VA: 0x7018424
	public void set_Nickname(string value) { }

	// RVA: 0x70184B0 Offset: 0x70184B0 VA: 0x70184B0
	public string get_UserID() { }

	// RVA: 0x7018568 Offset: 0x7018568 VA: 0x7018568 Slot: 4
	private void COW.GamePlay.UGCRuntime.IUGCModule.Init(object[] args) { }

	// RVA: 0x7019358 Offset: 0x7019358 VA: 0x7019358
	public void OnTickEventHandle() { }

	// RVA: 0x70197F4 Offset: 0x70197F4 VA: 0x70197F4
	public UGCPersonaModule Create(UGCRuntime ugcRuntime) { }

	// RVA: 0x701986C Offset: 0x701986C VA: 0x701986C Slot: 5
	private void COW.GamePlay.UGCRuntime.IUGCModule.LoadParameters(Dictionary<object, object> parameters) { }

	// RVA: 0x7019AD8 Offset: 0x7019AD8 VA: 0x7019AD8 Slot: 6
	private void COW.GamePlay.UGCRuntime.IUGCModule.Destroy() { }

	// RVA: 0x7019C60 Offset: 0x7019C60 VA: 0x7019C60
	public List<string> GetObservers(string personaID) { }

	// RVA: 0x7018A78 Offset: 0x7018A78 VA: 0x7018A78
	private string GenerateRoomID(bool isShortTerm) { }

	// RVA: 0x7018B88 Offset: 0x7018B88 VA: 0x7018B88
	public void RequestCreateRoom(int retryCount) { }

	// RVA: 0x7019D2C Offset: 0x7019D2C VA: 0x7019D2C
	public long UGCAPIChatToPersona(string personaID, string content, string role, bool shouldReply) { }

	// RVA: 0x701A478 Offset: 0x701A478 VA: 0x701A478
	public long UGCAPIChatToPersonaStream(string personaID, string content, string role, bool shouldReply) { }

	// RVA: 0x701AC7C Offset: 0x701AC7C VA: 0x701AC7C
	public long UGCAPIUpdateContextToPersona(string personaID, string context, bool shouldReply) { }

	// RVA: 0x701B2A8 Offset: 0x701B2A8 VA: 0x701B2A8
	public void UGCAPIFeedbackToPersona(string responseID, bool likeOrDislike) { }

	// RVA: 0x701B594 Offset: 0x701B594 VA: 0x701B594
	public void UGCAPIRollbackPersonaMemory(string responseID) { }

	// RVA: 0x701B834 Offset: 0x701B834 VA: 0x701B834
	public long UGCAPIChatToPersonaVoice(string personaID, string content, string role, bool autoPlay) { }

	// RVA: 0x701A5E4 Offset: 0x701A5E4 VA: 0x701A5E4
	public long RequestChatStream(string content, string personaID, string role, bool shouldReply, bool voiceReply, Action<LLMStreamResponseBase> onFinished, Action<LLMStreamResponseBase> onUpdate) { }

	// RVA: 0x701B9B0 Offset: 0x701B9B0 VA: 0x701B9B0
	public void ReceiveChatStream_OnUpdate(LLMStreamResponseBase resp) { }

	// RVA: 0x701C5B4 Offset: 0x701C5B4 VA: 0x701C5B4
	private void ReceiveChatStream_OnFinished(LLMStreamResponseBase resp) { }

	// RVA: 0x701C1FC Offset: 0x701C1FC VA: 0x701C1FC
	private void OnUpdateVoiceDataForJson(LLMStreamResponseForJson resp) { }

	// RVA: 0x701C030 Offset: 0x701C030 VA: 0x701C030
	private void OnUpdateVoiceDataForProtobuf(LLMStreamResponseForProtobuf resp) { }

	// RVA: 0x701CE54 Offset: 0x701CE54 VA: 0x701CE54
	private void SetPlayStreamVoiceDelayCall(LLMStreamResponseBase resp) { }

	// RVA: 0x701D114 Offset: 0x701D114 VA: 0x701D114
	private void SplitStringsAndUpload(StringBuilder input, long requestID) { }

	// RVA: 0x701D3F8 Offset: 0x701D3F8 VA: 0x701D3F8
	private void RecordVoiceDataForJson(byte[] data, int length, long requestID) { }

	// RVA: 0x701CBCC Offset: 0x701CBCC VA: 0x701CBCC
	private void OnFinishVoiceDataForJson(LLMStreamResponseForJson resp) { }

	// RVA: 0x701CA0C Offset: 0x701CA0C VA: 0x701CA0C
	private void OnFinishVoiceDataForProtobuf(LLMStreamResponseForProtobuf resp) { }

	// RVA: 0x7019E54 Offset: 0x7019E54 VA: 0x7019E54
	private long RequestChat(string personaID, string content, string role, bool shouldReply, Action<LLMResponse> onFinished) { }

	// RVA: 0x701D7F8 Offset: 0x701D7F8 VA: 0x701D7F8
	private void ReceiveChat_OnFinished(LLMResponse resp) { }

	// RVA: 0x7019440 Offset: 0x7019440 VA: 0x7019440
	private void StopPlayingAudio() { }

	// RVA: 0x7019718 Offset: 0x7019718 VA: 0x7019718
	public void CheckSendLog() { }

	// RVA: 0x701DFE4 Offset: 0x701DFE4 VA: 0x701DFE4
	private UserControlHandler get_UserCtrl() { }

	// RVA: 0x701E0F8 Offset: 0x701E0F8 VA: 0x701E0F8
	public void RefreshRightBtnTouchingArea() { }

	// RVA: 0x701D5A4 Offset: 0x701D5A4 VA: 0x701D5A4
	private void AddCacheAudioData(UGCPersonaModule.CacheAudioDataItem item) { }

	// RVA: 0x701E318 Offset: 0x701E318 VA: 0x701E318
	private UGCPersonaModule.CacheAudioDataItem GetCacheAudioData(long requestID) { }

	// RVA: 0x701E514 Offset: 0x701E514 VA: 0x701E514
	public void PlayCacheAudioData(long requestID) { }

	// RVA: 0x701E764 Offset: 0x701E764 VA: 0x701E764
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class CacheAudioDataItem // TypeDefIndex: 38514
{

	// Fields
	public long requestID; // 0x10
	public string personaID; // 0x18
	public int GIError; // 0x20
	public byte[] audioData; // 0x28

	// Methods

	// RVA: 0x701E9F8 Offset: 0x701E9F8 VA: 0x701E9F8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class PlayingAudioContext // TypeDefIndex: 38515
{

	// Fields
	public uint PlayDelayCallID; // 0x10
	public long PlayingAudioID; // 0x18
	public long ToChangeAudioID; // 0x20
	public string PersonaID; // 0x28
	public int GIError; // 0x30
	public bool ReceiveEnd; // 0x34
	public bool VoicePlayStarted; // 0x35

	// Methods

	// RVA: 0x701EA5C Offset: 0x701EA5C VA: 0x701EA5C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 38516
{

	// Fields
	public static readonly UGCPersonaModule.<>c <>9; // 0x0
	public static Func<IJMGJFMJOGJ, string> <>9__27_1; // 0x8
	public static Func<IJMGJFMJOGJ, string> <>9__27_2; // 0x10

	// Methods

	// RVA: 0x701EAD0 Offset: 0x701EAD0 VA: 0x701EAD0
	private static void .cctor() { }

	// RVA: 0x701EB34 Offset: 0x701EB34 VA: 0x701EB34
	public void .ctor() { }

	// RVA: 0x701EB3C Offset: 0x701EB3C VA: 0x701EB3C
	internal string <RequestCreateRoom>b__27_1(IJMGJFMJOGJ personaData) { }

	// RVA: 0x701EB54 Offset: 0x701EB54 VA: 0x701EB54
	internal string <RequestCreateRoom>b__27_2(IJMGJFMJOGJ personaData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass27_0 // TypeDefIndex: 38517
{

	// Fields
	public UGCPersonaModule <>4__this; // 0x10
	public int retryCount; // 0x18

	// Methods

	// RVA: 0x701EB6C Offset: 0x701EB6C VA: 0x701EB6C
	public void .ctor() { }

	// RVA: 0x701EB74 Offset: 0x701EB74 VA: 0x701EB74
	internal void <RequestCreateRoom>b__0(NNMNFMPCOIH giError, NDJMBMCHIBL giWarning, byte[] giResp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass41_0 // TypeDefIndex: 38518
{

	// Fields
	public UGCPersonaModule <>4__this; // 0x10
	public LLMStreamResponseBase resp; // 0x18

	// Methods

	// RVA: 0x701ED9C Offset: 0x701ED9C VA: 0x701ED9C
	public void .ctor() { }

	// RVA: 0x701EDA4 Offset: 0x701EDA4 VA: 0x701EDA4
	internal void <SetPlayStreamVoiceDelayCall>b__0() { }

	// RVA: 0x701EE50 Offset: 0x701EE50 VA: 0x701EE50
	internal void <SetPlayStreamVoiceDelayCall>b__1() { }
}
