// using UnityEditor;
// using UnityEngine;
// using System.IO;
// using System.Collections.Generic;
// using System;
// using Newtonsoft;
// using Newtonsoft.Json.Linq;

// public static class EventImporter
// {
//     //[MenuItem("Tools/Import Events")]
//     public static void Import()
//     {
//         var json = File.ReadAllText("Assets/Ressources/events.json");

//         var rawList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<JObject>>(json);

//         var list = new List<RandomEventData>();

//         foreach (var obj in rawList)
//         {
//             var asset = ScriptableObject.CreateInstance<RandomEventData>();
//             Newtonsoft.Json.JsonConvert.PopulateObject(obj.ToString(), asset);
//             list.Add(asset);
//         }

//         var directoryPath = "Assets/Data/RandomEventData";
//         Directory.CreateDirectory(directoryPath);

//         foreach (var e in list)
//         {
//             var asset = ScriptableObject.CreateInstance<RandomEventData>();
//             asset.questionText = e.questionText;
//             asset.yesEffects = e.yesEffects;

//             var fileName = string.Concat(e.questionText.Split(Path.GetInvalidFileNameChars()));
//             AssetDatabase.CreateAsset(asset, $"{directoryPath}/{fileName}.asset");
//         }

//         AssetDatabase.SaveAssets();
//         AssetDatabase.Refresh();
//     }
// }