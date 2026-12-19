// Dll : Assembly-CSharp.dll
// Namespace: COW
[Serializable]
public class BaseHighlightInfo // TypeDefIndex: 13581
{

	// Fields
	public uint GameMode; // 0x10
	public uint Kill; // 0x14
	public uint HighlightScore; // 0x18
	public List<ReplayHighlightEvent> HighlightEvents; // 0x20
	public List<ReplayHighlightEvent> HeadShotHighlightEvents; // 0x28
	public List<ReplayHighlightEvent> MultiKillHighlightEvents; // 0x30
	public List<ReplayHighlightEvent> CSAceHighlightEvents; // 0x38
	public List<ReplayHighlightEvent> EpicHighlightEvents; // 0x40
	public List<ReplayHighlightEvent> GuaranteedEvents; // 0x48
	public List<ReplayKillEvent> KillEvents; // 0x50
	public List<ReplayDeadEvent> DeadEvents; // 0x58
	public HashSet<uint> CSAceRound; // 0x60

	// Methods

	// RVA: 0x61A5E00 Offset: 0x61A5E00 VA: 0x61A5E00
	public bool CorrectionKillEvent(uint serial, float point, int weapon_id) { }

	// RVA: 0x61A5FF4 Offset: 0x61A5FF4 VA: 0x61A5FF4
	public void .ctor() { }
}
