// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UILadderAnimationParam : MonoBehaviour // TypeDefIndex: 17934
{

	// Fields
	[SerializeField]
	private UISprite m_BRRankIconBefore; // 0x20
	[SerializeField]
	private UISprite m_BRRankIconAfter; // 0x28
	[SerializeField]
	private UISprite m_CSRankIconBefore; // 0x30
	[SerializeField]
	private UISprite m_CSRankIconAfter; // 0x38
	[SerializeField]
	private UILabel m_RankLabelBefore; // 0x40
	[SerializeField]
	private UILabel m_RankLabelAfter; // 0x48

	// Methods

	// RVA: 0x24F6704 Offset: 0x24F6704 VA: 0x24F6704
	private void Awake() { }

	// RVA: 0x24F6D18 Offset: 0x24F6D18 VA: 0x24F6D18
	public void SetLabelAndIcon(string beforeRankName, string afterRankName, ResourceID beforeRankIcon, ResourceID afterRankIcon, bool isBR = true) { }

	// RVA: 0x24F6EA4 Offset: 0x24F6EA4 VA: 0x24F6EA4
	private void SetVisiableState(bool isBR) { }

	// RVA: 0x24F7040 Offset: 0x24F7040 VA: 0x24F7040
	public void .ctor() { }
}
