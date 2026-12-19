// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudBombMatchInfoController : UIBaseController // TypeDefIndex: 21163
{

	// Fields
	public static float AnimationTime; // 0x0
	private UIHudBombMatchInfoView m_View; // 0xB0
	private List<UIHudCSPlayerStateInfoView> m_MyTeamViews; // 0xB8
	private List<UIHudCSPlayerStateInfoView> m_OppoTeamViews; // 0xC0
	private ACPGEAIIJJM mGame; // 0xC8
	private UIModelMatch m_ModelMatch; // 0xD0
	private uint m_BaseTeamCount; // 0xD8
	private uint m_BaseItemSize; // 0xDC
	private uint m_BombExplodeTime; // 0xE0
	private MutableString m_Timer; // 0xE8
	private Color m_BombCountDownDangerousColor; // 0xF0
	private Color m_BombCountDownDangerousColor1; // 0x100
	private int min; // 0x110
	private int sec; // 0x114
	private byte m_MyScore; // 0x118
	private byte m_OtherScore; // 0x119
	private bool m_IsMatchPointSoundPlayed; // 0x11A
	private List<int> m_states; // 0x120
	private int m_CachedSeconds; // 0x128
	private int m_CachedMilliSeconds; // 0x12C

	// Methods

	// RVA: 0x3418A4C Offset: 0x3418A4C VA: 0x3418A4C
	public static ResourceID GetResourceID() { }

	// RVA: 0x3418AF8 Offset: 0x3418AF8 VA: 0x3418AF8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x34199BC Offset: 0x34199BC VA: 0x34199BC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3419E98 Offset: 0x3419E98 VA: 0x3419E98 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3419FE0 Offset: 0x3419FE0 VA: 0x3419FE0
	private void OnBtnLeaderboardClick() { }

	// RVA: 0x3419F24 Offset: 0x3419F24 VA: 0x3419F24
	private void SetUIData() { }

	// RVA: 0x341A8FC Offset: 0x341A8FC VA: 0x341A8FC
	private void RefreshTeamStatesUI(HMGPJFPFGNN pId) { }

	// RVA: 0x341A360 Offset: 0x341A360 VA: 0x341A360
	private void SetTeamStatesUI(List<HMGPJFPFGNN> pids, List<UIHudCSPlayerStateInfoView> views, bool ascending = true) { }

	// RVA: 0x341AA44 Offset: 0x341AA44 VA: 0x341AA44
	private void OnPlayerHPChanged(GEvent data) { }

	// RVA: 0x341AB54 Offset: 0x341AB54 VA: 0x341AB54
	private void OnPlayerStateChanged(uint playerID) { }

	// RVA: 0x341AC34 Offset: 0x341AC34 VA: 0x341AC34
	private void OnPlayerQuit(uint playerID) { }

	// RVA: 0x341AD14 Offset: 0x341AD14 VA: 0x341AD14
	private void OnScoreChanged(uint playerId, int score) { }

	// RVA: 0x341AF58 Offset: 0x341AF58 VA: 0x341AF58
	private void PlayMatchPointSound(byte myScore, byte otherScore) { }

	// RVA: 0x341B0B0 Offset: 0x341B0B0 VA: 0x341B0B0
	public UIButton GetTutorialBtn() { }

	// RVA: 0x341B178 Offset: 0x341B178 VA: 0x341B178
	public UIWidget GetTutorialWidget() { }

	// RVA: 0x341A0D0 Offset: 0x341A0D0 VA: 0x341A0D0
	private void SetRoundInfoUI() { }

	// RVA: 0x341B45C Offset: 0x341B45C VA: 0x341B45C
	private void OnODFactionSwitchDone(int odFaction) { }

	// RVA: 0x341B7A8 Offset: 0x341B7A8 VA: 0x341B7A8
	private void OnODFactionChanged(int odFaction) { }

	// RVA: 0x3419930 Offset: 0x3419930 VA: 0x3419930
	private void ResetSwitchAnimation() { }

	// RVA: 0x341B6F8 Offset: 0x341B6F8 VA: 0x341B6F8
	private void ShowSwitchFactionSprites(bool v) { }

	// RVA: 0x341B648 Offset: 0x341B648 VA: 0x341B648
	private void ShowFixedFactionSprites(bool v) { }

	// RVA: 0x341B240 Offset: 0x341B240 VA: 0x341B240
	private void SetODFaction(int ODFactionId) { }

	// RVA: 0x341B8C8 Offset: 0x341B8C8 VA: 0x341B8C8
	private void OnBombPlantTimeSync(uint id) { }

	// RVA: 0x341B930 Offset: 0x341B930 VA: 0x341B930
	private void Update() { }

	// RVA: 0x341C100 Offset: 0x341C100 VA: 0x341C100
	public void .ctor() { }

	// RVA: 0x341C26C Offset: 0x341C26C VA: 0x341C26C
	private static void .cctor() { }

	// RVA: 0x341C2C0 Offset: 0x341C2C0 VA: 0x341C2C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x341C2C8 Offset: 0x341C2C8 VA: 0x341C2C8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x341C2D0 Offset: 0x341C2D0 VA: 0x341C2D0
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass34_0 // TypeDefIndex: 21162
{

	// Fields
	public UIHudBombMatchInfoController <>4__this; // 0x10
	public int odFaction; // 0x18

	// Methods

	// RVA: 0x341B640 Offset: 0x341B640 VA: 0x341B640
	public void .ctor() { }

	// RVA: 0x341C2D8 Offset: 0x341C2D8 VA: 0x341C2D8
	internal void <OnODFactionSwitchDone>b__0() { }
}
