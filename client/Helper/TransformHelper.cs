using UnityEngine;

public static class TransformHelper
{
    public static string GetPath(Transform transform)
    {
        if (transform == null)
            return string.Empty;

        string path = transform.name;

        while (transform.parent != null)
        {
            transform = transform.parent;
            path = transform.name + "/" + path;
        }

        return path;
    }
}