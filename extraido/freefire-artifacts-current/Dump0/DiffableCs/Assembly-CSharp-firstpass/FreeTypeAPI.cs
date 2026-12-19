// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public static class FreeTypeAPI // TypeDefIndex: 41717
{

	// Fields
	public const string FreeTypeDLL = "__Internal";

	// Methods

	// RVA: 0x14FAE14 Offset: 0x14FAE14 VA: 0x14FAE14
	public static extern int FT_Init_FreeType(out IntPtr library) { }

	// RVA: 0x14FAE18 Offset: 0x14FAE18 VA: 0x14FAE18
	public static extern int FT_New_Face(IntPtr library, string filepathname, int face_index, out IntPtr face) { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public struct FT_Generic // TypeDefIndex: 41706
{

	// Fields
	public IntPtr data; // 0x0
	public IntPtr finalizer; // 0x8
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public struct FT_Glyph_Metrics // TypeDefIndex: 41707
{

	// Fields
	public int width; // 0x0
	public int height; // 0x4
	public int horiBearingX; // 0x8
	public int horiBearingY; // 0xC
	public int horiAdvance; // 0x10
	public int vertBearingX; // 0x14
	public int vertBearingY; // 0x18
	public int vertAdvance; // 0x1C
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public struct FT_Vector // TypeDefIndex: 41708
{

	// Fields
	public int x; // 0x0
	public int y; // 0x4
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum FT_Glyph_Format // TypeDefIndex: 41709
{

	// Fields
	public int value__; // 0x0
	public const FreeTypeAPI.FT_Glyph_Format FT_GLYPH_FORMAT_NONE = 0;
	public const FreeTypeAPI.FT_Glyph_Format FT_GLYPH_FORMAT_COMPOSITE = 141585775;
	public const FreeTypeAPI.FT_Glyph_Format FT_GLYPH_FORMAT_BITMAP = 141784169;
	public const FreeTypeAPI.FT_Glyph_Format FT_GLYPH_FORMAT_OUTLINE = 141325429;
	public const FreeTypeAPI.FT_Glyph_Format FT_GLYPH_FORMAT_PLOTTER = 141848428;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum FT_Render_Mode // TypeDefIndex: 41710
{

	// Fields
	public int value__; // 0x0
	public const FreeTypeAPI.FT_Render_Mode FT_RENDER_MODE_NORMAL = 0;
	public const FreeTypeAPI.FT_Render_Mode FT_RENDER_MODE_LIGHT = 1;
	public const FreeTypeAPI.FT_Render_Mode FT_RENDER_MODE_MONO = 2;
	public const FreeTypeAPI.FT_Render_Mode FT_RENDER_MODE_LCD = 3;
	public const FreeTypeAPI.FT_Render_Mode FT_RENDER_MODE_LCD_V = 4;
	public const FreeTypeAPI.FT_Render_Mode FT_RENDER_MODE_MAX = 5;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public struct FT_Bitmap // TypeDefIndex: 41711
{

	// Fields
	public int rows; // 0x0
	public int width; // 0x4
	public int pitch; // 0x8
	public IntPtr buffer; // 0x10
	public short num_grays; // 0x18
	public sbyte pixel_mode; // 0x1A
	public sbyte palette_mode; // 0x1B
	public IntPtr palette; // 0x20
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public struct FT_Outline // TypeDefIndex: 41712
{

	// Fields
	public short n_contours; // 0x0
	public short n_points; // 0x2
	public IntPtr points; // 0x8
	public IntPtr tags; // 0x10
	public IntPtr contours; // 0x18
	public int flags; // 0x20
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public struct FT_BBox // TypeDefIndex: 41713
{

	// Fields
	public int xMin; // 0x0
	public int yMin; // 0x4
	public int xMax; // 0x8
	public int yMax; // 0xC
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public struct FT_ListRec // TypeDefIndex: 41714
{

	// Fields
	public IntPtr head; // 0x0
	public IntPtr tail; // 0x8
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public struct FT_FaceRec // TypeDefIndex: 41715
{

	// Fields
	public int num_faces; // 0x0
	public int face_index; // 0x4
	public int face_flags; // 0x8
	public int style_flags; // 0xC
	public int num_glyphs; // 0x10
	public IntPtr family_name; // 0x18
	public IntPtr style_name; // 0x20
	public int num_fixed_sizes; // 0x28
	public IntPtr available_sizes; // 0x30
	public int num_charmaps; // 0x38
	public IntPtr charmaps; // 0x40
	public FreeTypeAPI.FT_Generic generic; // 0x48
	public FreeTypeAPI.FT_BBox bbox; // 0x58
	public ushort units_per_EM; // 0x68
	public short ascender; // 0x6A
	public short descender; // 0x6C
	public short height; // 0x6E
	public short max_advance_width; // 0x70
	public short max_advance_height; // 0x72
	public short underline_position; // 0x74
	public short underline_thickness; // 0x76
	public IntPtr glyph; // 0x78
	public IntPtr size; // 0x80
	public IntPtr charmap; // 0x88
	public IntPtr driver; // 0x90
	public IntPtr memory; // 0x98
	public IntPtr stream; // 0xA0
	public FreeTypeAPI.FT_ListRec sizes_list; // 0xA8
	public FreeTypeAPI.FT_Generic autohint; // 0xB8
	public IntPtr extensions; // 0xC8
	public IntPtr _internal; // 0xD0
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public struct FT_GlyphSlotRec // TypeDefIndex: 41716
{

	// Fields
	public IntPtr library; // 0x0
	public IntPtr face; // 0x8
	public IntPtr next; // 0x10
	public uint reserved; // 0x18
	public FreeTypeAPI.FT_Generic generic; // 0x20
	public FreeTypeAPI.FT_Glyph_Metrics metrics; // 0x30
	public int linearHoriAdvance; // 0x50
	public int linearVertAdvance; // 0x54
	public FreeTypeAPI.FT_Vector advance; // 0x58
	public FreeTypeAPI.FT_Glyph_Format format; // 0x60
	public FreeTypeAPI.FT_Bitmap bitmap; // 0x68
	public int bitmap_left; // 0x90
	public int bitmap_top; // 0x94
	public FreeTypeAPI.FT_Outline outline; // 0x98
	public uint num_subglyphs; // 0xC0
	public IntPtr subglyphs; // 0xC8
	public IntPtr control_data; // 0xD0
	public int control_len; // 0xD8
	public int lsb_delta; // 0xDC
	public int rsb_delta; // 0xE0
	public IntPtr other; // 0xE8
	public IntPtr _internal; // 0xF0
}
