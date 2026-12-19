// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine
public class Atlas : IEnumerable<AtlasRegion>, IEnumerable // TypeDefIndex: 41873
{

	// Fields
	private readonly List<AtlasPage> pages; // 0x10
	private List<AtlasRegion> regions; // 0x18
	private TextureLoader textureLoader; // 0x20

	// Properties
	public List<AtlasRegion> Regions { get; }
	public List<AtlasPage> Pages { get; }

	// Methods

	// RVA: 0x141340C Offset: 0x141340C VA: 0x141340C Slot: 4
	public IEnumerator<AtlasRegion> GetEnumerator() { }

	// RVA: 0x14134A0 Offset: 0x14134A0 VA: 0x14134A0 Slot: 5
	private IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

	// RVA: 0x1413534 Offset: 0x1413534 VA: 0x1413534
	public List<AtlasRegion> get_Regions() { }

	// RVA: 0x141353C Offset: 0x141353C VA: 0x141353C
	public List<AtlasPage> get_Pages() { }

	// RVA: 0x1413544 Offset: 0x1413544 VA: 0x1413544
	public void .ctor(TextReader reader, string dir, TextureLoader textureLoader) { }

	// RVA: 0x141428C Offset: 0x141428C VA: 0x141428C
	public void .ctor(List<AtlasPage> pages, List<AtlasRegion> regions) { }

	// RVA: 0x1413654 Offset: 0x1413654 VA: 0x1413654
	private void Load(TextReader reader, string imagesDir, TextureLoader textureLoader) { }

	// RVA: 0x1414670 Offset: 0x1414670 VA: 0x1414670
	private static string ReadValue(TextReader reader) { }

	// RVA: 0x14143BC Offset: 0x14143BC VA: 0x14143BC
	private static int ReadTuple(TextReader reader, string[] tuple) { }

	// RVA: 0x1414744 Offset: 0x1414744 VA: 0x1414744
	public void FlipV() { }

	// RVA: 0x1414800 Offset: 0x1414800 VA: 0x1414800
	public AtlasRegion FindRegion(string name) { }
}
