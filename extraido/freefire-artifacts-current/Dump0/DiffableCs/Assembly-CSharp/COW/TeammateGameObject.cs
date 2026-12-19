// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TeammateGameObject // TypeDefIndex: 24479
{

	// Fields
	public GameObject teammate; // 0x10
	public GameObject id; // 0x18
	public GameObject direction; // 0x20
	public UIWidget directionSprite; // 0x28
	public UISprite directionSpriteArrow; // 0x30
	public UISprite deadGhostIcon; // 0x38
	public UISprite directionIconSprite; // 0x40
	public UIWidget directionArea; // 0x48
	public GameObject knockdown; // 0x50
	public GameObject dead; // 0x58
	public MiniMapVehicleHorse vehicle; // 0x60
	public GameObject quickChatEffect; // 0x68
	public GameObject idIndexLabel; // 0x70
	public UISprite inmapShowSpr; // 0x78
	public int TeamIndex; // 0x80
	public GameObject teamRallyIcon; // 0x88
	public GameObject teamMateIDContainer; // 0x90
	private TweenAlpha Firing_Tween; // 0x98
	private readonly UIWidget m_RootWidget; // 0xA0
	public GameObject adminAbuseWantedVFX; // 0xA8
	private VisualInstanceHolder m_AdminAbuseWantedVfxHolder; // 0xB0
	private ETeammateState m_CurrentState; // 0xB8
	private const string JSGhostTeammateMapIconName = "FF_ingame_hud_JS_GP_icon_Ghost_MinimapSign_Teammate";

	// Methods

	// RVA: 0x43DE0BC Offset: 0x43DE0BC VA: 0x43DE0BC
	public void .ctor(GameObject _teammate) { }

	// RVA: 0x43DF048 Offset: 0x43DF048 VA: 0x43DF048
	public void SetShopNearbyAlpha(float alpha) { }

	// RVA: 0x43DF144 Offset: 0x43DF144 VA: 0x43DF144
	private void SetTeamIDVisble(bool visible) { }

	// RVA: 0x43DF204 Offset: 0x43DF204 VA: 0x43DF204
	public ETeammateState GetState() { }

	// RVA: 0x43DE958 Offset: 0x43DE958 VA: 0x43DE958
	public void SetState(ETeammateState nextState, List<object> argList, uint playerID = 0) { }

	// RVA: 0x43DF740 Offset: 0x43DF740 VA: 0x43DF740
	private void EnsureDeadGhostIcon() { }

	// RVA: 0x43DF25C Offset: 0x43DF25C VA: 0x43DF25C
	private void ApplyJSGPDeadGhostVisual() { }

	// RVA: 0x43DFC14 Offset: 0x43DFC14 VA: 0x43DFC14
	public void RefreshDeadGhostIconPresentation() { }

	// RVA: 0x43DFD84 Offset: 0x43DFD84 VA: 0x43DFD84
	public void PlayQuickChatEffect() { }

	// RVA: 0x43DFE04 Offset: 0x43DFE04 VA: 0x43DFE04
	public void ShowTeamRallyIcon(bool show) { }

	// RVA: 0x43DFF50 Offset: 0x43DFF50 VA: 0x43DFF50
	public void SetAdminAbuseWantedVFXActive(bool active) { }

	// RVA: 0x43E0138 Offset: 0x43E0138 VA: 0x43E0138
	public void Destroy() { }

	// RVA: 0x43E01F0 Offset: 0x43E01F0 VA: 0x43E01F0
	public void ResetForReuse() { }
}
