// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WL26SYSPromptObject : IWL26SYSPromptObject // TypeDefIndex: 15544
{

	// Fields
	protected GameObject m_GameObject; // 0x10
	protected Animation m_Animation; // 0x18
	protected uint m_AnimKey; // 0x20
	protected uint m_DelayKey; // 0x24
	[CompilerGenerated]
	private EWL26SYSPromptType <PromptType>k__BackingField; // 0x28

	// Properties
	public EWL26SYSPromptType PromptType { get; set; }
	public bool IsRunning { get; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x19F7348 Offset: 0x19F7348 VA: 0x19F7348 Slot: 4
	public EWL26SYSPromptType get_PromptType() { }

	[CompilerGenerated]
	// RVA: 0x19F7350 Offset: 0x19F7350 VA: 0x19F7350
	private void set_PromptType(EWL26SYSPromptType value) { }

	// RVA: 0x19F7358 Offset: 0x19F7358 VA: 0x19F7358 Slot: 5
	public bool get_IsRunning() { }

	// RVA: 0x19F73D0 Offset: 0x19F73D0 VA: 0x19F73D0
	public void .ctor(GameObject gameObject, EWL26SYSPromptType promptType) { }

	// RVA: 0x19F75EC Offset: 0x19F75EC VA: 0x19F75EC Slot: 6
	public void SetActive(bool active) { }

	// RVA: 0x19F76D8 Offset: 0x19F76D8 VA: 0x19F76D8
	private void Reset() { }

	[IDTag(0)]
	// RVA: 0x19F77C0 Offset: 0x19F77C0 VA: 0x19F77C0 Slot: 11
	public virtual float Play(bool isFast = false) { }

	[IDTag(1)]
	// RVA: 0x19F7A88 Offset: 0x19F7A88 VA: 0x19F7A88 Slot: 8
	public void Play(float delay) { }

	// RVA: 0x19F7BC8 Offset: 0x19F7BC8 VA: 0x19F7BC8 Slot: 12
	public virtual void Stop() { }

	// RVA: 0x19F7CC4 Offset: 0x19F7CC4 VA: 0x19F7CC4 Slot: 10
	public void Destroy() { }

	[CompilerGenerated]
	// RVA: 0x19F7DF0 Offset: 0x19F7DF0 VA: 0x19F7DF0
	private void <Play>b__13_0() { }

	[CompilerGenerated]
	// RVA: 0x19F7DFC Offset: 0x19F7DFC VA: 0x19F7DFC
	private void <Play>b__14_0() { }
}
