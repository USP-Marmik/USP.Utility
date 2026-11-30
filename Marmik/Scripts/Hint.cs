using UnityEngine;
using Emp37.Utility;
using DG.Tweening;

namespace USP.Utility
{
	public class Hint : MonoBehaviour
	{
		private enum TransitionType { Scale, Fade }

		[StylizedTitle("Animation Settings", Shade.Yellow)]
		[SerializeField] private TransitionType transitionType;
		[Space(2F)]
		public float visibilityDuration = 0.25F;
		public Ease visibilityEase = Ease.Linear;

		private Vector3 originalScale;
		private Tween visibilityTween, delayedCall;

		[field: SerializeField] public bool IsVisible { get; private set; }


		private void Awake()
		{
			originalScale = transform.localScale;
		}
		private void OnEnable()
		{
			switch (transitionType)
			{
				case TransitionType.Scale:
					visibilityTween = transform.DOScale(originalScale, visibilityDuration).From(Vector2.zero);
					break;

				case TransitionType.Fade:
					if (TryGetComponent(out SpriteRenderer renderer))
					{
						visibilityTween = renderer.DOFade(1F, visibilityDuration).From(0F);
					}
					else
					{
						Debug.LogWarning($"No {typeof(SpriteRenderer).Name} component found on {name}. Disabling the hint.");
						enabled = false;
						return;
					}
					break;
			}
			visibilityTween.SetEase(visibilityEase).SetAutoKill(false).SetUpdate(true).Pause().OnKill(() =>
			{
				visibilityTween = null;
				IsVisible = false;
			});
		}
		private void OnDisable()
		{
			visibilityTween?.Kill();
		}

		public void Show()
		{
			delayedCall?.Kill(false);

			IsVisible = true;
			visibilityTween.PlayForward();
		}
		public void Show(float delay)
		{
			delayedCall?.Kill(false);
			delayedCall = DOVirtual.DelayedCall(delay, Show).OnKill(() => delayedCall = null);
		}
		public void Hide()
		{
			delayedCall?.Kill(false);

			visibilityTween.PlayBackwards();
			IsVisible = false;
		}
		public void HideImmediate()
		{
			visibilityTween.Rewind();
			IsVisible = false;
		}
	}
}