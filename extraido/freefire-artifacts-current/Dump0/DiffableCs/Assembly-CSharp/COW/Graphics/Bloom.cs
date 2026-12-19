// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class Bloom : CustomEffectBase // TypeDefIndex: 32541
{

	// Fields
	private Shader m_bloomShader; // 0x20
	private Material m_bloomMaterial; // 0x28
	private Vector4 m_threshold; // 0x30
	private Vector4 m_intensity; // 0x40
	private float m_sampleScale; // 0x50
	private int m_iterations; // 0x54
	private bool m_isInit; // 0x58
	private int width; // 0x5C
	private int height; // 0x60
	private int m_thresholdID; // 0x64
	private int m_intensityID; // 0x68
	private int m_srcTexID; // 0x6C
	private int m_sampleScaleID; // 0x70

	// Methods

	// RVA: 0x5633E60 Offset: 0x5633E60 VA: 0x5633E60
	public void Init() { }

	// RVA: 0x5633FE8 Offset: 0x5633FE8 VA: 0x5633FE8
	public void Release() { }

	// RVA: 0x56340CC Offset: 0x56340CC VA: 0x56340CC Slot: 5
	protected override void Update() { }

	// RVA: 0x5634128 Offset: 0x5634128 VA: 0x5634128 Slot: 7
	protected override void Render(RenderTexture src, RenderTexture dest) { }

	// RVA: 0x5634954 Offset: 0x5634954 VA: 0x5634954 Slot: 8
	public override void OnEnable() { }

	// RVA: 0x5634A2C Offset: 0x5634A2C VA: 0x5634A2C Slot: 9
	public override void OnDisable() { }

	// RVA: 0x5634AB8 Offset: 0x5634AB8 VA: 0x5634AB8 Slot: 10
	public override void RefreshData() { }

	// RVA: 0x5634E70 Offset: 0x5634E70 VA: 0x5634E70
	public void .ctor() { }

	// RVA: 0x5634FB4 Offset: 0x5634FB4 VA: 0x5634FB4
	public void <>iFixBaseProxy_Update() { }

	// RVA: 0x5635010 Offset: 0x5635010 VA: 0x5635010
	public void <>iFixBaseProxy_Render(RenderTexture P0, RenderTexture P1) { }

	// RVA: 0x5635088 Offset: 0x5635088 VA: 0x5635088
	public void <>iFixBaseProxy_OnEnable() { }

	// RVA: 0x56350E4 Offset: 0x56350E4 VA: 0x56350E4
	public void <>iFixBaseProxy_OnDisable() { }

	// RVA: 0x5635140 Offset: 0x5635140 VA: 0x5635140
	public void <>iFixBaseProxy_RefreshData() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum Pass // TypeDefIndex: 32540
{

	// Fields
	public int value__; // 0x0
	public const Bloom.Pass Prefilter4 = 0;
	public const Bloom.Pass Downsample4 = 1;
	public const Bloom.Pass UpsampleBox = 2;
	public const Bloom.Pass Final = 3;
	public const Bloom.Pass FinalLinear = 4;
}
