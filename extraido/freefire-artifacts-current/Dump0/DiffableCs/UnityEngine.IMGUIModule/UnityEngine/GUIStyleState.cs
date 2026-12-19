// Dll : UnityEngine.IMGUIModule.dll
// Namespace: UnityEngine
[NativeHeader("Modules/IMGUI/GUIStyle.bindings.h")]
[Serializable]
public sealed class GUIStyleState // TypeDefIndex: 43996
{

	// Fields
	internal IntPtr m_Ptr; // 0x10
	private readonly GUIStyle m_SourceStyle; // 0x18

	// Properties
	[NativeProperty("textColor", false)]
	public Color textColor { set; }

	// Methods

	// RVA: 0x8DE0A70 Offset: 0x8DE0A70 VA: 0x8DE0A70
	public void set_textColor(Color value) { }

	[FreeFunction(Name = "GUIStyleState_Bindings::Init", IsThreadSafe = true)]
	// RVA: 0x8DE10E0 Offset: 0x8DE10E0 VA: 0x8DE10E0
	private static IntPtr Init() { }

	[FreeFunction(Name = "GUIStyleState_Bindings::Cleanup", IsThreadSafe = true, HasExplicitThis = true)]
	// RVA: 0x8DE1120 Offset: 0x8DE1120 VA: 0x8DE1120
	private void Cleanup() { }

	// RVA: 0x8DE1170 Offset: 0x8DE1170 VA: 0x8DE1170
	public void .ctor() { }

	// RVA: 0x8DE11CC Offset: 0x8DE11CC VA: 0x8DE11CC
	private void .ctor(GUIStyle sourceStyle, IntPtr source) { }

	// RVA: 0x8DE1214 Offset: 0x8DE1214 VA: 0x8DE1214
	internal static GUIStyleState GetGUIStyleState(GUIStyle sourceStyle, IntPtr source) { }

	// RVA: 0x8DE1290 Offset: 0x8DE1290 VA: 0x8DE1290 Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8DE107C Offset: 0x8DE107C VA: 0x8DE107C
	private void set_textColor_Injected(ref Color value) { }
}
