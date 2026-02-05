using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class RotateToMouse : MonoBehaviour
{        
    public float moveSpeed = 2f;
 
    void Update()
    {
        if ( Input.GetMouseButton(1))
            LookAtMouse();        
    }
    private void LookAtMouse()
    {
        var direction = Input.mousePosition - Camera.main.WorldToScreenPoint(transform.position); // Нахождение катетов для расчёта тангенса, а в последствии и количества градусов угла. 
        var angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg; // Нахождение тангенса угла и перевод его в градусы.
        transform.rotation = Quaternion.AngleAxis(angle - 90f, Vector3.down); // Вращение объекта на полученное количество градусов. (именно тут в углу я вставлял костыль)
    }
}