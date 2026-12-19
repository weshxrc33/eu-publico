// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class AnimationRuntimeHandle // TypeDefIndex: 38778
{

	// Fields
	protected AnimationSystemComponent m_AnimationSystemComponent; // 0x10
	protected AnimationConfigData m_ConfigData; // 0x18
	protected bool m_HasFinished; // 0x20
	protected int m_CurrentNameHash; // 0x24
	protected float m_LastTime; // 0x28
	protected AnimationConfigData m_LastData; // 0x30
	protected bool m_IsLooping; // 0x38
	protected Action<float> m_AnimatorCheck; // 0x40
	protected Action m_AnimatorFinishCallBack; // 0x48
	protected Action<bool> m_AnimatorRealFinishCallBack; // 0x50
	private uint index; // 0x58
	private float m_custormEndNormalizeTime; // 0x5C

	// Properties
	public bool IsLooping { get; set; }
	public uint UniqueIndex { get; }
	public AnimationConfigData configData { get; }

	// Methods

	// RVA: 0x714B7FC Offset: 0x714B7FC VA: 0x714B7FC
	public bool get_IsLooping() { }

	// RVA: 0x714B804 Offset: 0x714B804 VA: 0x714B804
	public void set_IsLooping(bool value) { }

	// RVA: 0x714B80C Offset: 0x714B80C VA: 0x714B80C
	public uint get_UniqueIndex() { }

	// RVA: 0x714B814 Offset: 0x714B814 VA: 0x714B814
	public AnimationConfigData get_configData() { }

	// RVA: 0x714B81C Offset: 0x714B81C VA: 0x714B81C
	public void Reset(AnimationSystemComponent animationSystemComponent, AnimationConfigData data, uint uniqueIndex) { }

	// RVA: 0x714B8C0 Offset: 0x714B8C0 VA: 0x714B8C0
	public void SetAction(Action<float> callback) { }

	// RVA: 0x714B8C8 Offset: 0x714B8C8 VA: 0x714B8C8
	public void SetFinishCallback(Action callback, float custormEndNormalizeTime = -1) { }

	// RVA: 0x714B900 Offset: 0x714B900 VA: 0x714B900
	public void SetRealFinishCallback(Action<bool> callback, float custormEndNormalizeTime = -1) { }

	// RVA: 0x714B938 Offset: 0x714B938 VA: 0x714B938
	public bool CheckEnding(AnimationSystemComponent aniSys, int layer) { }

	// RVA: 0x714BFB0 Offset: 0x714BFB0 VA: 0x714BFB0
	public int GetCurrentHash() { }

	// RVA: 0x714BFB8 Offset: 0x714BFB8 VA: 0x714BFB8
	public int GetAnimID() { }

	// RVA: 0x714C06C Offset: 0x714C06C VA: 0x714C06C Slot: 4
	protected virtual void OnReset() { }

	// RVA: 0x714C070 Offset: 0x714C070 VA: 0x714C070
	internal void SetAnimationFinished() { }

	// RVA: 0x714C0C0 Offset: 0x714C0C0 VA: 0x714C0C0 Slot: 5
	public virtual bool CanInterrupted() { }

	// RVA: 0x714C0EC Offset: 0x714C0EC VA: 0x714C0EC
	public void .ctor() { }
}
