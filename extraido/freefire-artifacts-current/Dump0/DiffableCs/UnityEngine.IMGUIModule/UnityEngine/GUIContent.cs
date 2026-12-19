// Dll : UnityEngine.IMGUIModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/IMGUI/GUIContent.h")]
[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
[Serializable]
public class GUIContent // TypeDefIndex: 43986
{

	// Fields
	[SerializeField]
	private string m_Text; // 0x10
	[SerializeField]
	private Texture m_Image; // 0x18
	[SerializeField]
	private string m_Tooltip; // 0x20
	[DebuggerBrowsable]
	[CompilerGenerated]
	private Action OnTextChanged; // 0x28
	private static readonly GUIContent s_Text; // 0x0
	private static readonly GUIContent s_Image; // 0x8
	private static readonly GUIContent s_TextImage; // 0x10
	public static GUIContent none; // 0x18

	// Properties
	public string text { get; set; }
	public Texture image { set; }
	public string tooltip { get; set; }

	// Methods

	// RVA: 0x8DDB918 Offset: 0x8DDB918 VA: 0x8DDB918
	public string get_text() { }

	// RVA: 0x8DDB920 Offset: 0x8DDB920 VA: 0x8DDB920
	public void set_text(string value) { }

	// RVA: 0x8DDB994 Offset: 0x8DDB994 VA: 0x8DDB994
	public void set_image(Texture value) { }

	// RVA: 0x8DDA530 Offset: 0x8DDA530 VA: 0x8DDA530
	public string get_tooltip() { }

	// RVA: 0x8DDB99C Offset: 0x8DDB99C VA: 0x8DDB99C
	public void set_tooltip(string value) { }

	// RVA: 0x8DDB9A4 Offset: 0x8DDB9A4 VA: 0x8DDB9A4
	public void .ctor() { }

	// RVA: 0x8DDBA28 Offset: 0x8DDBA28 VA: 0x8DDBA28
	public void .ctor(string text) { }

	// RVA: 0x8DDBA94 Offset: 0x8DDBA94 VA: 0x8DDBA94
	public void .ctor(string text, Texture image, string tooltip) { }

	// RVA: 0x8DD893C Offset: 0x8DD893C VA: 0x8DD893C
	internal static GUIContent Temp(string t) { }

	// RVA: 0x8DDBB90 Offset: 0x8DDBB90 VA: 0x8DDBB90
	internal static void ClearStaticCache() { }

	// RVA: 0x8DDBCC8 Offset: 0x8DDBCC8 VA: 0x8DDBCC8 Slot: 3
	public override string ToString() { }

	// RVA: 0x8DDBCE8 Offset: 0x8DDBCE8 VA: 0x8DDBCE8
	private static void .cctor() { }
}
