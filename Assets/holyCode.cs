using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;
using KModkit;
using Rnd = UnityEngine.Random;
using AppendixSourceCode;

public class holyCode : MonoBehaviour
{
    [SerializeField] private KMBombInfo Bomb;
    [SerializeField] private KMAudio Audio;

    [SerializeField] private MeshRenderer BGRenderer;
    [SerializeField] private Text Code;
    [SerializeField] private KMSelectable CodeSelectable;
    [SerializeField] private KMSelectable Inventory;
    [SerializeField] private List<SpriteRenderer> InventoryItems;
    [SerializeField] private List<KMSelectable> InventoryItemSelectables;
    [SerializeField] private List<Sprite> ModIcons;
    [SerializeField] private Sprite SolveItemIcon;
    [SerializeField] private SpriteRenderer InventoryModName;
    [SerializeField] private List<Sprite> ModNameSprites;
    [SerializeField] private Sprite SolveModName;
    [SerializeField] private List<MeshRenderer> Hinges;
    [SerializeField] private SpriteRenderer BlackoutOverlay;
    [SerializeField] private GameObject Outside;
    [SerializeField] private GameObject Within;
    [SerializeField] private KMSelectable DoorSelectable;
    [SerializeField] private SpriteRenderer Door;
    [SerializeField] private SpriteRenderer DoorLabel;
    [SerializeField] private List<Sprite> DoorSprites;
    [SerializeField] private List<Sprite> DoorLabelSprites;
    [SerializeField] private List<KMSelectable> Arrows;
    [SerializeField] private List<SpriteRenderer> ArrowRenderers;
    [SerializeField] private List<Sprite> ArrowSprites;
    [SerializeField] private List<SpriteRenderer> SolveTexts;
    [SerializeField] private AudioClip SolveSound;
    [SerializeField] private AudioClip JumpSound;
    [SerializeField] private AudioClip GlitchSound;

    static int ModuleIdCounter = 1;
    int ModuleId;
    private bool ModuleSolved;

    string alpha = "ABCDEFGHIKLMNOPQRSTUVWXYZ"; // no J >:(
    string alphaJ = "ABCDEFGHIJKLMNOPQRSTUVWXYZ"; // J :D
    string hexAlpha = "0123456789ABCDEF";
    string hexXAlpha = "0123456789ABCDEFX";
    string[] colorNames = new string[26] { "Amber", "Blue", "Cyan", "Dandelion", "Emerald", "Forest", "Green", "Hazel", "Indigo", "Jade", "Black", "Lime", "Magenta", "Brown", "Orange", "Purple", "Quartz", "Red", "Rose", "Teal", "Ultramarine", "Vanilla", "White", "Xotic", "Yellow", "Azure" };
    Vector3 InvStart = new Vector3(0, 0.0153f, 0.1325f);
    Vector3 InvEnd = new Vector3(0, 0.0153f, 0.0657f);
    Color HingesStart = new Color(77 / 255f, 77 / 255f, 77 / 255f);
    Color InvisColor = new Color(0, 0, 0, 0);
    Vector3 CodeJumpPeak = new Vector3(0.7f, 0.7f, 0.7f);
    Vector3 CodeJumpSink = new Vector3(1.11f, 1.11f, 1.11f);
    Vector3 DoorInit = new Vector3(0.68f, 0.68f, 0.68f);
    Vector3 DoorEntered = new Vector3(1.7326f, 1.7326f, 1.7326f);

    List<string>[] HolyCodeExcerpts = new List<string>[2];
    List<string>[] VariableEncodings = { new List<string>(), new List<string>() };
    int[] ModuleItems = new int[4];
    int[] SourceModules = new int[2];
    string[] ModuleItemEncodings = new string[3];
    string[] ModuleItemEncodingsSubstrings = new string[2]; // What a variable name
    int[] KeyModuleItems = new int[2];
    int[] TuronCounts = new int[2];
    List<int> CorrectItems = new List<int> { };
    string[,] EncodingGrid = new string[5, 5] { { "", "", "", "", "" }, { "", "", "", "", "" }, { "", "", "", "", "" }, { "", "", "", "", "" }, { "", "", "", "", "" } };
    string OutlierModName;
    char correctDoor;

