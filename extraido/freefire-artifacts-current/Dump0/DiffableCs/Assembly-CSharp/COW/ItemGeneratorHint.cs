// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class ItemGeneratorHint : MonoBehaviour // TypeDefIndex: 18004
{

	// Fields
	public UISprite m_Icon; // 0x20
	public UISprite m_BgIcon; // 0x28
	public UILabel m_InfoText; // 0x30
	public UISprite m_InfoBg; // 0x38
	private const string LIFE_SPIRE = "";
	private const string AMMO_SPIRE = "";
	private const string ARMOR_SPIRE = "";
	private MutableString m_CountStr; // 0x40
	private DJPPHMNBDGN m_ObjectType; // 0x48
	private bool m_IsOpen; // 0x4C
	private int m_CurrentCountDown; // 0x50

	// Methods

	// RVA: 0x254BF34 Offset: 0x254BF34 VA: 0x254BF34
	private void Start() { }

	[IDTag(0)]
	// RVA: 0x254C018 Offset: 0x254C018 VA: 0x254C018
	public void SetInfo(DJPPHMNBDGN objType, bool isMyTeam) { }

	// RVA: 0x254C260 Offset: 0x254C260 VA: 0x254C260
	private void Update() { }

	[IDTag(1)]
	// RVA: 0x254C508 Offset: 0x254C508 VA: 0x254C508
	public void SetInfo(DJPPHMNBDGN objType, string IconName, bool open = false) { }

	// RVA: 0x254C7D0 Offset: 0x254C7D0 VA: 0x254C7D0
	public bool CheckPositionInArea(Vector3 position) { }

	// RVA: 0x254C8CC Offset: 0x254C8CC VA: 0x254C8CC
	public void .ctor() { }
}
