// Dll : Assembly-CSharp.dll
// Namespace: GCommon
[ExecuteInEditMode]
[AddComponentMenu("Effect Sprite")]
public class UIEffectSprite : UISprite // TypeDefIndex: 39364
{

	// Fields
	public GameObject Effect; // 0x218
	public float EffectScale; // 0x220
	public bool FollowParentAlpha; // 0x224
	private const int HEADSPRITE_WIDTH = 60;
	private const int HEADSPRITE_HEIGHT = 60;
	private ResourceID resId; // 0x228
	private uint loadingTicket; // 0x22C
	private ResourceID loadingRid; // 0x230
	private bool loadingResetRot; // 0x234

	// Methods

	// RVA: 0x72E75D0 Offset: 0x72E75D0 VA: 0x72E75D0 Slot: 23
	protected override void Awake() { }

	// RVA: 0x72E79CC Offset: 0x72E79CC VA: 0x72E79CC
	public void SetEffect(ResourceID effectResID, bool needResetRot = false, bool asyncload = false) { }

	// RVA: 0x72E8000 Offset: 0x72E8000 VA: 0x72E8000
	private void OnEffectLoaded(uint ticket, bool ret, Object obj) { }

	// RVA: 0x72E8210 Offset: 0x72E8210 VA: 0x72E8210
	private void SetEffectClip(GameObject effect) { }

	// RVA: 0x72E7604 Offset: 0x72E7604 VA: 0x72E7604
	public void SetEffect(GameObject effect, bool needRemove = true, bool needResetRot = false) { }

	// RVA: 0x72E8574 Offset: 0x72E8574 VA: 0x72E8574
	private void SetEffectScale() { }

	// RVA: 0x72E846C Offset: 0x72E846C VA: 0x72E846C
	private void SetEffeectPosition() { }

	// RVA: 0x72E7E24 Offset: 0x72E7E24 VA: 0x72E7E24
	private void CancelLoadingEffect() { }

	// RVA: 0x72E7EDC Offset: 0x72E7EDC VA: 0x72E7EDC
	public void RemoveEffect() { }

	// RVA: 0x72E8624 Offset: 0x72E8624 VA: 0x72E8624
	public void .ctor() { }
}
