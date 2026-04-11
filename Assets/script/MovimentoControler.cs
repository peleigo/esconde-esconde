using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;

public class MovimentoControler : NetworkBehaviour
{
    private CharacterController characterController;
    public float speed = 5f;
    public Animator Animator;
    public void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }
    public override void FixedUpdateNetwork()
    {
        if (HasStateAuthority)
        {
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");
            
            Vector3 direcao = new Vector3(horizontal, 0, vertical);
            if (direcao.magnitude > 0.1f)
            {
                characterController.Move(transform.forward * vertical * speed * Runner.DeltaTime);
                float rotationspeed = speed * 10;
                transform.Rotate(new Vector3(0,horizontal * speed * rotationspeed * Runner.DeltaTime, 0));
                #region 1° animacao
                ////Movimento do personagem
                //characterController.Move(direcao * speed * Runner.DeltaTime);
                ////rotacao do personagem
                //transform.rotation = Quaternion.LookRotation(direcao);
                #endregion
                Animator.SetBool("pode andar", true);
            }
            else
            {
                Animator.SetBool("pode andar",false);
            }
        }
    }
}
