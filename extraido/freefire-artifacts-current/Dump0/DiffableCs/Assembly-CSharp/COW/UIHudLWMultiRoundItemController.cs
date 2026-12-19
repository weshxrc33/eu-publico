// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudLWMultiRoundItemController : UIBaseController // TypeDefIndex: 17599
{

	// Fields
	private UIHudLWMultiRoundItemView m_View; // 0xB0
	private GameObject[] m_ScoreGameObjects; // 0xB8
	private UILabel[] m_ScoreLabels; // 0xC0
	private List<HMGPJFPFGNN> m_PlayerIDs; // 0xC8
	private int m_Score; // 0xD0
	private int m_Rank; // 0xD4
	private int m_OldRank; // 0xD8
	private bool m_IsSelf; // 0xDC
	private string m_AnimationEnter; // 0xE0
	private string m_AnimationFlash; // 0xE8
	private string m_AnimationBig; // 0xF0
	private string m_AnimationSmall; // 0xF8

	// Methods

	// RVA: 0x237A1E0 Offset: 0x237A1E0 VA: 0x237A1E0
	public static ResourceID GetResourceID() { }

	// RVA: 0x237A28C Offset: 0x237A28C VA: 0x237A28C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x237A604 Offset: 0x237A604 VA: 0x237A604
	public int GetOldRank() { }

	// RVA: 0x237A664 Offset: 0x237A664 VA: 0x237A664
	public int GetRank() { }

	// RVA: 0x237A6C4 Offset: 0x237A6C4 VA: 0x237A6C4
	public void InitItem(byte teamId, List<HMGPJFPFGNN> playerids, int defaultRank, bool isSelf) { }

	// RVA: 0x237AD58 Offset: 0x237AD58 VA: 0x237AD58
	private void InitPlayer(int i, HMGPJFPFGNN playerID) { }

	// RVA: 0x237B01C Offset: 0x237B01C VA: 0x237B01C
	public void BeforeAnimationRestUI() { }

	// RVA: 0x237B2C8 Offset: 0x237B2C8 VA: 0x237B2C8
	public void SetScoreInfoAnimation(int score, int[] roundAddScore) { }

	// RVA: 0x237B24C Offset: 0x237B24C VA: 0x237B24C
	private void PlayAnimation(string name) { }

	// RVA: 0x237B920 Offset: 0x237B920 VA: 0x237B920
	public void PlayRankChange(bool isUp) { }

	// RVA: 0x237B9D8 Offset: 0x237B9D8 VA: 0x237B9D8
	public void ShowMvp(HMGPJFPFGNN mvpPlayerId) { }

	// RVA: 0x237BC5C Offset: 0x237BC5C VA: 0x237BC5C
	public void AfterAnimation(bool close) { }

	// RVA: 0x237B678 Offset: 0x237B678 VA: 0x237B678
	private void ShowScore(int[] roundAddScore) { }

	// RVA: 0x237AA90 Offset: 0x237AA90 VA: 0x237AA90
	private void SetTeamCololr(int index) { }

	// RVA: 0x237BE44 Offset: 0x237BE44 VA: 0x237BE44
	public void SetRank(int rank) { }

	// RVA: 0x237BEB4 Offset: 0x237BEB4 VA: 0x237BEB4
	public void RefreshRank() { }

	// RVA: 0x237ABD0 Offset: 0x237ABD0 VA: 0x237ABD0
	private void SetRankView(int rank) { }

	// RVA: 0x237BF18 Offset: 0x237BF18 VA: 0x237BF18
	public UIListAnimQueueItem GetAnimQueueItem() { }

	// RVA: 0x237BF80 Offset: 0x237BF80 VA: 0x237BF80
	public void .ctor() { }

	// RVA: 0x237C084 Offset: 0x237C084 VA: 0x237C084
	public void <>iFixBaseProxy_OnUIInit() { }
}
