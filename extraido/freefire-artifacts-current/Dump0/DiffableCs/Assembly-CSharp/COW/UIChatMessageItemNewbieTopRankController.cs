// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChatMessageItemNewbieTopRankController : UIBaseController // TypeDefIndex: 19980
{

	// Fields
	private const string TitleLocKey = "T_53_L_NEWSOCIAL_ROOKIECHANNEL_RANKTITLE";
	private const int BgHeightOnePlayer = 106;
	private const int BgHeightStep = 60;
	private const int MaxPlayerCount = 3;
	private UIChatMessageItemNewbieTopRankView m_View; // 0xB0
	private readonly List<UIChatMessageNewBieTopPlayerController> m_PlayerCtrls; // 0xB8

	// Methods

	// RVA: 0x2E8C560 Offset: 0x2E8C560 VA: 0x2E8C560
	public static ResourceID GetResourceID() { }

	// RVA: 0x2E8C614 Offset: 0x2E8C614 VA: 0x2E8C614 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2E8C8A4 Offset: 0x2E8C8A4 VA: 0x2E8C8A4
	public void SetUIData(MessageInfo info) { }

	// RVA: 0x2E8CF3C Offset: 0x2E8CF3C VA: 0x2E8CF3C
	private void EnsurePlayerControllers(int count) { }

	// RVA: 0x2E8CCA8 Offset: 0x2E8CCA8 VA: 0x2E8CCA8
	private void HideAllPlayers() { }

	// RVA: 0x2E8CE18 Offset: 0x2E8CE18 VA: 0x2E8CE18
	private void RefreshBackgroundHeight(int playerCount) { }

	// RVA: 0x2E8D358 Offset: 0x2E8D358 VA: 0x2E8D358
	public void .ctor() { }

	// RVA: 0x2E8D410 Offset: 0x2E8D410 VA: 0x2E8D410
	public void <>iFixBaseProxy_OnUIInit() { }
}
