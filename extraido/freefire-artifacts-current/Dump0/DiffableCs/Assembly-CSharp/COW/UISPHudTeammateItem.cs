// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UISPHudTeammateItem : UIHudTeammateItem // TypeDefIndex: 18177
{

	// Fields
	public UISprite WeaponIcon; // 0x470
	public GameObject FiringGo; // 0x478
	public UILabel killCount; // 0x480
	public GameObject ReviveGo; // 0x488
	public GameObject GoGradeLv1; // 0x490
	public GameObject GoGradeLv2; // 0x498
	public GameObject GoGradeLv3; // 0x4A0
	public GameObject GoGradeAwaken; // 0x4A8
	public GameObject QualityMark1; // 0x4B0
	public GameObject QualityMark2; // 0x4B8
	public GameObject QualityMark3; // 0x4C0
	public GameObject SkyGo; // 0x4C8
	public GameObject BuyItemContainer; // 0x4D0
	public UISprite BuyItemSprite; // 0x4D8
	public Animation BuyItemAnim; // 0x4E0
	public GameObject TeamIndexBG; // 0x4E8
	public GameObject BG; // 0x4F0
	public UITexture CustomTeamIndexBG; // 0x4F8
	public UITexture CustomBG; // 0x500
	public GameObject SamoAI; // 0x508
	private const string CUSTOM_TEAM_INFO_BG_NAME = "TeamPlayerBackground";
	private const string CUSTOM_TEAM_INDEX_BG_NAME = "TeamPlayer";
	private List<uint> m_ItemIds; // 0x510
	private float m_NextPlayAnimTime; // 0x518
	private uint m_InterruptFrameNum; // 0x51C
	private int weapon_origin_width; // 0x520
	private int weapon_origin_height; // 0x524
	private uint m_SwitchSkyDelayCall; // 0x528
	private Player m_Player; // 0x530

	// Methods

	// RVA: 0x266FE08 Offset: 0x266FE08 VA: 0x266FE08
	public void .ctor() { }
}
