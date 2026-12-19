// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
public class UGCRunnerManager // TypeDefIndex: 33448
{

	// Fields
	private IUGCRunner<KLKGABNDALD> m_MapRunner; // 0x10
	private IUGCRunner<HNOBEMDMPPD> m_HudRunner; // 0x18
	[CompilerGenerated]
	private IUGCRunner<GOMNMIEHAGH> <PhysicsRunner>k__BackingField; // 0x20
	[CompilerGenerated]
	private EFPAIPBFPCG <SceneBuilder>k__BackingField; // 0x28
	[CompilerGenerated]
	private bool <HasCreatedAllEntityFromData>k__BackingField; // 0x30
	[CompilerGenerated]
	private KLKGABNDALD <RuntimeData>k__BackingField; // 0x38

	// Properties
	public IUGCRunner<GOMNMIEHAGH> PhysicsRunner { get; set; }
	public EFPAIPBFPCG SceneBuilder { get; set; }
	public bool HasCreatedAllEntityFromData { get; set; }
	public KLKGABNDALD RuntimeData { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x595762C Offset: 0x595762C VA: 0x595762C
	public IUGCRunner<GOMNMIEHAGH> get_PhysicsRunner() { }

	[CompilerGenerated]
	// RVA: 0x5957634 Offset: 0x5957634 VA: 0x5957634
	private void set_PhysicsRunner(IUGCRunner<GOMNMIEHAGH> value) { }

	[CompilerGenerated]
	// RVA: 0x595763C Offset: 0x595763C VA: 0x595763C
	public EFPAIPBFPCG get_SceneBuilder() { }

	[CompilerGenerated]
	// RVA: 0x5957644 Offset: 0x5957644 VA: 0x5957644
	private void set_SceneBuilder(EFPAIPBFPCG value) { }

	[CompilerGenerated]
	// RVA: 0x595764C Offset: 0x595764C VA: 0x595764C
	public bool get_HasCreatedAllEntityFromData() { }

	[CompilerGenerated]
	// RVA: 0x5957654 Offset: 0x5957654 VA: 0x5957654
	public void set_HasCreatedAllEntityFromData(bool value) { }

	[CompilerGenerated]
	// RVA: 0x595765C Offset: 0x595765C VA: 0x595765C
	public KLKGABNDALD get_RuntimeData() { }

	[CompilerGenerated]
	// RVA: 0x5957664 Offset: 0x5957664 VA: 0x5957664
	public void set_RuntimeData(KLKGABNDALD value) { }

	// RVA: 0x595766C Offset: 0x595766C VA: 0x595766C
	public void .ctor(IUGCRunner<KLKGABNDALD> mapRunner, IUGCRunner<HNOBEMDMPPD> hudRunner, IUGCRunner<GOMNMIEHAGH> phyRunner) { }

	// RVA: 0x5957728 Offset: 0x5957728 VA: 0x5957728
	public bool LoadRunners(KLKGABNDALD runtimeData) { }

	// RVA: 0x5957A6C Offset: 0x5957A6C VA: 0x5957A6C
	public bool UnloadRunners() { }
}
