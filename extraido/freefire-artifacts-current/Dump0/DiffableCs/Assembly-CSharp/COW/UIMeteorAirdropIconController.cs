// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMeteorAirdropIconController : MonoBehaviour // TypeDefIndex: 22761
{

	// Fields
	public const string MarkIconResName = "UI_minimap_Icon_meteordrop";
	private const float TapSize = 30;
	private const float ExplosionVFXLifetime = 5;
	private EntityVisualEffectManager m_ExplosionVFXManager; // 0x20
	private uint m_ExplosionVFXID; // 0x28
	private ResourceID m_ExplosionVFXResID; // 0x2C
	public GameObject TimeIcon; // 0x30
	public GameObject ExplosionEffect; // 0x38
	[CompilerGenerated]
	private Vector2 <WorldPos>k__BackingField; // 0x40
	[CompilerGenerated]
	private MeteorAirdropMapIconState <State>k__BackingField; // 0x48
	[CompilerGenerated]
	private ResourceID <ResourceID>k__BackingField; // 0x4C

	// Properties
	public Vector2 WorldPos { get; set; }
	public MeteorAirdropMapIconState State { get; set; }
	public ResourceID ResourceID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x3C4F040 Offset: 0x3C4F040 VA: 0x3C4F040
	public Vector2 get_WorldPos() { }

	[CompilerGenerated]
	// RVA: 0x3C4F048 Offset: 0x3C4F048 VA: 0x3C4F048
	public void set_WorldPos(Vector2 value) { }

	[CompilerGenerated]
	// RVA: 0x3C4F050 Offset: 0x3C4F050 VA: 0x3C4F050
	public MeteorAirdropMapIconState get_State() { }

	[CompilerGenerated]
	// RVA: 0x3C4F058 Offset: 0x3C4F058 VA: 0x3C4F058
	private void set_State(MeteorAirdropMapIconState value) { }

	[CompilerGenerated]
	// RVA: 0x3C4F060 Offset: 0x3C4F060 VA: 0x3C4F060
	public ResourceID get_ResourceID() { }

	[CompilerGenerated]
	// RVA: 0x3C4F068 Offset: 0x3C4F068 VA: 0x3C4F068
	public void set_ResourceID(ResourceID value) { }

	// RVA: 0x3C4F070 Offset: 0x3C4F070 VA: 0x3C4F070
	public void SetState(MeteorAirdropMapIconState state, ResourceID explosionVFXResID) { }

	// RVA: 0x3C4F444 Offset: 0x3C4F444 VA: 0x3C4F444
	private void LoadExplosionVFXAsync() { }

	// RVA: 0x3C4F3BC Offset: 0x3C4F3BC VA: 0x3C4F3BC
	private void ReleaseExplosionVFX() { }

	// RVA: 0x3C4F58C Offset: 0x3C4F58C VA: 0x3C4F58C
	private void OnDestroy() { }

	// RVA: 0x3C4F63C Offset: 0x3C4F63C VA: 0x3C4F63C
	public bool CheckPositionInArea(Vector3 position) { }

	// RVA: 0x3C4F788 Offset: 0x3C4F788 VA: 0x3C4F788
	public void .ctor() { }
}
