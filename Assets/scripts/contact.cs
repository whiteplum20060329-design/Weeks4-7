using UnityEngine;
using UnityEngine.Events;

public class contact : MonoBehaviour
{
    public Transform player;
    public UnityEvent OnEnter;
    public UnityEvent OnLeave;

    private SpriteRenderer hazardRenderer;
    private bool wasInTheHazard = false;
    public GameObject fishes;
    private GameObject fish;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hazardRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        bool isInTheHazard = hazardRenderer.bounds.Contains(player.position);
        if (isInTheHazard
            && wasInTheHazard == false)
        {
            wasInTheHazard = true;
            fish = Instantiate(fishes, transform.position, transform.rotation);
            fishmove fishmove = fish.GetComponent<fishmove>();
            fishmove.end = player;//get tohe player pos so the fish can follow the player;

            //WHAT WE WANT TO HAVE HAPPEN WHEN THE PLAYER ENTERS THE SENSOR
            OnEnter.Invoke();
        }
        else if (!isInTheHazard && wasInTheHazard)
        {
            wasInTheHazard = false;
            if (fish != null)
            {
                Destroy(fishes);

                //WHAT WE WANT TO HAVE HAPPEN WHEN THE PLAYER EXITS THE SENSOR
                OnLeave.Invoke();
            }


        }
    }
}
    