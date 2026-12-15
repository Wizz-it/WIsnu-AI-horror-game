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
        //do something before door open 
        if (_animatingDoorCoroutine != null)
        {
            StopCoroutine(_animatingDoorCoroutine);
        }
        StartCoroutine(SlideDoor(_openPosition));
        base.Open();
        //do something after door open
    }

    public override void Close()
    {
        //do something before door close 
        if (_animatingDoorCoroutine != null)
        {
            StopCoroutine(_animatingDoorCoroutine);
        }
        StartCoroutine(SlideDoor(_closedPosition));
        base.Close();
        //do something after door close
    }

    private IEnumerator SlideDoor(Vector3 targetPosition)
    {
       _isAnimating = true;
       Vector3 startPosition = _doorTransform.localPosition;
       float time = 0;

       while (time < _duration)
        {
            time = time + Time.deltaTime;
            Vector3 position = Vector3.Lerp(startPosition, targetPosition, time / _duration);
            _doorTransform.localPosition = position;
            yield return null; 
        }   
        _doorTransform.localPosition = targetPosition;
        _isAnimating = false;
    }
}
