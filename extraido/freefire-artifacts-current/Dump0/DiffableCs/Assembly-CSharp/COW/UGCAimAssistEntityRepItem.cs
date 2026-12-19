// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UGCAimAssistEntityRepItem // TypeDefIndex: 13918
{

	// Fields
	public const int PROP_ID_AIMASSISTDISTANCE = -321000;
	public const int PROP_ID_AIMASSISTCENTEROFFSET = -321001;
	private UGCEntityDataStore _repDataMgr; // 0x10
	public Action<float> OnAimAssistDistanceChangeEvent; // 0x18
	public Action<Vector3> OnAimAssistCenterOffsetChangeEvent; // 0x20
	[CompilerGenerated]
	private float <AimAssistDistance>k__BackingField; // 0x28
	[CompilerGenerated]
	private Vector3 <AimAssistCenterOffset>k__BackingField; // 0x2C
	[CompilerGenerated]
	private string <UGCEntityID>k__BackingField; // 0x38

	// Properties
	public float AimAssistDistance { get; set; }
	public Vector3 AimAssistCenterOffset { get; set; }
	public string UGCEntityID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x6DA2810 Offset: 0x6DA2810 VA: 0x6DA2810
	public float get_AimAssistDistance() { }

	[CompilerGenerated]
	// RVA: 0x6DA2818 Offset: 0x6DA2818 VA: 0x6DA2818
	private void set_AimAssistDistance(float value) { }

	[CompilerGenerated]
	// RVA: 0x6DA2820 Offset: 0x6DA2820 VA: 0x6DA2820
	public Vector3 get_AimAssistCenterOffset() { }

	[CompilerGenerated]
	// RVA: 0x6DA282C Offset: 0x6DA282C VA: 0x6DA282C
	private void set_AimAssistCenterOffset(Vector3 value) { }

	[CompilerGenerated]
	// RVA: 0x6DA2838 Offset: 0x6DA2838 VA: 0x6DA2838
	public string get_UGCEntityID() { }

	[CompilerGenerated]
	// RVA: 0x6DA2840 Offset: 0x6DA2840 VA: 0x6DA2840
	private void set_UGCEntityID(string value) { }

	// RVA: 0x6DA2848 Offset: 0x6DA2848 VA: 0x6DA2848
	public void .ctor(string ownerEntityID) { }

	// RVA: 0x6DA29DC Offset: 0x6DA29DC VA: 0x6DA29DC
	public void OnDestroy() { }

	// RVA: 0x6DA2AE4 Offset: 0x6DA2AE4 VA: 0x6DA2AE4
	private void OnRepItemChanged(long repDataIndex, UGCSimpleValue newValue) { }
}
