// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIRewardUpgradableCallsignFloatWindowController : UIBaseController // TypeDefIndex: 23278
{

	// Fields
	private UIRewardUpgradableCallsignFloatWindowView m_View; // 0xB0
	private UIBaseProfileInfoController m_BaseProfileInfoCtrl; // 0xB8
	private const string DefaultMedalSprite = "Icon_Rank_Medal_6";
	private const string LocNextLevelTip = "T_55_Y_CALLSIGN_NEXTLEVELTIP1";

	// Methods

	// RVA: 0x3EF6F38 Offset: 0x3EF6F38 VA: 0x3EF6F38
	public static ResourceID GetResourceID() { }

	// RVA: 0x3EF6FEC Offset: 0x3EF6FEC VA: 0x3EF6FEC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3EF7188 Offset: 0x3EF7188 VA: 0x3EF7188 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3EF71FC Offset: 0x3EF71FC VA: 0x3EF71FC
	public void Refresh(RankCallsignAwardProgressData data) { }

	// RVA: 0x3EF7980 Offset: 0x3EF7980 VA: 0x3EF7980
	public Vector3 GetFlyTargetWorldPos() { }

	// RVA: 0x3EF72C0 Offset: 0x3EF72C0 VA: 0x3EF72C0
	private void RefreshProfile(RankCallsignAwardDesc desc) { }

	// RVA: 0x3EF7598 Offset: 0x3EF7598 VA: 0x3EF7598
	private void RefreshTitle(RankCallsignAwardProgressData data) { }

	// RVA: 0x3EF7C1C Offset: 0x3EF7C1C VA: 0x3EF7C1C
	private static ResourceID GetMedalRes(RankCallsignAwardDesc awardDesc) { }

	// RVA: 0x3EF7A70 Offset: 0x3EF7A70 VA: 0x3EF7A70
	private static HeadPicData ResolveHeadPicData(uint headPicItemId) { }

	// RVA: 0x3EF7E6C Offset: 0x3EF7E6C VA: 0x3EF7E6C
	public void .ctor() { }

	// RVA: 0x3EF7EF4 Offset: 0x3EF7EF4 VA: 0x3EF7EF4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3EF7EFC Offset: 0x3EF7EFC VA: 0x3EF7EFC
	public void <>iFixBaseProxy_OnUIDestory() { }
}
