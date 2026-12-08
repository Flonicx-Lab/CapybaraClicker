using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

// 클릭하면 카피바라를 때리는 클리커
public class Clicker : MonoBehaviour
{
    private void Update()
    {
        HitCapybaraAtPointer();
    }

    private void HitCapybaraAtPointer()
    {
        Pointer point = Pointer.current;
        if (point == null || !point.press.wasReleasedThisFrame)
        {
            return;
        }

        // 팝업이나 HUD 위에서 뗀 입력이 뒤의 카피바라를 때리지 않게 한다.
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        // 스크린 좌표계를 월드 좌표계로
        Vector2 screenPosition = point.position.ReadValue();
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

        // 콜라이더 감지
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        if (hitCollider == null)
        {
            return;
        }

        // 카피바라 확인 및 때리기
        if (hitCollider.TryGetComponent(out Capybara capybara))
        {
            capybara.Hit(UpgradeManager.Instance.ClickPower, worldPosition, ClickType.Manual);
        }
    }
}
