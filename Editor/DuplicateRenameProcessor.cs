using UnityEditor;
using System.IO;
using System.Text.RegularExpressions;

public class DuplicateRenameProcessor : AssetPostprocessor
{
    static void OnPostprocessAllAssets(
        string[] importedAssets,
        string[] deletedAssets,
        string[] movedAssets,
        string[] movedFromAssetPaths)
    {
        if (!DuplicateRenamePreferences.Enabled)
            return;

        foreach (var path in importedAssets)
        {
            if (path.EndsWith(".meta"))
                continue;

            string fileName = Path.GetFileNameWithoutExtension(path);

            // 必ず「スペース + 数字」をトリガーにする
            var spaceMatch = Regex.Match(fileName, @"^(.*) (\d+)$");
            if (!spaceMatch.Success)
                continue;

            string left = spaceMatch.Groups[1].Value;
            int trailingNumber = int.Parse(spaceMatch.Groups[2].Value);

            string baseName = left;
            int finalNumber = trailingNumber;

            // "name_02 1" → name_03
            var underscoreMatch = Regex.Match(left, @"^(.*)_(\d+)$");
            if (underscoreMatch.Success)
            {
                baseName = underscoreMatch.Groups[1].Value;
                finalNumber = int.Parse(underscoreMatch.Groups[2].Value) + 1;
            }

            int padding = DuplicateRenamePreferences.ZeroPadding;
            string numberStr = padding > 0
                ? finalNumber.ToString($"D{padding}")
                : finalNumber.ToString();

            string newName = $"{baseName}_{numberStr}";

            // 同名チェック（無限ループ防止）
            if (newName == fileName)
                continue;

            AssetDatabase.RenameAsset(path, newName);
        }
    }
}
