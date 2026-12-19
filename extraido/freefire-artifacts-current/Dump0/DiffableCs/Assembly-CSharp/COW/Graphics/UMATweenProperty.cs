// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class UMATweenProperty : MonoBehaviour // TypeDefIndex: 32649
{

	// Fields
	[SerializeField]
	public List<UMATweenProperty.Target> targets; // 0x20
	public int propType; // 0x28
	public float fromFloat; // 0x2C
	public float toFloat; // 0x30
	public int vec4Idx; // 0x34
	public Gradient fromToColor; // 0x38
	public bool colorHDR; // 0x40
	public bool changeAlpha; // 0x41
	public bool UseForUMA; // 0x42
	public bool IsTriggeredByPrefab; // 0x43
	public bool influencedByUI; // 0x44
	protected UIRect uiParent; // 0x48
	public bool typeError; // 0x50
	public bool ShowEffectsBetweenChange; // 0x51
	public GameObject EffectsRootBeforeChange; // 0x58
	public GameObject EffectsRootAfterChange; // 0x60
	public List<GameObject> EffectsBeforeChange; // 0x68
	public List<GameObject> EffectsAfterChange; // 0x70
	public bool ShowEffectExitChange; // 0x78
	private bool m_LoopWithRestart; // 0x79
	private float m_TinyFactor; // 0x7C
	private UMAData m_umaData; // 0x80
	private UMATweenProperty.ChangeStatus m_StatusBeforeChange; // 0x88
	private bool m_PendingHideEffects; // 0x8C
	private int m_MainTexID; // 0x90
	private bool m_IsFromUIMaleAvatar; // 0x94
	private static List<Material> staticMats; // 0x0
	private static Dictionary<int, string> nameCache; // 0x8
	[HideInInspector]
	public UMATweenProperty.Method method; // 0x98
	[HideInInspector]
	public UMATweenProperty.Style style; // 0x9C
	[HideInInspector]
	public AnimationCurve animationCurve; // 0xA0
	[HideInInspector]
	public bool ignoreTimeScale; // 0xA8
	[HideInInspector]
	public float delay; // 0xAC
	[HideInInspector]
	public float duration; // 0xB0
	[HideInInspector]
	public bool steeperCurves; // 0xB4
	[HideInInspector]
	public int tweenGroup; // 0xB8
	private bool mStarted; // 0xBC
	private float mStartTime; // 0xC0
	private float mDuration; // 0xC4
	private float mAmountPerDelta; // 0xC8
	private float mFactor; // 0xCC

	// Properties
	private float valueFloat { get; set; }
	private float valueVector { get; set; }
	private Color valueColor { get; set; }
	public float amountPerDelta { get; }
	public float tweenFactor { get; set; }
	public Direction direction { get; }

	// Methods

	// RVA: 0x56B6500 Offset: 0x56B6500 VA: 0x56B6500
	private void Awake() { }

	// RVA: 0x56B6594 Offset: 0x56B6594 VA: 0x56B6594
	private float get_valueFloat() { }

	// RVA: 0x56B65F4 Offset: 0x56B65F4 VA: 0x56B65F4
	public void set_valueFloat(float value) { }

	// RVA: 0x56B7008 Offset: 0x56B7008 VA: 0x56B7008
	private float get_valueVector() { }

	// RVA: 0x56B7068 Offset: 0x56B7068 VA: 0x56B7068
	public void set_valueVector(float value) { }

	// RVA: 0x56B7584 Offset: 0x56B7584 VA: 0x56B7584
	private Color get_valueColor() { }

	// RVA: 0x56B75F0 Offset: 0x56B75F0 VA: 0x56B75F0
	public void set_valueColor(Color value) { }

	// RVA: 0x56B7B18 Offset: 0x56B7B18 VA: 0x56B7B18
	private static string GetCachedName(int instanceID) { }

	// RVA: 0x56B7C34 Offset: 0x56B7C34 VA: 0x56B7C34
	private static void StoreName(int instanceID, string name) { }

	// RVA: 0x56B7DC4 Offset: 0x56B7DC4 VA: 0x56B7DC4
	public static void ClearNameCache() { }

	// RVA: 0x56B7EA8 Offset: 0x56B7EA8 VA: 0x56B7EA8
	private static string GetShaderNameAndTryStore(Shader shader) { }

	// RVA: 0x56B8030 Offset: 0x56B8030 VA: 0x56B8030
	private static string GetTextureNameAndTryStore(Texture texture) { }

	// RVA: 0x56B81B8 Offset: 0x56B81B8 VA: 0x56B81B8
	public void SetMaterialByTexAndShaderName(int index) { }

	// RVA: 0x56B6BC0 Offset: 0x56B6BC0 VA: 0x56B6BC0
	public void FindRender(int index) { }

	// RVA: 0x56B6988 Offset: 0x56B6988 VA: 0x56B6988
	protected float GetUIFinalAlpha() { }

	// RVA: 0x56B905C Offset: 0x56B905C VA: 0x56B905C
	protected void OnUpdate(float factor, bool isFinished) { }

	// RVA: 0x56B918C Offset: 0x56B918C VA: 0x56B918C
	public void UpdateUMAData() { }

	// RVA: 0x56B94F4 Offset: 0x56B94F4 VA: 0x56B94F4
	public void SaveUMAData(string ShaderName, string TextureName, string propertyName) { }

	// RVA: 0x56B96B4 Offset: 0x56B96B4 VA: 0x56B96B4
	public void CleanUMAData() { }

	// RVA: 0x56B97AC Offset: 0x56B97AC VA: 0x56B97AC
	private void OnDestroy() { }

	// RVA: 0x56B9928 Offset: 0x56B9928 VA: 0x56B9928
	private void OnDisable() { }

	// RVA: 0x56B9C40 Offset: 0x56B9C40 VA: 0x56B9C40
	private bool IsFromUIMaleAvatar() { }

	// RVA: 0x56BA008 Offset: 0x56BA008 VA: 0x56BA008
	private void ResetEffectStatus() { }

	// RVA: 0x56BA094 Offset: 0x56BA094 VA: 0x56BA094
	private void ShowEffects(bool beforeChange) { }

	// RVA: 0x56B9D24 Offset: 0x56B9D24 VA: 0x56B9D24
	private void HideEffects(bool beforeChange) { }

	// RVA: 0x56B895C Offset: 0x56B895C VA: 0x56B895C
	public Renderer FindRenderInUMA(GameObject go) { }

	// RVA: 0x56BA378 Offset: 0x56BA378 VA: 0x56BA378
	public void UpdateEffectList(bool beforeChange) { }

	// RVA: 0x56BA744 Offset: 0x56BA744 VA: 0x56BA744
	public float get_amountPerDelta() { }

	// RVA: 0x56BA7F4 Offset: 0x56BA7F4 VA: 0x56BA7F4
	public float get_tweenFactor() { }

	// RVA: 0x56BA854 Offset: 0x56BA854 VA: 0x56BA854
	public void set_tweenFactor(float value) { }

	// RVA: 0x56BA8E0 Offset: 0x56BA8E0 VA: 0x56BA8E0
	public Direction get_direction() { }

	// RVA: 0x56BA9CC Offset: 0x56BA9CC VA: 0x56BA9CC Slot: 4
	protected virtual void Start() { }

	// RVA: 0x56BACDC Offset: 0x56BACDC VA: 0x56BACDC
	private void OnEnable() { }

	// RVA: 0x56BAA2C Offset: 0x56BAA2C VA: 0x56BAA2C
	private void Update() { }

	// RVA: 0x56BB59C Offset: 0x56BB59C VA: 0x56BB59C
	private void LateUpdate() { }

	// RVA: 0x56BB2AC Offset: 0x56BB2AC VA: 0x56BB2AC
	public void Sample(float factor, bool isFinished) { }

	// RVA: 0x56BB628 Offset: 0x56BB628 VA: 0x56BB628
	private float BounceLogic(float val) { }

	// RVA: 0x56BB78C Offset: 0x56BB78C VA: 0x56BB78C
	public void PlayForward() { }

	// RVA: 0x56BB8E8 Offset: 0x56BB8E8 VA: 0x56BB8E8
	public void PlayReverse() { }

	// RVA: 0x56BB944 Offset: 0x56BB944 VA: 0x56BB944
	public void ResetDuraing() { }

	// RVA: 0x56BB7E8 Offset: 0x56BB7E8 VA: 0x56BB7E8
	public void Play(bool forward) { }

	// RVA: 0x56B9830 Offset: 0x56B9830 VA: 0x56B9830
	public void ResetToBeginning() { }

	// RVA: 0x56BB9A4 Offset: 0x56BB9A4 VA: 0x56BB9A4
	public void ResetToForwardBeginning() { }

	// RVA: 0x56B9CA0 Offset: 0x56B9CA0 VA: 0x56B9CA0
	public void ResetToReverseBeginning() { }

	// RVA: 0x56BBA0C Offset: 0x56BBA0C VA: 0x56BBA0C
	public void SetToEnd() { }

	// RVA: 0x56BBA78 Offset: 0x56BBA78 VA: 0x56BBA78
	public void Toggle() { }

	// RVA: 0x56B6E58 Offset: 0x56B6E58 VA: 0x56B6E58
	private void ChangeEffect(float value) { }

	// RVA: 0x56BAFD8 Offset: 0x56BAFD8 VA: 0x56BAFD8
	private void UpdateAnimByUMAEvent(UMAData umaData) { }

	// RVA: 0x56BBC00 Offset: 0x56BBC00 VA: 0x56BBC00
	public void .ctor() { }

	// RVA: 0x56BBE04 Offset: 0x56BBE04 VA: 0x56BBE04
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class Target // TypeDefIndex: 32645
{

	// Fields
	public Renderer renderer; // 0x10
	protected Material mMat; // 0x18
	protected TweenPropertyAlpha[] mPropsAlpha; // 0x20
	public int propertyIndex; // 0x28
	public string propertyName; // 0x30
	private int m_PropertyID; // 0x38
	public TweenPropertyAlpha tweenPropertyAlpha; // 0x40
	public string ShaderName; // 0x48
	public string TextureName; // 0x50
	public string TexPropertyName; // 0x58
	public int MaterialIndex; // 0x60
	public int MaxMaterialIndex; // 0x64
	public bool DataInitialized; // 0x68

	// Properties
	public Material material { get; set; }
	public int PropertyID { get; set; }
	public float finalAlpha { get; set; }

	// Methods

	// RVA: 0x56B88F4 Offset: 0x56B88F4 VA: 0x56B88F4
	public void set_material(Material value) { }

	// RVA: 0x56B6B10 Offset: 0x56B6B10 VA: 0x56B6B10
	public Material get_material() { }

	// RVA: 0x56B8FFC Offset: 0x56B8FFC VA: 0x56B8FFC
	public void set_PropertyID(int value) { }

	// RVA: 0x56B6E00 Offset: 0x56B6E00 VA: 0x56B6E00
	public int get_PropertyID() { }

	// RVA: 0x56BBEAC Offset: 0x56BBEAC VA: 0x56BBEAC
	private void set_finalAlpha(float value) { }

	// RVA: 0x56B7A7C Offset: 0x56B7A7C VA: 0x56B7A7C
	public float get_finalAlpha() { }

	// RVA: 0x56BBF1C Offset: 0x56BBF1C VA: 0x56BBF1C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum ChangeStatus // TypeDefIndex: 32646
{

	// Fields
	public int value__; // 0x0
	public const UMATweenProperty.ChangeStatus BeforeChange = 0;
	public const UMATweenProperty.ChangeStatus Change = 1;
	public const UMATweenProperty.ChangeStatus AfterChange = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Method // TypeDefIndex: 32647
{

	// Fields
	public int value__; // 0x0
	public const UMATweenProperty.Method Linear = 0;
	public const UMATweenProperty.Method EaseIn = 1;
	public const UMATweenProperty.Method EaseOut = 2;
	public const UMATweenProperty.Method EaseInOut = 3;
	public const UMATweenProperty.Method BounceIn = 4;
	public const UMATweenProperty.Method BounceOut = 5;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Style // TypeDefIndex: 32648
{

	// Fields
	public int value__; // 0x0
	public const UMATweenProperty.Style Once = 0;
	public const UMATweenProperty.Style Loop = 1;
	public const UMATweenProperty.Style PingPong = 2;
	public const UMATweenProperty.Style OnceEverytimeOnEnable = 3;
	public const UMATweenProperty.Style LoopResetOnEnable = 4;
	public const UMATweenProperty.Style OnceAlwaysEnable = 5;
	public const UMATweenProperty.Style PingPongResetOnEnable = 6;
}
