using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private CharacterController character_controller;
    private float downward_velocity;


    [SerializeField] float movement_speed = 5f;
    [SerializeField] float rotation_speed = 500f;
    [SerializeField] float gravity_multipier = 2f;
    [SerializeField] float Jump_force = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        character_controller = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        float move_amount = Mathf.Abs(horizontal) + Mathf.Abs(vertical);
        Vector3 velocity = new Vector3 (horizontal, 0f, vertical).normalized * movement_speed;
        character_controller.Move(velocity *  Time.deltaTime);

        if (character_controller.isGrounded)
        {
            downward_velocity = -2f;
            if (Input.GetButtonDown("Jump")) 
            {
                downward_velocity = Jump_force;
            }
        }

        else 
        {
            downward_velocity += Physics.gravity.y * gravity_multipier * Time.deltaTime;
        }

        velocity.y = downward_velocity; 

        if (move_amount > 0) 
        {
            var target_rotation =  transform.rotation = Quaternion.LookRotation(new Vector3(velocity.x, 0f, velocity.z));
            transform.rotation = Quaternion.RotateTowards(transform.rotation, target_rotation, rotation_speed * Time.deltaTime);
        }



       
    }
}
