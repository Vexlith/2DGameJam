using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public float speed = 200f;
    Vector2 movement;
    [SerializeField] private string nextLevel;
    public GameObject caughtMenu;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        movement = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        transform.Translate(movement * speed * Time.deltaTime);

    }
    private void OnTriggerEnter2D(UnityEngine.Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Caught");
            caughtMenu.SetActive(true);
            this.enabled = false;
        }

        if (collision.gameObject.CompareTag("LevelEnd"))
        {
            SceneManager.LoadScene(nextLevel);
        }
    } 
}
