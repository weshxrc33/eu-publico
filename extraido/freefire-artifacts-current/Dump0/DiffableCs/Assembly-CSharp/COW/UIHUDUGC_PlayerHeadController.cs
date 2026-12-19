// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_PlayerHeadController : UIHudNameBaseController, IUIHUDBaseController // TypeDefIndex: 19646
{

	// Fields
	private UIUGCHudHeadView m_View; // 0x108
	private string m_UGCEntityID; // 0x110
	private UGCPlayerHeadHudRepItem m_HeadHudRepItem; // 0x118
	private UGCEntityRepItem m_EntityRepItem; // 0x120
	private Transform m_TrackObject; // 0x128
	private Vector3 m_OffsetPos; // 0x130
	private List<object> m_VisiblePlayers; // 0x140
	private bool m_ActiveSelf; // 0x148
	private int m_BarWidth; // 0x14C
	private int m_BarBgWidth; // 0x150
	private int m_TotalHp; // 0x154
	private int m_CurrHp; // 0x158
	private bool m_IsOpenTween; // 0x15C
	private bool m_IsLocalPos; // 0x15D
	private TweenWidth m_HpBarTween; // 0x160
	private TweenWidth m_AniHpBarTween; // 0x168
	private Color m_RestoreHpColor; // 0x170
	private Color m_LoseHpColor; // 0x180
	private List<GameObject> m_SpacingLines; // 0x190
	private int m_SpacingHpValue; // 0x198
	private List<UIWidget> m_MainColorWidgets; // 0x1A0
	private List<UIWidget> m_BgColorWidgets; // 0x1A8
	private UIRect[] m_AnthorsRects; // 0x1B0
	private string m_FollowEntityID; // 0x1B8
	private int m_BgAndHpBgWidth; // 0x1C0

	// Methods

	// RVA: 0x2C97E10 Offset: 0x2C97E10 VA: 0x2C97E10
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C97EBC Offset: 0x2C97EBC VA: 0x2C97EBC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C9850C Offset: 0x2C9850C VA: 0x2C9850C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2C98570 Offset: 0x2C98570 VA: 0x2C98570 Slot: 78
	public void SetEntityID(string entityID) { }

	// RVA: 0x2C98C4C Offset: 0x2C98C4C VA: 0x2C98C4C Slot: 79
	public void DestroyEntity() { }

	// RVA: 0x2C98E64 Offset: 0x2C98E64 VA: 0x2C98E64
	private void OnShowStateChangeHandler(bool value) { }

	// RVA: 0x2C990EC Offset: 0x2C990EC VA: 0x2C990EC
	private void OnLevelChangeHandler(int value) { }

	// RVA: 0x2C991FC Offset: 0x2C991FC VA: 0x2C991FC
	private void RefreshHpBgPos() { }

	// RVA: 0x2C993A4 Offset: 0x2C993A4 VA: 0x2C993A4
	private void OnVisiblePlayersChangeHandler(List<object> list) { }

	// RVA: 0x2C9941C Offset: 0x2C9941C VA: 0x2C9941C
	private void OnIsLocalPosHandler(bool value) { }

	// RVA: 0x2C99484 Offset: 0x2C99484 VA: 0x2C99484
	private void OnIsOpenTweenChangeHandler(bool value) { }

	// RVA: 0x2C99510 Offset: 0x2C99510 VA: 0x2C99510
	private void OnCurrentHpChangeHandler(int value) { }

	// RVA: 0x2C99A74 Offset: 0x2C99A74 VA: 0x2C99A74
	private void OnTotalHpChangeHandler(int value) { }

	// RVA: 0x2C995A4 Offset: 0x2C995A4 VA: 0x2C995A4
	private void OnRefreshHPBar(int value, int currHp) { }

	// RVA: 0x2C99EA4 Offset: 0x2C99EA4 VA: 0x2C99EA4
	private float GetTweenDuration(int width) { }

	// RVA: 0x2C99F18 Offset: 0x2C99F18 VA: 0x2C99F18
	private void OnLineSpacingChangeHandler(int value) { }

	// RVA: 0x2C99F84 Offset: 0x2C99F84 VA: 0x2C99F84
	private void OnOffsetChangeHandler(Vector3 vector) { }

	// RVA: 0x2C9A01C Offset: 0x2C9A01C VA: 0x2C9A01C
	private void OnGameObjectAdd(GameObject obj) { }

	// RVA: 0x2C9A118 Offset: 0x2C9A118 VA: 0x2C9A118
	private void OnFollowTargetChangeHandler(string value) { }

	// RVA: 0x2C9A4EC Offset: 0x2C9A4EC VA: 0x2C9A4EC
	private void OnWidthChangeHandler(int value) { }

	// RVA: 0x2C9A63C Offset: 0x2C9A63C VA: 0x2C9A63C
	private void OnPlayerNameChangeHandler(string value) { }

	// RVA: 0x2C9A6B8 Offset: 0x2C9A6B8 VA: 0x2C9A6B8
	private void OnScaleChangeHandler(Vector3 vector) { }

	// RVA: 0x2C9A764 Offset: 0x2C9A764 VA: 0x2C9A764
	private void OnAlphaChangeHandler(float value) { }

	// RVA: 0x2C9A7FC Offset: 0x2C9A7FC VA: 0x2C9A7FC
	private void OnBackGrColorChangeHandler(int value) { }

	// RVA: 0x2C9ABB8 Offset: 0x2C9ABB8 VA: 0x2C9ABB8
	private void OnRestoreHpColorChangeHandler(int value) { }

	// RVA: 0x2C9AC38 Offset: 0x2C9AC38 VA: 0x2C9AC38
	private void OnLoseHpColorChangeHandler(int value) { }

	// RVA: 0x2C9ACB8 Offset: 0x2C9ACB8 VA: 0x2C9ACB8
	private void OnMainColorChangeHandler(int value) { }

	// RVA: 0x2C99AF8 Offset: 0x2C99AF8 VA: 0x2C99AF8
	private void OnRefreshSpacingLine() { }

	// RVA: 0x2C98F08 Offset: 0x2C98F08 VA: 0x2C98F08
	private void OnRefreshActive() { }

	// RVA: 0x2C9AE90 Offset: 0x2C9AE90 VA: 0x2C9AE90
	private bool IsVisiblePlayer(HMGPJFPFGNN playerID) { }

	// RVA: 0x2C9B014 Offset: 0x2C9B014 VA: 0x2C9B014 Slot: 58
	protected override bool NeedKeepInScreen() { }

	// RVA: 0x2C9B070 Offset: 0x2C9B070 VA: 0x2C9B070 Slot: 59
	protected override bool NeedUpdatePosition() { }

	// RVA: 0x2C9B0D0 Offset: 0x2C9B0D0 VA: 0x2C9B0D0 Slot: 60
	protected override bool NeedShowDistance() { }

	// RVA: 0x2C9B12C Offset: 0x2C9B12C VA: 0x2C9B12C Slot: 56
	protected override Vector3 TargetPosition() { }

	// RVA: 0x2C9B3FC Offset: 0x2C9B3FC VA: 0x2C9B3FC
	public void .ctor() { }

	// RVA: 0x2C9B40C Offset: 0x2C9B40C VA: 0x2C9B40C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C9B414 Offset: 0x2C9B414 VA: 0x2C9B414
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2C9B41C Offset: 0x2C9B41C VA: 0x2C9B41C
	public bool <>iFixBaseProxy_NeedKeepInScreen() { }

	// RVA: 0x2C9B424 Offset: 0x2C9B424 VA: 0x2C9B424
	public bool <>iFixBaseProxy_NeedUpdatePosition() { }

	// RVA: 0x2C9B42C Offset: 0x2C9B42C VA: 0x2C9B42C
	public bool <>iFixBaseProxy_NeedShowDistance() { }

	// RVA: 0x2C9B434 Offset: 0x2C9B434 VA: 0x2C9B434
	public Vector3 <>iFixBaseProxy_TargetPosition() { }
}
