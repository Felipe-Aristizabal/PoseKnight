# Third-party notices

PoseKnight itself is under the [MIT licence](LICENSE). It stands on the work of the people below, and their work keeps
its own terms. The credits page of the game shows the same list. A test keeps both in step.

## In this repository

| Work | By | Terms | Where it is, and what was changed |
|---|---|---|---|
| [RTMPose](https://github.com/open-mmlab/mmpose/tree/main/projects/rtmpose) | OpenMMLab | [Apache License 2.0](game/Assets/_PoseKnight/NeuralNetworks/LICENSE-Apache-2.0.txt) | [pose.onnx](game/Assets/_PoseKnight/NeuralNetworks/pose.onnx). The small model for 256 × 192 pictures. The graph now also prepares the picture and finds the peaks. The weights are unchanged. |
| [MediaPipe Selfie Segmentation](https://huggingface.co/onnx-community/mediapipe_selfie_segmentation) | Google | [Apache License 2.0](game/Assets/_PoseKnight/NeuralNetworks/LICENSE-Apache-2.0.txt) | [silhouette.onnx](game/Assets/_PoseKnight/NeuralNetworks/silhouette.onnx). Input and output have new names. The weights are unchanged. |
| [Grenze Gotisch](https://github.com/Omnibus-Type/Grenze-Gotisch) | The Grenze Gotisch Project Authors | [SIL Open Font License 1.1](game/Assets/_PoseKnight/Art/UI/Fonts/GrenzeGotisch-OFL.txt) | [Fonts](game/Assets/_PoseKnight/Art/UI/Fonts). Unchanged, next to the font atlas that Unity makes from it. |
| [Grenze](https://github.com/Omnibus-Type/Grenze) | The Grenze Project Authors | [SIL Open Font License 1.1](game/Assets/_PoseKnight/Art/UI/Fonts/Grenze-OFL.txt) | The same. |
| [Photographs of Queenie Newall and William Dod, 1908](https://commons.wikimedia.org/wiki/Category:Archery_at_the_1908_Summer_Olympics) | British Olympic Association | Public domain | Two [test pictures](game/Assets/_PoseKnight/Tests/PlayMode/Fixtures), cropped to the shape of a webcam picture. They are from the official report of the Olympic Games of 1908. |
| [Colours after the Codex Manesse](https://commons.wikimedia.org/wiki/File:Codex_Manesse_149v_Wolfram_von_Eschenbach.jpg) | Zürich, about 1300 | Public domain | The colours in [DESIGN.md](DESIGN.md). No picture of the book is in the repository. |
| [TextMesh Pro](https://docs.unity3d.com/Packages/com.unity.ugui@2.0) | Unity Technologies | [Unity Companion License](https://unity.com/legal/licenses/unity-companion-license) | The settings and shaders in [Plugins](game/Assets/Plugins), which Unity copies into every project with text. |

## Fetched by the Package Manager of Unity

| Work | By | Terms | Used for |
|---|---|---|---|
| [PrimeTween](https://github.com/KyryloKuzyk/PrimeTween) | Kyrylo Kuzyk | [PrimeTween License](https://github.com/KyryloKuzyk/PrimeTween/blob/main/license.md) | Every movement of the interface and the hits |
| [VContainer](https://github.com/hadashiA/VContainer) | hadashiA | MIT | Putting the game together in one place |
| [UI Particle](https://github.com/mob-sakai/ParticleEffectForUGUI) | mob-sakai | MIT | Flecks of gold and scraps of cloth on the pages |
| [Hierarchy Decorator](https://github.com/WooshiiDev/HierarchyDecorator) | Damian Slocombe | MIT | The headings that keep the scene in order |
| [Unity 6.3 LTS](https://unity.com) and its packages | Unity Technologies | [Unity Terms](https://unity.com/legal/terms-of-service), [Unity Companion License](https://unity.com/legal/licenses/unity-companion-license) | Engine, rendering, input, languages, running the networks, tests |

## From the Unity Asset Store

Free, under the [Standard Unity Asset Store EULA](https://unity.com/legal/as-terms). These terms do not allow a public copy, so the files are not in this repository.
[This page](game/Assets/ThirdParty/README.md) explains how to get them. The finished game contains them.

| Package | By | Used for |
|---|---|---|
| [RPG Hero PBR HP Polyart](https://assetstore.unity.com/packages/slug/121480) | Dungeon Mason | Characters and weapons |
| [RPG Tiny Hero Duo PBR Polyart](https://assetstore.unity.com/packages/slug/225148) | Dungeon Mason | Characters and weapons |
| [Mini Legion Grunt PBR HP Polyart](https://assetstore.unity.com/packages/slug/98187) | Dungeon Mason | Characters and weapons |
| [Mini Legion Lich PBR HP Polyart](https://assetstore.unity.com/packages/slug/91497) | Dungeon Mason | Characters and weapons |
| [RPG Monster Partners PBR Polyart](https://assetstore.unity.com/packages/slug/168251) | Dungeon Mason | Characters and weapons |
| [Human Archer Animations FREE](https://assetstore.unity.com/packages/slug/335880) | Kevin Iglesias | Characters and weapons |
| [RPG Tiny Fantasy Forest PBR](https://assetstore.unity.com/packages/slug/309458) | Dungeon Mason | Forest and effects |
| [Low Poly Nature: Essentials](https://assetstore.unity.com/packages/slug/266763) | Vertex Rage Studio | Forest and effects |
| [Fantasy Soundtrack Pack Free for all](https://assetstore.unity.com/packages/slug/207566) | SGDZ Interactive | Music |
| [RPG Essentials Sound Effects - FREE!](https://assetstore.unity.com/packages/slug/227708) | leohpaz | Sound effects |
| [Bow and Hammer Sound Effects](https://assetstore.unity.com/packages/slug/163948) | MGWSoundDesign | Sound effects |
| [Casual Jingles - 022420](https://assetstore.unity.com/packages/slug/163758) | GWriterStudio | Sound effects |
| [FREE CASUAL PACK SFX](https://assetstore.unity.com/packages/slug/197054) | mk.matheusklein | Sound effects |
| [Free UI Click Sound Pack](https://assetstore.unity.com/packages/slug/244644) | SwishSwoosh | Sound effects |

## Used by the study

Nothing of this is in the repository. The study downloads it and publishes only its measurements and the small network
that it trains, [gesture.onnx](game/Assets/_PoseKnight/NeuralNetworks/gesture.onnx).

| Work | By | Terms | Used for |
|---|---|---|---|
| [UTD-MHAD](https://personal.utdallas.edu/~kehtar/UTD-MHAD.html) | Chen, Jafari and Kehtarnavaz | Used for research only | Training and comparing |
| [HMDB51](https://serre.lab.brown.edu/hmdb51.html) | Kuehne, Jhuang, Garrote, Poggio and Serre | CC BY 4.0 | Training and comparing |
| [UCF101](https://www.crcv.ucf.edu/research/data-sets/ucf101/) | Soomro, Zamir and Shah | Used for research only | The final test on unseen videos |
| [COCO](https://cocodataset.org) | COCO Consortium | CC BY 4.0 for the labels, the terms of Flickr for the pictures | Measuring the pose models |
| [RTMPose](https://github.com/open-mmlab/mmpose/tree/main/projects/rtmpose), tiny and medium | OpenMMLab | Apache License 2.0 | Comparing pose models |
| [BlazePose](https://huggingface.co/unity/inference-engine-blaze-pose) and [MediaPipe](https://ai.google.dev/edge/mediapipe/solutions/vision/pose_landmarker) | Google | Apache License 2.0 | Comparing pose models |
| [MoveNet](https://www.tensorflow.org/hub/tutorials/movenet) | Google | Apache License 2.0 | Comparing pose models |
| [S3D trained on Kinetics-400](https://github.com/pytorch/vision) | PyTorch team | BSD 3-Clause | The network that learns from pixels |
| [PyTorch](https://github.com/pytorch/pytorch) | PyTorch Contributors | BSD 3-Clause | Training |
| [ONNX Runtime](https://github.com/microsoft/onnxruntime) | Microsoft | MIT | Running networks outside of Unity |
| [OpenCV](https://github.com/opencv/opencv) | OpenCV team | Apache License 2.0 | Reading videos and changing pictures |
| [scikit-learn](https://github.com/scikit-learn/scikit-learn) | scikit-learn developers | BSD 3-Clause | Splitting the data |
