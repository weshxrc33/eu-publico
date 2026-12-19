// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChatMessageNewBieTopPlayerController : UIBaseController // TypeDefIndex: 19984
{

	// Fields
	private UIChatMessageNewBieTopPlayerView m_View; // 0xB0
	private FastNewbieTopRankPlayer m_CurrentData; // 0xB8
	private static readonly Color32 FirstRankUpIconColor; // 0x0
	private static readonly Color32 NormalRankUpIconColor; // 0x4
	private static readonly string[] RankBgSpriteNames; // 0x8

	// Methods

	// RVA: 0x2E90170 Offset: 0x2E90170 VA: 0x2E90170
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E90224 Offset: 0x2E90224 VA: 0x2E90224 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E8D124 Offset: 0x2E8D124 VA: 0x2E8D124
	public void SetUIData(FastNewbieTopRankPlayer data, int rankIndex) { }

	// RVA: 0x2E90458 Offset: 0x2E90458 VA: 0x2E90458
	private void UpdateRankStyle(int rankIndex) { }

	// RVA: 0x2E906D4 Offset: 0x2E906D4 VA: 0x2E906D4
	private void UpdateHeadPic(FastNewbieTopRankPlayer data) { }

	// RVA: 0x2E90BAC Offset: 0x2E90BAC VA: 0x2E90BAC
	private void OnHeadBtnClick() { }

	// RVA: 0x2E90D88 Offset: 0x2E90D88 VA: 0x2E90D88
	public void .ctor() { }

	// RVA: 0x2E90E10 Offset: 0x2E90E10 VA: 0x2E90E10
	private static void .cctor() { }

	// RVA: 0x2E90F50 Offset: 0x2E90F50 VA: 0x2E90F50
	public void <>iFixBaseProxy_OnUIInit() { }
}
