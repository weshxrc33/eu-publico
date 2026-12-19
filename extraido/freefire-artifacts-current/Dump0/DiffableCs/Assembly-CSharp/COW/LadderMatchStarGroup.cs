// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class LadderMatchStarGroup // TypeDefIndex: 17802
{

	// Fields
	public const string ANIMATION_LABEL_CHANGE = "UILadderCSMatchLabelStarChange";
	private List<LadderMatchStar> starsList; // 0x10
	private uint currentOnCnt; // 0x18
	private uint starCnt; // 0x1C
	private Transform m_starRoot; // 0x20
	private GameObject m_starRes; // 0x28
	private UILabel m_starLabel; // 0x30
	private UILabel m_starLabelAfter; // 0x38
	private Animation m_labelAnim; // 0x40
	public Transform LabelStarPos; // 0x48
	private bool isStarRank; // 0x50

	// Methods

	// RVA: 0x2450B84 Offset: 0x2450B84 VA: 0x2450B84
	public void .ctor(Transform startRoot, GameObject starRes, UILabel rankLabel, UILabel rankLabel_after, Animation labelAnimation, Transform labelStarPos) { }

	// RVA: 0x2450CA0 Offset: 0x2450CA0 VA: 0x2450CA0
	public void InitMatchStarGroup(uint starCont) { }

	// RVA: 0x2450F00 Offset: 0x2450F00 VA: 0x2450F00
	public void InitMatchRankLabel() { }

	// RVA: 0x2450D14 Offset: 0x2450D14 VA: 0x2450D14
	private void CreateStar(uint starCount) { }

	// RVA: 0x24512D4 Offset: 0x24512D4 VA: 0x24512D4
	public void InitStarsState(uint starOnCnt) { }

	// RVA: 0x24515A4 Offset: 0x24515A4 VA: 0x24515A4
	public void ChangeStars(bool isUp) { }

	// RVA: 0x245162C Offset: 0x245162C VA: 0x245162C
	public void ChangeLabelStars(bool isUp) { }

	// RVA: 0x245176C Offset: 0x245176C VA: 0x245176C
	public void ShowFinalLabelStar() { }

	// RVA: 0x245185C Offset: 0x245185C VA: 0x245185C
	public LadderMatchStar GetNeedGainStar() { }

	// RVA: 0x2451928 Offset: 0x2451928 VA: 0x2451928
	public LadderMatchStar GetNeedLoseStar() { }

	// RVA: 0x24519F8 Offset: 0x24519F8 VA: 0x24519F8
	public Animation GetLabelAnimation() { }
}
