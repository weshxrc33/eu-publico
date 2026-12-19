// Dll : Assembly-CSharp.dll
// Namespace: 
public class TrampleObject : MetaObject // TypeDefIndex: 215
{

	// Fields
	[HideInInspector]
	public bool Enable; // 0x28
	[AssetReference]
	[DisplayName(ES_WaitForStop = , m_NetworkTexture = 4597615000000000000000000)]
	public uint MeshTemplateID; // 0x2C
	[DisplayName("TriggerID")]
	[AssetReference]
	public uint TriggerTemplateID; // 0x30
	private float timeStamp; // 0x34
	private GameObject m_AudioSource; // 0x38
	private List<Material> mats; // 0x40
	private MaterialEffect materialEffect; // 0x48

	// Methods

	// RVA: 0x155C2C8 Offset: 0x155C2C8 VA: 0x155C2C8
	public void Init() { }

	// RVA: 0x155C2CC Offset: 0x155C2CC VA: 0x155C2CC
	private void GenerateShadowMats(GameObject go) { }

	// RVA: 0x155C4EC Offset: 0x155C4EC VA: 0x155C4EC
	public void SetStatus(bool enable) { }

	// RVA: 0x155C524 Offset: 0x155C524 VA: 0x155C524
	public void PlaySound(ResourceID resourceID) { }

	// RVA: 0x155C63C Offset: 0x155C63C VA: 0x155C63C
	public void SetStatus(bool enable, ulong curTimeStamp) { }

	// RVA: 0x155C758 Offset: 0x155C758 VA: 0x155C758
	public void Update() { }

	// RVA: 0x155C8F8 Offset: 0x155C8F8 VA: 0x155C8F8
	public void .ctor() { }
}