    List<string> CodeText = new List<string> { "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "" };
    bool invHL, itemHL, ready, animating, glitching, jumped;
    string doorOrder = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    int curDoor = 0;

    void Awake()
    {
        ModuleId = ModuleIdCounter++;
        for (int i = 0; i < 4; i++)
        {
            int j = i;
            InventoryItemSelectables[j].OnHighlight = delegate () { ItemHL(j); };
            InventoryItemSelectables[j].OnHighlightEnded = delegate () { ItemHLEnd(); };
            InventoryItemSelectables[j].OnInteract = delegate () { UseItem(j); return false; };
            if (j < 2)
            {
                Arrows[j].OnInteract = delegate () { CycleDoors(j); return false; };
                Arrows[j].OnHighlight = delegate () { ArrowRenderers[j].sprite = ArrowSprites[1]; };
                Arrows[j].OnHighlightEnded = delegate () { ArrowRenderers[j].sprite = ArrowSprites[0]; };
            }
        }
        Inventory.OnHighlight += delegate () { if (!glitching) { StopCoroutine("CloseInventory"); StartCoroutine("OpenInventory"); invHL = true; } };
        Inventory.OnHighlightEnded += delegate () { if (!itemHL) { invHL = false; StartCoroutine("CloseInventory"); } };
        CodeSelectable.OnInteract += delegate () { TryJump(); return false; };
        DoorSelectable.OnInteract += delegate () { if (!animating) StartCoroutine("EnterDoor"); return false; };
        /*
        foreach (KMSelectable object in keypad) {
            object.OnInteract += delegate () { keypadPress(object); return false; };
            }
        */

        //button.OnInteract += delegate () { buttonPress(); return false; };
    }

    void ItemHL(int i)
    {
        if (animating) return;
        itemHL = true;
        if (ModuleItems[i] != -1) InventoryModName.sprite = ModNameSprites[ModuleItems[i]];
        else InventoryModName.sprite = SolveModName;
        StartCoroutine("OpenInventory");
    }

    void ItemHLEnd()
    {
        itemHL = false;
        InventoryModName.sprite = null;
        StartCoroutine("CloseInventory");
    }

    void UseItem(int i)
    {
        if (ready || animating) return;
        InventoryItemSelectables[i].AddInteractionPunch();
        bool correct = CorrectItems.Contains(ModuleItems[i]);
        bool sourceUsed = ModuleItems[i] == SourceModules[0] || ModuleItems[i] == SourceModules[1];
        Log($"Used {ModName(ModuleItems[i])}, which is {(correct ? "correct!" : "incorrect. Strike!")}{(sourceUsed ? " The Source Module was used - fully resetting the module..." : "")}");
        if (correct)
        {
            StartCoroutine("UseCorrect", i);
        }
        else if (!sourceUsed)
        {
            StopCoroutine("FlashStrike");
            StartCoroutine("FlashStrike");
        }
        else
        {
            StopAllCoroutines();
            StartCoroutine("GlitchReset");
        }
    }

    void TryJump()
    {
        if (!ready || animating || jumped) return;
        CodeSelectable.AddInteractionPunch();
        StartCoroutine("Jump");
    }

    void CycleDoors(int d)
    {
        if (animating) return;
        Arrows[d].AddInteractionPunch();
        curDoor += d == 0 ? -1 : 1;
        curDoor %= 26;
        if (curDoor == -1) curDoor = 25;
        SetDoor();
    }

    void SetDoor()
    {
        int li = alphaJ.IndexOf(doorOrder[curDoor]);
        Door.sprite = DoorSprites[li];
        DoorLabel.sprite = DoorLabelSprites[li];
    }

    void Start()
    {
        foreach (MeshRenderer hinge in Hinges) hinge.material.color = HingesStart;
        for (int i = 0; i < 4; i++) InventoryItemSelectables[i].transform.Find("HL").gameObject.SetActive(false);
        ObtainEncodingGrid();
        ResetModule();
    }

    void ResetModule()
    {
        Outside.SetActive(true);
        Within.SetActive(false);
        GetComponent<KMSelectable>().UpdateChildrenProperly();
        Door.transform.localScale = DoorInit;
        ArrowRenderers[0].color = Color.white;
        ArrowRenderers[1].color = Color.white;
        DoorLabel.color = Color.white;
        CodeText = new List<string> { "", "", "", "", "", "", "", "", "", "", "", "", "", "", "", "" };
        CorrectItems = new List<int> { };
        HolyCodeExcerpts = new List<string>[2];
        VariableEncodings = new List<string>[] { new List<string>(), new List<string>() };
        InventoryModName.sprite = null;
        TuronCounts = new int[2];
        jumped = false;
        ready = false;
        animating = false;

        GenSourceMods();
        GenNonSourceModItems();
        FindCorrectItem();
        ObfuscateVars();

        Log($"Inventory: {ModuleItems.Select(x => ModName(x)).Join(", ")}.");
        Log($"The Source Module is {ModName(SourceModules[0])} (and the other module whose source code is in the Holy Code is {ModName(SourceModules[1])}).");
        Log($"{ModName(KeyModuleItems[0])}'s and {ModName(KeyModuleItems[1])}'s encodings' substrings ({ModuleItemEncodings[0]} → {ModuleItemEncodingsSubstrings[0]} and {ModuleItemEncodings[1]} → {ModuleItemEncodingsSubstrings[1]}) can be found as the Source Module's code excerpt's variables, making {OutlierModName} the Outlier Module.");
        Log($"{ModName(KeyModuleItems[0])} has {TuronCounts[0]} letter{(TuronCounts[0] == 1 ? "" : "s")} from the word \"TURRON\", and {ModName(KeyModuleItems[1])} has {TuronCounts[1]}. {(CorrectItems.Count == 2 ? "The totals are the same, so either of the two modules can be used." : $"{ModName(CorrectItems[0])} should be used as its total is greater.")}");
        FindCorrectDoor();

        for (int i = 0; i < 4; i++) InventoryItems[i].sprite = ModIcons[ModuleItems[i]];
        StartCoroutine("ScrollCode");
        StartCoroutine("AddRemoveSpaces");
    }

    void GenSourceMods()
    {
        for (int i = 0; i < 2; i++)
        {
            int modIdx = Rnd.Range(0, Appendix.excerpts.Count);
            if (i == 1) while (SourceModules[0] == modIdx) modIdx = Rnd.Range(0, Appendix.excerpts.Count);
            else ModuleItems[0] = modIdx;
            SourceModules[i] = modIdx;
            HolyCodeExcerpts[i] = Appendix.excerpts[SourceModules[i]].Select(x => x).ToList();
            HolyCodeExcerpts[i].Add("");
        }
    }

    void ObtainEncodingGrid()
    {
        string encountered = "";
        foreach (char c in Bomb.GetSerialNumber())
        {
            int cVal;
            string cStr = "";
            if (char.IsDigit(c))
            {
                cVal = (c - '0' + 3) % 4 + 1;
                cStr = cVal.ToString();
                while (encountered.Contains(cStr))
                {
                    cVal = cVal % 4 + 1;
                    cStr = cVal.ToString();
                }
            }
            else if (char.IsLetter(c))
            {
                cVal = (c - 'A' + 4) % 4;
                cStr = alpha[cVal].ToString();
                while (encountered.Contains(cStr))
                {
                    cVal = (cVal + 1) % 4;
                    cStr = alpha[cVal].ToString();
                }
            }
            encountered += cStr;
        }

        int next = 0;
        foreach (char c in encountered)
        {
            if (char.IsDigit(c))
            {
                int row = c - '0' - 1;
                for (int i = 0; i < 4; i++)
                {
                    if (EncodingGrid[row, i] == "")
                    {
                        EncodingGrid[row, i] = hexAlpha[next].ToString();
                        next++;
                        if (next == 16) break;
                    }
                }
            }
            else if (char.IsLetter(c))
            {
                int col = c - 'A';
                for (int i = 0; i < 4; i++)
                {
                    if (EncodingGrid[i, col] == "")
                    {
                        EncodingGrid[i, col] = hexAlpha[next].ToString();
                        next++;
                        if (next == 16) break;
                    }
                }
            }
            if (next == 16) break;
        }
        if (next < 16)
        {
            for (int i = 0; i < 4; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    if (EncodingGrid[i, j] == "")
                    {
                        EncodingGrid[i, j] = hexAlpha[next].ToString();
                        next++;
                    }
                }
            }
        }

        for (int i = 0; i < 4; i++) EncodingGrid[i, 4] = "X" + EncodingGrid[i, 3];
        for (int i = 0; i < 5; i++) EncodingGrid[4, i] = "X" + EncodingGrid[3, i];
        EncodingGrid[4, 4] = "XX";
        EncodingGrid[4, 3] = "X" + EncodingGrid[0, 0];

        Log($"The Encoding Grid:");
        for (int i = 0; i < 5; i++)
        {
            string row = "";
            for (int j = 0; j < 5; j++)
            {
                row += EncodingGrid[i, j];
                if (j < 4) row += new string(' ', -EncodingGrid[i, j].Length + 3);
            }
            Log(row);
        }
    }

