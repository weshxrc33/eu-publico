// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WL26SYSFlyCallbackEffectGo : UIModelWL26SYS.FlyGo // TypeDefIndex: 15583
{

	// Fields
	private Action<uint> m_Callback; // 0x98
	private bool m_IsCallbackExecuted; // 0xA0
	private uint m_Val; // 0xA4

	// Methods

	// RVA: 0x1A0E530 Offset: 0x1A0E530 VA: 0x1A0E530
	public void .ctor(bool aSync) { }

	// RVA: 0x1A0E558 Offset: 0x1A0E558 VA: 0x1A0E558
	public void SetVal(uint val) { }

	// RVA: 0x1A0E5B8 Offset: 0x1A0E5B8 VA: 0x1A0E5B8
	public void AddCallback(Action<uint> callback) { }

	// RVA: 0x1A0E620 Offset: 0x1A0E620 VA: 0x1A0E620 Slot: 9
	public override bool Update(float deltaTime) { }

	// RVA: 0x1A0E804 Offset: 0x1A0E804 VA: 0x1A0E804 Slot: 8
	public override void Destroy() { }

	// RVA: 0x1A0E874 Offset: 0x1A0E874 VA: 0x1A0E874
	public bool <>iFixBaseProxy_Update(float P0) { }

	// RVA: 0x1A0E87C Offset: 0x1A0E87C VA: 0x1A0E87C
	public void <>iFixBaseProxy_Destroy() { }
}
