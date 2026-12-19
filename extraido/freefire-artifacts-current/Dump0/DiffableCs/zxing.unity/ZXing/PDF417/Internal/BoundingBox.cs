// Dll : zxing.unity.dll
// Namespace: ZXing.PDF417.Internal
public sealed class BoundingBox // TypeDefIndex: 42933
{

	// Fields
	private readonly BitMatrix image; // 0x10
	[CompilerGenerated]
	private ResultPoint <TopLeft>k__BackingField; // 0x18
	[CompilerGenerated]
	private ResultPoint <TopRight>k__BackingField; // 0x20
	[CompilerGenerated]
	private ResultPoint <BottomLeft>k__BackingField; // 0x28
	[CompilerGenerated]
	private ResultPoint <BottomRight>k__BackingField; // 0x30
	[CompilerGenerated]
	private int <MinX>k__BackingField; // 0x38
	[CompilerGenerated]
	private int <MaxX>k__BackingField; // 0x3C
	[CompilerGenerated]
	private int <MinY>k__BackingField; // 0x40
	[CompilerGenerated]
	private int <MaxY>k__BackingField; // 0x44

	// Properties
	public ResultPoint TopLeft { get; set; }
	public ResultPoint TopRight { get; set; }
	public ResultPoint BottomLeft { get; set; }
	public ResultPoint BottomRight { get; set; }
	public int MinX { get; set; }
	public int MaxX { get; set; }
	public int MinY { get; set; }
	public int MaxY { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x8E76DB0 Offset: 0x8E76DB0 VA: 0x8E76DB0
	public ResultPoint get_TopLeft() { }

	[CompilerGenerated]
	// RVA: 0x8E76DB8 Offset: 0x8E76DB8 VA: 0x8E76DB8
	private void set_TopLeft(ResultPoint value) { }

	[CompilerGenerated]
	// RVA: 0x8E76DC0 Offset: 0x8E76DC0 VA: 0x8E76DC0
	public ResultPoint get_TopRight() { }

	[CompilerGenerated]
	// RVA: 0x8E76DC8 Offset: 0x8E76DC8 VA: 0x8E76DC8
	private void set_TopRight(ResultPoint value) { }

	[CompilerGenerated]
	// RVA: 0x8E76DD0 Offset: 0x8E76DD0 VA: 0x8E76DD0
	public ResultPoint get_BottomLeft() { }

	[CompilerGenerated]
	// RVA: 0x8E76DD8 Offset: 0x8E76DD8 VA: 0x8E76DD8
	private void set_BottomLeft(ResultPoint value) { }

	[CompilerGenerated]
	// RVA: 0x8E76DE0 Offset: 0x8E76DE0 VA: 0x8E76DE0
	public ResultPoint get_BottomRight() { }

	[CompilerGenerated]
	// RVA: 0x8E76DE8 Offset: 0x8E76DE8 VA: 0x8E76DE8
	private void set_BottomRight(ResultPoint value) { }

	[CompilerGenerated]
	// RVA: 0x8E76DF0 Offset: 0x8E76DF0 VA: 0x8E76DF0
	public int get_MinX() { }

	[CompilerGenerated]
	// RVA: 0x8E76DF8 Offset: 0x8E76DF8 VA: 0x8E76DF8
	private void set_MinX(int value) { }

	[CompilerGenerated]
	// RVA: 0x8E76E00 Offset: 0x8E76E00 VA: 0x8E76E00
	public int get_MaxX() { }

	[CompilerGenerated]
	// RVA: 0x8E76E08 Offset: 0x8E76E08 VA: 0x8E76E08
	private void set_MaxX(int value) { }

	[CompilerGenerated]
	// RVA: 0x8E76E10 Offset: 0x8E76E10 VA: 0x8E76E10
	public int get_MinY() { }

	[CompilerGenerated]
	// RVA: 0x8E76E18 Offset: 0x8E76E18 VA: 0x8E76E18
	private void set_MinY(int value) { }

	[CompilerGenerated]
	// RVA: 0x8E76E20 Offset: 0x8E76E20 VA: 0x8E76E20
	public int get_MaxY() { }

	[CompilerGenerated]
	// RVA: 0x8E76E28 Offset: 0x8E76E28 VA: 0x8E76E28
	private void set_MaxY(int value) { }

	// RVA: 0x8E76E30 Offset: 0x8E76E30 VA: 0x8E76E30
	public static BoundingBox Create(BitMatrix image, ResultPoint topLeft, ResultPoint bottomLeft, ResultPoint topRight, ResultPoint bottomRight) { }

	// RVA: 0x8E772CC Offset: 0x8E772CC VA: 0x8E772CC
	public static BoundingBox Create(BoundingBox box) { }

	// RVA: 0x8E76EF0 Offset: 0x8E76EF0 VA: 0x8E76EF0
	private void .ctor(BitMatrix image, ResultPoint topLeft, ResultPoint bottomLeft, ResultPoint topRight, ResultPoint bottomRight) { }

	// RVA: 0x8E77330 Offset: 0x8E77330 VA: 0x8E77330
	private void .ctor(BoundingBox boundingBox) { }

	// RVA: 0x8E773B8 Offset: 0x8E773B8 VA: 0x8E773B8
	internal static BoundingBox merge(BoundingBox leftBox, BoundingBox rightBox) { }

	// RVA: 0x8E7746C Offset: 0x8E7746C VA: 0x8E7746C
	public BoundingBox addMissingRows(int missingStartRows, int missingEndRows, bool isLeft) { }
}
