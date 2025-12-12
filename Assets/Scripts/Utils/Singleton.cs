using UnityEngine;

/// <summary>
/// Sahneye manuel olarak yerleştirilmesi gereken basit ve performanslı bir Singleton yapısı.
/// </summary>
/// <typeparam name="T">Singleton yapılacak MonoBehaviour sınıfı</typeparam>
public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
    // Instance'a public olarak sadece okunabilir erişim sağlanır,
    // atama işlemi ise sadece bu sınıf içerisinden (private) yapılabilir.
    public static T Instance { get; private set; }

    protected virtual void Awake()
    {
        // Henüz bir instance atanmamışsa, bu objeyi instance olarak ata.
        if (Instance == null)
        {
            Instance = this as T;
            // İsteğe bağlı: Sahneler arasında yok olmamasını sağlamak için.
            // DontDestroyOnLoad(gameObject);
        }
        // Eğer bir instance zaten varsa ve bu obje o instance değilse, bu objeyi yok et.
        else if (Instance != this)
        {
            Debug.LogError($"'{typeof(T)}' tipinde ikinci bir Singleton objesi bulundu. '{gameObject.name}' objesi yok ediliyor.");
            Destroy(gameObject);
        }
    }
}