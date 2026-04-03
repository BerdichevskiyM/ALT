using System.Collections.Generic;
using UnityEngine;

namespace Code
{
    public class WaterSpawnPoint : MonoBehaviour
    {
        [SerializeField] GameObject _waterPrefab;
        [SerializeField] float _sourceSpawnTime = 0.5f;
        [SerializeField] bool _updateMode;
        [SerializeField] bool _handleMode;
        List<Transform> _spawned = new List<Transform>();
        float _spawnTime;
    
        void Start()
        {
            _spawnTime = _sourceSpawnTime;
        }
    
        void Update()
        {
            if (!_updateMode)
                return;
            _spawnTime -= Time.deltaTime;
            if (_spawnTime <= 0f)
            {
                _spawned.Add(Instantiate(_waterPrefab, transform.position, Quaternion.identity).transform);
                _spawnTime = _sourceSpawnTime;
                for (int i = 0; i < _spawned.Count; i++)
                {
                    if (Vector3.Distance(_spawned[i].position, transform.position) > 10f)
                    {
                        Destroy(_spawned[i].gameObject);
                        _spawned.RemoveAt(i);
                        i--;
                    }
                }
            }
        }
    }
}
