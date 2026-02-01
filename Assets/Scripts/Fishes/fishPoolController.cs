using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Fishing_Test.Fishes
{
    [RequireComponent(typeof(SphereCollider))]
    public class fishPoolController : MonoBehaviour
    {
        #region Private Fields
        private float _radius;
        #endregion

        #region Mono
        private void Awake()
        {
            getReferences();
        }
        #endregion

        #region Private Methods
        private void getReferences()
        {
            _radius = GetComponent<SphereCollider>().radius;
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Gets a random position inside the pool limits.
        /// </summary>
        /// <returns></returns>
        public Vector3 GetRandomPosition()
        {
            Vector3 result = transform.position;

            result.x += Random.Range(-_radius, _radius);
            result.z += Random.Range(-_radius, _radius);

            return result;
        }
        #endregion
    }
}
