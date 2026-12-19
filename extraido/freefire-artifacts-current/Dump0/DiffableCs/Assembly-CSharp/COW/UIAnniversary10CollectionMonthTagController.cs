// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIAnniversary10CollectionMonthTagController : UITurntableItemController // TypeDefIndex: 15879
{

	// Fields
	private const float TANGENT_SLOT_DELTA = 0.01;
	private const float MIN_VISIBLE_ALPHA = 0.001;
	[SerializeField]
	[Tooltip("Ring slot offset from the bound card. -0.5 sits halfway to the previous card.")]
	private float m_SlotOffset; // 0x188
	[SerializeField]
	[Tooltip("Distance from the ring along its outward normal, in front-scale UI units.")]
	private float m_OutwardOffset; // 0x18C
	[SerializeField]
	private bool m_FollowTangent; // 0x190
	[SerializeField]
	[Tooltip("Gap between the month text and the arrow.")]
	private float m_ArrowSpacing; // 0x194
	[Tooltip("Keep full alpha until this |orbit angle|, then fade out toward HideAngle.")]
	[Range(0, 180)]
	[SerializeField]
	private float m_FadeStartAngle; // 0x198
	[Range(0, 180)]
	[SerializeField]
	private float m_HideAngle; // 0x19C
	private UIAnniversary10CollectionMonthTagView m_View; // 0x1A0
	private UIWidget m_RootWidget; // 0x1A8
	private UIBasicSprite.Flip m_ArrowBaseFlip; // 0x1B0
	private float m_RevealAlpha; // 0x1B4

	// Properties
	public float SlotOffset { get; }

	// Methods

	// RVA: 0x1B2B780 Offset: 0x1B2B780 VA: 0x1B2B780
	public float get_SlotOffset() { }

	// RVA: 0x1B2BABC Offset: 0x1B2BABC VA: 0x1B2BABC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1B2BB68 Offset: 0x1B2BB68 VA: 0x1B2BB68 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1B2B034 Offset: 0x1B2B034 VA: 0x1B2B034
	public void SetMarker(string monthKey) { }

	// RVA: 0x1B2BD34 Offset: 0x1B2BD34 VA: 0x1B2BD34
	private void LayoutContent() { }

	// RVA: 0x1B2B6FC Offset: 0x1B2B6FC VA: 0x1B2B6FC
	public void SetRevealAlpha(float alpha) { }

	// RVA: 0x1B2B7D8 Offset: 0x1B2B7D8 VA: 0x1B2B7D8
	public bool UpdateLayout(UITurntableLayoutSettings layout, float phase, float period) { }

	// RVA: 0x1B2BF60 Offset: 0x1B2BF60 VA: 0x1B2BF60 Slot: 60
	public override void ApplyTurntableLayout(UITurntableLayoutSettings layout, float phase, float period) { }

	// RVA: 0x1B2C558 Offset: 0x1B2C558 VA: 0x1B2C558
	private void ApplyArrowDirection(bool reversed) { }

	// RVA: 0x1B2BEA0 Offset: 0x1B2BEA0 VA: 0x1B2BEA0
	private float GetAngleFade(float absAngle) { }

	// RVA: 0x1B2C5D0 Offset: 0x1B2C5D0 VA: 0x1B2C5D0 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1B2C634 Offset: 0x1B2C634 VA: 0x1B2C634
	public void .ctor() { }

	// RVA: 0x1B2C664 Offset: 0x1B2C664 VA: 0x1B2C664
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1B2C66C Offset: 0x1B2C66C VA: 0x1B2C66C
	public void <>iFixBaseProxy_ApplyTurntableLayout(UITurntableLayoutSettings P0, float P1, float P2) { }

	// RVA: 0x1B2C674 Offset: 0x1B2C674 VA: 0x1B2C674
	public void <>iFixBaseProxy_OnUIClose() { }
}
