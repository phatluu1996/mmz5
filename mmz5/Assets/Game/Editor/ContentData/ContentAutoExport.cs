using System.Linq;
using UnityEditor;

namespace MMZ5.EditorTools
{
    /// <summary>Rewrites the content file whenever a clip or an attack asset is saved, so the file always follows hand edits.</summary>
    public sealed class ContentAutoExport : AssetModificationProcessor
    {
        /// <summary>Called by Unity before it saves assets.</summary>
        /// <param name="paths">Assets about to be saved.</param>
        /// <returns>The same paths: nothing is held back.</returns>
        static string[] OnWillSaveAssets(string[] paths)
        {
            if (paths.Any(ContentStore.Covers))
            {
                // After the save, so the file is written from what was saved and only once per save.
                EditorApplication.delayCall -= ContentStore.ExportAll;
                EditorApplication.delayCall += ContentStore.ExportAll;
            }
            return paths;
        }
    }
}
