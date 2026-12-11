using UnityEngine;

public class Mine : MonoBehaviour
{
    [SerializeField] private GameObject _blastPrefab;
    [SerializeField] private int _damage;
    [SerializeField] private float _blastForce;
    [Range(0, 100)][SerializeField] private int _createChance;    

    private void Awake()
    {
        SetActive();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Car"))
        {
            Car car = other.GetComponentInParent<Car>();
            Crash(car);
        }
    }

    private void Crash(Car car)
    {
        if (!car.IsVisible)
            return;
        GameObject blast = Instantiate(_blastPrefab, transform.position, Quaternion.identity);
        AudioSource audioSource = blast.GetComponent<AudioSource>();
        audioSource.volume = car.Hub.Game.Sound.VolumeSound;

        Vector3 direction = (car.transform.position - transform.position).normalized;
        car.Rigidbody.AddForce(direction * _blastForce);
        car.DamageCounter.DamageAdd(_damage, false);

        gameObject.SetActive(false);
    }

    private void SetActive()
    {
        int rnd = Random.Range(0, 100);

        if (rnd > _createChance)
            gameObject.SetActive(false);
    }
}
