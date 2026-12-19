// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudFPPInspectionController : UIHudButtonBaseController // TypeDefIndex: 21399
{

	// Fields
	private UIHudFPPInspectionView m_View; // 0xB8
	private uint m_DelayCall; // 0xC0
	private List<uint> m_GuideFinishiedGameModes; // 0xC8
	private uint m_UGCPhaseIndex; // 0xD0

	// Methods

	// RVA: 0x3566AA4 Offset: 0x3566AA4 VA: 0x3566AA4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3566B50 Offset: 0x3566B50 VA: 0x3566B50 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3566E40 Offset: 0x3566E40 VA: 0x3566E40
	private void OnStartNewPhase(UiHudStartnewphaseContext ctx) { }

	// RVA: 0x3567080 Offset: 0x3567080 VA: 0x3567080
	private void OnUgcPhaseChange() { }

	// RVA: 0x3566F24 Offset: 0x3566F24 VA: 0x3566F24
	private void TryTutorial() { }

	// RVA: 0x3567100 Offset: 0x3567100 VA: 0x3567100
	private bool IsTutorialFinised() { }

	// RVA: 0x3567490 Offset: 0x3567490 VA: 0x3567490
	private void SetTutorialFinished() { }

	// RVA: 0x35672A4 Offset: 0x35672A4 VA: 0x35672A4
	private List<uint> ParseStringToUintList(string input) { }

	// RVA: 0x356773C Offset: 0x356773C VA: 0x356773C
	private void OnBtnFPPInspectionClick() { }

	// RVA: 0x3567858 Offset: 0x3567858 VA: 0x3567858 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x3567918 Offset: 0x3567918 VA: 0x3567918 Slot: 59
	protected override string GetMappingName() { }

	// RVA: 0x3567A54 Offset: 0x3567A54 VA: 0x3567A54
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x3567A5C Offset: 0x3567A5C VA: 0x3567A5C
	private void <TryTutorial>b__8_0() { }

	// RVA: 0x3567B54 Offset: 0x3567B54 VA: 0x3567B54
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3567B5C Offset: 0x3567B5C VA: 0x3567B5C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21398
{

	// Fields
	public static readonly UIHudFPPInspectionController.<>c <>9; // 0x0
	public static Func<uint, string> <>9__10_0; // 0x8

	// Methods

	// RVA: 0x3567B64 Offset: 0x3567B64 VA: 0x3567B64
	private static void .cctor() { }

	// RVA: 0x3567BC8 Offset: 0x3567BC8 VA: 0x3567BC8
	public void .ctor() { }

	// RVA: 0x3567BD0 Offset: 0x3567BD0 VA: 0x3567BD0
	internal string <SetTutorialFinished>b__10_0(uint value) { }
}
