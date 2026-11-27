using UnityEngine;

// Colocado na página de inventário: toda vez que a página fica visível
// (aba Inventory aberta), reconstrói a UI a partir dos dados atuais.
// Isso elimina qualquer dependência de ordem de Start/Awake entre cenas.
public class InventoryPageRefresher : MonoBehaviour
{
    void OnEnable()
    {
        InventoryController.instance?.RefreshUI();
    }
}
