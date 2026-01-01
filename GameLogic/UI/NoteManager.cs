using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NoteManager : MonoBehaviour
{
    [TextArea]
    public string NoteTitle;
    [TextArea(15, 20)]
    public string NoteText;
    [TextArea]
    public string NoteSignature;
    
    public TMP_Text NoteTitleText;
    public TMP_Text NoteBodyText;
    public TMP_Text NoteSignatureText;

    public bool NoteActive;

    public void FillNote()
    {
        NoteTitleText.text = NoteTitle;
        NoteBodyText.text = NoteText;
        NoteSignatureText.text = NoteSignature;
    }
}
