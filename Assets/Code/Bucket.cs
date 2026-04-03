using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

namespace Code
{
    public class Bucket : MonoBehaviour
    {
        [SerializeField] TextMeshProUGUI _label;
        [SerializeField] GameObject _waterPrefab;
        List<GameObject> _waters = new List<GameObject>();

        public void Fill()
        {
            _waters.Add(Instantiate(_waterPrefab, transform.position, Quaternion.identity));
            _label.text = (int.Parse(_label.text) + 1).ToString();
        }

        public void Drain()
        {
            if (_waters.Count == 0)
                return;
            Destroy(_waters[0]);
            _waters.RemoveAt(0);
            _label.text = (int.Parse(_label.text) - 1).ToString();
        }

        void FixedUpdate()
        {
            foreach (GameObject water in _waters
                         .Where(water =>
                             Vector3.Distance(transform.position, water.transform.position) > 0.15f))
            {
                water.transform.position = new Vector3(transform.position.x, transform.position.y - 0.095f,
                    transform.position.z);
            }
        }
    }
}