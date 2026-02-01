using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Fishing_Test.Fishes
{
    [RequireComponent(typeof(SphereCollider))]
    public class fishPoolController : MonoBehaviour
    {
        #region Serialized Fields
        [SerializeField, Tooltip("It is the max fishes teh pool can have")]
        private int _maxFishCount;
        [SerializeField,]
        private Vector2 _fishSpawnTimeRange;
        [SerializeField,]
        private fishMoveController[] _fishPrefabs;
        #endregion

        #region Private Fields
        private float _radius;

        #endregion

        #region Mono
        private void Awake()
        {
            getReferences();
            spawnFish();
        }
        #endregion

        #region Private Methods
        private void getReferences()
        {
            _radius = GetComponent<SphereCollider>().radius;
        }
        private void spawnFish()
        {
            if (getFishCount() >= _maxFishCount)
                return;

            var fish = getRandomFishPrefab();

            var spawnPosition = GetRandomPosition();

            var nextSpawnTime = Time.time + Random.Range(_fishSpawnTimeRange.x, _fishSpawnTimeRange.x);

            Debug.Log(this.name + ":Next fish spawn time-."+nextSpawnTime);

            Invoke("spawnFish", nextSpawnTime);

            Instantiate(fish, spawnPosition,Quaternion.identity,transform);

            Debug.Log(this.name + ":Next fish spawed,");
        }
        private fishMoveController getRandomFishPrefab()
        {
            return _fishPrefabs[Random.Range(0, _fishPrefabs.Length)];
        }
        private int getFishCount()
        {
            return transform.childCount;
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