    void GenNonSourceModItems()
    {
        for (int i = 1; i < 4; i++)
        {
            int modIdx = Rnd.Range(0, Appendix.supportedModules.Count);
            while (modIdx == SourceModules[1] || ModuleItems.Any(x => x == modIdx)) modIdx = Rnd.Range(0, Appendix.supportedModules.Count);
            ModuleItems[i] = modIdx;
            ModuleItemEncodings[i - 1] = EncodeName(ModName(modIdx));
        }
        for (int i = 0; i < 2; i++)
        {
            KeyModuleItems[i] = ModuleItems[i + 1];
            ModuleItemEncodingsSubstrings[i] = ConditionalRandomHexXString(ModuleItemEncodings[i], ModuleItemEncodings[i ^ 1], ModuleItemEncodings[2]);
        }

        if (ModuleItemEncodingsSubstrings[0] == "" || ModuleItemEncodingsSubstrings[1] == "") GenNonSourceModItems();
        else
        {
            OutlierModName = Appendix.supportedModules[ModuleItems[3]];
            ModuleItems = ModuleItems.Shuffle();
        }
    }

    void FindCorrectDoor()
    {
        int initX = alphaJ.IndexOf(OutlierModName.ToUpper().First()) + 1;
        int initY = alphaJ.IndexOf(OutlierModName.ToUpper().Last()) + 1;
        int x = initX;
        int y = initY;
        Log($"X and Y are initially equal to {x} and {y}.");

        x %= Appendix.varCounts[SourceModules[0]];
        string xVar = Appendix.varNames[SourceModules[0]][x];
        string th1 = x == 0 ? "st" : (x == 1 ? "nd" : (x == 2 ? "rd" : "th"));
        Log($"{initX} % {Appendix.varCounts[SourceModules[0]]} + 1 = {x + 1}. The {x + 1}{th1} variable within the Source Module's excerpt is {xVar}.");
        xVar = RemoveSpecial(xVar);

        y %= xVar.Length;
        string th2 = y == 0 ? "st" : (y == 1 ? "nd" : (y == 2 ? "rd" : "th"));
        correctDoor = xVar[y];
        Log($"{initY} % {xVar.Length} + 1 = {y + 1}. The {y + 1}{th2} letter of the obtained variable is {correctDoor}, making the door that should be entered within the Holy Code {DoorName(correctDoor)}.");
    }

