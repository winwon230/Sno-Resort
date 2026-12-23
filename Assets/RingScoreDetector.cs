
using UnityEngine;
using System.Collections.Generic;

public class RingScoreDetector : MonoBehaviour
{
    public string stickType;
    public float cooldown = 0.2f;

    private ringManager manager;
    private Collider[] checkBoxes;

    private Dictionary<Rigidbody, HashSet<int>> ringContacts =
        new Dictionary<Rigidbody, HashSet<int>>();

    private Dictionary<Rigidbody, float> lastScoreTime =
        new Dictionary<Rigidbody, float>();

    void Start()
    {
        checkBoxes = GetComponentsInChildren<Collider>();
        manager = FindFirstObjectByType<ringManager>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("RING")) return;

        Rigidbody ring = other.attachedRigidbody;
        if (ring == null) return;

        if (!ringContacts.ContainsKey(ring))
            ringContacts[ring] = new HashSet<int>();

        for (int i = 0; i < checkBoxes.Length; i++)
        {
            if (checkBoxes[i] == null) continue;

            if (checkBoxes[i].isTrigger &&
                checkBoxes[i].bounds.Intersects(other.bounds))
            {
                ringContacts[ring].Add(i);
            }
        }

        if (ringContacts[ring].Count >= 4)
        {
            if (!lastScoreTime.ContainsKey(ring) ||
                Time.time - lastScoreTime[ring] >= cooldown)
            {
                if (stickType == "BLUE")
                {
                    manager.addScore(1);
                }

                else if(stickType == "GREEN")
                {
                    manager.addScore(2);
                }

                else if(stickType == "YELLOW")
                {
                    manager.addScore(5);
                }

                else if(stickType == "ORANGE")
                {
                    manager.addScore(10);
                }

                else if(stickType == "RED")
                {
                    manager.addScore(50);
                }

                Debug.Log("SUCCESSFUL RING TOSS!");

                lastScoreTime[ring] = Time.time;
            }

            ringContacts.Remove(ring);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("RING")) return;

        Rigidbody ring = other.attachedRigidbody;
        if (ring == null || !ringContacts.ContainsKey(ring)) return;

        for (int i = 0; i < checkBoxes.Length; i++)
        {
            if (checkBoxes[i] != null &&
                checkBoxes[i].isTrigger &&
                checkBoxes[i].bounds.Intersects(other.bounds))
            {
                ringContacts[ring].Remove(i);
            }
        }

        if (ringContacts[ring].Count == 0)
            ringContacts.Remove(ring);
    }
}
