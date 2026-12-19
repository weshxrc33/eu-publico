// Dll : Assembly-CSharp.dll
// Namespace: 
public interface ICustomVideoPlayer // TypeDefIndex: 547
{

	// Properties
	public abstract bool isInit { get; }
	public abstract bool isLooping { get; set; }
	public abstract float time { get; }
	public abstract float length { get; }
	public abstract VideoState videoState { get; }
	public abstract Action onVideoPrepare { get; set; }
	public abstract Action onVideoStart { get; set; }
	public abstract Action onVideoEnd { get; set; }
	public abstract Action onVideoSeek { get; set; }

	// Methods

	//  Slot: 0
	public abstract void Prepare(VideoClip clip, float volume = 100, bool islooping = false);

	//  Slot: 1
	public abstract void Prepare(string path, int width, int height, float volume = 100, bool islooping = false);

	//  Slot: 2
	public abstract bool Play();

	//  Slot: 3
	public abstract bool Pause();

	//  Slot: 4
	public abstract void Destroy();

	//  Slot: 5
	public abstract void Update();

	//  Slot: 6
	public abstract bool PrepareSeekTo();

	//  Slot: 7
	public abstract bool SeekTo(float time);

	//  Slot: 8
	public abstract Texture GetTexture();

	//  Slot: 9
	public abstract bool get_isInit();

	//  Slot: 10
	public abstract bool get_isLooping();

	//  Slot: 11
	public abstract void set_isLooping(bool value);

	//  Slot: 12
	public abstract float get_time();

	//  Slot: 13
	public abstract float get_length();

	//  Slot: 14
	public abstract VideoState get_videoState();

	//  Slot: 15
	public abstract Action get_onVideoPrepare();

	//  Slot: 16
	public abstract void set_onVideoPrepare(Action value);

	//  Slot: 17
	public abstract Action get_onVideoStart();

	//  Slot: 18
	public abstract void set_onVideoStart(Action value);

	//  Slot: 19
	public abstract Action get_onVideoEnd();

	//  Slot: 20
	public abstract void set_onVideoEnd(Action value);

	//  Slot: 21
	public abstract Action get_onVideoSeek();

	//  Slot: 22
	public abstract void set_onVideoSeek(Action value);

	//  Slot: 23
	public abstract void OnApplicationPause(bool pause);
}
