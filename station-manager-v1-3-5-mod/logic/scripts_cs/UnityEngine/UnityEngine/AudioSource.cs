using UnityEngine.Internal;
using UnityEngine.Scripting;

namespace UnityEngine;

public sealed class AudioSource : Behaviour
{
	public float volume
	{
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public float time
	{
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	[ThreadAndSerializationSafe]
	public AudioClip clip
	{
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public bool isPlaying
	{
		[GeneratedByOldBindingsGenerator]
		get
		{
			return false;
		}
	}

	public bool loop
	{
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	public bool playOnAwake
	{
		[GeneratedByOldBindingsGenerator]
		set
		{
		}
	}

	[GeneratedByOldBindingsGenerator]
	public void Play(ulong delay)
	{
	}

	[ExcludeFromDocs]
	public void Play()
	{
	}

	[GeneratedByOldBindingsGenerator]
	public void Stop()
	{
	}
}
