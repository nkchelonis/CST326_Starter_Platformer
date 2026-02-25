using System.Collections.Generic;
using TMPro;
using Unity.Mathematics.Geometry;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

/*
 * This script is responsible for reading a level layout from a text file and constructing the level
 * in a Unity scene by instantiating block GameObjects. The level file should be placed in the
 * Resources folder, and each line in the file represents a row of blocks.
 *
 * WHAT YOU NEED TO DO:
 * 1. In the for loop that iterates over each character (i.e. letter) in the current row, determine
 *    which type of block to create based on the letter (e.g., use 'R' for rock, 'B' for brick, etc.).
 *
 * 2. Instantiate the correct prefab (rockPrefab, brickPrefab, questionBoxPrefab, stonePrefab) corresponding
 *    to the letter.
 *
 * 3. Calculate the position for the new block GameObject using the current row and column index.
 *    - You will likely need to maintain a separate column counter as you iterate through the characters.
 *
 * 4. Set the instantiated block’s parent to 'environmentRoot' to keep the hierarchy organized.
 *
 * ADDITIONAL NOTES:
 * - The level reloads when the player presses the 'R' key, which clears all blocks under levelRoot
 *   and then re-parses the level file.
 * - Ensure that the level file's name (without the extension) matches the 'filename' variable.
 *
 * By completing these TODOs, you will enable the level parser to dynamically create and position
 * the blocks based on the level file data.
 */


public class LevelParser : MonoBehaviour
{
    public TextAsset levelFile;
    public Transform levelRoot;

    [Header("Prefabs")]
    public GameObject rockPrefab;
    public GameObject brickPrefab;
    public GameObject questionBoxPrefab;
    public GameObject stonePrefab;
    public GameObject waterPrefab;
    public GameObject goalPrefab;
    public GameObject mushroomPrefab;

    public Camera rayCamera;
    public TextMeshProUGUI coinsText;

    //private int _coins = 0;
    private float _cameraSpeed = 5f;
        
    void Start()
    {
        LoadLevel();
    }

    void Update()
    {
        if (Keyboard.current.rKey.wasPressedThisFrame)
            ReloadLevel();

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            Ray screenRay = rayCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            bool screenRayHit = Physics.Raycast(screenRay, out RaycastHit onHit);
            //Debug.DrawRay(screenRay.origin, screenRay.direction, Color.rebeccaPurple);
            if (screenRayHit)
            {
                string collisionName = onHit.collider.gameObject.name;
                //Debug.Log("Hit: " + collisionName);
               /* if (collisionName == "Question Block(Clone)")
                {
                    _coins++; 
                    coinsText.text = "  x" + _coins;
                } */

                if (collisionName == "Stone(Clone)" || collisionName == "Brick(Clone)" || collisionName == "Rock(Clone)")
                {
                    Destroy(onHit.collider.gameObject);
                }
                
            }
            
        }

        //camera scroll left and right w/ arrow keys
        if (Keyboard.current.rightArrowKey.isPressed)
        {
            Vector3 newCameraPosition = new Vector3(rayCamera.transform.position.x+(_cameraSpeed*Time.deltaTime), rayCamera.transform.position.y, rayCamera.transform.position.z);
            newCameraPosition.x = Mathf.Clamp(newCameraPosition.x, 21, 208);
            rayCamera.transform.position = newCameraPosition;
        }
        else if (Keyboard.current.leftArrowKey.isPressed)
        {
            Vector3 newCameraPosition = new Vector3(rayCamera.transform.position.x-(_cameraSpeed*Time.deltaTime), rayCamera.transform.position.y, rayCamera.transform.position.z);
            newCameraPosition.x = Mathf.Clamp(newCameraPosition.x, 21, 208);
            rayCamera.transform.position = newCameraPosition;
        }
    }

    void LoadLevel()
    {
        // Push lines onto a stack so we can pop bottom-up rows. This is easy to reason
        //  about, but an index-based loop over the string array is faster.
        Stack<string> levelRows = new Stack<string>();

        foreach (string line in levelFile.text.Split('\n'))
            levelRows.Push(line);

        int row = 0;
        while (levelRows.Count > 0)
        {
            string rowString = levelRows.Pop();
            char[] rowChars = rowString.ToCharArray();
            
            for (var columnIndex = 0; columnIndex < rowChars.Length; columnIndex++)
            {
                var currentChar = rowChars[columnIndex];

                // Instantiate a new GameObject that matches the type specified by the character
                // Position the new GameObject at the appropriate location by using row and column

                Vector3 newPosition = new Vector3(columnIndex + .5f, row + .5f, 0);
                if (currentChar == 'x')
                {
                     Transform rockInstance = Instantiate(rockPrefab, levelRoot).transform;
                     rockInstance.position = newPosition;
                }
                else if (currentChar == 'b')
                {
                    
                    Transform brickInstance = Instantiate(brickPrefab, levelRoot).transform;
                    brickInstance.position = newPosition;
                }
                else if (currentChar == '?')
                {
                    Transform questionInstance = Instantiate(questionBoxPrefab, levelRoot).transform;
                    questionInstance.position = newPosition;
                }
                else if (currentChar == 's')
                {
                    Transform stoneInstance = Instantiate(stonePrefab, levelRoot).transform;
                    stoneInstance.position = newPosition;
                }
                else if (currentChar == 'w')
                {
                    Transform waterInstance = Instantiate(waterPrefab, levelRoot).transform;
                    waterInstance.position = newPosition;
                }
                else if (currentChar == 'g')
                {
                    Transform goalInstance = Instantiate(goalPrefab, levelRoot).transform;
                    goalInstance.position = newPosition;
                }
                else if (currentChar == 'm')
                {
                    Transform mushroomInstance = Instantiate(mushroomPrefab, levelRoot).transform;
                    newPosition.y -= .5f;
                    mushroomInstance.position = newPosition;
                }
                

            }

            row++;
        }
    }

    // --------------------------------------------------------------------------
    void ReloadLevel()
    {
        foreach (Transform child in levelRoot)
           Destroy(child.gameObject);
        
        LoadLevel();
    }
}



