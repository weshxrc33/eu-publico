// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
[HelpURL("")]
[AddComponentMenu("Spine/SkeletonAnimation")]
[ExecuteAlways]
public class SkeletonAnimation : SkeletonRenderer, ISkeletonAnimation, IAnimationStateComponent // TypeDefIndex: 41957
{

	// Fields
	public AnimationState state; // 0xE8
	private bool wasUpdatedAfterInit; // 0xF0
	[CompilerGenerated]
	private UpdateBonesDelegate _BeforeApply; // 0xF8
	[CompilerGenerated]
	private UpdateBonesDelegate _UpdateLocal; // 0x100
	[CompilerGenerated]
	private UpdateBonesDelegate _UpdateWorld; // 0x108
	[CompilerGenerated]
	private UpdateBonesDelegate _UpdateComplete; // 0x110
	[SerializeField]
	[SpineAnimation("", "", true, false)]
	private string _animationName; // 0x118
	public bool autoReset; // 0x120
	public bool loop; // 0x121
	public float timeScale; // 0x124

	// Properties
	public AnimationState AnimationState { get; }
	public string AnimationName { get; set; }

	// Methods

	// RVA: 0x1444CD4 Offset: 0x1444CD4 VA: 0x1444CD4 Slot: 18
	public AnimationState get_AnimationState() { }

	[CompilerGenerated]
	// RVA: 0x1444D14 Offset: 0x1444D14 VA: 0x1444D14
	protected void add__BeforeApply(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1444DB8 Offset: 0x1444DB8 VA: 0x1444DB8
	protected void remove__BeforeApply(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1444E5C Offset: 0x1444E5C VA: 0x1444E5C
	protected void add__UpdateLocal(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1444F00 Offset: 0x1444F00 VA: 0x1444F00
	protected void remove__UpdateLocal(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1444FA4 Offset: 0x1444FA4 VA: 0x1444FA4
	protected void add__UpdateWorld(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1445048 Offset: 0x1445048 VA: 0x1445048
	protected void remove__UpdateWorld(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x14450EC Offset: 0x14450EC VA: 0x14450EC
	protected void add__UpdateComplete(UpdateBonesDelegate value) { }

	[CompilerGenerated]
	// RVA: 0x1445190 Offset: 0x1445190 VA: 0x1445190
	protected void remove__UpdateComplete(UpdateBonesDelegate value) { }

	// RVA: 0x1445234 Offset: 0x1445234 VA: 0x1445234 Slot: 11
	public void add_UpdateLocal(UpdateBonesDelegate value) { }

	// RVA: 0x14452D8 Offset: 0x14452D8 VA: 0x14452D8 Slot: 12
	public void remove_UpdateLocal(UpdateBonesDelegate value) { }

	// RVA: 0x144537C Offset: 0x144537C VA: 0x144537C Slot: 13
	public void add_UpdateWorld(UpdateBonesDelegate value) { }

	// RVA: 0x1445420 Offset: 0x1445420 VA: 0x1445420 Slot: 14
	public void remove_UpdateWorld(UpdateBonesDelegate value) { }

	// RVA: 0x14454C4 Offset: 0x14454C4 VA: 0x14454C4 Slot: 15
	public void add_UpdateComplete(UpdateBonesDelegate value) { }

	// RVA: 0x1445568 Offset: 0x1445568 VA: 0x1445568 Slot: 16
	public void remove_UpdateComplete(UpdateBonesDelegate value) { }

	// RVA: 0x144560C Offset: 0x144560C VA: 0x144560C
	public string get_AnimationName() { }

	// RVA: 0x1445658 Offset: 0x1445658 VA: 0x1445658
	public void set_AnimationName(string value) { }

	// RVA: 0x144575C Offset: 0x144575C VA: 0x144575C Slot: 8
	public override void ClearState() { }

	// RVA: 0x1445884 Offset: 0x1445884 VA: 0x1445884 Slot: 9
	public override void Initialize(bool overwrite, bool quiet = false) { }

	// RVA: 0x1445D3C Offset: 0x1445D3C VA: 0x1445D3C
	private void OnEnable() { }

	// RVA: 0x1445DD0 Offset: 0x1445DD0 VA: 0x1445DD0
	public void Replay() { }

	// RVA: 0x1445E60 Offset: 0x1445E60 VA: 0x1445E60
	public float GetCurrentAniamtionDurtion() { }

	// RVA: 0x1445EC8 Offset: 0x1445EC8 VA: 0x1445EC8
	private void Update() { }

	// RVA: 0x1445F70 Offset: 0x1445F70 VA: 0x1445F70
	public void Update(float deltaTime) { }

	// RVA: 0x1446018 Offset: 0x1446018 VA: 0x1446018
	protected void UpdateAnimationStatus(float deltaTime) { }

	// RVA: 0x144606C Offset: 0x144606C VA: 0x144606C
	protected void ApplyAnimation() { }

	// RVA: 0x1446160 Offset: 0x1446160 VA: 0x1446160 Slot: 10
	public override void LateUpdate() { }

	// RVA: 0x1446990 Offset: 0x1446990 VA: 0x1446990
	public void .ctor() { }
}
