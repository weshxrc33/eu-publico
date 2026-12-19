// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudFootballGameGoalScoreBannerController : UIBaseController // TypeDefIndex: 14498
{

	// Fields
	protected UIHudFootballGameGoalScoreBannerView m_View; // 0xB0
	protected HMGPJFPFGNN m_RecentScorerID; // 0xB8
	private uint m_AutoHideDelay; // 0xD0

	// Methods

	// RVA: 0x163ACA0 Offset: 0x163ACA0 VA: 0x163ACA0
	public static ResourceID GetResourceID() { }

	// RVA: 0x163AD44 Offset: 0x163AD44 VA: 0x163AD44 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x163AF90 Offset: 0x163AF90 VA: 0x163AF90 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x163B040 Offset: 0x163B040 VA: 0x163B040
	private void OnRecentScorerIDChange(uint id) { }

	// RVA: 0x163B10C Offset: 0x163B10C VA: 0x163B10C Slot: 56
	protected virtual void OnTeamScoreChange(UihudFootballgameScorechangeContext ctx) { }

	// RVA: 0x163B69C Offset: 0x163B69C VA: 0x163B69C
	public void .ctor() { }

	// RVA: 0x163B754 Offset: 0x163B754 VA: 0x163B754
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x163B75C Offset: 0x163B75C VA: 0x163B75C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