    string EncodeName(string n)
    {
        n = RemoveSpecial(n);
        string e = "";
        foreach (char c in n)
        {
            int cVal = alpha.IndexOf(c);
            e += EncodingGrid[cVal / 5, cVal % 5];
        }
        return e;
    }

    void FindCorrectItem()
    {
        for (int i = 0; i < 2; i++)
        {
            foreach (char c in ModName(KeyModuleItems[i]))
            {
                if ("TURONturon".Contains(c)) TuronCounts[i] = TuronCounts[i] + 1;
            }
        }
        if (TuronCounts[0] > TuronCounts[1]) CorrectItems.Add(KeyModuleItems[0]);
        else if (TuronCounts[1] > TuronCounts[0]) CorrectItems.Add(KeyModuleItems[1]);
        else
        {
            CorrectItems.Add(KeyModuleItems[0]);
            CorrectItems.Add(KeyModuleItems[1]);
        }
    }

    void ObfuscateVars()
    {
        for (int i = 0; i < 2; i++)
        {
            for (int j = 0; j < Appendix.varCounts[SourceModules[i]]; j++) VariableEncodings[i].Add(ExclusiveRandomHexXString());
            if (i == 0)
            {
                int subIdx1 = Rnd.Range(0, VariableEncodings[0].Count);
                int subIdx2 = Rnd.Range(0, VariableEncodings[0].Count);
                while (subIdx2 == subIdx1) subIdx2 = Rnd.Range(0, VariableEncodings[0].Count);
                VariableEncodings[0][subIdx1] = ModuleItemEncodingsSubstrings[0];
                VariableEncodings[0][subIdx2] = ModuleItemEncodingsSubstrings[1];
            }
            for (int j = 0; j < HolyCodeExcerpts[i].Count; j++)
            {
                for (int k = 0; k < Appendix.varCounts[SourceModules[i]]; k++)
                {
                    if (HolyCodeExcerpts[i][j].Contains($"<v{k}>")) HolyCodeExcerpts[i][j] = HolyCodeExcerpts[i][j].Replace($"<v{k}>", VariableEncodings[i][k]);
                }
            }
        }
    }

