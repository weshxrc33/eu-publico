// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudLWSORoundResultController : UIBaseController // TypeDefIndex: 17637
{

	// Fields
	private UIHudLWSORoundResultView m_View; // 0xB0
	private UIModelMatch m_ModelMatch; // 0xB8
	private byte m_MyTeamID; // 0xC0
	private bool m_LocalPlayerWin; // 0xC1
	private OOIAPDCANGF m_Game; // 0xC8
	private List<UISprite> m_MyTeamHP; // 0xD0
	private List<Animation> m_MyTeamHPAnim; // 0xD8
	private List<UISprite> m_OppoTeamHP; // 0xE0
	private List<Animation> m_OppoTeamHPAnim; // 0xE8
	private bool m_Inited; // 0xF0
	private bool m_LoseTeamIsEliminate; // 0xF1

	// Methods

	// RVA: 0x239DD7C Offset: 0x239DD7C VA: 0x239DD7C
	public static ResourceID GetResourceID() { }

	// RVA: 0x239DE28 Offset: 0x239DE28 VA: 0x239DE28 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x239E184 Offset: 0x239E184 VA: 0x239E184 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x239EC24 Offset: 0x239EC24 VA: 0x239EC24
	public void SetResultInfo(ALHMILFJIHE res) { }

	// RVA: 0x239E9A4 Offset: 0x239E9A4 VA: 0x239E9A4
	private void SetTeamInfo() { }

	// RVA: 0x239EDD4 Offset: 0x239EDD4 VA: 0x239EDD4
	private void SetTeamName(byte teamID, UILabel teamNameLabel) { }

	// RVA: 0x239F094 Offset: 0x239F094 VA: 0x239F094
	private void SetTeamFactionIcon(UISprite sprite, AGKCJIGPCED identity, bool isSelf) { }

	// RVA: 0x239E374 Offset: 0x239E374 VA: 0x239E374
	private void InitTeamHP() { }

	// RVA: 0x239F1A8 Offset: 0x239F1A8 VA: 0x239F1A8
	private void ProcessAnimEvt(string data) { }

	// RVA: 0x239F61C Offset: 0x239F61C VA: 0x239F61C
	public void .ctor() { }

	// RVA: 0x239F770 Offset: 0x239F770 VA: 0x239F770
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x239F778 Offset: 0x239F778 VA: 0x239F778
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
