// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCParticlesRepItem // TypeDefIndex: 14066
{

	// Fields
	public const int PROP_ID_RESUUID = -417000;
	public const int PROP_ID_ELAPSEDPERCENTAGE = -417001;
	public const int PROP_ID_RENDERERONLY = -417002;
	public const int PROP_ID_EMISSIONCOUNTSCALE = -417003;
	public const int PROP_ID_EMISSIONRATESCALE = -417004;
	public const int PROP_ID_PARTICLESPEEDSCALE = -417005;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<string> OnResUUIDChangeEvent; // 0x18
	public Action<float> OnElapsedPercentageChangeEvent; // 0x20
	public Action<bool> OnRendererOnlyChangeEvent; // 0x28
	public Action<float> OnEmissionCountScaleChangeEvent; // 0x30
	public Action<float> OnEmissionRateScaleChangeEvent; // 0x38
	public Action<float> OnParticleSpeedScaleChangeEvent; // 0x40
	[CompilerGenerated]
	private string <ResUUID>k__BackingField; // 0x48
	[CompilerGenerated]
	private float <ElapsedPercentage>k__BackingField; // 0x50
	[CompilerGenerated]
	private bool <RendererOnly>k__BackingField; // 0x54
	[CompilerGenerated]
	private float <EmissionCountScale>k__BackingField; // 0x58
	[CompilerGenerated]
	private float <EmissionRateScale>k__BackingField; // 0x5C
	[CompilerGenerated]
	private float <ParticleSpeedScale>k__BackingField; // 0x60
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x68

	// Properties
	public string ResUUID { get; set; }
	public float ElapsedPercentage { get; set; }
	public bool RendererOnly { get; set; }
	public float EmissionCountScale { get; set; }
	public float EmissionRateScale { get; set; }
	public float ParticleSpeedScale { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x77786EC Offset: 0x77786EC VA: 0x77786EC
	public string get_ResUUID() { }

	[CompilerGenerated]
	// RVA: 0x77786F4 Offset: 0x77786F4 VA: 0x77786F4
	private void set_ResUUID(string value) { }

	[CompilerGenerated]
	// RVA: 0x77786FC Offset: 0x77786FC VA: 0x77786FC
	public float get_ElapsedPercentage() { }

	[CompilerGenerated]
	// RVA: 0x7778704 Offset: 0x7778704 VA: 0x7778704
	private void set_ElapsedPercentage(float value) { }

	[CompilerGenerated]
	// RVA: 0x777870C Offset: 0x777870C VA: 0x777870C
	public bool get_RendererOnly() { }

	[CompilerGenerated]
	// RVA: 0x7778714 Offset: 0x7778714 VA: 0x7778714
	private void set_RendererOnly(bool value) { }

	[CompilerGenerated]
	// RVA: 0x777871C Offset: 0x777871C VA: 0x777871C
	public float get_EmissionCountScale() { }

	[CompilerGenerated]
	// RVA: 0x7778724 Offset: 0x7778724 VA: 0x7778724
	private void set_EmissionCountScale(float value) { }

	[CompilerGenerated]
	// RVA: 0x777872C Offset: 0x777872C VA: 0x777872C
	public float get_EmissionRateScale() { }

	[CompilerGenerated]
	// RVA: 0x7778734 Offset: 0x7778734 VA: 0x7778734
	private void set_EmissionRateScale(float value) { }

	[CompilerGenerated]
	// RVA: 0x777873C Offset: 0x777873C VA: 0x777873C
	public float get_ParticleSpeedScale() { }

	[CompilerGenerated]
	// RVA: 0x7778744 Offset: 0x7778744 VA: 0x7778744
	private void set_ParticleSpeedScale(float value) { }

	[CompilerGenerated]
	// RVA: 0x777874C Offset: 0x777874C VA: 0x777874C
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x7778754 Offset: 0x7778754 VA: 0x7778754
	private void set_UGCEntityID(string value) { }

	// RVA: 0x777875C Offset: 0x777875C VA: 0x777875C
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x777898C Offset: 0x777898C VA: 0x777898C
	public void OnDestroy() { }

	// RVA: 0x7778AD4 Offset: 0x7778AD4 VA: 0x7778AD4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
