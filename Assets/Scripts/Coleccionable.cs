using UnityEngine;

public class Coleccionable : MonoBehaviour
{
    public enum TipoColeccionable
    {
        Platano,
        Moneda
    }

    [SerializeField] private TipoColeccionable tipo = TipoColeccionable.Platano;
    [SerializeField] private int cantidad = 1;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player") && other.GetComponentInParent<DisparoJugador>() == null)
        {
            return;
        }

        if (GameManager.Instancia != null)
        {
            if (tipo == TipoColeccionable.Platano)
            {
                GameManager.Instancia.SumarPlatano(cantidad);
            }
            else
            {
                GameManager.Instancia.SumarMoneda(cantidad);
            }
        }

        Destroy(gameObject);
    }
}