    string CompletelyRandomHexXString()
    {
        string h = "";
        for (int i = 0; i < Rnd.Range(3, 6); i++) h += hexXAlpha.PickRandom();
        return h;
    }

    string ConditionalRandomHexXString(string inStr, string notInStr1, string notInStr2)
    {
        int m = Math.Min(inStr.Length, 6);
        int sl = Rnd.Range(3, m + 1);
        for (int a = 0; a < m; a++)
        {
            int l = (sl + a) % m;
            if (l < 3) l += 3;
            int i = Rnd.Range(0, inStr.Length - l + 1);
            for (int j = 0; j < inStr.Length - l + 1; j++)
            {
                int si = (i + j) % (inStr.Length - l + 1);
                string s = inStr.Substring(si, l);
                if (notInStr1.Contains(s) || notInStr1.Contains(s)) continue;
                return s;
            }
        }
        return "";
    }

    string ExclusiveRandomHexXString()
    {
        string s = CompletelyRandomHexXString();
        while (ModuleItemEncodings.Any(x => x.Contains(s))) s = CompletelyRandomHexXString();
        return s;
    }

    void InitWithin()
    {
        Outside.SetActive(false);
        Within.SetActive(true);
        GetComponent<KMSelectable>().UpdateChildrenProperly();
        doorOrder = doorOrder.ToList().Shuffle().Join("");
        curDoor = 0;
        SetDoor();
    }

    void Log(string arg)
    {
        Debug.Log($"[The Holy Code #{ModuleId}] {arg}");
    }

    string ModName(int idx)
    {
        return Appendix.supportedModules[idx];
    }

    string DoorName(char l)
    {
        return $"The {colorNames[l - 'A']} Door";
    }

    string RemoveSpecial(string s)
    {
        string special = "_-’ 0123456789";
        foreach (char c in special) s = s.Replace(c.ToString(), "");
        return s.ToUpper();
    }

    IEnumerator ScrollCode()
    {
        int el1 = HolyCodeExcerpts[0].Count;
        int el2 = HolyCodeExcerpts[1].Count;
        int i = 0;
        while (!ModuleSolved)
        {
            CodeText.RemoveAt(0);
            CodeText.Add(i < el1 ? HolyCodeExcerpts[0][i] : HolyCodeExcerpts[1][i - el1]);
            Code.text = CodeText.Join("\n");
            yield return new WaitForSeconds(1f);
            i++;
            i %= (el1 + el2);
        }
    }

    IEnumerator AddRemoveSpaces()
    {
        while (!ModuleSolved)
        {
            for (int t = 0; t < 2; t++)
            {
                for (int j = 0; j < CodeText.Count; j++)
                {
                    int k = Rnd.Range(-2, 3);
                    if (k < -1)
                    {
                        int idx = CodeText[j].IndexOf(" ");
                        CodeText[j] = (idx < 0) ? CodeText[j] : CodeText[j].Remove(idx, 1);
                    }
                    else if (k > 1 && CodeText[j].Length < 32) CodeText[j] = CodeText[j].Insert(Rnd.Range(0, CodeText[j].Length), " ");
                }
                Code.text = CodeText.Join("\n");
            }
            yield return new WaitForSeconds(1 / 3f);
        }
    }

