using PoseKnight.Editor.ArtBuilder.Assets;
using PoseKnight.Presentation.Audio;
using UnityEditor;
using UnityEngine;

namespace PoseKnight.Editor.ArtBuilder
{
    /// <summary>
    /// Chooses the recordings and sets their levels. They come from six packages with very different levels, so every
    /// recording is first brought to full scale when it is imported. The volumes here follow from measured loudness:
    /// blows are the loudest, then the arrows and spells, and clicks stay in the background.
    /// </summary>
    public static class StoreSounds
    {
        public static SoundSet Build()
        {
            SoundSet set = new AssetFolder(StoreArt.Root + "Resources")
                .Save(ScriptableObject.CreateInstance<SoundSet>(), "StoreSounds.asset");
            using var serialized = new SerializedObject(set);
            serialized.FindProperty("_menuMusic").objectReferenceValue = Music(StoreAssets.Sounds.MenuMusic);
            serialized.FindProperty("_runMusic").objectReferenceValue = Music(StoreAssets.Sounds.RunMusic);
            SerializedProperty entries = serialized.FindProperty("_entries");
            entries.ClearArray();
            Add(entries, SoundCue.Click, (StoreAssets.Sounds.Click, 0.6f));
            Add(entries, SoundCue.Swing, (StoreAssets.Sounds.Swing, 0.4f));
            Add(entries, SoundCue.SwordHit, (StoreAssets.Sounds.Clang, 0.45f), (StoreAssets.Sounds.Thud, 0.75f));
            Add(entries, SoundCue.ShieldUp, (StoreAssets.Sounds.Whoosh, 0.22f));
            Add(entries, SoundCue.ShieldHit, (StoreAssets.Sounds.Block, 0.63f));
            Add(entries, SoundCue.BowShot, (StoreAssets.Sounds.BowShot, 0.4f));
            Add(entries, SoundCue.ArrowHit, (StoreAssets.Sounds.ArrowHit, 0.32f));
            Add(entries, SoundCue.Bolt, (StoreAssets.Sounds.Spell, 0.17f));
            Add(entries, SoundCue.Hurt, (StoreAssets.Sounds.Punch, 1f), (StoreAssets.Sounds.Thud, 0.5f));
            Add(entries, SoundCue.RunOver, (StoreAssets.Sounds.Fall, 0.47f));
            Add(entries, SoundCue.Record, (StoreAssets.Sounds.Fanfare, 0.45f));
            Add(entries, SoundCue.LessonDone, (StoreAssets.Sounds.Bright, 0.2f));
            serialized.ApplyModifiedPropertiesWithoutUndo();
            return set;
        }

        private static void Add(SerializedProperty entries, SoundCue cue, params (StoreAsset Recording, float Volume)[] layers)
        {
            SerializedProperty entry = Append(entries);
            entry.FindPropertyRelative("Cue").enumValueIndex = (int)cue;
            SerializedProperty list = entry.FindPropertyRelative("Layers");
            list.ClearArray();
            foreach ((StoreAsset recording, float volume) in layers)
            {
                SerializedProperty layer = Append(list);
                layer.FindPropertyRelative("Clip").objectReferenceValue = Effect(recording);
                layer.FindPropertyRelative("Volume").floatValue = volume;
            }
        }

        private static SerializedProperty Append(SerializedProperty list)
        {
            list.arraySize++;
            return list.GetArrayElementAtIndex(list.arraySize - 1);
        }

        // Short, in one channel, at full scale and ready before it is needed.
        private static AudioClip Effect(StoreAsset recording)
        {
            return Import(recording, true, AudioClipLoadType.DecompressOnLoad, AudioCompressionFormat.ADPCM);
        }

        private static AudioClip Music(StoreAsset recording)
        {
            return Import(recording, false, AudioClipLoadType.Streaming, AudioCompressionFormat.Vorbis);
        }

        private static AudioClip Import(StoreAsset recording, bool isEffect, AudioClipLoadType load, AudioCompressionFormat format)
        {
            recording.Load<AudioClip>();
            var importer = (AudioImporter)AssetImporter.GetAtPath(recording.Path);
            AudioImporterSampleSettings settings = importer.defaultSampleSettings;
            if (importer.forceToMono != isEffect || settings.loadType != load || settings.compressionFormat != format)
            {
                importer.forceToMono = isEffect;
                settings.loadType = load;
                settings.compressionFormat = format;
                settings.quality = 0.7f;
                settings.preloadAudioData = isEffect;
                importer.defaultSampleSettings = settings;
                using (var serialized = new SerializedObject(importer))
                {
                    serialized.FindProperty("m_Normalize").boolValue = isEffect;
                    serialized.ApplyModifiedPropertiesWithoutUndo();
                }

                importer.SaveAndReimport();
            }

            return recording.Load<AudioClip>();
        }
    }
}
