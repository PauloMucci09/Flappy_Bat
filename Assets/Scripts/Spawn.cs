using UnityEngine;

public class Spawn : MonoBehaviour
{
    public GameObject obstaclePrefab;//Obstaculo que vai ser spawnado
    public float spawnInterval = 2f;//Intervalo entre cada spawn 
    public Vector3 spawnPosition = new Vector3(14f, -2f, 0f);//Posição onde vai ser spawnado
    private float timer;//Contador do intervalo 

    public float MaximoY = -0.1f;//Valor máximo do eixo Y para o spawn 
    public float MinimoY = -3f;

    

    private void Update()
    {
        if (PlayerController.instance.gameStarted && !GameOver.instance.IsGameOver)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                SpawnObstacle();//Método logo abaixo
                timer = spawnInterval;//Reseta o contador 

            }
        }

    }
    void SpawnObstacle()
    {
        spawnPosition.y = Random.Range(MinimoY, MaximoY);//Spawnando Aleatório no Y
        Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);//Instancia o obstáculo 
    }


}
