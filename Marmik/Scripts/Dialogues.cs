using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace USP.Utility
{
	[RequireComponent(typeof(AudioSource))]
	public class Dialogues : MonoBehaviour
	{
		public const int None = -1;

		public sealed class Playback : CustomYieldInstruction
		{
			public AudioClip Clip;
			public bool IsComplete;
			public override bool keepWaiting => !IsComplete;
		}

		[SerializeField] private AudioSource audioSource;
		[SerializeField] private AudioClip[] audioClips_female, audioClips_male;

		private readonly Queue<Playback> playbackQueue = new();
		private Coroutine runner;

		[field: SerializeField] public bool IsFemale { get; set; } = true;
		public AudioClip[] ActiveClips => IsFemale ? audioClips_female : audioClips_male;


		private void Reset()
		{
			audioSource = GetComponent<AudioSource>();
			audioSource.playOnAwake = false;
		}

		#region Play
		public void Play(AudioClip clip)
		{
			CancelQueue();
			if (clip == null) return;

			audioSource.Stop();
			audioSource.clip = clip;
			audioSource.Play();
		}
		public void Play(int index)
		{
			if (TryGetClip(index, out AudioClip clip)) Play(clip);
		}
		public void Play(params int[] indices) => Play(PickRandom(indices));
		#endregion

		#region Queue
		public Playback Enqueue(AudioClip clip)
		{
			Playback playback = new() { Clip = clip };
			if (clip == null)
			{
				playback.IsComplete = true;
				return playback;
			}

			playbackQueue.Enqueue(playback);
			runner ??= StartCoroutine(RunQueueRoutine());
			return playback;
		}
		public Playback Enqueue(int index) => Enqueue(TryGetClip(index, out AudioClip clip) ? clip : null);
		public Playback Enqueue(params int[] indices) => Enqueue(PickRandom(indices));
		#endregion

		public void Stop()
		{
			if (audioSource != null) audioSource.Stop();

			if (runner != null)
			{
				StopCoroutine(runner);
				runner = null;
			}
			CancelQueue();
		}

		private static int PickRandom(int[] indices) => indices == null || indices.Length == 0 ? None : indices[Random.Range(0, indices.Length)];
		private bool TryGetClip(int index, out AudioClip clip)
		{
			clip = null;
			if (index <= None) return false;

			AudioClip[] clips = ActiveClips;
			if (index < 0 || index >= clips.Length)
			{
				Debug.LogWarning($"[{nameof(Dialogues)}] Invalid audio clip index: {index}");
				return false;
			}
			clip = clips[index];
			return true;
		}
		private IEnumerator RunQueueRoutine()
		{
			while (audioSource.isPlaying) yield return null;
			while (playbackQueue.Count > 0)
			{
				Playback playback = playbackQueue.Dequeue();
				audioSource.PlayOneShot(playback.Clip);

				while (audioSource.isPlaying) yield return null;
				playback.IsComplete = true;
			}
			runner = null;
		}
		private void CancelQueue()
		{
			foreach (Playback playback in playbackQueue) playback.IsComplete = true;
			playbackQueue.Clear();
		}
	}
}