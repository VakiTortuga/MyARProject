using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class TouchPlaceOnPlane : MonoBehaviour
{
    [Header("References")]
    public ARRaycastManager raycastManager;
    public GameObject tracePrefab;

    [Header("Settings")]
    public float lifeTime = 2f;

    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Update()
    {
#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            TryPlace(Input.mousePosition);
        }
#else
    if (Input.touchCount > 0)
    {
        Touch touch = Input.GetTouch(0);
        if (touch.phase == TouchPhase.Began)
            TryPlace(touch.position);
    }
#endif
    }

    void TryPlace(Vector2 screenPos)
    {
        if (raycastManager.Raycast(screenPos, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;
            GameObject obj = Instantiate(tracePrefab, hitPose.position, hitPose.rotation);
            Destroy(obj, lifeTime);
        }
    }

}
