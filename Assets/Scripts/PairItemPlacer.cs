using System.Collections;
using UnityEngine;

public class PairItemPlacer : MonoBehaviour
{
    [SerializeField] private Transform leftPoint;
    [SerializeField] private Transform rightPoint;
    private PairCollector pairCollector;
    private float speed = 5f;

    private void Awake()
    {
        pairCollector = GetComponent<PairCollector>();
    }

    public void RequestPlacer(ICollectable pairItem)
    {
        StartCoroutine(Move(pairItem.Transform));
    }

    private IEnumerator Move(Transform targetItem)
    {
        Vector3 targetPoint = pairCollector.ItemOnTheLeftDoor == null ? leftPoint.position : pairCollector.ItemOnTheRightDoor == null ? rightPoint.position : targetItem.position;

        while (Vector3.Distance(targetItem.position, targetPoint) > 0.5f)
        {
            targetItem.position = Vector3.MoveTowards(targetItem.position, targetPoint, Time.deltaTime * speed * 4);
            targetItem.rotation = Quaternion.RotateTowards(targetItem.rotation, Quaternion.identity, Time.deltaTime * speed * 4);
            yield return null;
        }
        targetItem.rotation = Quaternion.identity;
        targetItem.position = targetPoint;
        Debug.Log("exit");
    }
}
