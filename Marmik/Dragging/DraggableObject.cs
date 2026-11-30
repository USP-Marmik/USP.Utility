using System.Collections;

using UnityEngine;
using UnityEngine.Events;
using DG.Tweening;
using Emp37.Utility;

namespace USP.Utility
{
	[RequireComponent(typeof(Collider2D))]
	public sealed class DraggableObject : MonoBehaviour
	{
		private new Transform transform;
		private new Collider2D collider;


		[StylizedTitle("Drag", Shade.Heliotrope)]
		public Collider2D Confiner;
		public Vector2 Offset;
		[Min(0F)] public float SmoothTime = 0.1F, MaximumSpeed = 1000F;
		public bool FreezeX, FreezeY;

		private Vector2 origin, dragVelocity;


		[StylizedTitle("Tween Settings", Shade.Heliotrope)]
		public bool autoReturnOnRelease;
		public Ease returnEase = Ease.OutQuad;
		public float returnDuration = 0.5F;

		[Separator(Shade.Heliotrope, 0.5F)]
		public bool punchOnPick;
		[Range(-1F, 1F)] public float punchOffset;
		public float punchDuration = 0.5F, punchElasticity = 1F;

		[Separator(Shade.Heliotrope, 0.5F)]
		public bool resizeOnPick;
		public Vector2 resizeOffset;
		public float resizeDuration = 0.5F;
		public Ease resizeEase = Ease.InOutSine;

		private Tween punchTween, resizeTween;
		private Tweener returnTween;
		private Coroutine releaseCoroutine;


		[StylizedTitle("Events", Shade.Heliotrope)]
		public UnityEvent OnPick;
		public UnityEvent OnRelease;
		public UnityEvent OnReturn;


		public Vector3 Origin
		{
			get => origin;
			set
			{
				origin = value;
				returnTween?.ChangeEndValue(value, true);
			}
		}
		public bool IsDragging { get; private set; }

		public Vector2 Velocity => dragVelocity;
		public bool IsReturning => returnTween.IsActive() && returnTween.IsPlaying();


		private void Awake()
		{
			transform = base.transform;
			collider = GetComponent<Collider2D>();

			origin = transform.localPosition;
		}
		private void OnDisable()
		{
			dragVelocity = Vector2.zero;
			IsDragging = false;

			StopReleaseCoroutine();
			returnTween.Kill(false);

			if (punchTween.IsActive() && punchTween.IsPlaying()) punchTween.Rewind();
			punchTween?.Kill(); punchTween = null;
			resizeTween?.Kill(); resizeTween = null;
		}

		internal void Pick()
		{
			StopReleaseCoroutine();
			PauseAutoReturn();

			IsDragging = true;
			OnPick.Invoke();

			if (punchOnPick)
			{
				resizeTween?.Rewind();
				punchTween?.Rewind();
				punchTween?.Kill();
				punchTween = transform.DOPunchScale(Vector3.one * punchOffset, punchDuration, 1, punchElasticity);

				if (resizeOnPick)
				{
					punchTween.OnComplete(PlayResize);
					return;
				}
			}
			if (resizeOnPick) PlayResize();
		}
		internal void DragTo(Vector2 position)
		{
			Vector2 target = position + Offset;
			Vector3 pos = transform.position;

			if (Confiner != null) target = ClampTarget(target);

			if (!FreezeX && pos.x != target.x)
				pos.x = Mathf.SmoothDamp(pos.x, target.x, ref dragVelocity.x, SmoothTime, MaximumSpeed);
			if (!FreezeY && pos.y != target.y)
				pos.y = Mathf.SmoothDamp(pos.y, target.y, ref dragVelocity.y, SmoothTime, MaximumSpeed);

			transform.position = pos;
		}
		internal void Release()
		{
			dragVelocity = Vector2.zero;
			IsDragging = false;

			if (autoReturnOnRelease)
			{
				StopReleaseCoroutine();
				releaseCoroutine = StartCoroutine(ReturnOnNextPhysicsUpdate());
			}
			OnRelease.Invoke();

			if (resizeTween.IsActive()) resizeTween.PlayBackwards();
		}

		public void Return()
		{
			if (returnTween == null)
				returnTween = transform.DOLocalMove(origin, returnDuration).SetEase(returnEase).OnComplete(OnReturn.Invoke).OnKill(() => returnTween = null).SetAutoKill(false);
			else
				returnTween.ChangeStartValue(transform.localPosition).Restart();
		}
		public void PauseAutoReturn() => returnTween?.Pause();

		private void PlayResize()
		{
			if (!IsDragging) return; // released while the punch was still playing

			resizeTween ??= transform.DOScale(resizeOffset, resizeDuration).SetEase(resizeEase).SetRelative().SetAutoKill(false);
			resizeTween.PlayForward();
		}
		private void StopReleaseCoroutine()
		{
			if (releaseCoroutine == null) return;

			StopCoroutine(releaseCoroutine);
			releaseCoroutine = null;
		}
		private IEnumerator ReturnOnNextPhysicsUpdate()
		{
			yield return new WaitForFixedUpdate();

			Return();
			releaseCoroutine = null;
		}
		private Vector2 ClampTarget(Vector2 target)
		{
			if (Confiner == null) return target;

			Bounds confinerBounds = Confiner.bounds, draggableBounds = collider.bounds;

			Vector2 min = confinerBounds.min + draggableBounds.extents, max = confinerBounds.max - draggableBounds.extents;

			if (min.x > max.x) min.x = max.x = confinerBounds.center.x;
			if (min.y > max.y) min.y = max.y = confinerBounds.center.y;

			Vector2 offset = draggableBounds.center - transform.position;
			Vector2 center = target + offset;
			Vector2 output = new(Mathf.Clamp(center.x, min.x, max.x), Mathf.Clamp(center.y, min.y, max.y));

			return output - offset;
		}
	}
}
