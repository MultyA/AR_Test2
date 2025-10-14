using UnityEngine;

public class ModelBehaviour : MonoBehaviour
{
    public void ActivateGameObject(GameObject obj)  //public porque se volverá a utilizar. ActivateGameObjet es el nombre que le doy, y lo otro es lo que creo con su nombre
    {
        obj.SetActive(true);
    }
    
    public void DeactivateGameObject(GameObject obj)
    {
        obj.SetActive(false);
    }

    public void SetRandomColor(GameObject obj)
    {
        obj.GetComponent<MeshRenderer>().material.color = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
    }

    public void RotateGameObject(GameObject obj)
    {
        obj.transform.Rotate(Vector3.up, 5);
    }
}
