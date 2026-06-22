using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class PairItemPlacer : MonoBehaviour
{
    [Header("Base Position")]
    [SerializeField] private Transform[] basePoint;
    [Header("Target Place Position")]
    [SerializeField] private Transform leftPoint;
    [SerializeField] private Transform rightPoint;

    [Header("Parameters for the Move Items")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float riseSpeed = 2f;
    private float multiply = 3f;

    [Header("Particle")]
    [SerializeField] private GameObject particlePrefabClick;

    // parameters for the Toy items
    private Quaternion targetRotation;
    private float distance = 0.5f;
    private int targetLayer = 6;

    public event Action placedItems;
    private PairCollector pairCollector;
    private PairCollectorAudio pairCollectorAudio;

    private void Awake()
    {
        pairCollectorAudio = GetComponent<PairCollectorAudio>();
        pairCollector = GetComponent<PairCollector>();
    }

    private void Start()
    {
        targetRotation = Quaternion.Euler(-90, 0, -180);
    }

    public void RequestPlacer(ICollectable pairItem, GameObject item)
    {
        Instantiate(particlePrefabClick, item.transform.position, particlePrefabClick.transform.rotation);
        pairCollectorAudio.ChooseClikSound();
        if (item == pairCollector.ItemOnTheLeftDoor)
        {
            StartCoroutine(ReturnItem(pairItem.Transform, pairItem.Rigidbody, item));
        }
        else
        {
            if (pairCollector.ItemOnTheLeftDoor != null && pairCollector.ItemOnTheRightDoor != null)
            {
                return;
            }

            bool moveToLeft = pairCollector.ItemOnTheLeftDoor == null;
            StartCoroutine(Move(pairItem.Transform, pairItem.Rigidbody, item, moveToLeft));
        }
    }

    private IEnumerator Move(Transform targetItem, Rigidbody rgb, GameObject item, bool moveToLeft)
    {
        Vector3 targetPoint = moveToLeft ? leftPoint.position : rightPoint.position;
        item.layer = targetLayer;
        pairCollector.AddItem(item);

        Vector3 pos;
        bool StopMoveUp = false;

        while (targetItem != null && Vector3.Distance(targetItem.position, targetPoint) >= distance)
        {
            pos = Vector3.MoveTowards(targetItem.position, targetPoint, Time.deltaTime * speed * multiply);

            if (targetItem.position.y < targetPoint.y && !StopMoveUp)
            {
                pos += Vector3.up * riseSpeed * Time.deltaTime;
            }
            else
            {
                StopMoveUp = true;
            }

            targetItem.position = pos;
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

    private IEnumerator ReturnItem(Transform targetItem, Rigidbody rgb, GameObject item)
    {
        rgb.isKinematic = false;
        pairCollector.ItemOnTheLeftDoor = null;

        int num = Random.Range(0, basePoint.Length - 1);
        Vector3 targetPoint = basePoint[num].position;

        while (Vector3.Distance(targetItem.position, targetPoint) > distance)
        {
            targetItem.position = Vector3.MoveTowards(targetItem.position, targetPoint, Time.deltaTime * speed * multiply);
            targetItem.rotation = Quaternion.RotateTowards(targetItem.rotation, Quaternion.identity, Time.deltaTime * speed * multiply);
            yield return null;
        }
        item.layer = 0;
    }
}
