// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class UVSeqPlayer : MonoBehaviour // TypeDefIndex: 32653
{

	// Fields
	public int[] columnRow; // 0x20
	public float playVelocity; // 0x28
	public float durationTime; // 0x2C
	private int m_OneDurationFrameCount; // 0x30
	private bool m_PingPongForward; // 0x34
	public float startIndex; // 0x38
	public bool useInterval; // 0x3C
	[SerializeField]
	public List<UVSeqPlayer.Interval> intervals; // 0x40
	public List<string> propertyNames; // 0x48
	public List<Vector2> propertyScale; // 0x50
	[HideInInspector]
	public bool useForUMA; // 0x58
	[HideInInspector]
	public string shaderName; // 0x60
	[HideInInspector]
	public string textureName; // 0x68
	[HideInInspector]
	public string texPropertyName; // 0x70
	[HideInInspector]
	public bool DataInitialized; // 0x78
	[HideInInspector]
	public int MaterialIndex; // 0x7C
	[HideInInspector]
	public int MaxMaterialIndex; // 0x80
	[HideInInspector]
	public bool IsTriggeredByPrefab; // 0x84
	[HideInInspector]
	public bool changePropertyInGame; // 0x85
	[HideInInspector]
	public int propertyIndex; // 0x88
	[HideInInspector]
	public string propertyName; // 0x90
	[HideInInspector]
	public int propType; // 0x98
	[HideInInspector]
	public float newFloat; // 0x9C
	[HideInInspector]
	public int vec4Idx; // 0xA0
	[HideInInspector]
	public Color newColor; // 0xA4
	private int m_index; // 0xB4
	private float m_intervalDuration; // 0xB8
	public UVSeqPlayer.PlayType m_playType; // 0xBC
	private Renderer m_renderer; // 0xC0
	private Material m_material; // 0xC8
	private UMAData m_umaData; // 0xD0
	private float m_frameCount; // 0xD8
	private int m_count; // 0xDC
	private float m_shuffleCounter; // 0xE0
	private List<int> m_valid; // 0xE8
	private const float ONEFRAMETIME = 0.033;
	private const float MAXTIMESUM = 100000;
	private float m_timeRecord; // 0xF0
	private bool m_playedOnce; // 0xF4
	private static Dictionary<int, string> nameCache; // 0x0
	private static List<Material> staticMats; // 0x8

	// Properties
	public UVSeqPlayer.PlayType playType { get; set; }
	public Material SelectedMaterial { get; set; }

	// Methods

	// RVA: 0x56BBFA8 Offset: 0x56BBFA8 VA: 0x56BBFA8
	public void set_playType(UVSeqPlayer.PlayType value) { }

	// RVA: 0x56BC020 Offset: 0x56BC020 VA: 0x56BC020
	public UVSeqPlayer.PlayType get_playType() { }

	// RVA: 0x56BC080 Offset: 0x56BC080 VA: 0x56BC080
	public void set_SelectedMaterial(Material value) { }

	// RVA: 0x56BC0E8 Offset: 0x56BC0E8 VA: 0x56BC0E8
	public Material get_SelectedMaterial() { }

	// RVA: 0x56BC148 Offset: 0x56BC148 VA: 0x56BC148
	private void Awake() { }

	// RVA: 0x56BC2D4 Offset: 0x56BC2D4 VA: 0x56BC2D4
	private void Start() { }

	// RVA: 0x56BCE10 Offset: 0x56BCE10 VA: 0x56BCE10
	private void Update() { }

	// RVA: 0x56BD22C Offset: 0x56BD22C VA: 0x56BD22C
	public void SetToOrigin() { }

	// RVA: 0x56BC4F0 Offset: 0x56BC4F0 VA: 0x56BC4F0
	public int Count() { }

	// RVA: 0x56BC8E8 Offset: 0x56BC8E8 VA: 0x56BC8E8
	private void CalcTilingAndOffset() { }

	// RVA: 0x56BD3BC Offset: 0x56BD3BC VA: 0x56BD3BC
	public void SaveUMAData(string ShaderName, string TextureName, string propertyName) { }

	// RVA: 0x56BD4F8 Offset: 0x56BD4F8 VA: 0x56BD4F8
	public void CleanUMAData() { }

	// RVA: 0x56BD288 Offset: 0x56BD288 VA: 0x56BD288
	private void FindRender() { }

	// RVA: 0x56BD854 Offset: 0x56BD854 VA: 0x56BD854
	private static string GetCachedName(int instanceID) { }

	// RVA: 0x56BD978 Offset: 0x56BD978 VA: 0x56BD978
	private static void StoreName(int instanceID, string name) { }

	// RVA: 0x56BDB10 Offset: 0x56BDB10 VA: 0x56BDB10
	public static void ClearNameCache() { }

	// RVA: 0x56BDBF4 Offset: 0x56BDBF4 VA: 0x56BDBF4
	private static string GetShaderNameAndTryStore(Shader shader) { }

	// RVA: 0x56BDD84 Offset: 0x56BDD84 VA: 0x56BDD84
	private static string GetTextureNameAndTryStore(Texture texture) { }

	// RVA: 0x56BDF14 Offset: 0x56BDF14 VA: 0x56BDF14
	public void SetMaterialByTexAndShaderName() { }

	// RVA: 0x56BE51C Offset: 0x56BE51C VA: 0x56BE51C
	private void OnDisable() { }

	// RVA: 0x56BE71C Offset: 0x56BE71C VA: 0x56BE71C
	private void ResetAll() { }

	// RVA: 0x56BE788 Offset: 0x56BE788 VA: 0x56BE788
	private void OnEnable() { }

	// RVA: 0x56BEA60 Offset: 0x56BEA60 VA: 0x56BEA60
	private void UpdateAnimByUMAEvent(UMAData umaData) { }

	// RVA: 0x56BD63C Offset: 0x56BD63C VA: 0x56BD63C
	private void SetMatAndChangeIngameProperty() { }

	// RVA: 0x56BEBA8 Offset: 0x56BEBA8 VA: 0x56BEBA8
	public void .ctor() { }

	// RVA: 0x56BEE94 Offset: 0x56BEE94 VA: 0x56BEE94
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PlayType // TypeDefIndex: 32650
{

	// Fields
	public int value__; // 0x0
	public const UVSeqPlayer.PlayType Normal = 0;
	public const UVSeqPlayer.PlayType Shuffle = 1;
	public const UVSeqPlayer.PlayType TimeIncrement = 2;
	public const UVSeqPlayer.PlayType TriggerOnceWithoutReset = 3;
	public const UVSeqPlayer.PlayType LoobyLoop = 4;
	public const UVSeqPlayer.PlayType PingPong = 5;
	public const UVSeqPlayer.PlayType TriggerOnceWithReset = 6;
	public const UVSeqPlayer.PlayType LoobyLoopReset = 7;
	public const UVSeqPlayer.PlayType PingPongReset = 8;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class Interval // TypeDefIndex: 32651
{

	// Fields
	public int a; // 0x10
	public int b; // 0x14

	// Methods

	// RVA: 0x56BEF3C Offset: 0x56BEF3C VA: 0x56BEF3C
	public void .ctor(int x, int y) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32652
{

	// Fields
	public static readonly UVSeqPlayer.<>c <>9; // 0x0
	public static Comparison<UVSeqPlayer.Interval> <>9__51_0; // 0x8

	// Methods

	// RVA: 0x56BEF74 Offset: 0x56BEF74 VA: 0x56BEF74
	private static void .cctor() { }

	// RVA: 0x56BEFD8 Offset: 0x56BEFD8 VA: 0x56BEFD8
	public void .ctor() { }

	// RVA: 0x56BEFE0 Offset: 0x56BEFE0 VA: 0x56BEFE0
	internal int <Count>b__51_0(UVSeqPlayer.Interval x, UVSeqPlayer.Interval y) { }
}
