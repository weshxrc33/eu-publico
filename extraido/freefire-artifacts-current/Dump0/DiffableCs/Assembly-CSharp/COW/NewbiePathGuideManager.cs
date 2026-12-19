// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class NewbiePathGuideManager : SingletonModule<NewbiePathGuideManager> // TypeDefIndex: 24922
{

	// Fields
	[CompilerGenerated]
	private int <GuideProgress>k__BackingField; // 0x14
	[CompilerGenerated]
	private ENewbieGuideType <CurNewbieGuideType>k__BackingField; // 0x18
	private Dictionary<int, string[]> m_GuideTips; // 0x20

	// Properties
	public bool InGuideProgress { get; }
	public int GuideProgress { get; set; }
	public ENewbieGuideType CurNewbieGuideType { get; set; }

	// Methods

	// RVA: 0x4555E2C Offset: 0x4555E2C VA: 0x4555E2C
	public bool get_InGuideProgress() { }

	[CompilerGenerated]
	// RVA: 0x4555E8C Offset: 0x4555E8C VA: 0x4555E8C
	private void set_GuideProgress(int value) { }

	[CompilerGenerated]
	// RVA: 0x4555E94 Offset: 0x4555E94 VA: 0x4555E94
	public int get_GuideProgress() { }

	[CompilerGenerated]
	// RVA: 0x4555E9C Offset: 0x4555E9C VA: 0x4555E9C
	private void set_CurNewbieGuideType(ENewbieGuideType value) { }

	[CompilerGenerated]
	// RVA: 0x4555EA4 Offset: 0x4555EA4 VA: 0x4555EA4
	public ENewbieGuideType get_CurNewbieGuideType() { }

	// RVA: 0x4555EAC Offset: 0x4555EAC VA: 0x4555EAC Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4555F10 Offset: 0x4555F10 VA: 0x4555F10 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x4555F6C Offset: 0x4555F6C VA: 0x4555F6C
	public int GetTotalGuideSteps(ENewbieGuideType type) { }

	// RVA: 0x455603C Offset: 0x455603C VA: 0x455603C
	public string GetCurGuideTips() { }

	// RVA: 0x4556184 Offset: 0x4556184 VA: 0x4556184
	public void StartGuide(object[] param) { }

	// RVA: 0x4556450 Offset: 0x4556450 VA: 0x4556450
	public void BoostCurGuideProgress() { }

	// RVA: 0x45564BC Offset: 0x45564BC VA: 0x45564BC
	public void ForceStopAllGuide() { }

	// RVA: 0x45562B4 Offset: 0x45562B4 VA: 0x45562B4
	public void SetGuideProgress(ENewbieGuideType type, int value, int ctdvalue = -1) { }

	// RVA: 0x4556584 Offset: 0x4556584 VA: 0x4556584
	private void StopOldGuide() { }

	// RVA: 0x4556654 Offset: 0x4556654 VA: 0x4556654
	public void .ctor() { }
}