    IEnumerator OpenInventory()
    {
        if (!jumped)
        {
            for (int i = 0; i < 4; i++) InventoryItemSelectables[i].transform.Find("HL").gameObject.SetActive(true);
            GetComponent<KMSelectable>().UpdateChildrenProperly();
            for (float t = 0; t < 1f; t += Time.deltaTime)
            {
                Inventory.transform.localPosition = Vector3.Lerp(Inventory.transform.localPosition, InvEnd, t / 2);
                yield return null;
            }
        }
    }

    IEnumerator CloseInventory()
    {
        if (!itemHL && !invHL)
        {
            yield return null;
            if (!itemHL && !invHL)
            {
                StopCoroutine("OpenInventory");
                for (int i = 0; i < 4; i++) InventoryItemSelectables[i].transform.Find("HL").gameObject.SetActive(false);
                for (float t = 0; t < 1f; t += Time.deltaTime)
                {
                    if (itemHL || invHL) break;
                    Inventory.transform.localPosition = Vector3.Lerp(Inventory.transform.localPosition, InvStart, t);
                    if (itemHL || invHL) break;
                    yield return null;
                }
            }
        }
    }

    IEnumerator UseCorrect(int i)
    {
        animating = true;
        InventoryModName.sprite = null;
        ModuleItems[i] = -1;
        for (float t = 0; t < 0.5f; t += Time.deltaTime)
        {
            InventoryItems[i].color = Color.Lerp(Color.white, new Color(1, 1, 1, 0), 2 * t);
            yield return null;
        }
        InventoryItems[i].sprite = SolveItemIcon;
        for (float t = 0; t < 0.5f; t += Time.deltaTime)
        {
            InventoryItems[i].color = Color.Lerp(new Color(1, 1, 1, 0), Color.white, 2 * t);
            yield return null;
        }
        ready = true;
        animating = false;
    }

    IEnumerator FlashStrike()
    {
        GetComponent<KMBombModule>().HandleStrike();
        for (float t = 0; t < 1/5f; t += Time.deltaTime)
        {
            foreach (MeshRenderer hinge in Hinges) hinge.material.color = Color.Lerp(HingesStart, Color.red, t * 5);
            yield return null;
        }
        yield return new WaitForSeconds(0.2f);
        for (float t = 0; t < 1f; t += Time.deltaTime)
        {
            foreach (MeshRenderer hinge in Hinges) hinge.material.color = Color.Lerp(Color.red, HingesStart, t);
            yield return null;
        }
    }

    IEnumerator Jump()
    {
        animating = true;
        jumped = true;
        Audio.PlaySoundAtTransform(JumpSound.name, transform);
        for (float t = 0; t < 4 / 9f; t += Time.deltaTime)
        {
            Code.gameObject.transform.localScale = Vector3.Lerp(Vector3.one, CodeJumpPeak, (float)Math.Sin(9 / 8f * t * Math.PI));
            yield return null;
        }
        for (float t = 0; t < 4 / 9f; t += Time.deltaTime)
        {
            Code.gameObject.transform.localScale = Vector3.Lerp(CodeJumpPeak, Vector3.one, 1 - (float)Math.Cos(9 / 8f * t * Math.PI));
            yield return null;
        }
        for (float t = 0; t < 1.5f; t += Time.deltaTime)
        {
            Code.gameObject.transform.localScale = Vector3.Lerp(Vector3.one, CodeJumpSink, t * 2 / 3f);
            BlackoutOverlay.color = Color.Lerp(InvisColor, Color.black, t * t * 4 / 9f);
            yield return null;
        }
        StopCoroutine("ScrollCode");
        StopCoroutine("AddRemoveSpaces");
        Code.gameObject.transform.localScale = Vector3.one;
        Code.text = "";
        yield return new WaitForSeconds(0.5f);
        InitWithin();
        for (float t = 0; t < 1.5f; t += Time.deltaTime)
        {
            BlackoutOverlay.color = Color.Lerp(Color.black, InvisColor, t * t * 4 / 9f);
            yield return null;
        }
        animating = false;
    }

