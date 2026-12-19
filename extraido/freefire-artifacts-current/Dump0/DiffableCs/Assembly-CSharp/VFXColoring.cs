// Dll : Assembly-CSharp.dll
// Namespace: 
public class VFXColoring : MonoBehaviour // TypeDefIndex: 760
{

	// Fields
	public int SettingsIndex; // 0x20
	public List<VFXColoring.VFXColoringSetting> ColoringSettings; // 0x28
	public List<Renderer> RenderersScanned; // 0x30
	public List<Renderer> Renderers; // 0x38
	public List<int> RenderersChildLayer; // 0x40
	public List<bool> RenderersChildFold; // 0x48
	public bool _NULL_RenderersFold; // 0x50
	public bool _NULL_ColoringFold; // 0x51
	private static int ColorId; // 0x0
	private static int TintId; // 0x4
	private static int ColorTexId; // 0x8
	private static bool propIdsReady; // 0xC

	// Methods

	// RVA: 0x6FB0330 Offset: 0x6FB0330 VA: 0x6FB0330
	private static void EnsurePropIds() { }

	// RVA: 0x6FB0434 Offset: 0x6FB0434 VA: 0x6FB0434
	public void ApplySettings(int index) { }

	// RVA: 0x6FB043C Offset: 0x6FB043C VA: 0x6FB043C
	public void ChangeMaterialColors() { }

	// RVA: 0x6FB07A8 Offset: 0x6FB07A8 VA: 0x6FB07A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class VFXColoringSetting // TypeDefIndex: 759
{

	// Fields
	public string Name; // 0x10
	public List<float> RenderersWeight; // 0x18
	public Color Highlights; // 0x20
	public Color Midtones; // 0x30
	public Color Shadows; // 0x40

	// Methods

	// RVA: 0x6FB0908 Offset: 0x6FB0908 VA: 0x6FB0908
	public void .ctor() { }
}
