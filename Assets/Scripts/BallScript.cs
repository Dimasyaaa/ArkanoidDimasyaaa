using UnityEngine;
using System.Collections;

public class BallScript : MonoBehaviour
{
    [Header("Состояние мяча")]
    private bool ballIsActive;               // Активен ли мяч (летит или на платформе)
    private Vector3 ballPosition;             // Текущая позиция мяча

    [Header("Физика")]
    private Vector2 ballInitialForce;         // Сила начального толчка
    private Rigidbody2D rb;                   // Компонент Rigidbody2D
    private float yOffset;                    // Смещение мяча над платформой

    [Header("Ссылки")]
    public GameObject playerObject;           // Ссылка на объект платформы

    [Header("Звуковые эффекты")]
    public AudioClip hitSound;                // Звук при ударе

    private AudioSource audioSource;          // Компонент AudioSource

    void Start()
    {
        // Получаем компоненты
        rb = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();

        // Рассчитываем смещение мяча над платформой
        float playerHeight = playerObject.GetComponent<SpriteRenderer>().bounds.size.y;
        float ballRadius = GetComponent<CircleCollider2D>().radius;
        yOffset = playerHeight / 2 + ballRadius;

        // Начальная сила толчка (подобрана под размеры сцены)
        ballInitialForce = new Vector2(1000.0f, 1800.0f);

        // Инициализация состояния
        ballIsActive = false;
        ballPosition = transform.position;

        // Отключаем физику в начале (мяч следует за платформой)
        rb.bodyType = RigidbodyType2D.Kinematic;

        // Устанавливаем начальную позицию над платформой
        ballPosition.x = playerObject.transform.position.x;
        ballPosition.y = playerObject.transform.position.y + yOffset;
        transform.position = ballPosition;
    }

    void Update()
    {
        // Запуск мяча по нажатию пробела
        if (Input.GetButtonDown("Jump") == true)
        {
            if (!ballIsActive)
            {
                // Убеждаемся, что мяч над платформой
                ballPosition.x = playerObject.transform.position.x;
                ballPosition.y = playerObject.transform.position.y + yOffset;
                transform.position = ballPosition;

                // Включаем физику
                rb.bodyType = RigidbodyType2D.Dynamic;

                // Придаем импульс
                rb.AddForce(ballInitialForce);

                // Активируем мяч
                ballIsActive = true;
            }
        }

        // Если мяч неактивен - следуем за платформой
        if (!ballIsActive && playerObject != null)
        {
            ballPosition.x = playerObject.transform.position.x;
            ballPosition.y = playerObject.transform.position.y + yOffset;
            transform.position = ballPosition;
        }

        // Проверка падения мяча за пределы экрана
        if (ballIsActive && transform.position.y < -60)
        {
            // Деактивируем мяч
            ballIsActive = false;

            // Возвращаем мяч на платформу
            ballPosition.x = playerObject.transform.position.x;
            ballPosition.y = playerObject.transform.position.y + yOffset;
            transform.position = ballPosition;

            // Отключаем физику и сбрасываем скорость
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.linearVelocity = Vector2.zero;

            // Отнимаем жизнь у игрока
            playerObject.SendMessage("TakeLife");
        }

        // Выход по Escape
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    /// <summary>
    /// Обработка столкновений с другими объектами
    /// </summary>
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Воспроизводим звук при столкновении, если мяч активен
        if (ballIsActive && hitSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hitSound);
        }
    }
}