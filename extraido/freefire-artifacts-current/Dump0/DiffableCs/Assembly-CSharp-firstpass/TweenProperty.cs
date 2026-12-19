// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[AddComponentMenu("NGUI/Tween/Tween Property")]
public class TweenProperty : UITweener // TypeDefIndex: 41687
{

	// Fields
	[SerializeField]
	public List<TweenProperty.Target> targets; // 0x88
	public int propType; // 0x90
	public float fromFloat; // 0x94
	public float toFloat; // 0x98
	public int vec4Idx; // 0x9C
	public Gradient fromToColor; // 0xA0
	public bool colorHDR; // 0xA8
	public bool changeAlpha; // 0xA9
	public bool UseForUMA; // 0xAA
	public bool IsTriggeredByPrefab; // 0xAB
	public bool influencedByUI; // 0xAC
	protected UIRect uiParent; // 0xB0
	public bool typeError; // 0xB8
	public bool ShowEffectsBetweenChange; // 0xB9
	public List<GameObject> EffectsBeforeChange; // 0xC0
	public List<GameObject> EffectsAfterChange; // 0xC8
	private bool m_StatusBeforeChange; // 0xD0
	private float m_SwitchControl; // 0xD4
	private string m_ControlKeyword; // 0xD8

	// Properties
	private float valueFloat { get; set; }
	private float valueVector { get; set; }
	private Color valueColor { get; set; }

	// Methods

	// RVA: 0x14E766C Offset: 0x14E766C VA: 0x14E766C
	private float get_valueFloat() { }

	// RVA: 0x14E7674 Offset: 0x14E7674 VA: 0x14E7674
	public void set_valueFloat(float value) { }

	// RVA: 0x14E830C Offset: 0x14E830C VA: 0x14E830C
	private float get_valueVector() { }

	// RVA: 0x14E8314 Offset: 0x14E8314 VA: 0x14E8314
	public void set_valueVector(float value) { }

	// RVA: 0x14E86F0 Offset: 0x14E86F0 VA: 0x14E86F0
	private Color get_valueColor() { }

	// RVA: 0x14E8704 Offset: 0x14E8704 VA: 0x14E8704
	public void set_valueColor(Color value) { }

	// RVA: 0x14E8BFC Offset: 0x14E8BFC VA: 0x14E8BFC
	public void SetMaterialByTexAndShaderName(int index) { }

	// RVA: 0x14E7C88 Offset: 0x14E7C88 VA: 0x14E7C88
	public void FindRender(int index) { }

	// RVA: 0x14E79F0 Offset: 0x14E79F0 VA: 0x14E79F0
	protected float GetUIFinalAlpha() { }

	// RVA: 0x14E90D0 Offset: 0x14E90D0 VA: 0x14E90D0 Slot: 5
	protected override void OnUpdate(float factor, bool isFinished) { }

	// RVA: 0x14E9198 Offset: 0x14E9198 VA: 0x14E9198
	public void SaveUMAData(string ShaderName, string TextureName, string propertyName) { }

	// RVA: 0x14E9308 Offset: 0x14E9308 VA: 0x14E9308
	public void CleanUMAData() { }

	// RVA: 0x14E93C4 Offset: 0x14E93C4 VA: 0x14E93C4
	private void OnDestroy() { }

	// RVA: 0x14E94B8 Offset: 0x14E94B8 VA: 0x14E94B8
	private void OnDisable() { }

	// RVA: 0x14E7DCC Offset: 0x14E7DCC VA: 0x14E7DCC
	private void ShowEffects(bool beforeChange) { }

	// RVA: 0x14E806C Offset: 0x14E806C VA: 0x14E806C
	private void HideEffects(bool beforeChange) { }

	// RVA: 0x14E9534 Offset: 0x14E9534 VA: 0x14E9534
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class Target // TypeDefIndex: 41686
{

	// Fields
	public Renderer renderer; // 0x10
	protected Material mMat; // 0x18
	protected TweenPropertyAlpha[] mPropsAlpha; // 0x20
	public int propertyIndex; // 0x28
	public string propertyName; // 0x30
	public TweenPropertyAlpha tweenPropertyAlpha; // 0x38
	public bool UMAEnabled; // 0x40
	public string ShaderName; // 0x48
	public string TextureName; // 0x50
	public string TexPropertyName; // 0x58
	public int MaterialIndex; // 0x60
	public int MaxMaterialIndex; // 0x64
	public bool DataInitialized; // 0x68

	// Properties
	public Material material { get; set; }
	public float finalAlpha { get; set; }

	// Methods

	// RVA: 0x14E963C Offset: 0x14E963C VA: 0x14E963C
	public void set_material(Material value) { }

	// RVA: 0x14E7B3C Offset: 0x14E7B3C VA: 0x14E7B3C
	public Material get_material() { }

	// RVA: 0x14E9644 Offset: 0x14E9644 VA: 0x14E9644
	private void set_finalAlpha(float value) { }

	// RVA: 0x14E8ADC Offset: 0x14E8ADC VA: 0x14E8ADC
	public float get_finalAlpha() { }

	// RVA: 0x14E9648 Offset: 0x14E9648 VA: 0x14E9648
	public void .ctor() { }
}
