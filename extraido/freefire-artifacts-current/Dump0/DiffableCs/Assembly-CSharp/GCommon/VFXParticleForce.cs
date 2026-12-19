// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class VFXParticleForce : MonoBehaviour // TypeDefIndex: 38743
{

	// Fields
	public List<ParticleSystem> Particles; // 0x20
	[HideInInspector]
	public bool IsEnabled; // 0x28
	[HideInInspector]
	[Header("Settings")]
	public bool Boundary; // 0x29
	[HideInInspector]
	public float CenterWeight; // 0x2C
	[HideInInspector]
	public float EdgeWeight; // 0x30
	[HideInInspector]
	[Header("Properties")]
	public VFXParticleForce.ForceShapeType ForceShape; // 0x34
	[HideInInspector]
	public Vector3 Velocity; // 0x38
	[HideInInspector]
	public Vector3 Twirl; // 0x44
	[HideInInspector]
	public Vector3 Shockwave; // 0x50
	[Header("Flowmap")]
	[HideInInspector]
	public float FlowStrength; // 0x5C
	[HideInInspector]
	public VFXParticleForce.FlowmapAxisType FlowmapAxis; // 0x60
	[HideInInspector]
	public Texture2D Flowmap; // 0x68
	[HideInInspector]
	public int FlowmapSize; // 0x70
	[SerializeField]
	[HideInInspector]
	public Vector2[] FlowmapData; // 0x78
	[HideInInspector]
	public string FlowmapName; // 0x80
	private int m_FlowmapDataSize; // 0x88
	private Collider m_ColliderTrigger; // 0x90
	public int MaxParticleCount; // 0x98
	public static int[] s_MaxParticleCountList; // 0x0

	// Methods

	// RVA: 0x713AD8C Offset: 0x713AD8C VA: 0x713AD8C
	private static Texture2D GetReadableTexture(Texture2D texture) { }

	// RVA: 0x713AF80 Offset: 0x713AF80 VA: 0x713AF80
	private void OnEnable() { }

	// RVA: 0x713B5CC Offset: 0x713B5CC VA: 0x713B5CC
	private void OnDisable() { }

	// RVA: 0x713B7D0 Offset: 0x713B7D0 VA: 0x713B7D0
	public Vector3 GetDirection(Vector3 pos) { }

	// RVA: 0x713BD98 Offset: 0x713BD98 VA: 0x713BD98
	private Vector3 CalculateFlowDirection(Vector3 posTemp) { }

	// RVA: 0x713B7F0 Offset: 0x713B7F0 VA: 0x713B7F0
	private Vector3 GetDirection(Vector3 pos, out bool inside) { }

	// RVA: 0x713C038 Offset: 0x713C038 VA: 0x713C038
	public void .ctor() { }

	// RVA: 0x713C058 Offset: 0x713C058 VA: 0x713C058
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum FlowmapAxisType // TypeDefIndex: 38741
{

	// Fields
	public int value__; // 0x0
	public const VFXParticleForce.FlowmapAxisType Up = 0;
	public const VFXParticleForce.FlowmapAxisType Right = 1;
	public const VFXParticleForce.FlowmapAxisType Fowrard = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ForceShapeType // TypeDefIndex: 38742
{

	// Fields
	public int value__; // 0x0
	public const VFXParticleForce.ForceShapeType Cube = 0;
	public const VFXParticleForce.ForceShapeType Sphere = 1;
}
