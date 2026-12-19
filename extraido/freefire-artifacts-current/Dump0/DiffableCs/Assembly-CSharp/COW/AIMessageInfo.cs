// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AIMessageInfo // TypeDefIndex: 25287
{

	// Fields
	public string Content; // 0x10
	public string MessageId; // 0x18
	public int MessageIndex; // 0x20
	public bool IsSelf; // 0x24
	public bool IsLike; // 0x25
	public bool IsDislike; // 0x26
	public bool IsLoading; // 0x27
	public bool isFullText; // 0x28
	public bool IsToptip; // 0x29
	public bool IsFastChat; // 0x2A
	public List<AIAssistantSuggestedQuestionsTableDesc> FastChatData; // 0x30
	public List<UGCSetParamData> UGCSetParams; // 0x38
	public List<string> InvalidUGCSetParams; // 0x40
	public bool PramasModifyExcuted; // 0x48

	// Methods

	// RVA: 0x4620270 Offset: 0x4620270 VA: 0x4620270
	public void .ctor() { }
}
