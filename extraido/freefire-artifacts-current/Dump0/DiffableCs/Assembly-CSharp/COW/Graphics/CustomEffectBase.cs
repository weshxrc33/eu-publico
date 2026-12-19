// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class CustomEffectBase // TypeDefIndex: 32545
{

	// Fields
	protected PostEffectManagerBase m_effectManager; // 0x10
	private bool m_isEnable; // 0x18

	// Properties
	public bool Enabled { get; set; }

	// Methods

	// RVA: 0x56318CC Offset: 0x56318CC VA: 0x56318CC
	public void set_Enabled(bool value) { }

	// RVA: 0x5630898 Offset: 0x5630898 VA: 0x5630898
	public bool get_Enabled() { }

	// RVA: 0x5635D0C Offset: 0x5635D0C VA: 0x5635D0C Slot: 4
	public virtual void Start(PostEffectManagerBase manager) { }

	// RVA: 0x5635D7C Offset: 0x5635D7C VA: 0x5635D7C
	public void UpdateEffect() { }

	// RVA: 0x5635E04 Offset: 0x5635E04 VA: 0x5635E04
	public void PreRenderEffect() { }

	// RVA: 0x5635E8C Offset: 0x5635E8C VA: 0x5635E8C
	public void RenderEffect(RenderTexture source, RenderTexture destination) { }

	// RVA: 0x5633D30 Offset: 0x5633D30 VA: 0x5633D30 Slot: 5
	protected virtual void Update() { }

	// RVA: 0x5635F3C Offset: 0x5635F3C VA: 0x5635F3C Slot: 6
	protected virtual void PreRender() { }

	// RVA: 0x5631CF8 Offset: 0x5631CF8 VA: 0x5631CF8 Slot: 7
	protected virtual void Render(RenderTexture source, RenderTexture destination) { }

	// RVA: 0x56308F8 Offset: 0x56308F8 VA: 0x56308F8 Slot: 8
	public virtual void OnEnable() { }

	// RVA: 0x5630C34 Offset: 0x5630C34 VA: 0x5630C34 Slot: 9
	public virtual void OnDisable() { }

	// RVA: 0x5633B0C Offset: 0x5633B0C VA: 0x5633B0C Slot: 10
	public virtual void RefreshData() { }

	// RVA: 0x5631E34 Offset: 0x5631E34 VA: 0x5631E34 Slot: 11
	public virtual bool NeedCallRender() { }

	// RVA: 0x5631BC0 Offset: 0x5631BC0 VA: 0x5631BC0
	public void .ctor() { }
}
