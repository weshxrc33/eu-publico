// Dll : Assembly-CSharp.dll
// Namespace: FF_TA
[ExecuteInEditMode]
public class GlobalLightSetting : MonoBehaviour // TypeDefIndex: 930
{

	// Fields
	[Range(0, 10)]
	public float _RefStrength; // 0x20
	public Color _ShadowColor; // 0x24
	[Range(0, 30)]
	public float _OutLineWidth; // 0x34
	[Range(1, 100)]
	public float _DistanceFix; // 0x38
	public Color _OutLineColor; // 0x3C
	[Range(0, 4)]
	public float _LightScale; // 0x4C
	[Range(0, 5)]
	public float _LightmapScale; // 0x50
	public bool _AutoCharacterAmbinet; // 0x54
	public bool _AmbientSH; // 0x55
	public GlobalLightSetting.AmbientType _AmbientType; // 0x58
	public bool _PropMode; // 0x5C
	[HideInInspector]
	public float _bakeyShadow; // 0x60
	public Color _AmbientColor; // 0x64
	[Range(0, 10)]
	public float _LightScaleLow; // 0x74
	[Range(0, 1)]
	public float _AoScale; // 0x78
	public bool _Optimize; // 0x7C
	public bool _OptimizeOnlyUltra; // 0x7D
	public bool _OptimizeOnlyLow; // 0x7E
	public bool _OptimizeOnlyLowest; // 0x7F
	[Range(0, 1)]
	public float _fogCover; // 0x80
	[Range(0, 128)]
	public float _sunPow; // 0x84
	[Range(0, 2)]
	public float _sunIntencity; // 0x88
	public Color _sunColor; // 0x8C
	[Range(0, 1000)]
	public float _sunDistance; // 0x9C
	[HideInInspector]
	public Color characterAmbinet; // 0xA0
	[HideInInspector]
	public Vector4 _custom_SHAr; // 0xB0
	[HideInInspector]
	public Vector4 _custom_SHAg; // 0xC0
	[HideInInspector]
	public Vector4 _custom_SHAb; // 0xD0
	[HideInInspector]
	public Vector4 _custom_SHBr; // 0xE0
	[HideInInspector]
	public Vector4 _custom_SHBg; // 0xF0
	[HideInInspector]
	public Vector4 _custom_SHBb; // 0x100
	[HideInInspector]
	public Vector4 _custom_SHC; // 0x110
	private int m_custom_ambientSHID; // 0x120
	private int m_custom_ShadowColorID; // 0x124
	private int m_custom_OutLineColorID; // 0x128
	private int m_custom_Ref_OutW_LiS_LimapSID; // 0x12C
	private int m_custom_SHArID; // 0x130
	private int m_custom_SHAgID; // 0x134
	private int m_custom_SHAbID; // 0x138
	private int m_custom_SHBrID; // 0x13C
	private int m_custom_SHBgID; // 0x140
	private int m_custom_SHBbID; // 0x144
	private int m_custom_SHCID; // 0x148
	private int m_custom_AmbientColorID; // 0x14C
	private int m_custom_LightScaleLowID; // 0x150
	private int m_custom_BakedShadowScale; // 0x154
	private int m_custom_fogCoverID; // 0x158
	private int m_custom_sunColID; // 0x15C
	private int m_custom_sunIntencityID; // 0x160
	private int m_custom_sunPowID; // 0x164
	private int m_custom_sunStartEndID; // 0x168
	private int m_custom_AoScaleID; // 0x16C

	// Properties
	public float BakeyShadow { get; }

	// Methods

	// RVA: 0x1591BA0 Offset: 0x1591BA0 VA: 0x1591BA0
	public float get_BakeyShadow() { }

	// RVA: 0x1591CDC Offset: 0x1591CDC VA: 0x1591CDC
	private void Start() { }

	// RVA: 0x1591DA0 Offset: 0x1591DA0 VA: 0x1591DA0
	private void SetCharacterAmbint() { }

	// RVA: 0x1591DD4 Offset: 0x1591DD4 VA: 0x1591DD4
	private void HideLight() { }

	// RVA: 0x1591F30 Offset: 0x1591F30 VA: 0x1591F30
	private void SetGloalLight() { }

	// RVA: 0x159226C Offset: 0x159226C VA: 0x159226C
	private void SetOptimize() { }

	// RVA: 0x15923F8 Offset: 0x15923F8 VA: 0x15923F8
	private void OnDisable() { }

	// RVA: 0x1592440 Offset: 0x1592440 VA: 0x1592440
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum AmbientType // TypeDefIndex: 929
{

	// Fields
	public int value__; // 0x0
	public const GlobalLightSetting.AmbientType Environment_On = 0;
	public const GlobalLightSetting.AmbientType Character_Off = 1;
	public const GlobalLightSetting.AmbientType UnityAmbient = 2;
}
