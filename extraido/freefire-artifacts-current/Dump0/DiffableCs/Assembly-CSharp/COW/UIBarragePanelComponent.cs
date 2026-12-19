// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIBarragePanelComponent // TypeDefIndex: 19825
{

	// Fields
	private List<BarrageLauncherRandomDelayCall> m_RandomCalls; // 0x10
	private HashSet<int> m_BarrageTypes; // 0x18
	private List<UIBarrageLauncher> m_UIBarrageLaunchers; // 0x20
	private UIModelBarrage m_ModelBarrage; // 0x28
	private bool m_IsInit; // 0x30

	// Methods

	[IDTag(1)]
	// RVA: 0x2D82F94 Offset: 0x2D82F94 VA: 0x2D82F94
	public void Init(HashSet<int> barrageTypes, List<UIBarrageLauncher> barrageLaunchers, GetBarrageDataFunc getBarrageDataFunc) { }

	[IDTag(0)]
	// RVA: 0x2D83028 Offset: 0x2D83028 VA: 0x2D83028
	public void Init(HashSet<int> barrageTypes, List<UIBarrageLauncher> barrageLaunchers, GetBarrageDataFunc getBarrageDataFunc, bool eventDriven) { }

	// RVA: 0x2D83A00 Offset: 0x2D83A00 VA: 0x2D83A00
	public void Start() { }

	// RVA: 0x2D83BC8 Offset: 0x2D83BC8 VA: 0x2D83BC8
	public void Stop() { }

	// RVA: 0x2D83D84 Offset: 0x2D83D84 VA: 0x2D83D84
	public void StopWithoutHide() { }

	// RVA: 0x2D83F0C Offset: 0x2D83F0C VA: 0x2D83F0C
	public void Wake() { }

	// RVA: 0x2D84094 Offset: 0x2D84094 VA: 0x2D84094
	public void .ctor() { }
}
