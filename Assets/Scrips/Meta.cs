using UnityEngine;

// Bandera del final (el collider debe ser Is Trigger)
public class Meta : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            VidaJugador vida = other.GetComponent<VidaJugador>();
            if (vida != null) vida.Ganar();
        }
    }
}
