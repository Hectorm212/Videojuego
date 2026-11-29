using UnityEngine;
using Unity.Cinemachine; // Si usas Cinemachine 3.x

public class PlayerSpawner : MonoBehaviour
{
    public GameObject[] playerPrefabs;
    public Transform spawnPoint;

    [Header("Cinemachine")]
    public CinemachineCamera vcam; // Arrastra aquí tu CinemachineCamera

    void Start()
    {
        int index = PlayerPrefs.GetInt("PersonajeElegido", 0);
        index = Mathf.Clamp(index, 0, playerPrefabs.Length - 1);

        GameObject player = Instantiate(playerPrefabs[index], spawnPoint.position, spawnPoint.rotation);

        // Asignar el objetivo de seguimiento a la cámara
        if (vcam != null)
        {
            vcam.Follow = player.transform;
            // Si también necesitas que la cámara mire al jugador (para juegos 3D o de perspectiva)
            vcam.LookAt = player.transform;
        }
    }
}