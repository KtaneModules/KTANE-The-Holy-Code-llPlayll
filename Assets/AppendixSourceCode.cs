using System.Collections.Generic;

namespace AppendixSourceCode
{
    public class Appendix
    {
        public static readonly List<string> supportedModules = new List<string> { "ENA Cipher", "Pip-Nado", "Synapse Cipher", "Stroop’s Test", "Quantum Passwords", "Starmessage", "RGB Chess", "Cornflower Cipher", "Simon Subdivides", "Off-White Cipher", "Bamboozling Button", "Decolour Flash", "Ultimate Team", "XO", "Inselectables", "Mystic Maze" };
        public static readonly List<List<string>> excerpts = new List<List<string>>
        {
            new List<string> // ENA Cipher
            {
                "string <v0> = \"\";",
                "for (int <v1> = 0; <v1> < <v2>.Length; <v1> += 3)",
                "{",
                "    string <v3> = <v2>.Substring(<v1>, 3);",
                "    int[] <v4> = <v3>.Select(<v5> => <v6>.IndexOf(<v5>) / 5).ToArray();",
                "    int[] <v7> = <v3>.Select(<v5> => <v6>.IndexOf(<v5>) % 5).ToArray();",
                "    int <v8> = <v7>.Min();",
                "    int <v9> = <v7>.Max();",
                "    int <v10> = <v9> - <v8>;",
                "    <v7> = <v7>.Select(<v5> => (<v8> + <v10> - <v5> + <v8>) % 5).ToArray();",
                "    for (int <v11> = 0; <v11> < 3; <v11>++)",
                "    {",
                "        <v0> += <v6>[(5 * <v4>[<v11>] + <v7>[<v11>]) % 26];",
                "    }",
                "}",
                "return <v0>;"
            },
            new List<string> // Pip-Nado
            {
                "<v0> = false;",
                "int <v1> = int.Parse(<v2>[0].ToString() + <v2>[1].ToString() + <v2>[2].ToString());",
                "if (<v1> == <v3>)",
                "{",
                "    StartCoroutine(solveStuff());",
                "}",
                "else",
                "{",
                "    string <v4> = \"Expected \" + <v3>.ToString() + \", but inputted \" + <v1>.ToString() + \".\";",
                "    strikeMessage(<v4>);",
                "}"
            },
            new List<string> // Synapse Cipher
            {
                "var <v0> = \"\";",
                "for (var <v1> = 0; <v1> < <v2>.Length; <v1>++)",
                "{",
                "    var <v3> = (<v4>.IndexOf(<v5>[1][<v1>]) - <v4>.IndexOf(<v5>[2][p]) + 26) % 26;",
                "    <v0> += <v4>[(<v4>.IndexOf(<v6>[<v1>]) + <v3>) % 26];",
                "}",
                "<v6> = <v0>;"
            },
            new List<string> // Stroop’s Test
            {
                "while (true)",
                "{",
                "    var <v0> = rnd.Range(0, <v1>.Length);",
                "    var <v2> = rnd.Range(0, <v1>.Length);",
                "    if (<v3>.Count > 20 && <v4>.Count > 20)",
                "    {",
                "        for (var <v5> = 0; <v5> < 10; <v5>++)",
                "        {",
                "            <v3>.RemoveAt(<v5>);",
                "            <v4>.RemoveAt(<v5>);",
                "        }",
                "    }",
                "    if (<v3>.Count >= 1 && <v4>.Count >= 1)",
                "    {",
                "        <v6> = true;",
                "        while (<v3>.Last() == <v0> && <v4>.Last() == <v2>)",
                "        {",
                "            <v0> = rnd.Range(0, <v1>.Length);",
                "            <v2> = rnd.Range(0, <v1>.Length);",
                "        }",
                "    }",
                "    <v3>.Add(<v0>);",
                "    <v4>.Add(<v2>);",
                "    <v7>.text = <v8>[<v0>];",
                "    <v7>.color = <v1>[<v2>];",
                "    yield return new WaitForSeconds(1.55f);",
                "}"
            },
            new List<string> // Quantum Passwords
            {
                "for (int <v0> = 0; <v0> < 2; <v0>++)",
                "{",
                "    int[] <v1> = new int[2];",
                "    <v1>[<v0>] = rnd.Range(1, <v2>[<v0>].Count());",
                "    if (<v1>[0] == <v1>[1])",
                "    {",
                "        while (<v1>[0] == <v1>[1])",
                "        {",
                "            <v1>[<v0>] = rnd.Range(1, <v2>[<v0>].Count());",
                "        }",
                "    }",
                "    <v2>[<v0>] = shiftingText(<v2>[<v0>], <v1>[<v0>]);",
                "}"
            },
            new List<string> // Starmessage
            {
                "int <v0> = rnd.Range(0, <v1>.Count());",
                "<v2> = <v1>[<v0>];",
                "<v3> = <v4>[<v0>, <v5>.GetSerialNumberNumbers().Last()];",
                "string <v6> = string.Empty;",
                "var <v7> = new List<int>() { 0, 1, 2, 3 };",
                "<v7>.Shuffle();",
                "for (int <v8> = 0; <v8> < 4; <v8>++)",
                "{",
                "    <v6> += <v2>[<v7>[<v8>]];",
                "}"
            },
            new List<string> // RGB Chess
            {
                "for (int <v0> = 0; <v0> < <v1>; <v0>++)",
                "{",
                "    <v2> = Rnd.Range(0, 6).ToString() + Rnd.Range(0, 6).ToString();",
                "    while (<v3>.Contains(<v2>))",
                "    {",
                "        <v2> = Rnd.Range(0, 6).ToString() + Rnd.Range(0, 6).ToString();",
                "    }",
                "    <v3>.Add(<v2>);",
                "    <v4> = Rnd.Range(0, 2).ToString() + Rnd.Range(0, 2).ToString() + Rnd.Range(0, 2).ToString();",
                "    while (<v4> == \"000\")",
                "    {",
                "        <v4> = Rnd.Range(0, 2).ToString() + Rnd.Range(0, 2).ToString() + Rnd.Range(0, 2).ToString();",
                "    }",
                "    <v5>.Add(<v4>);",
                "    <v6>.Add(<v7>[Rnd.Range(0, 5)].ToString());",
                "}"
            },
            new List<string> // Cornflower Cipher
            {
                "var <v0> = new int[(<v1>.Length * 3 + 1) / 2];",
                "for (int <v2> = 0; <v2> < <v1>.Length; <v2>++)",
                "    for (var <v3> = 0; <v3> < 6; <v3>++)",
                "        if (<v4>[<v1>[<v2>] - 'A'][<v3>])",
                "            <v0>[(<v3> % 3 + 3 * <v2>) / 2] |= 1 << ((<v3> % 3 + 3 * <v2>) % 2) * 2 + <v3> / 3;",
                "var <v5> = sequencing(<v6>.Substring(0, 4));",
                "var <v7> = sequencing(<v6>.Substring(4));",
                "var <v8> = (<v9>[0] ? (<v6> + \"ABCDEFGHIJKLMNOP\") : \"ABCDEFGHIJKLMNOP\".Except(<v6>).Concat(<v6>)).Distinct().Where(<v10> => <v10> <= 'P').Join(\"\");",
                "<v11> = <v0>.Select(<v12> => <v8>[<v5>[<v12> % 4] + 4 * <v7>[<v12> / 4]]).Join(\"\");"
            },
            new List<string> // Simon Subdivides
            {
                "int <v0> = Random.Range(0, 4);",
                "int <v1> = ((<v2> + 1) * 4) + <v0>;",
                "<v3>[0].Add(<v4>[<v2> + 1, <v0>]);",
                "<v3>[1].Add(<v5>[(<v6> + <v7>) % 5, <v3>[0][<v8>], <v3>[0][<v8> + 2]]);",
                "if (<v9>[<v2> + 1][<v0>])",
                "{",
                "    int <v10> = Random.Range(0, 4);",
                "    <v3>[0].Add(<v4>[<v1> + 1, <v10>]);",
                "    <v3>[1].Add(<v5>[(<v6> + <v7>) % 5, <v3>[0][<v8>], <v3>[0][<v8> + 3]]);",
                "    <v11>[0].Add(((<v1> + 1) * 4) + <v10>);",
                "    <v11>[1].Add(<v4>[<v1> + 1, <v10>]);",
                "    <v8> += 2;",
                "}",
                "else",
                "{",
                "    <v11>[0].Add(<v1>);",
                "    <v11>[1].Add(<v4>[<v2> + 1, <v0>]);",
                "    <v8>++;",
                "}"
            },
            new List<string> // Off-White Cipher
            {
                "int <v0> = Array.IndexOf(<v1>, <v2>) % 5;",
                "int <v3> = Array.IndexOf(<v1>, <v2>) / 5;",
                "int <v4> = Array.IndexOf(<v1>, <v5>) % 5;",
                "int <v6> = Array.IndexOf(<v1>, <v5>) / 5;",
                "int <v7> = Mod(<v4> - <v0>, 5);",
                "int <v8> = Mod(<v6> - <v3>, 5);",
                "int <v9> = (<v4> + <v7>) % 5;",
                "int <v10> = (<v6> + <v8>) % 5;",
                "char <v11> = <v1>[5 * <v10> + <v9>];"
            },
            new List<string> // Bamboozling Button
            {
                "<v0>[0] = <v1>[<v2>[0]][<v2>[5] - <v2>[3]] + <v1>[14 - <v2>[0]][<v2>[6] - <v2>[4]];",
                "<v0>[1] = <v1>[<v2>[1]][<v2>[7]] + <v1>[<v2>[2]][<v2>[8]];",
                "if (<v2>[10] == 1)",
                "{",
                "    int <v3> = <v0>[0];",
                "    <v0>[0] = <v0>[1];",
                "    <v0>[1] = <v3>;",
                "}",
                "switch (<v2>[9])",
                "{",
                "    case 0:",
                "        <v0>[0] = (<v0>[0] + 20) % 10;",
                "        <v0>[1] = (<v0>[1] + 20) % 10;",
                "        break;",
                "    case 1:",
                "        <v0>[0] = ((<v0>[0] + 27) % 9) + 3;",
                "        <v0>[1] = ((<v0>[1] + 27) % 9) + 3;",
                "        break;",
                "    case 2:",
                "        <v0>[0] = (((2 * <v0>[0]) + 54) % 9) + 3;",
                "        <v0>[1] = (((2 * <v0>[1]) + 54) % 9) + 3;",
                "        break;",
                "}"
            },
            new List<string> // Decolour Flash
            {
                "var <v0> = <v1>.Where(<v2> => !<v3>.Any(<v4> => <v4>.Neighbors.Contains(<v2>))).PickRandom();",
                "<v5>.Add(<v0>);",
                "<v1>.Remove(<v0>);",
                "var <v6> = <v1>.Where(<v2> => <v0>.Neighbors.Contains(<v2>)).PickRandom();",
                "<v5>.Add(<v6>);",
                "<v1>.Remove(<v6>);",
                "var <v7> = <v1>.Where(<v2> => <v0>.Neighbors.Contains(<v2>) && <v6>.Neighbors.Contains(<v2>)).PickRandom();",
                "<v5>.Add(<v7>);",
                "<v8>.AddRange(<v5>);"
            },
            new List<string> // Ultimate Team
            {
                "var <v0> = ScoringSystem.<v1>(<v2>.GetSerialNumber());",
                "var <v3> = new[] { \"Easy\", \"Medium\", \"Hard\", \"VeryHard\" };",
                "for (var <v4> = 0; <v4> < 6; <v4>++)",
                "    foreach (var <v5> in <v6>[<v4>])",
                "        <v0>[<v4>] += <v7>[<v5>].ExpertDifficulty == \"Extreme\" ? 4 : Array.IndexOf(<v3>, <v7>[<v5>].ExpertDifficulty) + 1;",
                "for (var <v4> = 0; <v4> < 6; <v4>++)",
                "    for (var <v5> = 0; <v5> < <v7>.Count; <v5>++)",
                "        if (<v7>[<v5>] != null && (",
                "            <v8>[<v4>] == <v7>[<v5>].ExpertDifficulty ||",
                "            (<v8>[<v4>] == \"VeryHard/Extreme\" && (<v7>[<v5>].ExpertDifficulty == \"VeryHard\" || <v7>[<v5>].ExpertDifficulty == \"Extreme\"))))",
                "            <v0>[<v4>]++;",
                "<v0> = ScoringSystem.modifyingScores(<v2>, <v7>, <v9>, <v0>, <v10>.ToArray());"
            },
            new List<string> // XO
            {
                "<v0> = <v1>[UnityEngine.Random.Range(0, <v1>.Count)];",
                "int <v2> = <v3>.IndexOf(<v4>.GetSerialNumber()[3]) - <v4>.GetSerialNumberNumbers().Sum();",
                "while (<v2> < 0) <v2> += 26;",
                "<v5> = <v3>.Substring(<v2>, 27 - <v2>) + <v3>.Substring(0, <v2>);",
                "<v5> = <v5>.Substring(14, 13) + <v5>.Substring(0, 14);",
                "<v6>.Shuffle();",
                "for (int <v7> = 0; <v7> < 6; <v7>++) {",
                "    <v8>.Shuffle();",
                "    int <v9> = 0;",
                "    int <v10> = <v5>.IndexOf(<v0>[<v7>]) / 3, <v11> = <v5>.IndexOf(<v0>[<v7>]) % 3;",
                "    while (!IterateBoards(<v10>, <v12>[<v11>], <v9>)) <v9>++;",
                "}"
            },
            new List<string> // Inselectables
            {
                "for (int <v0> = 0; <v0> < 7;)",
                "{",
                "    int <v1> = Rnd.Range(0, 26);",
                "    if (!<v2>.Contains(<v1>))",
                "    {",
                "        if (<v0> < 3)",
                "        {",
                "            <v2>.Add(<v1>);",
                "            <v0>++;",
                "        }",
                "        else if (!<v2>.Contains(<v1>) && !<v3>.Contains(<v1>))",
                "        {",
                "            <v3>.Add(<v1>);",
                "            <v0>++;",
                "        }",
                "    }",
                "}"
            },
            new List<string> // Mystic Maze
            {
                "string <v0> = <v1>.GetSerialNumber();",
                "List<int> <v2> = new List<int>();",
                "foreach (var <v3> in <v0>)",
                "    <v2>.Add((<v3> >= '0' && <v3> <= '9') ? (<v3> - '0') : (<v3> - 'A' + 1));",
                "for (int <v4> = 0; <v5>.Count < 19; <v4>++)",
                "{",
                "    <v6> += <v2>[<v4> % 6];",
                "    for (; <v6> > 'Z';)",
                "        <v6> -= 26;",
                "    while (<v5>.Contains((char)<v6>))",
                "    {",
                "        <v6> += 1;",
                "        for (; <v6> > 'Z';)",
                "            <v6> -= 26;",
                "    }",
                "    <v5>.Add((char)<v6>);",
                "}"
            }
        };
        public static readonly List<int> varCounts = new List<int> { 12, 5, 7, 9, 3, 9, 8, 13, 12, 12, 4, 9, 11, 13, 4, 7 };
        public static readonly List<List<string>> varNames = new List<List<string>>
        {
            new List<string> { "output", "i", "word", "currentSet", "row", "x", "key", "col", "cMin", "cMax", "cRange", "j" },
            new List<string> { "countdownTimer", "finalNumber", "dispNumbers", "calculatedNumber", "strike" },
            new List<string> { "finalEncrypted", "p", "word", "offsetCurLetter", "keyC", "superPositionKW", "encrypted" },
            new List<string> { "textIx", "colors", "colorIx", "wordList", "colorList", "i", "isActivated", "screenText", "colorNames" },
            new List<string> { "i", "shiftValue", "selectedWords", },
            new List<string> { "ix", "wordList", "selectedWord", "selectedValue", "digitTable", "Bomb", "modified", "shuffleThing", "i" },
            new List<string> { "i", "genPieceAmount", "randomPosition", "randomPositions", "randomColor", "randomColors", "randomPieces", "pieceShortNames" },
            new List<string> { "brailleNibbles", "word", "i", "dot", "brailleDots", "colSeq", "kw3", "rowSeq", "polybius", "bits", "ch", "encrypted", "nibble" },
            new List<string> { "s", "t", "r", "sequences", "arrange", "grids", "gridselect", "subnum", "i", "split", "u", "flashseq" },
            new List<string> { "aX", "_orphanage", "a", "aY", "bX", "b", "bY", "xChange", "yChange", "cX", "cY", "c" },
            new List<string> { "answerKey", "table", "randomiser", "temp", },
            new List<string> { "rndHex", "hexes", "h", "_goals", "g", "_startPos", "rndHex2", "rndHex3", "_currentPos" },
            new List<string> { "scores", "baseScores", "Bomb", "ixes", "expIx", "modIx", "expertProficiencies", "virtualBomb", "currExpertPrefDiffs", "realBomb", "experts" },
            new List<string> { "answer", "wordBank", "snKey", "alphabet", "Bomb", "moduleKey", "boardPool", "i", "backupBoardPool", "pointer", "currentPosition", "currentPiece", "pieces" },
            new List<string> { "i", "temp", "chosenLetters", "decoyLetters", },
            new List<string> { "serialNo", "bomb", "mappingIndex", "c", "i", "MappedLetters", "initialLetter" },
        };
    }
}