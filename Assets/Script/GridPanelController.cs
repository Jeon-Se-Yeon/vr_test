using System.Collections;
using UnityEngine;

public class GridPanelController : MonoBehaviour
{
    [SerializeField] private GameObject[] gameObjects;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartColorChangeSequence();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void StartColorChangeSequence()
    {
        StartCoroutine(ChangeColorAfterDelay(gameObjects[0], Color.red, 1f));
    }
    
    IEnumerator ChangeColorAfterDelay(GameObject obj, Color color, float delay)
    {
        yield return new WaitForSeconds(delay);
        obj.GetComponent<Renderer>().material.color = color;
        int previousIndex = 0;
        for (int i = 0; i < gameObjects.Length;)
        {
            Debug.Log("Previous index: " + previousIndex + " Current index: " + i);
            if (i >= gameObjects.Length)
            {
                break;
            }

            if ((int)(i / 10) > (int)(previousIndex / 10))
            {
                i = (int)(previousIndex / 10) * 10 + 9;
                Debug.Log("last index: " + i);
                Renderer tmp = gameObjects[i].GetComponent<Renderer>();
                if (previousIndex != i)
                {
                    tmp.material.color = color;
                }
                previousIndex = i;
                i = i + 1;
                yield return new WaitForSeconds(delay);
            }

            if (gameObjects[i] != obj)
            {
                gameObjects[i].GetComponent<Renderer>().material.color = color;
            }
            previousIndex = i;
            i += Random.Range(1, 4);
            yield return new WaitForSeconds(delay);
        }

        Renderer lastGridObject = gameObjects[gameObjects.Length - 1].GetComponent<Renderer>();
        if (previousIndex != gameObjects.Length - 1)
        {
            lastGridObject.material.color = color;
        }
    }
}
