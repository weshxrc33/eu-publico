// Dll : UnityEngine.AudioModule.dll
// Namespace: UnityEngine.Experimental.Audio
[StaticAccessor("AudioSampleProviderBindings")]
[NativeType(DoubleColon = , mDeIceWallInside = , WishingTree = , m_LerpBeginAnimColor = )]
public class AudioSampleProvider // TypeDefIndex: 44246
{

	// Fields
	[CompilerGenerated]
	[DebuggerBrowsable]
	private AudioSampleProvider.SampleFramesHandler sampleFramesAvailable; // 0x10
	[DebuggerBrowsable]
	[CompilerGenerated]
	private AudioSampleProvider.SampleFramesHandler sampleFramesOverflow; // 0x18

	// Methods

	[RequiredByNativeCode]
	// RVA: 0x8D39494 Offset: 0x8D39494 VA: 0x8D39494
	private void InvokeSampleFramesAvailable(int sampleFrameCount) { }

	[RequiredByNativeCode]
	// RVA: 0x8D394B8 Offset: 0x8D394B8 VA: 0x8D394B8
	private void InvokeSampleFramesOverflow(int droppedSampleFrameCount) { }
}

// Dll : UnityEngine.AudioModule.dll
// Namespace: 
public sealed class SampleFramesHandler : MulticastDelegate // TypeDefIndex: 44245
{

	// Methods

	// RVA: 0x8D39788 Offset: 0x8D39788 VA: 0x8D39788
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x8D3989C Offset: 0x8D3989C VA: 0x8D3989C Slot: 13
	public virtual void Invoke(AudioSampleProvider provider, uint sampleFrameCount);
}
