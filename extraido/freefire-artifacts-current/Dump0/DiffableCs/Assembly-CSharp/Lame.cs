// Dll : Assembly-CSharp.dll
// Namespace: 
public static class Lame // TypeDefIndex: 781
{
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class MP3 // TypeDefIndex: 780
{

	// Fields
	private static Lame.MP3.Impl __Impl; // 0x0

	// Properties
	private static Lame.MP3.Impl _Impl { get; }

	// Methods

	// RVA: 0x6FB409C Offset: 0x6FB409C VA: 0x6FB409C
	private static Lame.MP3.Impl get__Impl() { }

	// RVA: 0x6FB4158 Offset: 0x6FB4158 VA: 0x6FB4158
	public static IntPtr Init() { }

	// RVA: 0x6FB420C Offset: 0x6FB420C VA: 0x6FB420C
	public static void Set_In_SampleRate(IntPtr lame, int rate) { }

	// RVA: 0x6FB42D8 Offset: 0x6FB42D8 VA: 0x6FB42D8
	public static void Set_Out_SampleRate(IntPtr lame, int rate) { }

	// RVA: 0x6FB43A4 Offset: 0x6FB43A4 VA: 0x6FB43A4
	public static void Set_Num_Channels(IntPtr lame, int channels) { }

	// RVA: 0x6FB4470 Offset: 0x6FB4470 VA: 0x6FB4470
	public static void Set_BitRate(IntPtr lame, int brate) { }

	// RVA: 0x6FB453C Offset: 0x6FB453C VA: 0x6FB453C
	public static void Init_Params(IntPtr lame) { }

	// RVA: 0x6FB4600 Offset: 0x6FB4600 VA: 0x6FB4600
	public static int Encode_Buffer(IntPtr lame, short[] pcm_l, short[] pcm_r, int num_samples, byte[] mp3buf, int mp3buf_size) { }

	// RVA: 0x6FB46FC Offset: 0x6FB46FC VA: 0x6FB46FC
	public static int Encode_Flush(IntPtr lame, byte[] mp3buf, int mp3buf_size) { }

	// RVA: 0x6FB47D8 Offset: 0x6FB47D8 VA: 0x6FB47D8
	public static int PCM_to_MP3(float[] pcm, uint pcm_size, ref byte[] mp3, ref uint mp3_size, int sampleRate, int channels, int bitRate) { }

	// RVA: 0x6FB48F4 Offset: 0x6FB48F4 VA: 0x6FB48F4
	public static void Close(IntPtr lame) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Impl // TypeDefIndex: 778
{

	// Methods

	// RVA: 0x6FB49BC Offset: 0x6FB49BC VA: 0x6FB49BC Slot: 4
	public virtual IntPtr Init() { }

	// RVA: 0x6FB49C4 Offset: 0x6FB49C4 VA: 0x6FB49C4 Slot: 5
	public virtual void Set_In_SampleRate(IntPtr lame, int rate) { }

	// RVA: 0x6FB49C8 Offset: 0x6FB49C8 VA: 0x6FB49C8 Slot: 6
	public virtual void Set_Out_SampleRate(IntPtr lame, int rate) { }

	// RVA: 0x6FB49CC Offset: 0x6FB49CC VA: 0x6FB49CC Slot: 7
	public virtual void Set_Num_Channels(IntPtr lame, int channels) { }

	// RVA: 0x6FB49D0 Offset: 0x6FB49D0 VA: 0x6FB49D0 Slot: 8
	public virtual void Set_BitRate(IntPtr lame, int brate) { }

	// RVA: 0x6FB49D4 Offset: 0x6FB49D4 VA: 0x6FB49D4 Slot: 9
	public virtual void Init_Params(IntPtr lame) { }

	// RVA: 0x6FB49D8 Offset: 0x6FB49D8 VA: 0x6FB49D8 Slot: 10
	public virtual int Encode_Buffer(IntPtr lame, short[] pcm_l, short[] pcm_r, int num_samples, byte[] mp3buf, int mp3buf_size) { }

	// RVA: 0x6FB49E0 Offset: 0x6FB49E0 VA: 0x6FB49E0 Slot: 11
	public virtual int Encode_Flush(IntPtr lame, byte[] mp3buf, int mp3buf_size) { }

	// RVA: 0x6FB49E8 Offset: 0x6FB49E8 VA: 0x6FB49E8 Slot: 12
	public virtual int PCM_to_MP3(float[] pcm, uint pcm_size, ref byte[] mp3, ref uint mp3_size, int sampleRate, int channels, int bitRate) { }

	// RVA: 0x6FB49F0 Offset: 0x6FB49F0 VA: 0x6FB49F0 Slot: 13
	public virtual void Close(IntPtr lame) { }

	// RVA: 0x6FB49F4 Offset: 0x6FB49F4 VA: 0x6FB49F4
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Impl_PInvoke : Lame.MP3.Impl // TypeDefIndex: 779
{

	// Fields
	private const string LIB_NAME = "__Internal";

	// Methods

	// RVA: 0x6FB49FC Offset: 0x6FB49FC VA: 0x6FB49FC
	private static extern int pcm_to_mp3_float([In] float[] pcm, uint pcmSize, [In] [Out] byte[] mp3Data, ref uint mp3Size, int sampleRate, int channels, int bitRate) { }

	// RVA: 0x6FB4A18 Offset: 0x6FB4A18 VA: 0x6FB4A18
	private static extern IntPtr lame_init() { }

	// RVA: 0x6FB4A1C Offset: 0x6FB4A1C VA: 0x6FB4A1C
	private static extern void lame_set_in_samplerate(IntPtr lame, int rate) { }

	// RVA: 0x6FB4A20 Offset: 0x6FB4A20 VA: 0x6FB4A20
	private static extern void lame_set_out_samplerate(IntPtr lame, int rate) { }

	// RVA: 0x6FB4A24 Offset: 0x6FB4A24 VA: 0x6FB4A24
	private static extern void lame_set_num_channels(IntPtr lame, int channels) { }

	// RVA: 0x6FB4A28 Offset: 0x6FB4A28 VA: 0x6FB4A28
	private static extern void lame_set_brate(IntPtr lame, int brate) { }

	// RVA: 0x6FB4A2C Offset: 0x6FB4A2C VA: 0x6FB4A2C
	private static extern void lame_init_params(IntPtr lame) { }

	// RVA: 0x6FB4A30 Offset: 0x6FB4A30 VA: 0x6FB4A30
	private static extern int lame_encode_buffer(IntPtr lame, [In] short[] pcm_l, [In] short[] pcm_r, int num_samples, [In] byte[] mp3buf, int mp3buf_size) { }

	// RVA: 0x6FB4A58 Offset: 0x6FB4A58 VA: 0x6FB4A58
	private static extern int lame_encode_flush(IntPtr lame, [In] byte[] mp3buf, int mp3buf_size) { }

	// RVA: 0x6FB4A68 Offset: 0x6FB4A68 VA: 0x6FB4A68
	private static extern void lame_close(IntPtr lame) { }

	// RVA: 0x6FB4A6C Offset: 0x6FB4A6C VA: 0x6FB4A6C Slot: 4
	public override IntPtr Init() { }

	// RVA: 0x6FB4A70 Offset: 0x6FB4A70 VA: 0x6FB4A70 Slot: 5
	public override void Set_In_SampleRate(IntPtr lame, int rate) { }

	// RVA: 0x6FB4A7C Offset: 0x6FB4A7C VA: 0x6FB4A7C Slot: 6
	public override void Set_Out_SampleRate(IntPtr lame, int rate) { }

	// RVA: 0x6FB4A88 Offset: 0x6FB4A88 VA: 0x6FB4A88 Slot: 7
	public override void Set_Num_Channels(IntPtr lame, int channels) { }

	// RVA: 0x6FB4A94 Offset: 0x6FB4A94 VA: 0x6FB4A94 Slot: 8
	public override void Set_BitRate(IntPtr lame, int brate) { }

	// RVA: 0x6FB4AA0 Offset: 0x6FB4AA0 VA: 0x6FB4AA0 Slot: 9
	public override void Init_Params(IntPtr lame) { }

	// RVA: 0x6FB4AA8 Offset: 0x6FB4AA8 VA: 0x6FB4AA8 Slot: 10
	public override int Encode_Buffer(IntPtr lame, short[] pcm_l, short[] pcm_r, int num_samples, byte[] mp3buf, int mp3buf_size) { }

	// RVA: 0x6FB4AE0 Offset: 0x6FB4AE0 VA: 0x6FB4AE0 Slot: 11
	public override int Encode_Flush(IntPtr lame, byte[] mp3buf, int mp3buf_size) { }

	// RVA: 0x6FB4AF8 Offset: 0x6FB4AF8 VA: 0x6FB4AF8 Slot: 12
	public override int PCM_to_MP3(float[] pcm, uint pcm_size, ref byte[] mp3, ref uint mp3_size, int sampleRate, int channels, int bitRate) { }

	// RVA: 0x6FB4B30 Offset: 0x6FB4B30 VA: 0x6FB4B30 Slot: 13
	public override void Close(IntPtr lame) { }

	// RVA: 0x6FB4150 Offset: 0x6FB4150 VA: 0x6FB4150
	public void .ctor() { }
}
