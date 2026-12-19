// Dll : zxing.unity.dll
// Namespace: ZXing.Aztec.Internal
public class AztecDetectorResult : DetectorResult // TypeDefIndex: 43091
{

	// Fields
	[CompilerGenerated]
	private bool <Compact>k__BackingField; // 0x20
	[CompilerGenerated]
	private int <NbDatablocks>k__BackingField; // 0x24
	[CompilerGenerated]
	private int <NbLayers>k__BackingField; // 0x28
	[CompilerGenerated]
	private int <ErrorsCorrected>k__BackingField; // 0x2C

	// Properties
	public bool Compact { get; set; }
	public int NbDatablocks { get; set; }
	public int NbLayers { get; set; }
	public int ErrorsCorrected { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8EEFECC Offset: 0x8EEFECC VA: 0x8EEFECC
	public bool get_Compact() { }

	[CompilerGenerated]
	// RVA: 0x8EEFED4 Offset: 0x8EEFED4 VA: 0x8EEFED4
	private void set_Compact(bool value) { }

	[CompilerGenerated]
	// RVA: 0x8EEFEDC Offset: 0x8EEFEDC VA: 0x8EEFEDC
	public int get_NbDatablocks() { }

	[CompilerGenerated]
	// RVA: 0x8EEFEE4 Offset: 0x8EEFEE4 VA: 0x8EEFEE4
	private void set_NbDatablocks(int value) { }

	[CompilerGenerated]
	// RVA: 0x8EEFEEC Offset: 0x8EEFEEC VA: 0x8EEFEEC
	public int get_NbLayers() { }

	[CompilerGenerated]
	// RVA: 0x8EEFEF4 Offset: 0x8EEFEF4 VA: 0x8EEFEF4
	private void set_NbLayers(int value) { }

	[CompilerGenerated]
	// RVA: 0x8EEFEFC Offset: 0x8EEFEFC VA: 0x8EEFEFC
	public int get_ErrorsCorrected() { }

	[CompilerGenerated]
	// RVA: 0x8EEFF04 Offset: 0x8EEFF04 VA: 0x8EEFF04
	private void set_ErrorsCorrected(int value) { }

	// RVA: 0x8EEFF0C Offset: 0x8EEFF0C VA: 0x8EEFF0C
	public void .ctor(BitMatrix bits, ResultPoint[] points, bool compact, int nbDatablocks, int nbLayers) { }

	// RVA: 0x8EEFF50 Offset: 0x8EEFF50 VA: 0x8EEFF50
	public void .ctor(BitMatrix bits, ResultPoint[] points, bool compact, int nbDatablocks, int nbLayers, int errorsCorrected) { }
}
