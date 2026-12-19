// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPlayerRemainingInfoController : UIBaseController, IUIModelDataChangeObserver // TypeDefIndex: 21794
{

	// Fields
	private UIHudPlayerRemainingInfoView m_View; // 0xB0
	private UIModelMatch m_MatchModel; // 0xB8
	private bool m_ShowKda; // 0xC0
	private InfoStyle m_InfoStyle; // 0xC4
	private int m_AliveCount; // 0xC8
	private bool m_IsShowRating; // 0xCC
	private UIHudBigHeadScoreInfoController m_BigHeadScoreCtrl; // 0xD0
	private uint PlayerRatingLvImproveGoldVFXDelayCall; // 0xD8
	private uint PlayerRatingLvImproveSilveryVFXDelayCall; // 0xDC
	private uint PlayerRatingHighImproveVFXDelayCall; // 0xE0

	// Properties
	public bool IsShowRating { get; }

	// Methods

	// RVA: 0x37BA72C Offset: 0x37BA72C VA: 0x37BA72C
	public bool get_IsShowRating() { }

	// RVA: 0x37BA7E4 Offset: 0x37BA7E4 VA: 0x37BA7E4
	public List<Transform> GetRemainInfoList() { }

	// RVA: 0x37BAAA8 Offset: 0x37BAAA8 VA: 0x37BAAA8
	public static ResourceID GetResourceID() { }

	// RVA: 0x37BAB54 Offset: 0x37BAB54 VA: 0x37BAB54 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x37BABB4 Offset: 0x37BABB4 VA: 0x37BABB4
	public static bool DontDestroy() { }

	// RVA: 0x37BAC00 Offset: 0x37BAC00 VA: 0x37BAC00 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37BAD7C Offset: 0x37BAD7C VA: 0x37BAD7C Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x37BBC40 Offset: 0x37BBC40 VA: 0x37BBC40
	private void OnSwitchObserver(ObserverSwitchContext ctx) { }

	// RVA: 0x37BBEE4 Offset: 0x37BBEE4 VA: 0x37BBEE4
	private void OnBRRatingChange(GEvent gEvent) { }

	// RVA: 0x37BC1C0 Offset: 0x37BC1C0 VA: 0x37BC1C0
	private void PlayerRatingLvImproveGoldVFX(float delta) { }

	// RVA: 0x37BC57C Offset: 0x37BC57C VA: 0x37BC57C
	private void PlayerRatingLvImproveSilveryVFX(float delta) { }

	// RVA: 0x37BC938 Offset: 0x37BC938 VA: 0x37BC938
	private void PlayerRatingHighImproveVFX(float delta) { }

	// RVA: 0x37BD250 Offset: 0x37BD250 VA: 0x37BD250 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x37BD570 Offset: 0x37BD570 VA: 0x37BD570 Slot: 30
	public override void OnRecyle() { }

	// RVA: 0x37BB628 Offset: 0x37BB628 VA: 0x37BB628
	private void HideObject() { }

	// RVA: 0x37BB758 Offset: 0x37BB758 VA: 0x37BB758
	private void ResetCntLabel() { }

	// RVA: 0x37BD6B8 Offset: 0x37BD6B8 VA: 0x37BD6B8
	public void OnHideTheUIView(bool flag) { }

	// RVA: 0x37BD71C Offset: 0x37BD71C VA: 0x37BD71C Slot: 56
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x37BE04C Offset: 0x37BE04C VA: 0x37BE04C Slot: 57
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x37BE17C Offset: 0x37BE17C VA: 0x37BE17C
	private void OnTrainingZonePlayerCntChange(uint id) { }

	// RVA: 0x37BB8D4 Offset: 0x37BB8D4 VA: 0x37BB8D4
	public void InitGameModeStyle() { }

	// RVA: 0x37BE3C0 Offset: 0x37BE3C0 VA: 0x37BE3C0
	public void RefreshInfoStyle(InfoStyle infoType) { }

	// RVA: 0x37BCFD0 Offset: 0x37BCFD0 VA: 0x37BCFD0
	private void RefreshAlive_Kill() { }

	// RVA: 0x37BE624 Offset: 0x37BE624 VA: 0x37BE624
	public void SetRemainLabel(string transfer) { }

	// RVA: 0x37BE5B0 Offset: 0x37BE5B0 VA: 0x37BE5B0
	private void SetScoreText(string transfer) { }

	// RVA: 0x37BDBBC Offset: 0x37BDBBC VA: 0x37BDBBC
	private int GetPlayerKillCount() { }

	// RVA: 0x37BDE40 Offset: 0x37BDE40 VA: 0x37BDE40
	private void UpdateKillCnt(int cnt, bool isNeedCheckMax = true) { }

	// RVA: 0x37BE6B0 Offset: 0x37BE6B0 VA: 0x37BE6B0
	private void OnPlayerKillCountChanged(uint playerId, int value) { }

	// RVA: 0x37BCD10 Offset: 0x37BCD10 VA: 0x37BCD10
	private void UpdateRatingNum(float rating) { }

	// RVA: 0x37BDF74 Offset: 0x37BDF74 VA: 0x37BDF74
	private void UpdateKDACnt(float cnt) { }

	// RVA: 0x37BD9BC Offset: 0x37BD9BC VA: 0x37BD9BC
	private void UpdateAliveCnt(int cnt) { }

	// RVA: 0x37BDAF0 Offset: 0x37BDAF0 VA: 0x37BDAF0
	private void UpdateEnemyCnt(int cnt) { }

	// RVA: 0x37BE98C Offset: 0x37BE98C VA: 0x37BE98C
	private void ShowTutorial() { }

	// RVA: 0x37BEA78 Offset: 0x37BEA78 VA: 0x37BEA78
	private void OnSettingNoHudNotify() { }

	// RVA: 0x37BEADC Offset: 0x37BEADC VA: 0x37BEADC
	private void OnScoreChanged(uint playerId, int score) { }

	// RVA: 0x37BEC68 Offset: 0x37BEC68 VA: 0x37BEC68
	private void OnShowFateRandomGuide(int value) { }

	// RVA: 0x37BED70 Offset: 0x37BED70 VA: 0x37BED70
	private void OnSPSwitchOB(ObserverSwitchContext ctx) { }

	// RVA: 0x37BEEAC Offset: 0x37BEEAC VA: 0x37BEEAC
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x37BEF34 Offset: 0x37BEF34 VA: 0x37BEF34
	private void <PlayerRatingLvImproveGoldVFX>b__20_0() { }

	[CompilerGenerated]
	// RVA: 0x37BEFC4 Offset: 0x37BEFC4 VA: 0x37BEFC4
	private void <PlayerRatingLvImproveSilveryVFX>b__21_0() { }

	[CompilerGenerated]
	// RVA: 0x37BF054 Offset: 0x37BF054 VA: 0x37BF054
	private void <PlayerRatingHighImproveVFX>b__22_0() { }

	// RVA: 0x37BF0E4 Offset: 0x37BF0E4 VA: 0x37BF0E4
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x37BF0EC Offset: 0x37BF0EC VA: 0x37BF0EC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x37BF0F4 Offset: 0x37BF0F4 VA: 0x37BF0F4
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x37BF0FC Offset: 0x37BF0FC VA: 0x37BF0FC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x37BF104 Offset: 0x37BF104 VA: 0x37BF104
	public void <>iFixBaseProxy_OnRecyle() { }
}
