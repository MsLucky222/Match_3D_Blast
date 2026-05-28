using System.Collections;
using UnityEngine;

public class PairCollector : MonoBehaviour
{
    //Ответсвенность только сравнивать объектыы
    [Header("Match Items")]
    [SerializeField] private GameObject itemOnTheLeftDoor;
    [SerializeField] private GameObject itemOnTheRightDoor;
    private TypeToys leftToy;
    private TypeToys rightToy;

    public GameObject ItemOnTheLeftDoor { get { return itemOnTheLeftDoor; } private set { } }
    public GameObject ItemOnTheRightDoor { get { return itemOnTheRightDoor; } private set { } }

    [Header("Force")]
    [SerializeField] float force;
    private int multiply;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        multiply = 2;
    }

    private void SetItem(GameObject item)
    {
        if (itemOnTheLeftDoor == null)
        {
            itemOnTheLeftDoor = item;
            leftToy = item.GetComponent<PairItem>().TypeToys;
        }
        else if (itemOnTheRightDoor == null)
        {
            itemOnTheRightDoor = item;
            rightToy = item.GetComponent<PairItem>().TypeToys;
        }

        if (itemOnTheLeftDoor != null && itemOnTheRightDoor != null)
        {
            IsMatchItems();
        }
    }

    private void RemoveItem()
    {
        if (itemOnTheLeftDoor != null && itemOnTheRightDoor == null)
        {
            itemOnTheLeftDoor = itemOnTheLeftDoor != null ? null : itemOnTheLeftDoor;
        }
    }

    private void IsMatchItems()
    {
        if (leftToy.Equals(rightToy))
        {
            StartCoroutine(GetPoint());
        }
        else
        {
            Debug.Log("Throw it");
            audioSource.Play();

            Rigidbody rgb = itemOnTheLeftDoor.GetComponent<Rigidbody>();
            Rigidbody rgb2 = itemOnTheRightDoor.GetComponent<Rigidbody>();

            Vector3 direction = new Vector3(0, 0.1f, 1);

            rgb.AddForce(direction * force * multiply, ForceMode.Impulse);
            rgb2.AddForce(direction * force * multiply, ForceMode.Impulse);
            ResetItems();
        }
    }

    private IEnumerator GetPoint()
    {
        yield return new WaitForSeconds(0.5f);
        Debug.Log("Destroy");
        Destroy(itemOnTheLeftDoor);
        Destroy(itemOnTheRightDoor);
        ResetItems();;
    }

    private void ResetItems()
    {
        itemOnTheLeftDoor = null;
        itemOnTheRightDoor = null;
        leftToy = TypeToys.Nothing;
        rightToy = TypeToys.Nothing;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            SetItem(other.gameObject);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Item"))
        {
            RemoveItem();
        }
    }
}
