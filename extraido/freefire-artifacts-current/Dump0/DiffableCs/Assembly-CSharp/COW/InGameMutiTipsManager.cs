// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InGameMutiTipsManager // TypeDefIndex: 19349
{

	// Fields
	private const int MAX_TIPS = 6;
	private const int BASE_DEPTH = 900;
	private List<UIHudMutiTipsController> m_CachedCtrls; // 0x10
	private int m_CurrentDepth; // 0x18
	private List<UIHudMutiTipsController> m_RunningCtrls; // 0x20

	// Methods

	// RVA: 0x2B836C4 Offset: 0x2B836C4 VA: 0x2B836C4
	public void Init() { }

	// RVA: 0x2B838C4 Offset: 0x2B838C4 VA: 0x2B838C4
	public void Clear() { }

	// RVA: 0x2B83B40 Offset: 0x2B83B40 VA: 0x2B83B40
	public void ShowTips(string message, float duration, int color = -1) { }

	// RVA: 0x2B83EBC Offset: 0x2B83EBC VA: 0x2B83EBC
	public void UpdateRunningList(UIHudMutiTipsController ctrl) { }

	// RVA: 0x2B83F5C Offset: 0x2B83F5C VA: 0x2B83F5C
	public void .ctor() { }
}
