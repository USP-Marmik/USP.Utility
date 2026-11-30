using DG.Tweening;
using Emp37.Utility;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace USP.Utility
{
	[RequireComponent(typeof(Collider2D))]
	public class SqueezeOnClick : MonoBehaviour, IPointerClickHandler
	{
		[Title("Squeeze")]
		[SerializeField] private Vector3 squeezeScale = Vector3.one;
		[SerializeField] private float squeezeDuration = 0.1F;
		[SerializeField] private Ease squeezeEase = Ease.OutQuad;

		[Title("Release")]
		[SerializeField] private float releaseDuration = 0.5F;
		[SerializeField] private Ease releaseEase = Ease.OutElastic;

		[Title("Settings")]
		[SerializeField] private bool blockWhilePlaying;

		[Title("Events")]
		public UnityEvent OnClick;

		private Vector3 baseScale;
		private Tween tween;


		private void Awake()
		{
			baseScale = transform.localScale;
		}
		private void OnDisable()
		{
			KillTween();
		}

		public void OnPointerClick(PointerEventData _)
		{
			Play();
		}

		[Button(Size.Large)]
		public void Play()
		{
			if (blockWhilePlaying && tween.IsActive()) return;

			OnClick.Invoke();

			tween.Kill();
			transform.localScale = baseScale;

			tween = DOTween.Sequence()
				.Append(transform.DOScale(Vector3.Scale(baseScale, squeezeScale), squeezeDuration).SetEase(squeezeEase))
				.Append(transform.DOScale(baseScale, releaseDuration).SetEase(releaseEase))
				.OnKill(KillTween);
		}
		private void KillTween()
		{
			tween = null;
			transform.localScale = baseScale;
		}
	}
}