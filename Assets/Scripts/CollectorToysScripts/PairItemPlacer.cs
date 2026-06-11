using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class PairItemPlacer : MonoBehaviour
{
    [SerializeField] private Transform[] basePoint;
    [SerializeField] private Transform leftPoint;
    [SerializeField] private Transform rightPoint;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float multiply = 3f;
    public event Action placedItems;
    private PairCollector pairCollector;

    private void Awake()
    {
        pairCollector = GetComponent<PairCollector>();
    }

    public void RequestPlacer(ICollectable pairItem, GameObject item)
    {
        if (item == pairCollector.ItemOnTheLeftDoor)
        {
            StartCoroutine(ReturnItem(pairItem.Transform, pairItem.Rigidbody));
        }
        else
        {
            if (pairCollector.ItemOnTheLeftDoor != null && pairCollector.ItemOnTheRightDoor != null)
            {
                return;
            }

            StartCoroutine(Move(pairItem.Transform, pairItem.Rigidbody, item));
        }
    }

    private IEnumerator Move(Transform targetItem, Rigidbody rgb, GameObject item)
    {
        Vector3 targetPoint = pairCollector.ItemOnTheLeftDoor == null ? leftPoint.position : pairCollector.ItemOnTheRightDoor == null ? rightPoint.position : targetItem.position;
        pairCollector.AddItem(item);
        Quaternion targetRotation = Quaternion.Euler(-90, 0, -180);

        while (targetItem != null && Vector3.Distance(targetItem.position, targetPoint) >= 0.5f)
        {
            targetItem.position = Vector3.MoveTowards(targetItem.position, targetPoint, Time.deltaTime * speed * multiply);
            targetItem.rotation = Quaternion.RotateTowards(targetItem.rotation, targetRotation, Time.deltaTime * speed * multiply);
            yield return null;
        }
        targetItem.rotation = targetRotation;
        targetItem.position = targetPoint;
        rgb.isKinematic = true;

        if (targetPoint == rightPoint.position)
        {
            placedItems?.Invoke();
        }
    }

    private IEnumerator ReturnItem(Transform targetItem, Rigidbody rgb)
    {
        rgb.isKinematic = false;
        pairCollector.ItemOnTheLeftDoor = null;

        int num = Random.Range(0, basePoint.Length - 1);
        Vector3 targetPoint = basePoint[num].position;

        while (Vector3.Distance(targetItem.position, targetPoint) > 0.5f)
        {
            targetItem.position = Vector3.MoveTowards(targetItem.position, targetPoint, Time.deltaTime * speed * multiply);
            targetItem.rotation = Quaternion.RotateTowards(targetItem.rotation, Quaternion.identity, Time.deltaTime * speed * multiply);
            yield return null;
        }
    }
}
