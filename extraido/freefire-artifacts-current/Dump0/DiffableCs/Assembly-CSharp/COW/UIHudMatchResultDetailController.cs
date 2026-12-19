// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudMatchResultDetailController : UIBaseController // TypeDefIndex: 17875
{

	// Fields
	private UIHudMatchResultDetailView m_View; // 0xB0
	private UIClickMask m_ClickMask; // 0xB8
	private const string m_ClanBuffKey = "T_44_L_MATCHRESULT_REWARDTIP_GUILDBUFF";
	private const string m_CardBuffKey = "T_45_L_MATCHRESULT_REWARDTIP_CARDBUFF";
	private const string m_EventBuffKey = "T_45_L_MATCHRESULT_REWARDTIP_EVENTBUFF";
	private const int m_HasRewardGoldBgHeight = 55;
	private const int m_HasRewardGoldContainerHeight = 60;

	// Methods

	// RVA: 0x24A31F8 Offset: 0x24A31F8 VA: 0x24A31F8
	public static ResourceID GetResourceID() { }

	// RVA: 0x24A32A4 Offset: 0x24A32A4 VA: 0x24A32A4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x24A345C Offset: 0x24A345C VA: 0x24A345C Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x24A35A8 Offset: 0x24A35A8 VA: 0x24A35A8 Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x24A3670 Offset: 0x24A3670 VA: 0x24A3670
	private void RefreshClickMask() { }

	// RVA: 0x24A352C Offset: 0x24A352C VA: 0x24A352C
	private void ClearClickMask() { }

	// RVA: 0x24A385C Offset: 0x24A385C VA: 0x24A385C
	public void RefreshDetailView(MatchIncome income, MatchStats stats, ulong timeStamp) { }

	// RVA: 0x24A45A4 Offset: 0x24A45A4 VA: 0x24A45A4
	public void .ctor() { }

	// RVA: 0x24A462C Offset: 0x24A462C VA: 0x24A462C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x24A4634 Offset: 0x24A4634 VA: 0x24A4634
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x24A463C Offset: 0x24A463C VA: 0x24A463C
	public void <>iFixBaseProxy_OnDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 17874
{

	// Fields
	public int createdFrame; // 0x10

	// Methods

	// RVA: 0x24A3854 Offset: 0x24A3854 VA: 0x24A3854
	public void .ctor() { }

	// RVA: 0x24A4644 Offset: 0x24A4644 VA: 0x24A4644
	internal bool <RefreshClickMask>b__0() { }
}
