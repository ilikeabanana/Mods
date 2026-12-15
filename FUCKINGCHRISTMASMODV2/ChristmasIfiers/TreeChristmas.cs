using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FUCKINGCHRISTMASMOD.ChristmasIfiers
{
    public class TreeChristmas
    {
        public static void Init()
        {
            MaterialSwapper.OnFinish += ReplaceAllTrees;
        }
        private static void ReplaceAllTrees()
        {
            if (!ModConfig.ChristmasTrees.Value) return;
            List<GameObject> trees = new List<GameObject>();
            GameObject[] allObjects = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var obj in allObjects)
            {
                string lower = obj.name.ToLower();
                if (lower.Contains("tree"))
                {
                    if (lower.Contains("christmas")) continue;
                    if (lower.Contains("street")) continue;
                    if (lower.Contains("hungry")) continue;
                    if (lower.Contains("area")) continue;
                    if (lower.Contains("leaves")) continue;

                    if (obj.GetComponent<BloodFiller>()) continue;

                    if (obj.name == "Trees" && (obj.transform.parent && obj.transform.parent.gameObject.name == "LimboSkybox"))
                    {
                        ReplaceLimboTrees(obj);
                    }
                    else
                    {
                        if (lower.Contains("trees")) continue; //trees prob means a collection lol
                        trees.Add(ReplaceTree(obj));
                    }

                }
            }

            List<Vector3> points = new List<Vector3>();
            foreach (GameObject tree in trees)
            {

                Transform star = tree.transform.Find("Star");
                if (star) points.Add(star.position);
            }

            if (points.Count < 2) return;

            SortByNearest(points);

            LineRenderer christmasLights = GameObject.Instantiate(Plugin.ChristmasLights, Vector3.zero, Quaternion.identity).GetComponent<LineRenderer>();
            christmasLights.useWorldSpace = true;
            christmasLights.loop = false;
            christmasLights.positionCount = points.Count;
            christmasLights.SetPositions(points.ToArray());
        }

        private static void SortByNearest(List<Vector3> points)
        {
            int start = 0;
            for (int i = 1; i < points.Count; i++)
            {
                if (points[i].x < points[start].x) start = i;
            }
            (points[0], points[start]) = (points[start], points[0]);

            // each point is followed by the closest one not used yet
            for (int i = 0; i < points.Count - 2; i++)
            {
                int nearest = i + 1;
                for (int j = i + 2; j < points.Count; j++)
                {
                    if ((points[j] - points[i]).sqrMagnitude < (points[nearest] - points[i]).sqrMagnitude)
                        nearest = j;
                }
                (points[i + 1], points[nearest]) = (points[nearest], points[i + 1]);
            }
        }

        public static void ReplaceLimboTrees(GameObject parent)
        {
            var children = new List<Transform>();
            foreach (Transform t in parent.transform)
                children.Add(t);

            foreach (Transform original in children)
            {
                GameObject christmas = Object.Instantiate(Plugin.christmasTree, original.position, Plugin.christmasTree.transform.rotation, parent.transform);
                christmas.transform.localScale = Vector3.one * 0.2f;
                Object.Destroy(original.gameObject);
            }
        }

        public static GameObject ReplaceTree(GameObject tree)
        {
            Transform original = tree.transform;
            GameObject christmas = Object.Instantiate(Plugin.christmasTree, original.position, original.rotation);
            christmas.transform.parent = original.parent;
            //christmas.transform.localScale = original.localScale;

            Object.Destroy(tree);

            return christmas;
        }
    }
}