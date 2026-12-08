using UnityEngine;

public static class ScreenBounds
{
    static Camera mainCamera;

    static Camera MainCam
    {
        get
        {
            if (mainCamera == null) mainCamera = Camera.main;
            return mainCamera;
        }
    }

    public static float Left => MainCam.transform.position.x - MainCam.orthographicSize * MainCam.aspect;
    public static float Right => MainCam.transform.position.x + MainCam.orthographicSize * MainCam.aspect;
    public static float Top => MainCam.transform.position.y + MainCam.orthographicSize;
    public static float Bottom => MainCam.transform.position.y - MainCam.orthographicSize;

    public static Vector3 Clamp(Vector3 pos, float margin = 0f)
    {
        pos.x = Mathf.Clamp(pos.x, Left + margin, Right - margin);
        pos.y = Mathf.Clamp(pos.y, Bottom + margin, Top - margin);
        return pos;
    }
}