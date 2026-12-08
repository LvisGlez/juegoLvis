using UnityEngine;

// Corazon que cura al jugador (el collider debe ser Is Trigger)
public class Botiquin : MonoBehaviour
{
    public int curacion = 30;
    public float velocidadGiro = 90f;

    void Update()
    {
        transform.Rotate(0, velocidadGiro * Time.deltaTime, 0, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            VidaJugador vida = other.GetComponent<VidaJugador>();
            if (vida != null) vida.Curar(curacion);
            Destroy(gameObject);
        }
    }
}
