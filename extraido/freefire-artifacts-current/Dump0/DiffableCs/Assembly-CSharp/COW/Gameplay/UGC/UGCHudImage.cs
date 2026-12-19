// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[RequireComponent]
public class UGCHudImage : UGCHudWidget // TypeDefIndex: 33573
{

	// Fields
	protected UISprite m_Sprite; // 0x118
	private UISpriteAnimation m_SpriteAnimation; // 0x120
	private bool m_IsApplyAnimation; // 0x128
	private int m_FrameRate; // 0x12C
	private bool m_Loop; // 0x130
	private UIAtlas m_AnimationAtlas; // 0x138

	// Properties
	public bool IsApplyAnimation { get; }
	public UISprite Image { get; }

	// Methods

	// RVA: 0x59D59FC Offset: 0x59D59FC VA: 0x59D59FC
	public bool get_IsApplyAnimation() { }

	// RVA: 0x59D5A5C Offset: 0x59D5A5C VA: 0x59D5A5C Slot: 30
	public override UGCHudWidgetType GetHudWidgetType() { }

	// RVA: 0x59D5ABC Offset: 0x59D5ABC VA: 0x59D5ABC
	public UISprite get_Image() { }

	// RVA: 0x59D5BC4 Offset: 0x59D5BC4 VA: 0x59D5BC4 Slot: 32
	public override void RefreshSprite() { }

	// RVA: 0x59D5DFC Offset: 0x59D5DFC VA: 0x59D5DFC
	public void SetIsApplyAnimation(bool value) { }

	// RVA: 0x59D6390 Offset: 0x59D6390 VA: 0x59D6390
	public void SetAnimationAtlas(UIAtlas atlas) { }

	// RVA: 0x59D64E0 Offset: 0x59D64E0 VA: 0x59D64E0
	public void SetFrameRate(int rate) { }

	// RVA: 0x59D65EC Offset: 0x59D65EC VA: 0x59D65EC
	public void SetLoop(bool loop) { }

	// RVA: 0x59D5F08 Offset: 0x59D5F08 VA: 0x59D5F08
	private void ApplyAnimationAtlas() { }

	// RVA: 0x59D606C Offset: 0x59D606C VA: 0x59D606C
	private void StartAnimation() { }

	// RVA: 0x59D6278 Offset: 0x59D6278 VA: 0x59D6278
	private void StopAnimation() { }

	// RVA: 0x59D66E0 Offset: 0x59D66E0 VA: 0x59D66E0
	public void .ctor() { }

	// RVA: 0x59D66F8 Offset: 0x59D66F8 VA: 0x59D66F8
	public UGCHudWidgetType <>iFixBaseProxy_GetHudWidgetType() { }

	// RVA: 0x59D6754 Offset: 0x59D6754 VA: 0x59D6754
	public void <>iFixBaseProxy_RefreshSprite() { }
}
