// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class UISpriteData // TypeDefIndex: 41810
{

	// Fields
	public static HashSet<string> NeedAdjustPaddingSpriteName; // 0x0
	public static int AdjustSpritePixel; // 0x8
	public string name; // 0x10
	public int x; // 0x18
	public int y; // 0x1C
	public int width; // 0x20
	public int height; // 0x24
	public int CDNWidth; // 0x28
	public int CDNHeight; // 0x2C
	public int borderLeft; // 0x30
	public int borderRight; // 0x34
	public int borderTop; // 0x38
	public int borderBottom; // 0x3C
	public int paddingLeft; // 0x40
	public int paddingRight; // 0x44
	public int paddingTop; // 0x48
	public int paddingBottom; // 0x4C
	private bool m_TryAdjusted; // 0x50

	// Properties
	public bool hasBorder { get; }
	public bool hasPadding { get; }

	// Methods

	// RVA: 0x13F5EF8 Offset: 0x13F5EF8 VA: 0x13F5EF8
	public bool get_hasBorder() { }

	// RVA: 0x13F8718 Offset: 0x13F8718 VA: 0x13F8718
	public bool get_hasPadding() { }

	// RVA: 0x13F873C Offset: 0x13F873C VA: 0x13F873C
	public void SetRect(int x, int y, int width, int height) { }

	// RVA: 0x13F8748 Offset: 0x13F8748 VA: 0x13F8748
	public void SetPadding(int left, int bottom, int right, int top) { }

	// RVA: 0x13F8754 Offset: 0x13F8754 VA: 0x13F8754
	public void SetBorder(int left, int bottom, int right, int top) { }

	// RVA: 0x13F8760 Offset: 0x13F8760 VA: 0x13F8760
	public void CopyFrom(UISpriteData sd) { }

	// RVA: 0x13F87B0 Offset: 0x13F87B0 VA: 0x13F87B0
	public void CopyBorderFrom(UISpriteData sd) { }

	// RVA: 0x13F5BA8 Offset: 0x13F5BA8 VA: 0x13F5BA8
	public void AdjustPadding() { }

	// RVA: 0x13F87CC Offset: 0x13F87CC VA: 0x13F87CC
	public static void SetAdjustPadingParameter(string spriteNameString, int pixel) { }

	// RVA: 0x13F89C8 Offset: 0x13F89C8 VA: 0x13F89C8
	public void .ctor() { }

	// RVA: 0x13F8A2C Offset: 0x13F8A2C VA: 0x13F8A2C
	private static void .cctor() { }
}
