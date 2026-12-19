// Dll : Assembly-CSharp.dll
// Namespace: 
internal class PVEDamageAnimLabel : MonoBehaviour // TypeDefIndex: 519
{

	// Fields
	public UILabel m_Label; // 0x20
	public UISprite DamageTypeIcon; // 0x28
	public float[] HeadPos; // 0x30
	public bool FollowTarget; // 0x38
	public float DistanceHead; // 0x3C
	public float RedColorScale; // 0x40
	public bool DistanceReduce; // 0x44
	private bool m_IsStart; // 0x45
	private AttackableEntity m_Owner; // 0x48
	private Vector3 m_MovePos; // 0x50
	private float m_RandX; // 0x5C
	private float m_RandY; // 0x60
	private TweenScale m_Scale; // 0x68
	private TweenPosition m_LabelPos; // 0x70
	private Transform m_CachedTransform; // 0x78
	private bool m_IsUsing; // 0x80
	private UITweener[] m_Tweeners; // 0x88
	private Vector3[] m_CacheScaleValue; // 0x90
	private bool m_StillFollow; // 0x98
	private Vector3 m_BaseScale; // 0x9C
	private uint m_UnFreezeID; // 0xA8
	private float m_StartTime; // 0xAC
	private ResourceID m_LastShowDamageIcon; // 0xB0

	// Properties
	public AttackableEntity Owner { set; }
	public bool IsUsing { get; }

	// Methods

	// RVA: 0x3FA6728 Offset: 0x3FA6728 VA: 0x3FA6728
	public void set_Owner(AttackableEntity value) { }

	// RVA: 0x3FA69F8 Offset: 0x3FA69F8 VA: 0x3FA69F8
	private void Awake() { }

	// RVA: 0x3FA6BEC Offset: 0x3FA6BEC VA: 0x3FA6BEC
	private void OnEnable() { }

	// RVA: 0x3FA6CB4 Offset: 0x3FA6CB4 VA: 0x3FA6CB4
	private void Start() { }

	// RVA: 0x3FA6750 Offset: 0x3FA6750 VA: 0x3FA6750
	private void MoveObjecTo() { }

	// RVA: 0x3FA6CC4 Offset: 0x3FA6CC4 VA: 0x3FA6CC4
	public float ReduceValue() { }

	// RVA: 0x3FA7118 Offset: 0x3FA7118 VA: 0x3FA7118
	public void SetLabelString(string score, Color color, int weaponDataID, bool followTarget = true, int shieldDamage = 0, Color shieldOutlineColor, string damageIconName, Color damageIconColor) { }

	// RVA: 0x3FA7994 Offset: 0x3FA7994 VA: 0x3FA7994
	private void FreezeTweeners() { }

	// RVA: 0x3FA7A2C Offset: 0x3FA7A2C VA: 0x3FA7A2C
	private void UnfreezeTweeners() { }

	// RVA: 0x3FA7A98 Offset: 0x3FA7A98 VA: 0x3FA7A98
	public void Reset() { }

	// RVA: 0x3FA7CAC Offset: 0x3FA7CAC VA: 0x3FA7CAC
	public bool get_IsUsing() { }

	// RVA: 0x3FA7CB4 Offset: 0x3FA7CB4 VA: 0x3FA7CB4
	private void Update() { }

	// RVA: 0x3FA7D24 Offset: 0x3FA7D24 VA: 0x3FA7D24
	public void OnFinished() { }

	// RVA: 0x3FA7EA8 Offset: 0x3FA7EA8 VA: 0x3FA7EA8
	public void .ctor() { }
}
