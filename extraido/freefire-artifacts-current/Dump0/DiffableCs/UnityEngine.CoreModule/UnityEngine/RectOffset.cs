// Dll : UnityEngine.CoreModule.dll
// Namespace: UnityEngine
[UsedByNativeCode]
[NativeHeader("Modules/IMGUI/GUIStyle.h")]
[Serializable]
public class RectOffset : IFormattable // TypeDefIndex: 42252
{

	// Fields
	[VisibleToOtherModules]
	internal IntPtr m_Ptr; // 0x10
	private readonly object m_SourceStyle; // 0x18

	// Properties
	[NativeProperty("left", false)]
	public int left { get; }
	[NativeProperty("right", false)]
	public int right { get; }
	[NativeProperty("top", false)]
	public int top { get; }
	[NativeProperty("bottom", false)]
	public int bottom { get; }
	public int horizontal { get; }
	public int vertical { get; }

	// Methods

	// RVA: 0x8D4F578 Offset: 0x8D4F578 VA: 0x8D4F578
	public void .ctor() { }

	[VisibleToOtherModules]
	// RVA: 0x8D4F614 Offset: 0x8D4F614 VA: 0x8D4F614
	internal void .ctor(object sourceStyle, IntPtr source) { }

	// RVA: 0x8D4F65C Offset: 0x8D4F65C VA: 0x8D4F65C Slot: 1
	protected override void Finalize() { }

	// RVA: 0x8D4F7A8 Offset: 0x8D4F7A8 VA: 0x8D4F7A8 Slot: 3
	public override string ToString() { }

	// RVA: 0x8D4FAA0 Offset: 0x8D4FAA0 VA: 0x8D4FAA0 Slot: 4
	public string ToString(string format, IFormatProvider formatProvider) { }

	// RVA: 0x8D4F740 Offset: 0x8D4F740 VA: 0x8D4F740
	private void Destroy() { }

	[ThreadAndSerializationSafe]
	// RVA: 0x8D4F5D4 Offset: 0x8D4F5D4 VA: 0x8D4F5D4
	private static IntPtr InternalCreate() { }

	[ThreadAndSerializationSafe]
	// RVA: 0x8D4FEC8 Offset: 0x8D4FEC8 VA: 0x8D4FEC8
	private static void InternalDestroy(IntPtr ptr) { }

	// RVA: 0x8D4FD88 Offset: 0x8D4FD88 VA: 0x8D4FD88
	public int get_left() { }

	// RVA: 0x8D4FDD8 Offset: 0x8D4FDD8 VA: 0x8D4FDD8
	public int get_right() { }

	// RVA: 0x8D4FE28 Offset: 0x8D4FE28 VA: 0x8D4FE28
	public int get_top() { }

	// RVA: 0x8D4FE78 Offset: 0x8D4FE78 VA: 0x8D4FE78
	public int get_bottom() { }

	// RVA: 0x8D4FF18 Offset: 0x8D4FF18 VA: 0x8D4FF18
	public int get_horizontal() { }

	// RVA: 0x8D4FF68 Offset: 0x8D4FF68 VA: 0x8D4FF68
	public int get_vertical() { }
}
