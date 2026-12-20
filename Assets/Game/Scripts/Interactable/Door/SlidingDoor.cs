using UnityEngine;
using System.Collections;

public class SlidingDoor : Door
{
    [SerializeField]
    private Vector3 _openPosition;
    [SerializeField]
    private Vector3 _closedPosition;

    public override void Open()
    {
        StopCurrentAnimation();
        _animatingDoorCoroutine = StartCoroutine(SlideDoor(_openPosition));
        base.Open();
    }

    public override void Close()
    {
        StopCurrentAnimation();
        _animatingDoorCoroutine = StartCoroutine(SlideDoor(_closedPosition));
        base.Close();
    }

    private void StopCurrentAnimation()
    {
        if (_animatingDoorCoroutine != null)
        {
            StopCoroutine(_animatingDoorCoroutine);
            _animatingDoorCoroutine = null;
        }

        _isAnimating = false;
    }

    private IEnumerator SlideDoor(Vector3 targetPosition)
    {
        _isAnimating = true;
        Vector3 startPosition = _doorTransform.localPosition;
        float time = 0f;

        if (_duration <= 0f)
        {
            _doorTransform.localPosition = targetPosition;
            _isAnimating = false;
            _animatingDoorCoroutine = null;
            yield break;
        }

        while (time < _duration)
        {
            time += Time.deltaTime;
            float progress = Mathf.Clamp01(time / _duration);
            _doorTransform.localPosition = Vector3.Lerp(
                startPosition,
                targetPosition,
                progress
            );

            yield return null;
        }

        _doorTransform.localPosition = targetPosition;
        _isAnimating = false;
        _animatingDoorCoroutine = null;
    }
}
