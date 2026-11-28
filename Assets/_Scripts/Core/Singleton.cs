using UnityEngine;

namespace DependencyInjection
{
    public class Singleton<T> : MonoBehaviour where T : Component
    {
        protected static T instance;
        public static bool HasInstance => instance != null;
        public static T TryGetInstance() => HasInstance ? instance : null;
        public static T Current => instance;


        public static T Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindAnyObjectByType<T>();

                    if (instance == null)
                    {
                        GameObject obj = new()
                        {
                            name = typeof(T).Name + "AutoCreated"
                        };

                        instance = obj.AddComponent<T>();
                    }
                }

                return instance;
            }
        }


        protected virtual void Awake() => InitializeSingleton();


        protected virtual void InitializeSingleton()
        {
            if (!Application.isPlaying)
                return;

            if (TryGetInstance() == null)
            {
                instance = this as T;
                DontDestroyOnLoad(gameObject);
                return;
            }

            if (TryGetInstance() != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this as T;
        }
    }
}
