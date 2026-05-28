using UnityEngine;

public class PlayerBall : MonoBehaviour
{
    public float shotPower = 0.05f;

    Rigidbody2D rb;

    LineRenderer line;

    Vector2 dragStart;
    Vector2 dragEnd;

    bool canShoot = true;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        line = GetComponent<LineRenderer>();

        line.positionCount = 2;

        line.enabled = false;
    }

    void Update()
    {
        if (!canShoot) return;

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            Vector2 touchPos =
                Camera.main.ScreenToWorldPoint(touch.position);

            // タッチ開始
            if (touch.phase == TouchPhase.Began)
            {
                dragStart = touchPos;

                line.enabled = true;
            }

            // ドラッグ中
            if (touch.phase == TouchPhase.Moved)
            {
                line.SetPosition(0, transform.position);

                line.SetPosition(1, touchPos);
            }

            // 指を離した
            if (touch.phase == TouchPhase.Ended)
            {
                line.enabled = false;

                dragEnd = touchPos;

                Vector2 dir = dragStart - dragEnd;

                // 強さ制限
                dir = Vector2.ClampMagnitude(dir, 5f);

                rb.linearVelocity = dir * shotPower;

                canShoot = false;
            }
        }

        // 停止したら再発射可能
        if (rb.linearVelocity.magnitude < 0.1f)
        {
            rb.linearVelocity = Vector2.zero;
            canShoot = true;
        }
    }
}