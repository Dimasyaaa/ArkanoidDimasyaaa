using UnityEngine;
using System.Collections;

public class BlockScript : MonoBehaviour
{
    [Header("Настройки блока")]
    public int hitsToKill = 1;      // Количество ударов для уничтожения
    public int points = 10;         // Очки за уничтожение

    private int numberOfHits;       // Текущее количество полученных ударов

    void Start()
    {
        // Инициализируем счетчик ударов
        numberOfHits = 0;
    }

    /// <summary>
    /// Обработка столкновения с мячом
    /// </summary>
    void OnCollisionEnter2D(Collision2D collision)
    {
        // Проверяем, что столкновение произошло с мячом
        if (collision.gameObject.tag == "Ball")
        {
            // Увеличиваем счетчик ударов
            numberOfHits++;

            // Если количество ударов достигло нужного, уничтожаем блок
            if (numberOfHits == hitsToKill)
            {
                // Находим игрока (платформу)
                GameObject player = GameObject.FindGameObjectWithTag("Player");

                // Отправляем очки игроку
                if (player != null)
                {
                    player.SendMessage("AddPoints", points);
                }

                // Уничтожаем блок
                Destroy(gameObject);
            }
        }
    }
}