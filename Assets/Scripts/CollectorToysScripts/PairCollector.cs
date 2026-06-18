using System;
using System.Collections;
using UnityEngine;

public class PairCollector : MonoBehaviour
{
    //Ответсвенность только сравнивать объектыы
    [Header("Match Items")]
    [SerializeField] private GameObject itemOnTheLeftDoor;
    [SerializeField] private GameObject itemOnTheRightDoor;
    private ToyData leftToy;
    private ToyData rightToy;

    public GameObject ItemOnTheLeftDoor { get { return itemOnTheLeftDoor; } set { itemOnTheLeftDoor = value; } }
    public GameObject ItemOnTheRightDoor { get { return itemOnTheRightDoor; } private set { } }

    [Header("Force")]
    [SerializeField] float force;
    private int multiply;

    [Header("Particle")]
    [SerializeField] private GameObject particlePrefabMerge;

    private PairCollectorAudio pairCollectorAudio;
    private PairItemPlacer pairItemPlacer;
    public event Action FindedMatchItem;
    public event Action<ToyData> RemoveItem;

    private void Awake()
    {
        pairCollectorAudio = GetComponent<PairCollectorAudio>();
        pairItemPlacer = GetComponent<PairItemPlacer>();
    }

    private void Start()
    {
        pairItemPlacer.placedItems += IsMatchItems;
        multiply = 2;
    }

    public void AddItem(GameObject item)
    {
        if (item == itemOnTheLeftDoor || item == itemOnTheRightDoor)
        {
            return;
        }


        if (itemOnTheLeftDoor == null)
        {
            itemOnTheLeftDoor = item;
            leftToy = item.GetComponent<PairItem>().ToyData;
        }
        else if (itemOnTheRightDoor == null)
        {
            itemOnTheRightDoor = item;
            rightToy = item.GetComponent<PairItem>().ToyData;
        }
    }

    private void IsMatchItems()
    {
        if (leftToy.Equals(rightToy))
        {
            Instantiate(particlePrefabMerge, transform.position + Vector3.up * 4, particlePrefabMerge.transform.rotation);
            StartCoroutine(DestroyMatchItems());
        }
        else
        {
            pairCollectorAudio.ChoosErrorMergeSound();

            Rigidbody rgb = itemOnTheLeftDoor.GetComponent<Rigidbody>();
            Rigidbody rgb2 = itemOnTheRightDoor.GetComponent<Rigidbody>();
            rgb.isKinematic = false;
            rgb2.isKinematic = false;


            Vector3 direction = new Vector3(0, 0.1f, 1);

            rgb.AddForce(direction * force * multiply, ForceMode.Impulse);
            rgb2.AddForce(direction * force * multiply, ForceMode.Impulse);
            ResetItems();
        }
    }

    private IEnumerator DestroyMatchItems()
    {
        yield return new WaitForSeconds(0.1f);
        pairCollectorAudio.ChoosMergeSound();

        RemoveItem?.Invoke(rightToy);
        Destroy(itemOnTheLeftDoor);
        Destroy(itemOnTheRightDoor);
        FindedMatchItem?.Invoke();
        ResetItems();
    }

    private void ResetItems()
    {
        itemOnTheLeftDoor = null;
        itemOnTheRightDoor = null;
        leftToy = null;
        rightToy = null;
    }

}
