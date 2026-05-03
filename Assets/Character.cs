using UnityEngine;

public class Character : MonoBehaviour
{
    [Header("Components")]
    public CharacterController controller;
    public Animator animator;

    [Header("Movement Settings")]
    public float walkSpeed = 5f;     
    public float runSpeed = 12f;      
    public float rotationSpeed = 20f;

    [Header("Animation Settings")]
    public float transitionSpeed = 0.1f; 

    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        Vector3 direction = new Vector3(x, 0f, z).normalized;

        if (direction.magnitude >= 0.1f)
        {
         
            bool isRunning = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            float currentSpeed = isRunning ? runSpeed : walkSpeed;

           
            controller.Move(direction * currentSpeed * Time.deltaTime);

            
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);

            
            float targetBlendValue = isRunning ? 10.0f : 5.0f;
            animator.SetFloat("Blend", targetBlendValue, transitionSpeed, Time.deltaTime);
        }
        else
        {
          
            animator.SetFloat("Blend", 0f, transitionSpeed, Time.deltaTime);
        }
    }
}