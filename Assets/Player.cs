using UnityEngine;

public class Player : MonoBehaviour
{

    public string playerName = "Bot";
    public int age = 25;
    public int characterLevel = 80;
    public float moveSpeed = 3.5f;
    public bool gameOver = true;
    public Rigidbody2D rb;

   public int currentHP = 100;

   private void Start()
   {
       TakeDamage(25);
   }

   private void TakeDamage(int damage)
   {
       currentHP -= damage;
   }


   private void Awake()
   {
       //GetPlayerInfo();
       Debug.Log("PLayer name is :" + playerName);
        Debug.Log("PLayer age is :" + age);
        Debug.Log("PLayer character Level  is :" + characterLevel);

    }

   //private void Start()
   //{
   //     GetPlayerInfo();
   //     Debug.Log("PLayer name is :" + playerName);
   //     Debug.Log("PLayer age is :" + age);
   //     Debug.Log("PLayer character Level  is :" + characterLevel);
   // }
    private void Update()
   {
       rb.linearVelocity = new Vector2(Input.GetAxis("Horizontal"), rb.linearVelocityY);
   }

    private void GetPlayerInfo()
    {
        Debug.Log("PLayer name is :" + playerName);
        Debug.Log("PLayer age is :" + age);
        Debug.Log("PLayer character Level  is :" + characterLevel);

    }



}
