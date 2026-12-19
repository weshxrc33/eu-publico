// Dll : Assembly-CSharp.dll
// Namespace: Cinemachine
[DocumentationSorting]
[Serializable]
public struct CinemachineBlendDefinition // TypeDefIndex: 1466
{

	// Fields
	[Tooltip("Shape of the blend curve")]
	public CinemachineBlendDefinition.Style m_Style; // 0x0
	[Tooltip("Duration of the blend, in seconds")]
	public float m_Time; // 0x4
	public AnimationCurve m_CustomCurve; // 0x8
	private static AnimationCurve[] sStandardCurves; // 0x0

	// Properties
	public AnimationCurve BlendCurve { get; }

	// Methods

	// RVA: 0x20F4470 Offset: 0x20F4470 VA: 0x20F4470
	public void .ctor(CinemachineBlendDefinition.Style style, float time) { }

	// RVA: 0x20F4498 Offset: 0x20F4498 VA: 0x20F4498
	private void CreateStandardCurves() { }

	// RVA: 0x20F49FC Offset: 0x20F49FC VA: 0x20F49FC
	public AnimationCurve get_BlendCurve() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[DocumentationSorting]
public enum Style // TypeDefIndex: 1465
{

	// Fields
	public int value__; // 0x0
	public const CinemachineBlendDefinition.Style Cut = 0;
	public const CinemachineBlendDefinition.Style EaseInOut = 1;
	public const CinemachineBlendDefinition.Style EaseIn = 2;
	public const CinemachineBlendDefinition.Style EaseOut = 3;
	public const CinemachineBlendDefinition.Style HardIn = 4;
	public const CinemachineBlendDefinition.Style HardOut = 5;
	public const CinemachineBlendDefinition.Style Linear = 6;
	public const CinemachineBlendDefinition.Style Custom = 7;
}
