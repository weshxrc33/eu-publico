// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudGiantMatchInfoController : UIBaseController // TypeDefIndex: 21428
{

	// Fields
	private UIHudGiantMatchInfoView m_View; // 0xB0
	private int mSeconds; // 0xB8
	private StringBuilder m_Timer; // 0xC0
	private uint min; // 0xC8
	private uint sec; // 0xCC
	private HONKKOMAFHP mGame; // 0xD0
	private UIModelMatch m_ModelMatch; // 0xD8
	private const uint TEAMCOUNT = 4;
	private const string EMPTY_DIST = "---";
	private const string ZERO_DIST = "0m";

	// Methods

	// RVA: 0x3581610 Offset: 0x3581610 VA: 0x3581610
	public static ResourceID GetResourceID() { }

	// RVA: 0x35816BC Offset: 0x35816BC VA: 0x35816BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x358206C Offset: 0x358206C VA: 0x358206C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x35824BC Offset: 0x35824BC VA: 0x35824BC
	private void OnBtnLeaderboardClick() { }

	// RVA: 0x35825AC Offset: 0x35825AC VA: 0x35825AC
	private void OnNewPhaseEnter(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x3582718 Offset: 0x3582718 VA: 0x3582718
	private void Update() { }

	// RVA: 0x35828FC Offset: 0x35828FC VA: 0x35828FC
	private void UpdateTimeTxt(int seconds) { }

	// RVA: 0x3582AE4 Offset: 0x3582AE4 VA: 0x3582AE4
	private void OnCurrentRoundChanged() { }

	// RVA: 0x3581E5C Offset: 0x3581E5C VA: 0x3581E5C
	private void UpdateTeamScore() { }

	// RVA: 0x3582B44 Offset: 0x3582B44 VA: 0x3582B44
	private void OnTeamIconChanged() { }

	// RVA: 0x3582D68 Offset: 0x3582D68 VA: 0x3582D68
	private void OnScoreChanged(uint playerId, int score) { }

	// RVA: 0x358301C Offset: 0x358301C VA: 0x358301C
	private void OnLastTeamScoreChanged(uint id) { }

	// RVA: 0x35831C4 Offset: 0x35831C4 VA: 0x35831C4
	private void OnCurrentMoveDistanceChanged(uint id) { }

	// RVA: 0x358336C Offset: 0x358336C VA: 0x358336C
	private void OnTotalDistanceChanged(uint id) { }

	// RVA: 0x35826BC Offset: 0x35826BC VA: 0x35826BC
	private void SetRoundInfoUI() { }

	// RVA: 0x358344C Offset: 0x358344C VA: 0x358344C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x35834D8 Offset: 0x35834D8 VA: 0x35834D8
	private void SetUIData() { }

	// RVA: 0x3583580 Offset: 0x3583580 VA: 0x3583580
	public void .ctor() { }

	// RVA: 0x3583608 Offset: 0x3583608 VA: 0x3583608
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3583610 Offset: 0x3583610 VA: 0x3583610
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3583618 Offset: 0x3583618 VA: 0x3583618
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}
