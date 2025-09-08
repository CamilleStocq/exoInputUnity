using UnityEngine;
using UnityEngine.InputSystem;

// !!!! pas de getComponent dans l'update()

[RequireComponent (typeof(Rigidbody))] // Le code à besoin d'un RigidBody, ca oblige à en mettre un dedans

public class InputMethode1Nul : MonoBehaviour
{
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return; // pour verifier qu'il y ai bien un clavier, si pas on arrete tout

        if (keyboard.downArrowKey.wasPressedThisFrame)// est ce qu'on vient de presser la touche ?
        {
            rb.useGravity = true; // si le bouton est pressé on active la gravitée
        }
    }
}
