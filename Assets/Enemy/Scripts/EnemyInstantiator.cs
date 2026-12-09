using System.Collections;
using UnityEngine;

public class EnemyInstantiator : MonoBehaviour
{

    [Header("Stats")]
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] Transform topLeft;
    [SerializeField] Transform bottomRight;
    [SerializeField] float spawnInterval = 3f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(InstantiateCoroutine());
    }

    IEnumerator InstantiateCoroutine() {

        while (true)
        {
            yield return new WaitForSeconds(spawnInterval);
            float randX = Random.Range(topLeft.position.x, bottomRight.position.x);
            float randY = Random.Range(topLeft.position.y, bottomRight.position.y);

            Vector3 instantiatePosition = new Vector3(randX, randY, 0f);

            Instantiate(enemyPrefab, instantiatePosition, Quaternion.identity);
        }
    }
}
