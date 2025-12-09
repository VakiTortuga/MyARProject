using UnityEngine;

public class TouchTrace : MonoBehaviour
{
    public GameObject tracePrefab; // Сюда перетащим префаб следа
    public float traceDuration = 2f; // Сколько секунд живет след

    void Update()
    {
        // Если коснулись экрана
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            // Создаем луч из камеры в точку касания
            Ray ray = Camera.main.ScreenPointToRay(Input.GetTouch(0).position);
            RaycastHit hit;

            // Если луч попал в AR плоскость
            if (Physics.Raycast(ray, out hit))
            {
                // Проверяем, что это ARPlane (плоскость)
                if (hit.collider.gameObject.name.Contains("ARPlane"))
                {
                    // Создаем след на плоскости
                    CreateTrace(hit.point, hit.normal);
                }
            }
        }
    }

    void CreateTrace(Vector3 position, Vector3 normal)
    {
        // Создаем копию префаба
        GameObject trace = Instantiate(tracePrefab, position, Quaternion.identity);

        // Поворачиваем след, чтобы лежал на плоскости
        trace.transform.up = normal;

        // Чуть приподнимаем, чтобы не было конфликта с плоскостью
        trace.transform.position += normal * 0.01f;

        // Уменьшаем размер
        trace.transform.localScale = Vector3.one * 0.1f;

        // Удаляем через время
        Destroy(trace, traceDuration);
    }
}
