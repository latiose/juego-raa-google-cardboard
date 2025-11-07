using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DialogueEditor;

public class TextDialogueTwoOptions : MonoBehaviour
{
    public string NPC1Tag;
    public NPCConversation NPC1ConversationBefore, NPC1ConversationAfter;
    private bool selectUp, selectDown = false;
    private float verticalAxis;

    void Update()
    {
        if ((ConversationManager.Instance != null) && (ConversationManager.Instance.IsConversationActive))
        {
            verticalAxis = Input.GetAxis("Vertical");
            if (!selectUp && verticalAxis > 0)
            {
                selectUp = true;
                selectDown = false;
                ConversationManager.Instance.SelectPreviousOption();
            }
            else if (!selectDown && verticalAxis < 0)
            {
                selectDown = true;
                selectUp = false;
                ConversationManager.Instance.SelectNextOption();
            }
            else if (Input.GetAxis("Fire1") == 1)
            {
                selectUp = selectDown = false;
                ConversationManager.Instance.PressSelectedOption();
            }
        }
    }

    void OnTriggerEnter(Collider collider)
    {
        bool fusibleColocado = PlayerPrefs.GetInt("FusibleColocado", 0) == 1;

        if (collider.gameObject.CompareTag(NPC1Tag))
        {
            if (fusibleColocado)
                ConversationManager.Instance.StartConversation(NPC1ConversationAfter);
            else
                ConversationManager.Instance.StartConversation(NPC1ConversationBefore);
        }

       
    }

    void OnTriggerExit(Collider collider)
    {
        if (collider.gameObject.CompareTag(NPC1Tag))
        {
            ConversationManager.Instance.EndConversation();
        }
    }
}
