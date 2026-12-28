# PoseKnight

![A knight runs down a forest road and shoots a flying enemy. On the banner beside him the player is painted as a knight with golden arms who draws a bow.](docs/images/run.gif)

*The game as it runs. Two photographs of archers from 1908 stand in for the webcam. The jump from one to the other looks
like a stroke for a moment, so the sword flashes before the bow comes.*

**A knight runs down a road full of enemies, and your arms are the controller.** Swing an arm and he strikes. Raise both
forearms and he lifts his shield. Draw a bow that is not there and he shoots. An ordinary webcam watches, three small
neural networks understand, and no picture ever leaves your computer.

Behind the game is a study: which network sees a player best, which kind of training makes the best controller, and
where it still fails. Everything was trained and measured on one laptop with free tools, and every number of the study
comes from a [result file](vision/reports/metrics) in this repository.

[Play it](#play-it) · [How it works](#how-a-picture-becomes-a-stroke-of-the-sword) · [The study](#the-study) ·
[The game](#the-game) · [Build it yourself](#build-it-yourself) · [Credits and licences](#credits-and-licences)

## Play it

1. Download `PoseKnight-Windows.zip` from the [releases](../../releases), unpack it and start `PoseKnight.exe`.
2. Press **Turn on** under the banner. The camera stays off until you do.
3. Stand about two metres away, with your head and both hands in the picture and the light in front of you.

| You | The knight | It stops | Without a camera |
| :--- | :--- | :--- | :--- |
| swing an arm | strikes with the sword | the raider, who runs at you | <kbd>J</kbd> or <kbd>←</kbd> |
| raise both forearms in front of your chest | lifts the shield | the bolt of the mage | <kbd>K</kbd> or <kbd>↓</kbd> |
| stretch one arm and pull the other hand to your chin | shoots with the bow | the flyer | <kbd>L</kbd> or <kbd>→</kbd> |

You have three lives. A combo of 5, 10 or 20 multiplies the points by two, three or four, and the lozenges of the frame
turn to gold with it. The road gets faster for two minutes. After every run you are granted a coat of arms that shows how
you fought. The game speaks English and Spanish.

## How a picture becomes a stroke of the sword

```mermaid
%%{init: {"theme": "base", "themeVariables": {"primaryColor": "#F2ECDC", "primaryTextColor": "#1D130E", "primaryBorderColor": "#1D130E", "lineColor": "#85898A"}}}%%
flowchart LR
    camera["Webcam<br>30 pictures a second"] --> pose["Pose network<br>finds the arms"]
    pose --> window["Path of 7 points<br>in the last 1.3 s"]
    window --> gesture["Gesture network<br>sword, shield, bow<br>or nothing?"]
    gesture --> trigger["Trigger<br>sure twice in a row"]
    trigger --> knight["The knight"]
    classDef trained fill:#C4381F,color:#F2ECDC,stroke:#1D130E
    class gesture trained
```

- **The pose network** is RTMPose small, ready-made. It finds the nose, shoulders, elbows and wrists in every picture.
- **The path** of these seven points is measured from the middle of the shoulders and in widths of the shoulders. So it
  does not matter where you stand, how far away or how tall you are.
- **The gesture network** is the one that this project trains. It has 68,803 weights in 418 kB. That is enough, because
  the seeing is already done. It looks back in time and never waits for what comes next.
- **The trigger** turns probabilities into moves. It needs two sure answers in a row, and an arm has to come to rest
  before it can strike again.
- **All of this takes time, and the game knows it.** It judges a stroke by the moment you moved, not by the moment it
  understood you.

A third network cuts the player out of the picture. The banner beside the road shows you painted in four tones, in a
closed helm and with golden arms. It never shows your room.

## The study

No public collection shows people who fight invisible monsters in front of a webcam. So the study borrows movements that
look alike from three collections of videos: baseball and tennis swings and sword scenes for the sword, crossed forearms
for the shield, archers for the bow, and people who wave, clap, drink, box or play the violin for everything the game
must *not* react to. [One table](vision/configs/labels.toml) decides what counts as what.

<!-- table: collections -->
| Collection | What is in it | Clips | People or films | Minutes | Sword | Shield | Bow | Used for |
| :--- | :--- | ---: | ---: | ---: | ---: | ---: | ---: | :--- |
| UTD-MHAD | students in a laboratory | 734 | 8 | 41 | 160 | 32 | 0 | training and tests |
| HMDB51 | scenes from films | 2,777 | 607 | 150 | 484 | 0 | 105 | training and tests |
| UCF101 | videos from the web | 986 | 25 | 122 | 162 | 0 | 135 | only the final test |
<!-- end: collections -->

**How it is judged.** Accuracy per picture says little about a game. A player notices three things: my move was ignored,
the knight did something else, or he moved although I did nothing. So every recogniser had to react to whole clips, and
the first thing the knight would have done counts. The score is the macro-F1, in which nothing, sword, shield and bow
count the same, however rare they are. Nobody who appears in a training clip appears in a test clip. The 95 % intervals
come from drawing whole people and films again and again, because clips of one film are not independent. Every network
was trained from three random starting points.

### What came out

1. **Real clips decide.** Every network that learned from real videos reaches 0.75 to 0.80. Rules written by hand stop at
   0.48, although their limits were fitted to the same clips, and they imagine eight times as many moves.
2. **Made-up movements do not replace them.** A network that only knows an animated body reaches 0.41, less than the
   rules. As an extra lesson they change nothing that could not be chance.
3. **Self-supervised learning first is the best choice, by a small margin.** The network fills in hidden body points in
   movements without labels, then it learns the moves. It comes out first in both tests. Its lead over plain training on
   the new collection is 0.06 (0.01 to 0.10). Its lead over varied clips may be chance.
4. **More clips help more than any trick.** With 5 % of the clips the score is 0.67, with all of them 0.80, and the curve
   is not flat yet.
5. **In a dark room the pose network decides.** With 1.5 % of the light RTMPose still scores 0.45, MoveNet 0.28, and
   BlazePose finds nobody.
6. **All the pixels tell more than seven points, but they cost too much.** A video network has the highest score in both
   tests, though never the same one, and in the first test its lead may be chance. It needs forty times as long on the
   processor, so the game stays with the points.
7. **Hidden hands are missed hands.** Of the strokes in films, the winner finds 35 % when the hands are often out of
   sight and 57 % otherwise.

### Who looks at the player?

Eight ready-made pose networks had to find the arms of people in 483 photographs. 1 is a perfect hit.

<!-- table: pose_models -->
| Network | All joints | Wrists | Processor | Graphics card |
| :--- | ---: | ---: | ---: | ---: |
| RTMPose medium | 0.92 (0.91 to 0.94) | 0.92 | 12.8 ms | 4.5 ms |
| MoveNet thunder | 0.89 (0.87 to 0.90) | 0.86 | 7.7 ms | 3.2 ms |
| **RTMPose small** | **0.88 (0.86 to 0.90)** | **0.86** | **4.5 ms** | **3.4 ms** |
| RTMPose tiny | 0.84 (0.81 to 0.86) | 0.82 | 3.1 ms | 2.9 ms |
| MoveNet lightning | 0.83 (0.81 to 0.85) | 0.77 | 2.9 ms | 3.0 ms |
| BlazePose heavy | 0.78 (0.75 to 0.80) | 0.76 | 13.6 ms | 7.7 ms |
| BlazePose full | 0.73 (0.71 to 0.76) | 0.72 | 4.7 ms | 4.1 ms |
| BlazePose lite | 0.68 (0.66 to 0.71) | 0.66 | 3.8 ms | 3.7 ms |
<!-- end: pose_models -->

RTMPose medium sees best, but it takes almost three times as long on the processor as the small one. The small one is as
exact as MoveNet Thunder and faster. Then four of them got pictures spoiled in ways that happen to webcams, and RTMPose
small was the last to give up. It watches the player in the game.

![Four charts: how well four pose networks find joints in dim light, with moving hands, with few pixels and after compression](vision/reports/figures/picture_quality.svg)

### Which kind of training is best?

The same small network learned from the same clips in six ways. Rules written by hand are the baseline.

| Kind of training | What happens |
| :--- | :--- |
| Hand-written rules | measure how fast and how high the hands move. Hundreds of random limits were tried on the training clips. |
| Made-up movements | An animated body with arms of two parts follows short scripts in front of a virtual camera. The result gets the mistakes of a real pose network: jitter, lost hands, missing pictures. Every moment has an exact label. |
| Real clips | A label only says *that* somebody swings, not *when*. The network has to find the moment by itself. |
| Real clips, varied | The clips are also mirrored, turned, sped up and thinned out while the network learns. |
| Real and made-up together | Both kinds in every lesson. |
| Made-up first, then real | Fine-tuning: the network starts with what it learned from the animated body. |
| Self-supervised first, then real | The network guesses hidden body points in unlabelled movements. Then it is fine-tuned on the labelled clips. |

![Two charts: the score of seven kinds of training on new people and films, and on a whole new collection](vision/reports/figures/kinds_of_training.svg)

*New people and films* means five folds of the two collections it learned from. *A whole new collection* means UCF101. It
was not used for training, for choosing a method or for setting a limit, and it was tested at the end.

<!-- table: kinds_of_training -->
| Kind of training | New people and films | A whole new collection | Sword | Shield | Bow | False alarms per minute | in the new collection |
| :--- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| **Self-supervised first, then real** | **0.80 (0.74 to 0.84)** | **0.70 (0.64 to 0.76)** | **57 %** | **91 %** | **74 %** | **1.4** | **1.5** |
| Made-up first, then real | 0.80 (0.75 to 0.83) | 0.66 (0.60 to 0.71) | 54 % | 95 % | 75 % | 1.7 | 2.4 |
| Real clips, varied | 0.80 (0.74 to 0.83) | 0.68 (0.61 to 0.74) | 57 % | 95 % | 68 % | 1.3 | 0.8 |
| Real and made-up together | 0.78 (0.73 to 0.81) | 0.69 (0.63 to 0.75) | 50 % | 94 % | 75 % | 1.0 | 3.2 |
| Real clips | 0.75 (0.70 to 0.81) | 0.64 (0.57 to 0.70) | 54 % | 85 % | 49 % | 1.2 | 2.4 |
| Hand-written rules | 0.48 (0.43 to 0.52) | 0.55 (0.50 to 0.61) | 58 % | 64 % | 42 % | 10.9 | 13.8 |
| Made-up movements | 0.41 (0.36 to 0.44) | 0.52 (0.47 to 0.55) | 53 % | 99 % | 52 % | 12.8 | 23.1 |
<!-- end: kinds_of_training -->

### How many clips does it need?

![A chart: the score grows from 0.67 with 5 % of the clips to 0.80 with all of them](vision/reports/figures/amount_of_data.svg)

Even the step from half of the clips to all of them helps. A first lesson with made-up movements does not save any.

### Does the shape of the network matter?

Yes, but not between the best two. A convolution over time and a transformer cannot be told apart. The recurrent network
is clearly worse, though it is also the smallest. The game uses the convolution, which was chosen before this comparison.

<!-- table: network_shapes -->
| Network | New people and films | Weights | One decision |
| :--- | ---: | ---: | ---: |
| Transformer | 0.80 (0.75 to 0.84) | 41,715 | 1.0 ms |
| **Convolution over time** | **0.80 (0.74 to 0.84)** | **68,803** | **1.5 ms** |
| Recurrent (GRU) | 0.66 (0.60 to 0.70) | 34,347 | 1.7 ms |
<!-- end: network_shapes -->

### Would a network that sees the pixels be better?

Seven points throw away nearly everything a picture shows. The other way is to give the pixels to a large network. S3D has
seen 400 kinds of actions in videos from the web. It learned the moves of this game twice: once only on top of what it
knew, and once with its last two blocks trained further. Both ways had to decide five times per second on the same clips.

<!-- table: pixels_or_points -->
| Recogniser | New people and films | A whole new collection | Weights | Processor | Graphics card |
| :--- | ---: | ---: | ---: | ---: | ---: |
| Video network, all blocks fixed | 0.72 (0.68 to 0.77) | 0.80 (0.74 to 0.84) | 7.9 million | 230 ms | 14 ms |
| Video network, last two blocks trained | 0.83 (0.76 to 0.88) | 0.75 (0.68 to 0.80) | 7.9 million | 230 ms | 14 ms |
| **Seven body points, small network** | **0.78 (0.72 to 0.81)** | **0.69 (0.63 to 0.76)** | **5.5 million** | **6 ms** | **6 ms** |
<!-- end: pixels_or_points -->

A video network has the highest score in both tests, but not the same one. With its last blocks trained further it is ahead
on new people and films. Its lead over the points there is 0.06 and may be chance (-0.01 to 0.13). On the new collection
the untouched blocks win. They lead the points by 0.10 (0.05 to 0.15) and the further trained network by 0.05 (0.02 to
0.09). So more training made the network better at the collections it learned from and worse at a new one.

One possible reason why pixels help is that they also show the bow, the racket and the tennis court. A player in front of
a webcam has none of these. This was not tested, so it stays a guess.

The price is clear. The video network needs 230 ms for one decision on the processor and the points need 6 ms. A stroke has
to be recognised while it still counts, on a computer that also draws a forest. So the game uses the points.

### Where does it still fail?

![Two tables: what the knight did for every move of the person](vision/reports/figures/mistakes.svg)

It misses strokes. In the new collection it also takes three of ten archers for swordsmen. The next chart looks for the
reasons.

![Three charts: which moves were found, how hidden hands lower that share, and which ordinary movements were taken for a move](vision/reports/figures/reasons.svg)

In a laboratory, filmed from the front, it finds every baseball swing. In films it finds 39 % of the sword scenes, and one
reason can be measured: when the hands are often out of sight, strokes get lost. That is why the game asks you to keep
both hands in the picture. A circle drawn in the air looks like a stroke to it half of the time. More strokes filmed from
the front would be the first thing to add.

### What this study cannot tell

- **Nobody in it played this game.** The moves are look-alikes from sports, films and a laboratory.
- **The shield stands on thin ice.** It was learned from 32 clips of eight people, and the new collection has none.
- **The photographs favour two of the pose networks.** They come from COCO. RTMPose and MoveNet learned from pictures of
  that kind, BlazePose did not.
- **The intervals speak for other people and other films**, not for other collections, cameras or rooms.

## The game

![The page after a run: the coat of arms that the player was granted, the score and the line of the herald](docs/images/results.png)

### Clean architecture

```mermaid
%%{init: {"theme": "base", "themeVariables": {"primaryColor": "#F2ECDC", "primaryTextColor": "#1D130E", "primaryBorderColor": "#1D130E", "lineColor": "#85898A"}}}%%
flowchart LR
    bootstrap["Bootstrap<br>puts the game together"] --> vision["Vision<br>camera, networks"]
    bootstrap --> presentation["Presentation<br>pages, world, sound"]
    bootstrap --> infrastructure["Infrastructure<br>keys, storage, languages"]
    vision --> application["Application<br>a run, the lessons,<br>recognition"]
    presentation --> application
    infrastructure --> application
    application --> domain["Domain<br>timing, combo,<br>score, heraldry"]
    classDef core fill:#1A5288,color:#F2ECDC,stroke:#1D130E
    class application,domain core
```

An arrow means "knows". The two blue layers are the game itself. They are plain C#, and the compiler does not let them
see Unity at all. Camera, pages and storage are details around them that never know each other. Every layer is an
assembly of its own, so a wrong arrow does not compile. The SOLID principles in practice:

- **Single responsibility.** [`HitJudge`](game/Assets/_PoseKnight/Scripts/Domain/Combat/HitJudge.cs) knows when a stroke
  is in time, `Score` what it is worth and `DifficultyCurve` how fast the road gets.
- **Open for more.** A new recogniser is one class that implements
  [`IRecogniser`](game/Assets/_PoseKnight/Scripts/Application/Recognition/IRecogniser.cs), one entry in the settings and
  one line in [`GameScope`](game/Assets/_PoseKnight/Scripts/Bootstrap/GameScope.cs). Nothing else changes.
- **Substitution.** Body and keyboard are both an `IActionSource`, rules and network are both an `IRecogniser`. The player
  switches between them in the settings, and the tests put two photographs in the place of the webcam.
- **Small interfaces.** The pages get the camera as
  [`ICameraSwitch`](game/Assets/_PoseKnight/Scripts/Application/Ports/ICameraSwitch.cs). They can turn it on and off, but
  they never get a picture out of it.
- **Dependency inversion.** The rules ask an `IRecordStore` for the record.
  [`GameScope`](game/Assets/_PoseKnight/Scripts/Bootstrap/GameScope.cs) is the only class that knows it comes from the
  registry of Windows.

### Folders

```text
PoseKnight
├── game                         the Unity project
│   └── Assets
│       ├── _PoseKnight          everything that was made for this game
│       │   ├── Art              characters, effects, environment, materials, interface, weapons
│       │   ├── Data             credits, colours, figures
│       │   ├── Localization     languages and texts
│       │   ├── NeuralNetworks   the three networks
│       │   ├── Prefabs          characters, effects, environment, pages and their parts, weapons
│       │   ├── Scenes
│       │   ├── Scripts          one folder per layer
│       │   ├── Settings         rendering, languages, plugins
│       │   ├── Shaders          interface, vision, world
│       │   └── Tests            EditMode and PlayMode
│       ├── Plugins              what Unity copies into every project with text
│       └── ThirdParty           packages of the Asset Store, not in the repository
├── vision                       the Python project of the study
│   ├── configs                  labels, kinds of training, the source of every download
│   ├── experiments              one script per question, in order
│   ├── models                   the network that was trained
│   ├── reports                  metrics, and the figures made from them
│   ├── src/poseknight_vision    the library behind the experiments
│   └── tests
├── DESIGN.md                    the look of the game
└── THIRD_PARTY_NOTICES.md       the work of others and its terms
```

The game follows the [guide of Unity](https://unity.com/how-to/organizing-your-project) and its larger
[sample projects](https://github.com/Unity-Technologies/com.unity.multiplayer.samples.coop): own files apart from the
files of others, first the kind and then the purpose, no spaces in names, namespaces like folders. The study follows
[Cookiecutter Data Science](https://cookiecutter-data-science.drivendata.org/) and the
[src layout](https://packaging.python.org/en/latest/discussions/src-layout-vs-flat-layout/).
[A test](game/Assets/_PoseKnight/Tests/EditMode/Project/FolderRulesTests.cs) keeps it that way.

### The look

![The first page: flags on a long lance, a knight who waits on the road and the standard with the player](docs/images/menu.png)

In a closed helm every knight looks the same, so knights were recognised by the arms on their shields. In this game a
camera recognises you by what your arms do. That is why the whole interface is heraldry, after the Codex Manesse, a book
painted in Zürich around 1300: flat colours, dark contours, a frame of lozenges and flags on long lances. Shaders
of its own paint the cloth, the frame, the player and the road the same way, so the pages do not lie on top of the game
but belong to it.

[DESIGN.md](DESIGN.md) holds colours, letters, spaces and the rules behind them. Three examples: every move has its own
colour, outline and direction of lines, so nobody has to tell red from green. All spaces are steps of one scale, and what
belongs together stands together. Letters that are needed while running are large enough to be read from two metres.

The pages are Canvas prefabs made of a few parts that repeat. All texts come from string tables in English and Spanish.

### Tests

About 300 tests check the rules, the recogniser and the pages in a few seconds. They run more than nine of ten lines of
the two inner layers. Some of them guard what this page says:
the network gives the same answers in Unity and in Python, the credits name everybody, and every file is where the map
above says. Others play the finished game. One goes from the first page through the lessons to a new record with nothing
but a keyboard. One walks through all pages in both languages and measures whether every word has room. One starts a run
and makes sure that the camera is still off. And one puts two photographs of 1908 in front of it, and only the archer who
draws her bow may shoot.

Compiler warnings count as errors in the code of this project, and the Windows build finishes without a single one.

### Tools, and why

| Tool | What it is good for here |
| :--- | :--- |
| Unity 6.3 LTS with URP | An engine with long support, and shaders for the painted look |
| Inference Engine | Runs the three networks inside the game. Nothing else has to be installed |
| Input System, Localization | Keyboard and gamepad, texts in two languages |
| [VContainer](https://github.com/hadashiA/VContainer) | One place where the game is put together, instead of classes that look for each other |
| [PrimeTween](https://github.com/KyryloKuzyk/PrimeTween) | Every movement of the pages, without garbage for the memory |
| Cinemachine | The two cameras, and the shake when something hits |
| [UI Particle](https://github.com/mob-sakai/ParticleEffectForUGUI) | Flecks of gold and scraps of cloth between the parts of a page |
| [Hierarchy Decorator](https://github.com/WooshiiDev/HierarchyDecorator) | Headings that keep the scene in order |
| Recorder, Code Coverage | The moving picture at the top of this page, and what the tests have not seen yet |
| [uv](https://docs.astral.sh/uv/), Ruff, ty, pytest | One locked Python environment, one style, checked types, tests |

## Build it yourself

### The game

1. Install Unity **6000.3.31f1** and [Git](https://git-scm.com). Unity needs Git to fetch three of the packages.
2. Open the folder `game` in the Unity Hub, then the scene `Assets/_PoseKnight/Scenes/Game.unity`, and press Play. It
   runs with simple figures of its own and without sound.
3. For the full look and the sound, fetch the free packages of the Asset Store.
   [This page](game/Assets/ThirdParty/README.md) lists them. Their licence does not allow a public copy.
4. Tests are under **Window › General › Test Runner**, the build under **File › Build Profiles**.

### The study

You need [uv](https://docs.astral.sh/uv/) and about 30 GB of space. An Nvidia graphics card saves many hours.

```powershell
cd vision
uv sync
uv run pytest
```

The data comes from the pages of its authors and stays outside the repository, in the folder `PoseKnightData` in your
home folder or wherever the variable `POSEKNIGHT_DATA` points.

```powershell
uv run python -m poseknight_vision.data.download --sources configs/sources.toml --root $HOME/PoseKnightData
```

Then run the scripts in order. Each one answers one question and writes one result file.

| Script | Question |
| :--- | :--- |
| [`01_pose_models.py`](vision/experiments/01_pose_models.py) | Which pose network sees the arms best, and what does it cost? |
| [`02_picture_quality.py`](vision/experiments/02_picture_quality.py) | Which one still works when the picture is bad? |
| [`03_movements.py`](vision/experiments/03_movements.py) | From three collections of videos to paths of seven points |
| [`04_training_methods.py`](vision/experiments/04_training_methods.py) | Which kind of training makes the best controller? |
| [`05_amount_of_data.py`](vision/experiments/05_amount_of_data.py) | How many clips does it need? |
| [`06_network_shapes.py`](vision/experiments/06_network_shapes.py) | Does the shape of the network matter? |
| [`07_pixels_or_points.py`](vision/experiments/07_pixels_or_points.py) | Would a network that sees the pixels be better? |
| [`08_final_test.py`](vision/experiments/08_final_test.py) | How does everybody do on a collection nobody has touched? |
| [`09_export_to_game.py`](vision/experiments/09_export_to_game.py) | Puts the winner into the game, with examples that prove both sides compute the same |
| [`10_mistakes.py`](vision/experiments/10_mistakes.py) | Which moves does the winner miss, and why? |
| [`11_report.py`](vision/experiments/11_report.py) | Draws the charts and writes the tables of this page |

## Credits and licences

The code, the interface, the shaders and the trained network are under the [MIT licence](LICENSE). The work of others is
listed with its terms in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) and on the credits page of the game.

The study would not exist without these collections:

- **UTD-MHAD.** C. Chen, R. Jafari and N. Kehtarnavaz, *UTD-MHAD: A multimodal dataset for human action recognition
  utilizing a depth camera and a wearable inertial sensor*, ICIP 2015.
- **HMDB51.** H. Kuehne, H. Jhuang, E. Garrote, T. Poggio and T. Serre, *HMDB: A large video database for human motion
  recognition*, ICCV 2011.
- **UCF101.** K. Soomro, A. R. Zamir and M. Shah, *UCF101: A dataset of 101 human actions classes from videos in the
  wild*, CRCV-TR-12-01, 2012.
- **COCO.** T.-Y. Lin et al., *Microsoft COCO: Common objects in context*, ECCV 2014.

No video, picture or movement of these people is in this repository. The game never stores or sends a picture.
