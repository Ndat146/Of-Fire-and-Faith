using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

// Gắn script này vào các Button bạn muốn giữ trạng thái "Selected" sau khi click.
[RequireComponent(typeof(Button))]
public class PersistentSelection : MonoBehaviour, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        // Khi người dùng bấm vào nút này, ra lệnh cho EventSystem
        // hãy coi nó là đối tượng đang được chọn.
        EventSystem.current.SetSelectedGameObject(this.gameObject);
    }

    // (Tùy chọn) Hàm này sẽ bỏ chọn khi nút bị vô hiệu hóa
    private void OnDisable()
    {
      
        if (EventSystem.current != null)
        {
            // Kiểm tra xem có phải nút này đang được chọn không
            if (EventSystem.current.currentSelectedGameObject == this.gameObject)
            {
                // Bỏ chọn bằng cách chọn một đối tượng null
                EventSystem.current.SetSelectedGameObject(null);
            }
        }
    }
}