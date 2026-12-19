// Dll : Assembly-CSharp.dll
// Namespace: COW
public class QuickChatView : MonoBehaviour // TypeDefIndex: 24370
{

	// Fields
	public UILabel m_IndexInTeam; // 0x20
	public UILabel m_Message; // 0x28
	public UISprite m_IndexBG; // 0x30
	public UISprite OKImg; // 0x38
	public UISprite OKImg1; // 0x40
	public UISprite OKImg2; // 0x48
	public UISprite HandImg; // 0x50
	public UISprite HandImg1; // 0x58
	public UISprite HandImg2; // 0x60
	private Animation m_OKAnimation; // 0x68
	private Animation m_OK1Animation; // 0x70
	private Animation m_OK2Animation; // 0x78
	private AnimatedAlpha m_OKAniAlpha; // 0x80
	private AnimatedAlpha m_OK1AniAlpha; // 0x88
	private AnimatedAlpha m_OK2AniAlpha; // 0x90
	private HashSet<int> m_okedPlayer; // 0x98
	private Vector3 m_TargetMarkPos; // 0xA0
	public int m_LastDistance; // 0xAC
	public bool m_IsPOI; // 0xB0
	public string m_POIName; // 0xB8

	// Methods

	// RVA: 0x4382434 Offset: 0x4382434 VA: 0x4382434
	public void SetDistanceInfo(Vector3 targetMarkPos) { }

	// RVA: 0x43824C8 Offset: 0x43824C8 VA: 0x43824C8
	public bool UpdateMarkPos() { }

	// RVA: 0x4382724 Offset: 0x4382724 VA: 0x4382724
	public void SetUIData(int index, string message, byte teamId, uint resItemId, string responseIcon = "") { }

	// RVA: 0x4382D70 Offset: 0x4382D70 VA: 0x4382D70
	public void SetSystemMessage(string message) { }

	// RVA: 0x4382A88 Offset: 0x4382A88 VA: 0x4382A88
	private void SetSenderIndexActive(bool active) { }

	// RVA: 0x4382DE8 Offset: 0x4382DE8 VA: 0x4382DE8
	public void ShowOKImg(int teamIndex, byte teamId) { }

	// RVA: 0x438350C Offset: 0x438350C VA: 0x438350C
	public void Reset() { }

	// RVA: 0x4382C30 Offset: 0x4382C30 VA: 0x4382C30
	private Color GetColorByIndex(int teamIndex, byte teamId) { }

	// RVA: 0x4383698 Offset: 0x4383698 VA: 0x4383698
	public void .ctor() { }
}
