// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class MipmapStreamingManager : MonoBehaviour // TypeDefIndex: 32592
{

	// Fields
	private MipmapStreamingManager.MipmapSel m_MipmapSel; // 0x20
	private MipmapStreamingManager.Phase m_Phase; // 0x24
	public List<MipmapStreamingObj> m_Objects; // 0x28
	public Camera m_Camera; // 0x30
	public List<float> m_DistanceLevels; // 0x38
	public List<MipmapStreamingObj.TextureInfo> m_TextureInfos; // 0x40

	// Methods

	// RVA: 0x566F9E0 Offset: 0x566F9E0 VA: 0x566F9E0
	private void Update() { }

	// RVA: 0x56703C4 Offset: 0x56703C4 VA: 0x56703C4
	private void OnInitPreviewMat(Material mat) { }

	// RVA: 0x56705A4 Offset: 0x56705A4 VA: 0x56705A4
	private void OnNoPreviewInitTerrain(Material mat) { }

	// RVA: 0x5670784 Offset: 0x5670784 VA: 0x5670784
	private void OnPreparePreviewOpaqueMat(Material mat) { }

	// RVA: 0x5670950 Offset: 0x5670950 VA: 0x5670950
	private void OnPreparePreivewBlendMat(Material mat) { }

	// RVA: 0x5670690 Offset: 0x5670690 VA: 0x5670690
	private void OnResumeMat(Material mat) { }

	// RVA: 0x5670E80 Offset: 0x5670E80 VA: 0x5670E80
	private void OnDestroy() { }

	// RVA: 0x5671034 Offset: 0x5671034 VA: 0x5671034
	private void Awake() { }

	// RVA: 0x566FB0C Offset: 0x566FB0C VA: 0x566FB0C
	private int ComputeMipmapLevel(MipmapStreamingObj obj) { }

	// RVA: 0x5671538 Offset: 0x5671538 VA: 0x5671538
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum MipmapSel // TypeDefIndex: 32590
{

	// Fields
	public int value__; // 0x0
	public const MipmapStreamingManager.MipmapSel Close = 0;
	public const MipmapStreamingManager.MipmapSel Lowest = 1;
	public const MipmapStreamingManager.MipmapSel Normal = 2;
	public const MipmapStreamingManager.MipmapSel Undefined = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum Phase // TypeDefIndex: 32591
{

	// Fields
	public int value__; // 0x0
	public const MipmapStreamingManager.Phase Init = 0;
	public const MipmapStreamingManager.Phase Opaque = 1;
	public const MipmapStreamingManager.Phase Blend = 2;
	public const MipmapStreamingManager.Phase Resume = 3;
	public const MipmapStreamingManager.Phase Undefined = 4;
}
