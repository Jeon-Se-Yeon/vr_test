using System.Collections;
using UnityEngine;

public class GridPanelController2 : MonoBehaviour
{
    [SerializeField] private GameObject[] MissionTargets;
    [SerializeField] private GameObject[] ActualTargets;

    public int dummy;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartColorChangeSequence2();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void ChangeTargetsColor(ColllisionBullet2 obj)
    {
        int objIndex = System.Array.IndexOf(ActualTargets, obj);
        if (objIndex >= 0) Debug.Log("Index: " + objIndex);
        else Debug.Log("Not found in ActualTargets");
    }

    void StartColorChangeSequence2()
    {
        StartCoroutine(ChangeColorAfterDelay2(MissionTargets[0], Color.red, 1f));
    }

    IEnumerator ChangeColorAfterDelay2(GameObject obj, Color color, float delay)
    {
        yield return new WaitForSeconds(delay);
        obj.GetComponent<Renderer>().material.color = color;
        int previousIndex = 0;
        for (int i = 0; i < MissionTargets.Length;)
        {
            Debug.Log("Previous index: " + previousIndex + " Current index: " + i);
            if (i >= MissionTargets.Length)
            {
                break;
            }

            if ((int)(i / 5) > (int)(previousIndex / 5))
            {
                i = (int)(previousIndex / 5) * 5 + 4;
                Debug.Log("last index: " + i);
                Renderer tmp = MissionTargets[i].GetComponent<Renderer>();
                if (previousIndex != i)
                {
                    tmp.material.color = color;
                }
                previousIndex = i;
                i = i + 1;
                yield return new WaitForSeconds(delay);
            }

            if (MissionTargets[i] != obj)
            {
                MissionTargets[i].GetComponent<Renderer>().material.color = color;
            }
            previousIndex = i;
            i += Random.Range(1, 4);
            yield return new WaitForSeconds(delay);
        }

        Renderer lastGridObject = MissionTargets[MissionTargets.Length - 1].GetComponent<Renderer>();
        if (previousIndex != MissionTargets.Length - 1)
        {
            lastGridObject.material.color = color;
        }
    }
}
