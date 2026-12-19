// Dll : Assembly-CSharp.dll
// Namespace: COW
public class LockAirDropIcon // TypeDefIndex: 22625
{

	// Fields
	public static Color ReviveBgNormal; // 0x0
	public static Color ReviveBgCD; // 0x10
	public static Color ItemGeneratorBg; // 0x20
	public static Color ItemGeneratorAuroraBg; // 0x30
	private const string ItemGeneratorStateBgSpriteName = "Minimap_LockAirdrop_Bg";
	public static Color LotusLampBg; // 0x40
	public static Color LotusLampProgress; // 0x50
	private static readonly Color LockAirDropColor; // 0x60
	private const string TechAirDropBgSpriteName = "UI_icon_Energydevice_BG2";
	private static readonly Color TechAirDropIconColor; // 0x70
	private static readonly Color TechAirDropBgColor; // 0x80
	private static readonly Color TechAirDropProgressBgColor; // 0x90
	public static Color LockAirDropProgress; // 0xA0
	public static Color lockAirDropStep2Color; // 0xB0
	public static Color lockAirDropStep3Color; // 0xC0
	public static Color lotusLampStep2Color; // 0xD0
	public static Color lotusLampStep3Color; // 0xE0
	public static Color lotusLampFinishedColor; // 0xF0
	private InteractiveState m_CurrentState; // 0x10
	private int m_stepValue; // 0x14
	private bool m_InTriggerAllIsEnemy; // 0x18
	private Transform m_IconTrans; // 0x20
	private UISprite Progress; // 0x28
	private UISprite StateBg; // 0x30
	private GameObject StateIcon01; // 0x38
	private GameObject StateIcon02; // 0x40
	private GameObject StateIcon03; // 0x48
	private GameObject TimeIcon; // 0x50
	private GameObject ProgressPanel; // 0x58
	private bool m_ProcessVisible; // 0x60
	private UISprite progressPanelSprite; // 0x68
	private GameObject FightPanel; // 0x70
	private VisualInstanceHolder m_InTriggerAllIsEnemyVfx; // 0x78
	private int m_Step1Value; // 0x80
	private int m_Step2Value; // 0x84
	private float[] m_InitValue; // 0x88
	private float m_FillAmount; // 0x90
	private GKECLCBKHEJ m_Type; // 0x94
	private uint m_SubType; // 0x98
	private int m_Step3Value; // 0x9C
	private string m_SpriteName; // 0xA0
	private bool m_IsRewardItemIcon; // 0xA8
	private Color m_TechAirDropBgColor; // 0xAC
	private string m_OrigStateBgSpriteName; // 0xC0
	private string m_OrigProgressSpriteName; // 0xC8

	// Methods

	// RVA: 0x3BD2190 Offset: 0x3BD2190 VA: 0x3BD2190
	private static Color GetTechAirDropIconColor(string spriteName, bool isRewardItemIcon = false) { }

	// RVA: 0x3BCF9DC Offset: 0x3BCF9DC VA: 0x3BCF9DC
	public void .ctor(Transform iconTrans, GKECLCBKHEJ type, uint param, UISprite progressBg, UISprite stateBg, GameObject stateIcon, GameObject stateIcon2, GameObject stateIcon3, GameObject timeIcon, GameObject progressPanel, GameObject fightBg, string spriteName = "", uint subType = 0, bool isRewardItemIcon = false, Nullable<Color> techAirDropBgColor) { }

	// RVA: 0x3BCF6EC Offset: 0x3BCF6EC VA: 0x3BCF6EC
	public void InitReset(GKECLCBKHEJ type, uint param, string spriteName = "", uint subType = 0, bool isRewardItemIcon = false, Nullable<Color> techAirDropBgColor) { }

	// RVA: 0x3BD2320 Offset: 0x3BD2320 VA: 0x3BD2320
	private void SetProcessVisible(bool value) { }

	// RVA: 0x3BD2384 Offset: 0x3BD2384 VA: 0x3BD2384
	private void RefreshProgressVisibility() { }

	// RVA: 0x3BD24CC Offset: 0x3BD24CC VA: 0x3BD24CC
	private void SetFightVisible(bool value) { }

	// RVA: 0x3BD25B8 Offset: 0x3BD25B8 VA: 0x3BD25B8
	private void SetTimeIconVisible(bool value) { }

	// RVA: 0x3BD0AD8 Offset: 0x3BD0AD8 VA: 0x3BD0AD8
	public void SetState(InteractiveState state) { }

	// RVA: 0x3BD12FC Offset: 0x3BD12FC VA: 0x3BD12FC
	public void SetStep(int step) { }

	// RVA: 0x3BD1954 Offset: 0x3BD1954 VA: 0x3BD1954
	public void SetTime(int time) { }

	// RVA: 0x3BCFFC8 Offset: 0x3BCFFC8 VA: 0x3BCFFC8
	public void Reset() { }

	// RVA: 0x3BD2724 Offset: 0x3BD2724 VA: 0x3BD2724
	private void SetStateBgSprite() { }

	// RVA: 0x3BD2B78 Offset: 0x3BD2B78 VA: 0x3BD2B78
	private void SetProgressSprite() { }

	// RVA: 0x3BD1EDC Offset: 0x3BD1EDC VA: 0x3BD1EDC
	public void SetInTriggerAllIsEnemy(bool value) { }

	// RVA: 0x3BD26A4 Offset: 0x3BD26A4 VA: 0x3BD26A4
	private void RefreshAllIsEnemy() { }

	// RVA: 0x3BD31D8 Offset: 0x3BD31D8 VA: 0x3BD31D8
	private void ShowAllIsEnemyVfx(bool show) { }

	// RVA: 0x3BD333C Offset: 0x3BD333C VA: 0x3BD333C
	private static void .cctor() { }
}
