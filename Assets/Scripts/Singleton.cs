namespace Utils
{
    public abstract class Singleton<T> where T : Singleton<T>, new()
    {
        private static T _instance = default(T);
        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new T();
                    _instance.OnInit();
                }
                return _instance;
            }
        }

        protected virtual void OnInit()
        {

        }

        public virtual void Init()
        {

        }
    }
}
