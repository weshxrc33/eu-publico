// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICSPeakTournamentLevelRewardItemController : UIBaseController // TypeDefIndex: 17250
{

	// Fields
	private UICSPeakTournamentLevelRewardItemView m_View; // 0xB0
	private UICSPeakTournamentRankIconController m_RankIconCtrl; // 0xB8
	private uint m_Points; // 0xC0
	private int m_Index; // 0xC4
	private GameObject m_AvatarFrameEffect; // 0xC8

	// Methods

	// RVA: 0x21850E4 Offset: 0x21850E4 VA: 0x21850E4
	public static ResourceID GetResourceID() { }

	// RVA: 0x2185198 Offset: 0x2185198 VA: 0x2185198 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2185374 Offset: 0x2185374 VA: 0x2185374 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x21853D8 Offset: 0x21853D8 VA: 0x21853D8
	public void SetViewData(CSPeakTournamentAwardDesc awardDesc, int index, uint count) { }

	// RVA: 0x2185E4C Offset: 0x2185E4C VA: 0x2185E4C
	public void SetHighLight(bool isHighLight) { }

	// RVA: 0x2185A88 Offset: 0x2185A88 VA: 0x2185A88
	private void SetClaimedState(bool hasClaimed, bool isFirst, bool isLast) { }

	// RVA: 0x2185F10 Offset: 0x2185F10 VA: 0x2185F10
	public void .ctor() { }

	// RVA: 0x2185F98 Offset: 0x2185F98 VA: 0x2185F98
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2185FA0 Offset: 0x2185FA0 VA: 0x2185FA0
	public void <>iFixBaseProxy_OnUIDestory() { }
}
