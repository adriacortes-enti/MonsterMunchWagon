using UnityEngine;

public class PlayerInteractions : MonoBehaviour
{
    RaycastHit hit;
    public GameObject heldObj;
    public float throwStrength = 5f;
    public bool triggered = false;

    // Update is called once per frame
    void Update()
    {
        Ray interactRay = Camera.main.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (Physics.Raycast(interactRay, out hit))
        {
            if (hit.transform.gameObject.GetComponent<Interactable>())
            {
                triggered = true;

                if (GameManager.Instance.input.Player.Attack.WasPressedThisFrame())
                {
                    hit.transform.gameObject.GetComponent<Interactable>().Interact(this);
                }
            }
            else triggered = false;
        }
        else triggered = false;

        if (GameManager.Instance.input.Player.Throw.WasPressedThisFrame() && heldObj)
        { 
            //drop items
            heldObj.GetComponent<Interactable>().Drop(this, throwStrength);
        }
    }
}
