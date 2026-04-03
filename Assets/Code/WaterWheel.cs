using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Code
{
    public class WaterWheel : MonoBehaviour
    {
        Transform _filledBucket;
        Dictionary<Transform, Bucket> _buckets = new Dictionary<Transform, Bucket>();
        Quaternion _bucketStartRotation;
        [SerializeField] float _sourceSpawnTime = 0.5f;
        [SerializeField] float _sourceDrainTime = 0.6f;
        [SerializeField] float _fillMass = 1e-7f;
        [SerializeField] float _drainMass = 1e-7f;
        float _spawnTime;
        float _drainTime;
    
        void Start()
        {
            _filledBucket = transform.GetChild(0);
            _bucketStartRotation = transform.GetChild(0).rotation;
            foreach (Transform bucket in transform)
                _buckets.Add(bucket, bucket.GetComponent<Bucket>());
        }

        void FixedUpdate()
        {
            foreach (Transform bucket in transform)
                bucket.rotation = _bucketStartRotation;
            _drainTime -= Time.deltaTime;
            if (_drainTime <= 0f)
            {
                foreach (Bucket bucket in _buckets.Values.Where(bucket => _buckets[_filledBucket] != bucket))
                    bucket.Drain();
                _drainTime = _sourceDrainTime;
            }
        }

        void OnTriggerEnter(Collider other)
        {
            float minDistance = float.MaxValue;
            foreach (Transform bucket in transform)
            {
                float distance = Vector3.Distance(bucket.position, other.transform.position);
                if (minDistance > distance)
                {
                    minDistance = distance;
                    _filledBucket = bucket;
                }
            }
        }

        void OnTriggerStay(Collider other)
        {
            _spawnTime -= Time.deltaTime;
            if (_spawnTime <= 0f)
            {
                _buckets[_filledBucket].Fill();
                _spawnTime = _sourceSpawnTime;
            }
        }
    }
}