    IEnumerator EnterDoor()
    {
        animating = true;
        for (float t = 0; t < 2 / 3f; t += Time.deltaTime)
        {
            Color fadeC = Color.Lerp(Color.white, InvisColor, t * 1.5f);
            ArrowRenderers[0].color = fadeC;
            ArrowRenderers[1].color = fadeC;
            DoorLabel.color = fadeC;
            yield return null;
        }
        for (float t = 0; t < 2.5f; t += Time.deltaTime)
        {
            Door.transform.localScale = Vector3.Lerp(DoorInit, DoorEntered, t * t * 0.16f);
            yield return null;
        }
        yield return new WaitForSeconds(1f);
        bool correct = doorOrder[curDoor] == correctDoor;
        Log($"Entered {DoorName(doorOrder[curDoor])}, which is {(correct ? "correct! Module Solved! :]" : "incorrect... resetting the module...")}");
        if (correct) StartCoroutine("SolveAnim");
        else StartCoroutine("GlitchReset");
    }

    IEnumerator SolveAnim()
    {
        Within.GetComponent<SpriteRenderer>().color = InvisColor;
        for (float t = 0; t < 1f; t += Time.deltaTime)
        {
            Door.color = Color.Lerp(Color.white, InvisColor, t);
            yield return null;
        }
        Audio.PlaySoundAtTransform(SolveSound.name, transform);

        yield return new WaitForSeconds(0.462f);
        SolveTexts[0].color = Color.white;
        yield return new WaitForSeconds(0.216f);
        SolveTexts[1].color = Color.white;
        yield return new WaitForSeconds(0.433f);
        SolveTexts[2].color = Color.white;
        yield return new WaitForSeconds(0.209f);
        SolveTexts[3].color = Color.white;
        yield return new WaitForSeconds(1.097f);

        SolveTexts[0].color = Color.green;
        yield return new WaitForSeconds(0.224f);
        SolveTexts[0].color = Color.white;
        SolveTexts[2].color = Color.green;
        yield return new WaitForSeconds(0.222f);
        SolveTexts[2].color = Color.white;
        SolveTexts[3].color = Color.green;
        yield return new WaitForSeconds(0.208f);
        SolveTexts[3].color = Color.white;
        SolveTexts[1].color = Color.green;
        yield return new WaitForSeconds(0.224f);
        SolveTexts[1].color = Color.white;
        SolveTexts[3].color = Color.green;
        yield return new WaitForSeconds(0.199f);
        SolveTexts[3].color = Color.white;
        SolveTexts[2].color = Color.green;
        yield return new WaitForSeconds(0.214f);
        SolveTexts[2].color = Color.white;
        SolveTexts[0].color = Color.green;
        yield return new WaitForSeconds(0.188f);

        SolveTexts[0].color = Color.white;
        SolveTexts[3].color = Color.green;
        yield return new WaitForSeconds(0.216f);
        SolveTexts[2].color = Color.green;
        yield return new WaitForSeconds(0.434f);
        StartCoroutine("FlashSolve");
        SolveTexts[1].color = Color.green;
        yield return new WaitForSeconds(0.209f);
        SolveTexts[0].color = Color.green;

        yield return null;
        StopAllCoroutines();
    }

    IEnumerator FlashSolve()
    {
        for (float t = 0; t < 0.209f; t += Time.deltaTime)
        {
            foreach (MeshRenderer hinge in Hinges) hinge.material.color = Color.Lerp(HingesStart, Color.green, t / 0.209f);
            yield return null;
        }
        GetComponent<KMBombModule>().HandlePass();
    }
    
    IEnumerator GlitchReset()
    {
        glitching = true;
        GetComponent<KMSelectable>().AddInteractionPunch(20);
        Audio.PlaySoundAtTransform(GlitchSound.name, transform);
        yield return new WaitForSeconds(GlitchSound.length);
        glitching = false;
        GetComponent<KMSelectable>().AddInteractionPunch(5);
        StartCoroutine("FlashStrike");
        ResetModule();
    }

#pragma warning disable 414
    private readonly string TwitchHelpMessage = @"Use <!{0} inventory> or <!{0} inv> to toggle between opening/closing the inventory. Use <!{0} cycle> with the inventory open to cycle through the items' names. Use <!{0} use 1/2/3/4> to use the 1st/2nd/3rd/4th item from the inventory. Use <!{0} jump> to jump into the Holy Code. Use <!{0} [COLOR]> to enter The [COLOR] Door within the Holy Code.";
