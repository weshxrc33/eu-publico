// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHudPlayerSPItem : MonoBehaviour // TypeDefIndex: 21811
{

	// Fields
	private UIHudPlayerSPItem.ESPVisualType m_CurVisualType; // 0x20
	public UISprite PermSP; // 0x28
	public UISprite TempSP; // 0x30
	public UISprite BackSP; // 0x38
	public GameObject EffectSPUp; // 0x40
	public GameObject EffectSPDown; // 0x48
	public UISprite EffectSPRecover; // 0x50
	private Vector3 m_DummyVector; // 0x58
	private bool m_DefaultWidthInitialized; // 0x64
	private int m_SpriteDefaultWidth; // 0x68
	private int m_SpriteMaxWidth; // 0x6C
	private int m_CurMinSP; // 0x70
	private int m_CurMaxSP; // 0x74
	private int m_CurPermSP; // 0x78
	private int m_CurTempSP; // 0x7C
	private Dictionary<uint, VisualInstanceHolder> m_CustomizedUIFXUp; // 0x80
	private Dictionary<uint, VisualInstanceHolder> m_CustomizedUIFXDown; // 0x88
	private bool m_SPRecoverPredictShow; // 0x90
	private int m_SPRecoverPredictValue; // 0x94

	// Methods

	// RVA: 0x37D2858 Offset: 0x37D2858 VA: 0x37D2858
	private void Awake() { }

	// RVA: 0x37D297C Offset: 0x37D297C VA: 0x37D297C
	public void Show(bool show) { }

	// RVA: 0x37D2A6C Offset: 0x37D2A6C VA: 0x37D2A6C
	public void SetWidth(int width) { }

	// RVA: 0x37D2900 Offset: 0x37D2900 VA: 0x37D2900
	private void TryInitializeDefaultWidth() { }

	// RVA: 0x37D2B84 Offset: 0x37D2B84 VA: 0x37D2B84
	public void SetSPValue(int index, int permSP, int tempSP, int total) { }

	// RVA: 0x37D2F64 Offset: 0x37D2F64 VA: 0x37D2F64
	public void PlayEffect(UIHudPlayerSPItem.ESPEffectType effect, uint delta = 0) { }

	// RVA: 0x37D31C8 Offset: 0x37D31C8 VA: 0x37D31C8
	public void SetSPRecoverValue(bool show, int value) { }

	// RVA: 0x37D2E28 Offset: 0x37D2E28 VA: 0x37D2E28
	private void RefreshRecoverEffect() { }

	// RVA: 0x37D3288 Offset: 0x37D3288 VA: 0x37D3288
	private void SetOriginalRendererEnabled(bool enabled) { }

	// RVA: 0x37D3498 Offset: 0x37D3498 VA: 0x37D3498
	private void Update() { }

	// RVA: 0x37D3BD8 Offset: 0x37D3BD8 VA: 0x37D3BD8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESPVisualType // TypeDefIndex: 21809
{

	// Fields
	public int value__; // 0x0
	public const UIHudPlayerSPItem.ESPVisualType Default = 0;
	public const UIHudPlayerSPItem.ESPVisualType GaaraShield = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ESPEffectType // TypeDefIndex: 21810
{

	// Fields
	public int value__; // 0x0
	public const UIHudPlayerSPItem.ESPEffectType SP_None = 0;
	public const UIHudPlayerSPItem.ESPEffectType SP_UP = 1;
	public const UIHudPlayerSPItem.ESPEffectType SP_DOWN = 2;
}
