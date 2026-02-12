using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Reducer))]
[RequireComponent(typeof(ColorChanger))]
public class Cube : MonoBehaviour
{
    [SerializeField] private float _currentSplitProbability = 1f;
    [SerializeField] private float _probabilityDivider = 2f;
    [SerializeField] private float _minProbabilityNumber = 0f;
    [SerializeField] private float _maxProbabilityNumber = 1f;

    public float CurrentSplitProbability => _currentSplitProbability;

    public bool CanSplit()
    {
        float randomNumber = Random.Range(_minProbabilityNumber, _maxProbabilityNumber);

        return randomNumber <= _currentSplitProbability;
    }

    public void ReducedSplitProbability(float previousSplitProbability)
    {
        _currentSplitProbability = previousSplitProbability / _probabilityDivider;
    }
}