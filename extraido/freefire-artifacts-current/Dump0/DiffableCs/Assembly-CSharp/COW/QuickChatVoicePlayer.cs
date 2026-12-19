// Dll : Assembly-CSharp.dll
// Namespace: COW
internal sealed class QuickChatVoicePlayer // TypeDefIndex: 21849
{

	// Fields
	private uint m_QuickChatVoiceDelayCallID; // 0x10
	private List<QuickChatVoicePlayer.DeferredQuickChatVoiceRequest> m_DeferredQuickChatVoiceRequests; // 0x18
	private List<QuickChatVoicePlayer.DeferredQuickChatVoiceRequest> m_FlushingQuickChatVoiceRequests; // 0x20
	private float m_LastHelpMeQuickChatPlayShotTime; // 0x28
	private HashSet<uint> m_HelpMeMuteQuickChatIds; // 0x30
	private bool m_IsStartMatchEndShow; // 0x38

	// Methods

	// RVA: 0x381632C Offset: 0x381632C VA: 0x381632C
	public void Initialize() { }

	// RVA: 0x381649C Offset: 0x381649C VA: 0x381649C
	public void OnStartMatchEndShow() { }

	// RVA: 0x38164F8 Offset: 0x38164F8 VA: 0x38164F8
	public void Dispose() { }

	// RVA: 0x38165D4 Offset: 0x38165D4 VA: 0x38165D4
	private void CancelDelay() { }

	// RVA: 0x38166B8 Offset: 0x38166B8 VA: 0x38166B8
	public void Receive(GHCFMAEHCOF res) { }

	// RVA: 0x3816DA4 Offset: 0x3816DA4 VA: 0x3816DA4
	private static bool HasValidMessageParameters(GHCFMAEHCOF res) { }

	// RVA: 0x3817140 Offset: 0x3817140 VA: 0x3817140
	private void Dispatch(GHCFMAEHCOF res, uint id) { }

	// RVA: 0x3817B80 Offset: 0x3817B80 VA: 0x3817B80
	private void FlushDeferredQuickChatVoice() { }

	// RVA: 0x38173E0 Offset: 0x38173E0 VA: 0x38173E0
	private void TryPlayQuickChatVoice(uint senderID, uint quickChatID, bool isResponse, bool mute, uint autoChatIdValue, uint id) { }

	// RVA: 0x3817D00 Offset: 0x3817D00 VA: 0x3817D00
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class DeferredQuickChatVoiceRequest // TypeDefIndex: 21848
{

	// Fields
	public uint SenderID; // 0x10
	public uint QuickChatID; // 0x14
	public bool IsResponse; // 0x18
	public bool Mute; // 0x19
	public uint AutoChatId; // 0x1C
	public uint VoiceItemId; // 0x20

	// Methods

	// RVA: 0x3817B78 Offset: 0x3817B78 VA: 0x3817B78
	public void .ctor() { }
}