#pragma warning restore 414

    IEnumerator ProcessTwitchCommand(string Command)
    {
		var commandArgs = Command.ToUpperInvariant().Split(new[] { " " }, StringSplitOptions.RemoveEmptyEntries);
        if (commandArgs.Length == 0) yield return "sendtochatmessage Invalid command!";
        else if (animating || glitching) yield return "sendtochatmessage Cannot perform a command right now!";
        else
        {
            switch (commandArgs[0])
            {
                case "INVENTORY":
                case "INV":
                    if (commandArgs.Length > 1 || jumped) yield return "sendtochatmessage Invalid command!";
                    else
                    {
                        yield return null;
                        invHL = !invHL;
                        StartCoroutine(invHL ? "OpenInventory" : "CloseInventory");
                        yield return new WaitForSeconds(0.85f);
                    }
                    break;
                case "CYCLE":
                    if (commandArgs.Length > 1 || jumped) yield return "sendtochatmessage Invalid command!";
                    else
                    {
                        if (!invHL) yield return "sendtochatmessage Cannot cycle with the inventory closed!";
                        else
                        {
                            yield return null;
                            foreach (KMSelectable item in InventoryItemSelectables)
                            {
                                item.OnHighlight();
                                yield return new WaitForSeconds(1f);
                                item.OnHighlightEnded();
                                yield return new WaitForSeconds(0.2f);
                            }
                        }
                    }
                    break;
                case "USE":
                    if (commandArgs.Length != 2 || jumped) yield return "sendtochatmessage Invalid command!";
                    else
                    {
                        string i = commandArgs[1];
                        if ("1234".Contains(i))
                        {
                            if (!invHL)
                            {
                                StartCoroutine("OpenInventory");
                                yield return new WaitForSeconds(1f);
                            }
                            yield return null;
                            InventoryItemSelectables["1234".IndexOf(i)].OnInteract();
                            yield return new WaitForSeconds(1f);
                        }
                        else yield return "sendtochatmessage Invalid item to use!";
                    }
                    break;
                case "JUMP":
                    if (commandArgs.Length > 1 || jumped || !ready) yield return "sendtochatmessage Invalid command!";
                    else
                    {
                        yield return null;
                        if (invHL || itemHL)
                        {
                            invHL = false;
                            itemHL = false;
                            StartCoroutine("CloseInventory");
                            yield return new WaitForSeconds(0.5f);
                        }
                        CodeSelectable.OnInteract();
                        yield return new WaitForSeconds(0.5f);
                    }
                    break;
                default:
                    if (!jumped || !colorNames.Any(c => c.ToUpper() == commandArgs[0])) yield return "sendtochatmessage Invalid command!";
                    else
                    {
                        yield return null;
                        char td = alphaJ[colorNames.IndexOf(c => c.ToUpper() == commandArgs[0])];
                        if (td == correctDoor) yield return "solve";
                        else yield return "strike";
                        Log(td.ToString());
                        while (doorOrder[curDoor] != td)
                        {
                            Arrows[1].OnInteract();
                            yield return new WaitForSeconds(0.1f);
                        }
                        DoorSelectable.OnInteract();
                        yield return new WaitForSeconds(0.5f);
                    }
                    break;
            }
        }
        yield return null;
    }

    IEnumerator TwitchHandleForcedSolve()
    {
        if (!ready)
        {
            if (!invHL) StartCoroutine("OpenInventory");
            InventoryItemSelectables[ModuleItems.IndexOf(i => i == CorrectItems[0])].OnInteract();
            while (!ready) yield return null;
        }
        if (!jumped)
        {
            invHL = false;
            itemHL = false;
            StartCoroutine("CloseInventory");
            CodeSelectable.OnInteract();
            yield return new WaitForSeconds(4f);
        }
        while (doorOrder[curDoor] != correctDoor)
        {
            Arrows[1].OnInteract();
            yield return new WaitForSeconds(0.05f);
        }
        DoorSelectable.OnInteract();
        yield return null;
    }
}
