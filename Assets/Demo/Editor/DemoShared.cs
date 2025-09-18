using System;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEngine;

namespace Demo.Editor
{
    public static class DemoShared
    {
        private static readonly long CreatedAt = DateTime.Now.Ticks;
        private static int _lastId;

        static DemoShared()
        {
            Debug.Log($"[{CreatedAt}] construct");

            EditorApplication.quitting += () => Debug.Log($"[{CreatedAt}] quit");
            EditorApplication.playModeStateChanged += state => Debug.Log($"[{CreatedAt}] changed: {state}");
            CompilationPipeline.compilationFinished += _ => Debug.Log($"[{CreatedAt}] pre-reload");

            // ログは以下のようになる (時刻は揃い方が分かりやすいよう変更)
            // (Play)
            // [100000000000000000] construct
            // [100000000000000000] changed: EnteredPlayMode
            // (Stop)
            // [100000000000000000] changed: ExitingPlayMode
            // [100000000000000000] changed: EnteredEditMode
            // (スクリプト変更)
            // [100000000000000000] pre-reload
            // [200000000000000000] construct
            // (Play)
            // [200000000000000000] changed: ExitingEditMode
            // (ログがクリアされる)
            // [300000000000000000] construct
            // [300000000000000000] changed: EnteredPlayMode

            // つまり、以下のタイミングでDisposableを破棄すればOK
            // - playModeStateChanged(ExitingEditMode)
            // - compilationFinished
        }

        public static int GetId()
        {
            return ++_lastId;
        }
    }
}
