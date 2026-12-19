// Dll : Assembly-CSharp.dll
// Namespace: UMA
[Serializable]
public class TextureProcessPROCoroutine : TextureProcessBaseCoroutine // TypeDefIndex: 1113
{

	// Fields
	private UMAData umaData; // 0x38
	private RenderTexture destinationTexture; // 0x40
	private Texture[] resultingTextures; // 0x48
	private UMAGeneratorBase umaGenerator; // 0x50
	private Camera renderCamera; // 0x58
	private RenderTextureDescriptor mTextureDescriptor; // 0x60
	private int _alphaMaskID; // 0x94
	private int _colorEffectParamID; // 0x98

	// Properties
	private int alphaMaskID { get; }
	private int colorEffectParamID { get; }

	// Methods

	// RVA: 0x19A5648 Offset: 0x19A5648 VA: 0x19A5648
	private int get_alphaMaskID() { }

	// RVA: 0x19A56B8 Offset: 0x19A56B8 VA: 0x19A56B8
	private int get_colorEffectParamID() { }

	// RVA: 0x19A5728 Offset: 0x19A5728 VA: 0x19A5728 Slot: 8
	public override void Prepare(UMAData _umaData, UMAGeneratorBase _umaGenerator) { }

	// RVA: 0x19A5790 Offset: 0x19A5790 VA: 0x19A5790 Slot: 4
	protected override void Start() { }

	[IteratorStateMachine]
	// RVA: 0x19A5794 Offset: 0x19A5794 VA: 0x19A5794 Slot: 5
	protected override IEnumerator workerMethod() { }

	// RVA: 0x19A5838 Offset: 0x19A5838 VA: 0x19A5838
	private bool ShouldBindDecalDirectly(UMAData.GeneratedMaterial atlas, int textureType) { }

	// RVA: 0x19A5B24 Offset: 0x19A5B24 VA: 0x19A5B24
	private bool IsOpenGL() { }

	// RVA: 0x19A5B7C Offset: 0x19A5B7C VA: 0x19A5B7C Slot: 6
	protected override void Stop() { }

	// RVA: 0x19A5B80 Offset: 0x19A5B80 VA: 0x19A5B80
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <workerMethod>d__14 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 1112
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public TextureProcessPROCoroutine <>4__this; // 0x20
	private bool <sharedTexExist>5__2; // 0x28
	private TextureMerge <textureMerge>5__3; // 0x30
	private int <atlasIndex>5__4; // 0x38
	private UMAData.GeneratedMaterial <atlas>5__5; // 0x40
	private UMAData.MaterialFragment <firstFragment>5__6; // 0x48
	private SlotData <slotData>5__7; // 0x50
	private bool <usingRGB565>5__8; // 0x58
	private int <textureType>5__9; // 0x5C
	private Texture2D <tempTexture>5__10; // 0x60
	private int <xblocks>5__11; // 0x68
	private int <yblocks>5__12; // 0x6C
	private int <x>5__13; // 0x70
	private int <y>5__14; // 0x74

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x19A580C Offset: 0x19A580C VA: 0x19A580C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x19A5BF4 Offset: 0x19A5BF4 VA: 0x19A5BF4 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x19A5BF8 Offset: 0x19A5BF8 VA: 0x19A5BF8 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x19A8310 Offset: 0x19A8310 VA: 0x19A8310 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x19A8318 Offset: 0x19A8318 VA: 0x19A8318 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x19A8358 Offset: 0x19A8358 VA: 0x19A8358 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
