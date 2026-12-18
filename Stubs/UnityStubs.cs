// Stand-ins for the parts of the Unity API that Assets/Scripts uses, so the
// project can compile on machines without Unity (CI, code analysis).
// Declarations only: nothing here runs. Unity never sees this file because it
// is outside Assets/. Used only when UnityManagedDir is not set.
// If a script starts using a new Unity member, add it here.

namespace UnityEngine
{
    public class Object
    {
        public string name { get; set; }
        public static void Destroy(Object obj) { }
        public static void Destroy(Object obj, float t) { }
        public static T Instantiate<T>(T original) where T : Object => original;
        public static T Instantiate<T>(T original, Transform parent) where T : Object => original;
        public static Object FindObjectOfType(System.Type type) => null;
        public static bool operator ==(Object a, Object b) => ReferenceEquals(a, b);
        public static bool operator !=(Object a, Object b) => !ReferenceEquals(a, b);
        public override bool Equals(object other) => ReferenceEquals(this, other);
        public override int GetHashCode() => base.GetHashCode();
    }

    public class ScriptableObject : Object { }

    public class Component : Object
    {
        public GameObject gameObject => null;
        public Transform transform => null;
        public T GetComponent<T>() => default;
    }

    public class Behaviour : Component
    {
        public bool enabled { get; set; }
    }

    public class MonoBehaviour : Behaviour { }

    public class GameObject : Object
    {
        public GameObject() { }
        public GameObject(string name) { }
        public Transform transform => null;
        public T AddComponent<T>() where T : Component => null;
        public T GetComponent<T>() => default;
        public void SetActive(bool value) { }
    }

    public class Transform : Component, System.Collections.IEnumerable
    {
        public Vector3 position { get; set; }
        public Vector3 localPosition { get; set; }
        public Vector3 localScale { get; set; }
        public Quaternion localRotation { get; set; }
        public Transform parent => null;
        public int childCount => 0;
        public void SetParent(Transform value) { }
        public System.Collections.IEnumerator GetEnumerator() => null;
    }

    public struct Vector2
    {
        public float x, y;
        public Vector2(float x, float y) { this.x = x; this.y = y; }
        public static implicit operator Vector3(Vector2 v) => new Vector3(v.x, v.y, 0);
        public static implicit operator Vector2(Vector3 v) => new Vector2(v.x, v.y);
    }

    public struct Vector3
    {
        public float x, y, z;
        public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public static Vector3 one => new Vector3(1, 1, 1);
        public static Vector3 Lerp(Vector3 a, Vector3 b, float t) => a;
        public static Vector3 operator +(Vector3 a, Vector3 b) => a;
        public static Vector3 operator *(Vector3 a, float d) => a;
        public static Vector3 operator /(Vector3 a, float d) => a;
    }

    public struct Vector3Int
    {
        public int x { get; set; }
        public int y { get; set; }
        public int z { get; set; }
        public Vector3Int(int x, int y, int z) { this.x = x; this.y = y; this.z = z; }
        public static Vector3Int zero => default;
        public static Vector3Int FloorToInt(Vector3 v) => default;
        public static Vector3Int operator +(Vector3Int a, Vector3Int b) => a;
        public static implicit operator Vector3(Vector3Int v) => new Vector3(v.x, v.y, v.z);
    }

    public struct Quaternion
    {
        public static Quaternion identity => default;
        public static Quaternion Euler(float x, float y, float z) => default;
        public static Vector3 operator *(Quaternion rotation, Vector3 point) => point;
    }

    public struct Color
    {
        public float r, g, b, a;
        public Color(float r, float g, float b, float a) { this.r = r; this.g = g; this.b = b; this.a = a; }
        public static Color red => new Color(1, 0, 0, 1);
        public static Color Lerp(Color a, Color b, float t) => a;
    }

    public struct LayerMask
    {
        public static implicit operator int(LayerMask mask) => 0;
    }

    public struct Ray { }

    public struct RaycastHit
    {
        public Vector3 point => default;
    }

    public class Camera : Behaviour
    {
        public Ray ScreenPointToRay(Vector3 pos) => default;
    }

    public class Sprite : Object { }

    public static class Physics
    {
        public static bool Raycast(Ray ray, out RaycastHit hitInfo, float maxDistance, int layerMask)
        {
            hitInfo = default;
            return false;
        }
    }

    public static class Input
    {
        public static Vector3 mousePosition => default;
        public static float GetAxis(string axisName) => 0;
        public static bool GetMouseButton(int button) => false;
        public static bool GetMouseButtonDown(int button) => false;
        public static bool GetMouseButtonUp(int button) => false;
    }

    public static class Gizmos
    {
        public static Color color { get; set; }
        public static void DrawCube(Vector3 center, Vector3 size) { }
    }

    public static class Time
    {
        public static float deltaTime => 0;
        public static float unscaledDeltaTime => 0;
    }

    public static class Mathf
    {
        public const float Infinity = float.PositiveInfinity;
    }

    public static class Random
    {
        public static float Range(float minInclusive, float maxInclusive) => minInclusive;
    }

    public static class Debug
    {
        public static void Log(object message) { }
        public static void LogError(object message) { }
    }

    public sealed class SerializeField : System.Attribute { }

    public sealed class RangeAttribute : System.Attribute
    {
        public RangeAttribute(float min, float max) { }
    }

    public sealed class CreateAssetMenuAttribute : System.Attribute
    {
        public string fileName { get; set; }
        public string menuName { get; set; }
        public int order { get; set; }
    }
}

namespace UnityEngine.Events
{
    public delegate void UnityAction();

    public class UnityEvent
    {
        public void AddListener(UnityAction call) { }
    }
}

namespace UnityEngine.EventSystems
{
    public class EventSystem : UnityEngine.MonoBehaviour
    {
        public static EventSystem current { get; set; }
        public bool IsPointerOverGameObject() => false;
    }

    public class PointerEventData { }

    public interface IPointerEnterHandler { void OnPointerEnter(PointerEventData eventData); }
    public interface IPointerExitHandler { void OnPointerExit(PointerEventData eventData); }
    public interface IPointerDownHandler { void OnPointerDown(PointerEventData eventData); }
}

namespace UnityEngine.UI
{
    public class Button : UnityEngine.MonoBehaviour
    {
        public UnityEngine.Events.UnityEvent onClick => null;
    }

    public class Image : UnityEngine.MonoBehaviour
    {
        public UnityEngine.Sprite sprite { get; set; }
        public UnityEngine.Color color { get; set; }
    }
}
