using UnityEngine;
using DG.Tweening;
using Emp37.Utility;

namespace USP.Utility
{
	[DisallowMultipleComponent]
	public class ScaleInOut : MonoBehaviour
	{
		[StylizedTitle("Tween Config", Shade.Orange)]
		[Min(0F)] public float durationIn;
		public Ease easeIn = Ease.Linear;

		[Separator(Shade.Orange, 0.25F)]
		[Min(0F)] public float durationOut;
		public Ease easeOut = Ease.Linear;

		[Separator(Shade.Orange, 0.25F)]
		[SerializeField] private bool ignoreTimeScale;
		[SerializeField] private bool playOnEnable, playOnDisable, deactivateOnDisable;

		private Vector3 originalScale;
		private Tween scaleTween;


		private void Awake()
		{
			originalScale = transform.localScale;

			if (playOnEnable) transform.localScale = Vector3.zero;
		}
		private void OnEnable()
		{
			if (playOnEnable) Show();
		}
		private void OnDisable()
		{
			if (playOnDisable) Hide();

			scaleTween = null;
		}

		public void Show()
		{
			ScaleTo(originalScale, durationIn, easeIn);
		}
		public void Hide()
		{
			ScaleTo(Vector3.zero, durationOut, easeOut);
			scaleTween.onKill += () =>
			{
				if (deactivateOnDisable) gameObject.SetActive(false);
			};
		}
		private void ScaleTo(Vector3 scale, float duration, Ease ease)
		{
			scaleTween?.Kill();

			scaleTween = transform.DOScale(scale, duration)
				.SetEase(ease)
				.SetUpdate(ignoreTimeScale)
				.SetLink(gameObject, LinkBehaviour.KillOnDestroy);
		}
	}
}