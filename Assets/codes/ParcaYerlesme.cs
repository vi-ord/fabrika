using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class ParcaYerlesme : MonoBehaviour
{
    public GameObject[] parcaPrefablari;
    
    public List<GameObject> yerlestirilenParcalar = new List<GameObject>();

    public LayerMask zeminLayer;
    public float donmeAcisi = 90f;

    private int seciliParcaIndex = -1;
    private float mevcutYRotasyon = 0f;

    public void ParcaSec(int index)
    {
        if (index >= 0 && index < parcaPrefablari.Length)
        {
            seciliParcaIndex = index;
            mevcutYRotasyon = 0f;
        }
    }

    void Update()
    {
         if (seciliParcaIndex < 0)
            return;

         if(Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame)
         {
             mevcutYRotasyon += donmeAcisi;
         }

         if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

         if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
         {
             Vector2 mousePos = Mouse.current.position.ReadValue();
             Ray ray = Camera.main.ScreenPointToRay(mousePos);

             if (Physics.Raycast(ray, out RaycastHit hit, 200f, zeminLayer))
             {
                Quaternion rotasyon = Quaternion.Euler(0f, mevcutYRotasyon, 0f);

                GameObject yeniParca = Instantiate(parcaPrefablari[seciliParcaIndex],
                hit.point, rotasyon);
                yerlestirilenParcalar.Add(yeniParca);
             }
         }   

    }
}
