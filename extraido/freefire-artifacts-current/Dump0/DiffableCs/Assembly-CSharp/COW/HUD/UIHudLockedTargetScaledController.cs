// Dll : Assembly-CSharp.dll
// Namespace: COW.HUD
[AddComponentMenu("")]
internal class UIHudLockedTargetScaledController : UIHudVehicleAsMissileTargetControllerBase // TypeDefIndex: 32195
{

	// Fields
	private UIHudLockedTargetScaledView m_View; // 0x150
	public Vector2 MaxViewSize; // 0x158
	public Vector2 MinViewSize; // 0x160
	private Transform m_SpriteTrans; // 0x168
	private Vector2 m_SpriteSize; // 0x170
	private Vector2 m_ScreenSize; // 0x178
	private bool m_TweeningAlpha; // 0x180
	private float m_TweenAlphaEndTime; // 0x184
	private AudioResource m_AudioRes; // 0x188

	// Methods

	// RVA: 0x55784F0 Offset: 0x55784F0 VA: 0x55784F0
	public static ResourceID GetResourceID() { }

	// RVA: 0x557859C Offset: 0x557859C VA: 0x557859C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x55787B8 Offset: 0x55787B8 VA: 0x55787B8 Slot: 61
	public override void RecycleUI() { }

	// RVA: 0x5578900 Offset: 0x5578900 VA: 0x5578900 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x557896C Offset: 0x557896C VA: 0x557896C Slot: 59
	public override void BindTarget(Entity e) { }

	// RVA: 0x5578AF0 Offset: 0x5578AF0 VA: 0x5578AF0 Slot: 65
	internal override void SetAsAimTarget(bool b, UiDriverAimingTargetChangeContext ctx) { }

	// RVA: 0x5578BC4 Offset: 0x5578BC4 VA: 0x5578BC4
	protected void InitAlphaTween(float time) { }

	// RVA: 0x5578EC0 Offset: 0x5578EC0 VA: 0x5578EC0
	protected void UpdateAlphaTween() { }

	// RVA: 0x5578D70 Offset: 0x5578D70 VA: 0x5578D70
	protected void StartAlphaTween() { }

	// RVA: 0x5578C68 Offset: 0x5578C68 VA: 0x5578C68
	protected void StopAlphaTween() { }

	// RVA: 0x5578824 Offset: 0x5578824 VA: 0x5578824
	protected void StopLoopSound() { }

	// RVA: 0x5578FEC Offset: 0x5578FEC VA: 0x5578FEC Slot: 62
	protected override void DoUpdate() { }

	// RVA: 0x5579060 Offset: 0x5579060 VA: 0x5579060
	private void UpdateScale() { }

	// RVA: 0x557930C Offset: 0x557930C VA: 0x557930C
	private Vector2 CalcPreferedSize(Camera cam, Transform localTrans, Vector3 size) { }

	// RVA: 0x5579C30 Offset: 0x5579C30 VA: 0x5579C30
	private void UpdateMinMax(Vector2 v, ref Vector2 min, ref Vector2 max) { }

	// RVA: 0x55799BC Offset: 0x55799BC VA: 0x55799BC
	private Vector2 CalcClampedSize(Vector2 size) { }

	// RVA: 0x5579B14 Offset: 0x5579B14 VA: 0x5579B14
	private Vector2 CalcScale(Vector2 size) { }

	// RVA: 0x5579BA0 Offset: 0x5579BA0 VA: 0x5579BA0
	private void ApplyScale(Vector2 scale) { }

	// RVA: 0x5579D1C Offset: 0x5579D1C VA: 0x5579D1C
	public void .ctor() { }

	// RVA: 0x5579D34 Offset: 0x5579D34 VA: 0x5579D34
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x5579D3C Offset: 0x5579D3C VA: 0x5579D3C
	public void <>iFixBaseProxy_RecycleUI() { }

	// RVA: 0x5579D44 Offset: 0x5579D44 VA: 0x5579D44
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x5579D4C Offset: 0x5579D4C VA: 0x5579D4C
	public void <>iFixBaseProxy_BindTarget(Entity P0) { }

	// RVA: 0x5579D54 Offset: 0x5579D54 VA: 0x5579D54
	public void <>iFixBaseProxy_SetAsAimTarget(bool P0, UiDriverAimingTargetChangeContext P1) { }

	// RVA: 0x5579D5C Offset: 0x5579D5C VA: 0x5579D5C
	public void <>iFixBaseProxy_DoUpdate() { }
}
