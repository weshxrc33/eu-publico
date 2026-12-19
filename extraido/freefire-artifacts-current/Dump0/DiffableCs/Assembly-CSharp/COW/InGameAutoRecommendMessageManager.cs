// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InGameAutoRecommendMessageManager : SingletonModule<InGameAutoRecommendMessageManager> // TypeDefIndex: 11548
{

	// Fields
	private Dictionary<uint, InGameAutoRecommendMessage> m_InGameAutoRecommendMessageMap; // 0x18
	private uint m_ResetEventIDDelayCallId; // 0x20
	private uint m_CurEventID; // 0x24

	// Properties
	public uint CurEventID { get; }

	// Methods

	// RVA: 0x49C4D10 Offset: 0x49C4D10 VA: 0x49C4D10
	public uint get_CurEventID() { }

	// RVA: 0x49C4D68 Offset: 0x49C4D68 VA: 0x49C4D68 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x49C4DFC Offset: 0x49C4DFC VA: 0x49C4DFC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x49C4E54 Offset: 0x49C4E54 VA: 0x49C4E54
	private void InitInGameAutoRecommendMessageData() { }

	// RVA: 0x49C511C Offset: 0x49C511C VA: 0x49C511C
	public void SetCurEventID(uint eventId) { }

	// RVA: 0x49C541C Offset: 0x49C541C VA: 0x49C541C
	public void OnAchieveAnAceTeam(HMGPJFPFGNN killerID) { }

	// RVA: 0x49C533C Offset: 0x49C533C VA: 0x49C533C
	private uint GetRecommendMessagePriority(uint eventId) { }

	// RVA: 0x49C55FC Offset: 0x49C55FC VA: 0x49C55FC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x49C5654 Offset: 0x49C5654 VA: 0x49C5654
	private void <SetCurEventID>b__8_0() { }
}
