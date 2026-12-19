// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCCyberpunkFilterStyleRepItem // TypeDefIndex: 13964
{

	// Fields
	public const int PROP_ID_EDGEINTENSITY = -486000;
	public const int PROP_ID_EDGESIZE = -486001;
	public const int PROP_ID_EDGESENSITIVITY = -486002;
	public const int PROP_ID_GLITCHINTERVAL = -486003;
	public const int PROP_ID_GLITCHDURATION = -486004;
	public const int PROP_ID_EDGECOLOR1 = -486005;
	public const int PROP_ID_EDGECOLOR2 = -486006;
	public const int PROP_ID_EDGENOISETEX = -486007;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnEdgeIntensityChangeEvent; // 0x18
	public Action<float> OnEdgeSizeChangeEvent; // 0x20
	public Action<float> OnEdgeSensitivityChangeEvent; // 0x28
	public Action<float> OnGlitchIntervalChangeEvent; // 0x30
	public Action<float> OnGlitchDurationChangeEvent; // 0x38
	public Action<int> OnEdgeColor1ChangeEvent; // 0x40
	public Action<int> OnEdgeColor2ChangeEvent; // 0x48
	public Action<string> OnEdgeNoiseTexChangeEvent; // 0x50
	[CompilerGenerated]
	private float <EdgeIntensity>k__BackingField; // 0x58
	[CompilerGenerated]
	private float <EdgeSize>k__BackingField; // 0x5C
	[CompilerGenerated]
	private float <EdgeSensitivity>k__BackingField; // 0x60
	[CompilerGenerated]
	private float <GlitchInterval>k__BackingField; // 0x64
	[CompilerGenerated]
	private float <GlitchDuration>k__BackingField; // 0x68
	[CompilerGenerated]
	private int <EdgeColor1>k__BackingField; // 0x6C
	[CompilerGenerated]
	private int <EdgeColor2>k__BackingField; // 0x70
	[CompilerGenerated]
	private string <EdgeNoiseTex>k__BackingField; // 0x78
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x80

	// Properties
	public float EdgeIntensity { get; set; }
	public float EdgeSize { get; set; }
	public float EdgeSensitivity { get; set; }
	public float GlitchInterval { get; set; }
	public float GlitchDuration { get; set; }
	public int EdgeColor1 { get; set; }
	public int EdgeColor2 { get; set; }
	public string EdgeNoiseTex { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6FC7760 Offset: 0x6FC7760 VA: 0x6FC7760
	public float get_EdgeIntensity() { }

	[CompilerGenerated]
	// RVA: 0x6FC7768 Offset: 0x6FC7768 VA: 0x6FC7768
	private void set_EdgeIntensity(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FC7770 Offset: 0x6FC7770 VA: 0x6FC7770
	public float get_EdgeSize() { }

	[CompilerGenerated]
	// RVA: 0x6FC7778 Offset: 0x6FC7778 VA: 0x6FC7778
	private void set_EdgeSize(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FC7780 Offset: 0x6FC7780 VA: 0x6FC7780
	public float get_EdgeSensitivity() { }

	[CompilerGenerated]
	// RVA: 0x6FC7788 Offset: 0x6FC7788 VA: 0x6FC7788
	private void set_EdgeSensitivity(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FC7790 Offset: 0x6FC7790 VA: 0x6FC7790
	public float get_GlitchInterval() { }

	[CompilerGenerated]
	// RVA: 0x6FC7798 Offset: 0x6FC7798 VA: 0x6FC7798
	private void set_GlitchInterval(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FC77A0 Offset: 0x6FC77A0 VA: 0x6FC77A0
	public float get_GlitchDuration() { }

	[CompilerGenerated]
	// RVA: 0x6FC77A8 Offset: 0x6FC77A8 VA: 0x6FC77A8
	private void set_GlitchDuration(float value) { }

	[CompilerGenerated]
	// RVA: 0x6FC77B0 Offset: 0x6FC77B0 VA: 0x6FC77B0
	public int get_EdgeColor1() { }

	[CompilerGenerated]
	// RVA: 0x6FC77B8 Offset: 0x6FC77B8 VA: 0x6FC77B8
	private void set_EdgeColor1(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC77C0 Offset: 0x6FC77C0 VA: 0x6FC77C0
	public int get_EdgeColor2() { }

	[CompilerGenerated]
	// RVA: 0x6FC77C8 Offset: 0x6FC77C8 VA: 0x6FC77C8
	private void set_EdgeColor2(int value) { }

	[CompilerGenerated]
	// RVA: 0x6FC77D0 Offset: 0x6FC77D0 VA: 0x6FC77D0
	public string get_EdgeNoiseTex() { }

	[CompilerGenerated]
	// RVA: 0x6FC77D8 Offset: 0x6FC77D8 VA: 0x6FC77D8
	private void set_EdgeNoiseTex(string value) { }

	[CompilerGenerated]
	// RVA: 0x6FC77E0 Offset: 0x6FC77E0 VA: 0x6FC77E0
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6FC77E8 Offset: 0x6FC77E8 VA: 0x6FC77E8
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6FC77F0 Offset: 0x6FC77F0 VA: 0x6FC77F0
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6FC7A74 Offset: 0x6FC7A74 VA: 0x6FC7A74
	public void OnDestroy() { }

	// RVA: 0x6FC7BDC Offset: 0x6FC7BDC VA: 0x6FC7BDC
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
