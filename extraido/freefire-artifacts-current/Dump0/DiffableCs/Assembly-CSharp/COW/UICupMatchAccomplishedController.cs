// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UICupMatchAccomplishedController : UIBaseController // TypeDefIndex: 16335
{

	// Fields
	private UICupMatchAccomplishedView m_View; // 0xB0
	private UIModelCupMatch m_Model; // 0xB8
	private int m_CupMatchKey; // 0xC0
	private string m_CupCDNPath; // 0xC8
	private string m_SquadName; // 0xD0
	private string m_CupName; // 0xD8
	private string m_TierLevel; // 0xE0
	private Transform[] m_ProfileContainerList; // 0xE8
	private UICupMatchProfileItemController[] m_ProfileCtrlList; // 0xF0
	private bool m_IsSolo; // 0xF8
	private const float SCREENSHOT_DELAY = 0.5;

	// Methods

	// RVA: 0x1D43A64 Offset: 0x1D43A64 VA: 0x1D43A64
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D43B08 Offset: 0x1D43B08 VA: 0x1D43B08 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D44004 Offset: 0x1D44004 VA: 0x1D44004
	public void SetViewData(int cupMatchKey) { }

	// RVA: 0x1D4433C Offset: 0x1D4433C VA: 0x1D4433C
	public void RefreshTeamView() { }

	// RVA: 0x1D44A70 Offset: 0x1D44A70 VA: 0x1D44A70
	private void OnBtnShareClick() { }

	// RVA: 0x1D44E24 Offset: 0x1D44E24 VA: 0x1D44E24
	public void .ctor() { }

	// RVA: 0x1D44EAC Offset: 0x1D44EAC VA: 0x1D44EAC
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass14_0 // TypeDefIndex: 16334
{

	// Fields
	public CupTeamInfo cupTeamInfo; // 0x10

	// Methods

	// RVA: 0x1D44A68 Offset: 0x1D44A68 VA: 0x1D44A68
	public void .ctor() { }

	// RVA: 0x1D44EB4 Offset: 0x1D44EB4 VA: 0x1D44EB4
	internal bool <RefreshTeamView>b__0(UIModelCupMatch.AccountInfoBasicWithCupInfo m) { }
}
