using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InstructionManager : MonoBehaviour
{
    public TextMeshProUGUI[] instructions; // Array for instruction texts
    //public RawImage instructionImage;     // Image display
    public RawImage[] instructionImages;   // Array for instruction images
    private int currentIndex = 0;         // Current instruction index

    void Start()
    {
        UpdateInstruction();
    }

    public void NextInstruction()
    {
        if (currentIndex < instructions.Length - 1)
        {
            instructions[currentIndex].gameObject.SetActive(false); // Hide current instruction
            instructionImages[currentIndex].gameObject.SetActive(false); 
            currentIndex++;
            UpdateInstruction();
        }
    }

    private void UpdateInstruction()
    {
        instructions[currentIndex].gameObject.SetActive(true);      // Show next instruction
        instructionImages[currentIndex].gameObject.SetActive(true); // Show next image
        //instructionImage = instructionImages[currentIndex]; // Update image
    }
}

