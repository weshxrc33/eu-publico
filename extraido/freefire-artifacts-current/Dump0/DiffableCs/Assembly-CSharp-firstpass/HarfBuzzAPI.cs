// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public class HarfBuzzAPI // TypeDefIndex: 41724
{

	// Fields
	public const string HarfBuzzDLL = "__Internal";

	// Methods

	// RVA: 0x14FB120 Offset: 0x14FB120 VA: 0x14FB120
	public static extern IntPtr hb_ft_font_create_referenced(IntPtr ft_face) { }

	// RVA: 0x14FB124 Offset: 0x14FB124 VA: 0x14FB124
	public static extern IntPtr hb_buffer_create() { }

	// RVA: 0x14FB128 Offset: 0x14FB128 VA: 0x14FB128
	public static extern void hb_buffer_reset(IntPtr buffer) { }

	// RVA: 0x14FB12C Offset: 0x14FB12C VA: 0x14FB12C
	public static extern void hb_buffer_add_utf16(IntPtr buffer, IntPtr text, int text_length, int item_offset, int item_length) { }

	// RVA: 0x14FB130 Offset: 0x14FB130 VA: 0x14FB130
	public static extern void hb_buffer_set_direction(IntPtr buffer, HarfBuzzAPI.hb_direction_t direction) { }

	// RVA: 0x14FB134 Offset: 0x14FB134 VA: 0x14FB134
	public static extern void hb_buffer_set_script(IntPtr buffer, HarfBuzzAPI.hb_script_t script) { }

	// RVA: 0x14FB138 Offset: 0x14FB138 VA: 0x14FB138
	public static extern void hb_buffer_set_flags(IntPtr buffer, HarfBuzzAPI.hb_buffer_flags_t flags) { }

	// RVA: 0x14FB13C Offset: 0x14FB13C VA: 0x14FB13C
	public static extern void hb_shape(IntPtr font, IntPtr buffer, IntPtr features, int num_features) { }

	// RVA: 0x14FB140 Offset: 0x14FB140 VA: 0x14FB140
	public static extern IntPtr hb_buffer_get_glyph_infos(IntPtr buffer, out int length) { }

	// RVA: 0x14FB144 Offset: 0x14FB144 VA: 0x14FB144
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum hb_direction_t // TypeDefIndex: 41719
{

	// Fields
	public int value__; // 0x0
	public const HarfBuzzAPI.hb_direction_t HB_DIRECTION_INVALID = 0;
	public const HarfBuzzAPI.hb_direction_t HB_DIRECTION_LTR = 4;
	public const HarfBuzzAPI.hb_direction_t HB_DIRECTION_RTL = 5;
	public const HarfBuzzAPI.hb_direction_t HB_DIRECTION_TTB = 6;
	public const HarfBuzzAPI.hb_direction_t HB_DIRECTION_BTT = 7;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum hb_script_t // TypeDefIndex: 41720
{

	// Fields
	public int value__; // 0x0
	public const HarfBuzzAPI.hb_script_t HB_SCRIPT_BENGALI = 140996197;
	public const HarfBuzzAPI.hb_script_t HB_SCRIPT_DEVANAGARI = 140605029;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum hb_buffer_flags_t // TypeDefIndex: 41721
{

	// Fields
	public int value__; // 0x0
	public const HarfBuzzAPI.hb_buffer_flags_t HB_BUFFER_FLAG_DEFAULT = 0;
	public const HarfBuzzAPI.hb_buffer_flags_t HB_BUFFER_FLAG_BOT = 1;
	public const HarfBuzzAPI.hb_buffer_flags_t HB_BUFFER_FLAG_EOT = 2;
	public const HarfBuzzAPI.hb_buffer_flags_t HB_BUFFER_FLAG_PRESERVE_DEFAULT_IGNORABLES = 4;
	public const HarfBuzzAPI.hb_buffer_flags_t HB_BUFFER_FLAG_REMOVE_DEFAULT_IGNORABLES = 8;
	public const HarfBuzzAPI.hb_buffer_flags_t HB_BUFFER_FLAG_DO_NOT_INSERT_DOTTED_CIRCLE = 16;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public struct GlyphInfo // TypeDefIndex: 41722
{

	// Fields
	public uint codepoint; // 0x0
	public uint mask; // 0x4
	public uint cluster; // 0x8
	public int var1; // 0xC
	public int var2; // 0x10
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public struct GlyphPosition // TypeDefIndex: 41723
{

	// Fields
	public int x_advance; // 0x0
	public int y_advance; // 0x4
	public int x_offset; // 0x8
	public int y_offset; // 0xC
	public int var; // 0x10
}
