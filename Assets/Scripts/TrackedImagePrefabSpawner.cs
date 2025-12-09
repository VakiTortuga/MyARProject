using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class TrackedImagePrefabSpawner : MonoBehaviour
{
    public ARTrackedImageManager imageManager;

    [Header("Prefabs")]
    public GameObject cubePrefab;
    public GameObject spherePrefab;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip spawnSound;

    [Header("Rotation")]
    public float rotationSpeed = 90f;

    private GameObject spawnedObject;
    private bool useCube = true;
    private ARTrackedImage currentImage;

    void OnEnable()
    {
        imageManager.trackedImagesChanged += OnImageChanged;
    }

    void OnDisable()
    {
        imageManager.trackedImagesChanged -= OnImageChanged;
    }

    void OnImageChanged(ARTrackedImagesChangedEventArgs args)
    {
        // Когда маркер появился (ПЕРВЫЙ РАЗ)
        foreach (var image in args.added)
        {
            currentImage = image;
            SpawnPrefab(image);
        }

        // Когда маркер обновился (ПРОСТО ОБНОВЛЯЕМ ПОЗИЦИЮ)
        foreach (var image in args.updated)
        {
            currentImage = image;

            // Если объект уже существует - просто обновляем его позицию
            if (spawnedObject != null)
            {
                Vector3 markerNormal = image.transform.up;
                spawnedObject.transform.position = image.transform.position + markerNormal * 0.05f;
                spawnedObject.SetActive(image.trackingState == TrackingState.Tracking);
            }
            else if (image.trackingState == TrackingState.Tracking)
            {
                // Если объекта нет (например, только что поменяли префаб) - создаем
                SpawnPrefab(image);
            }
        }

        // Когда маркер пропал
        foreach (var image in args.removed)
        {
            if (spawnedObject != null)
                Destroy(spawnedObject);
            spawnedObject = null;
            currentImage = null;
        }
    }

    void SpawnPrefab(ARTrackedImage image)
    {
        // Уничтожаем старый объект только если он существует
        if (spawnedObject != null)
            Destroy(spawnedObject);

        GameObject prefabToSpawn = useCube ? cubePrefab : spherePrefab;

        // Получаем нормаль маркера (перпендикуляр к поверхности)
        Vector3 markerNormal = image.transform.up; // Для ARFoundation это нормаль плоскости

        // Смещаем по нормали
        Vector3 spawnPosition = image.transform.position + markerNormal * 0.05f;

        spawnedObject = Instantiate(
            prefabToSpawn,
            spawnPosition,
            image.transform.rotation
        );

        spawnedObject.transform.SetParent(image.transform);

        // Звук появления (только при первом создании или смене)
        if (audioSource != null && spawnSound != null)
            audioSource.PlayOneShot(spawnSound);

        // Добавляем вращение
        var rotator = spawnedObject.GetComponent<RotateObject>();
        if (rotator == null)
        {
            rotator = spawnedObject.AddComponent<RotateObject>();
            rotator.speed = rotationSpeed;
        }
    }

    // Вызывается кнопкой UI
    public void SwitchPrefab()
    {
        useCube = !useCube;

        // Только при смене префаба создаем новый объект
        if (currentImage != null && currentImage.trackingState == TrackingState.Tracking)
        {
            SpawnPrefab(currentImage);
        }
    }
}