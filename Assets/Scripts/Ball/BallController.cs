using UnityEngine;

public class BallController : MonoBehaviour
{
    public float speed = 6f;
    public float curveStrength = 2f;
    public float speedIncrease = 1.2f;

    private readonly float _startPositionY = 1;
    private Rigidbody2D _rigidbody;
    private float _time;

    void Start()
    {
        this._rigidbody = GetComponent<Rigidbody2D>();

        // Початкове горизонтальне відхилення м`яча
        float startPositionX = Random.Range(-1f, 1f);
        
        // Формування напрямку та швидкості м`яча
        Vector2 direction = new Vector2(startPositionX, this._startPositionY).normalized;
        this._rigidbody.linearVelocity = direction * this.speed;
    }

    void FixedUpdate()
    {
        this._time += Time.fixedDeltaTime;

        Vector2 currentVelocity = this._rigidbody.linearVelocity;

        // додаємо вигин траєкторії
        float trajectoryCurve = Mathf.Sin(this._time * this.curveStrength) * 0.5f;

        currentVelocity.x += trajectoryCurve * Time.fixedDeltaTime;
        currentVelocity.y += trajectoryCurve * Time.fixedDeltaTime;

        this._rigidbody.linearVelocity = currentVelocity.normalized * speed;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.name.Contains("Paddle"))
        {
            this.speed *= speedIncrease;

            
            Vector2 velocity = this._rigidbody.linearVelocity.normalized;
            velocity.x += Random.Range(-0.2f, 0.2f);

            this._rigidbody.linearVelocity = velocity.normalized * this.speed;
        }
    }
}