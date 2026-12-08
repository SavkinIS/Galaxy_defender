using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathSpriteHolder : MonoBehaviour
{
    [SerializeField] private List<PathSpriteChanger> _spriteChangers;
    [SerializeField] private float _delay = 0.5f;
    [SerializeField, Min(1)] private int _groupSize = 4;

    private Coroutine _animationRoutine;
    private WaitForSeconds _waitDelay;

    private void OnEnable()
    {
        CollectChangers();
        StartAnimation();
    }

    private void OnDisable()
    {
        StopAnimation();
    }

    public void StartAnimation()
    {
        StopAnimation();

        if (_spriteChangers == null || _spriteChangers.Count == 0)
            return;

        _waitDelay = new WaitForSeconds(Mathf.Max(0f, _delay));
        _animationRoutine = StartCoroutine(Animate());
    }

    public void StopAnimation()
    {
        if (_animationRoutine == null)
            return;

        StopCoroutine(_animationRoutine);
        _animationRoutine = null;

        SetActivePhase(-1);
    }

    private void CollectChangers()
    {
        if (_spriteChangers == null)
            _spriteChangers = new List<PathSpriteChanger>();

        if (_spriteChangers.Count > 0)
            return;

        PathSpriteChanger[] changers = GetComponentsInChildren<PathSpriteChanger>(true);

        foreach (PathSpriteChanger changer in changers)
        {
            if (changer != null)
                _spriteChangers.Add(changer);
        }
    }

    private IEnumerator Animate()
    {
        int groupSize = Mathf.Max(1, _groupSize);
        int phase = 0;

        while (true)
        {
            SetActivePhase(phase);

            yield return _waitDelay;

            phase = (phase + 1) % groupSize;
        }
    }

    private void SetActivePhase(int phase)
    {
        if (_spriteChangers == null)
            return;

        int groupSize = Mathf.Max(1, _groupSize);

        for (int i = 0; i < _spriteChangers.Count; i++)
        {
            PathSpriteChanger changer = _spriteChangers[i];

            if (changer != null)
                changer.SetActive(phase >= 0 && i % groupSize == phase);
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        // Список собирается в OnEnable/CollectChangers, здесь его не пересобираем:
        // порядок элементов задаёт группы и правится вручную в инспекторе.
        if (_groupSize < 1)
            _groupSize = 1;

        if (_delay < 0f)
            _delay = 0f;
    }
#endif
}
