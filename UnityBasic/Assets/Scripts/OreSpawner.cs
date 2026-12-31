using System.Collections.Generic;
using UnityEngine;

namespace MiningClicker
{
    public class OreSpawner : MonoBehaviour
    {
        [Header("Dependencies")]
        public MiningRoundController roundController;
        public OreNode orePrefab;

        [Header("Spawn Settings")]
        public int maxActiveOres = 12;
        public Vector2 spawnAreaMin = new Vector2(-6f, -3f);
        public Vector2 spawnAreaMax = new Vector2(6f, 2.5f);
        public OreData[] oreTypes;

        private readonly List<OreNode> _activeOres = new List<OreNode>();

        private void OnEnable()
        {
            if (roundController != null)
            {
                roundController.OnRoundStarted += SpawnInitialOres;
                roundController.OnRoundEnded += ClearAllOres;
            }
        }

        private void OnDisable()
        {
            if (roundController != null)
            {
                roundController.OnRoundStarted -= SpawnInitialOres;
                roundController.OnRoundEnded -= ClearAllOres;
            }
        }

        private void SpawnInitialOres()
        {
            ClearAllOres();
            for (int i = 0; i < maxActiveOres; i++)
            {
                SpawnSingleOre();
            }
        }

        private void SpawnSingleOre()
        {
            if (orePrefab == null || oreTypes == null || oreTypes.Length == 0) return;

            Vector2 pos = new Vector2(
                Random.Range(spawnAreaMin.x, spawnAreaMax.x),
                Random.Range(spawnAreaMin.y, spawnAreaMax.y)
            );

            OreNode node = Instantiate(orePrefab, pos, Quaternion.identity, transform);
            OreData chosen = oreTypes[Random.Range(0, oreTypes.Length)];
            node.Initialize(chosen, HandleOreMined, HandleOreDamaged);
            _activeOres.Add(node);
        }

        private void HandleOreDamaged(Vector3 pos, float damage, Color color)
        {
            if (roundController != null)
            {
                roundController.RegisterHit(pos, damage, color);
            }
        }

        private void HandleOreMined(OreNode node, int goldReward, Color color)
        {
            Vector3 pos = node.transform.position;
            if (roundController != null)
            {
                roundController.AddMinedReward(pos, goldReward, color);
            }

            _activeOres.Remove(node);
            Destroy(node.gameObject);

            if (roundController != null && roundController.IsPlaying)
            {
                SpawnSingleOre();
            }
        }

        private void ClearAllOres()
        {
            for (int i = _activeOres.Count - 1; i >= 0; i--)
            {
                if (_activeOres[i] != null)
                {
                    Destroy(_activeOres[i].gameObject);
                }
            }
            _activeOres.Clear();
        }
    }
}
