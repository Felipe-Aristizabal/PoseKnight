---
version: alpha
name: PoseKnight
description: >-
  A painted medieval page that has come alive. The camera recognises players the way heralds recognised knights,
  by their arms.
omitted:
  - section: rounded
    reason: Nothing here is round. Cloth is cut, metal is faceted and signs have corners.
colors:
  primary: "#C4381F"
  lead-white: "#F2ECDC"
  parchment: "#E3D6B4"
  gold: "#EDBB35"
  vermilion: "#C4381F"
  vermilion-weave: "#A12C16"
  azurite: "#1A5288"
  azurite-weave: "#143F69"
  malachite: "#2D7843"
  malachite-weave: "#226036"
  night: "#33263A"
  night-weave: "#4A3A50"
  madder: "#8C4350"
  iron-grey: "#85898A"
  oak: "#74503A"
  ink: "#1D130E"
typography:
  title:
    fontFamily: Grenze Gotisch
    fontSize: 176px
    fontWeight: 800
    lineHeight: 1
  score:
    fontFamily: Grenze Gotisch
    fontSize: 120px
    fontWeight: 800
    lineHeight: 1
    fontFeature: '"lnum"'
  chosen:
    fontFamily: Grenze Gotisch
    fontSize: 88px
    fontWeight: 800
    lineHeight: 1
  rubric:
    fontFamily: Grenze Gotisch
    fontSize: 80px
    fontWeight: 800
    lineHeight: 1
  sign:
    fontFamily: Grenze Gotisch
    fontSize: 72px
    fontWeight: 800
    lineHeight: 1
  option:
    fontFamily: Grenze Gotisch
    fontSize: 62px
    fontWeight: 800
    lineHeight: 1
  line:
    fontFamily: Grenze
    fontSize: 50px
    fontWeight: 700
    lineHeight: 1.05
  note:
    fontFamily: Grenze
    fontSize: 38px
    fontWeight: 700
    lineHeight: 1.05
spacing:
  thread: 8px
  stitch: 16px
  seam: 24px
  hem: 32px
  fold: 48px
  field: 64px
motion:
  raise:
    duration: 140ms
    delay: 0ms
    timingFunction: ease-out
  unfurl:
    duration: 320ms
    delay: 40ms
    timingFunction: cubic-bezier(0.34, 1.56, 0.64, 1)
  furl:
    duration: 120ms
    delay: 0ms
    timingFunction: ease-in
  lance:
    duration: 340ms
    delay: 0ms
    timingFunction: ease-in-out
  gild:
    duration: 300ms
    delay: 0ms
    timingFunction: ease-out
  stamp:
    duration: 220ms
    delay: 750ms
    timingFunction: ease-in
components:
  title-banner:
    backgroundColor: "{colors.azurite}"
    textColor: "{colors.gold}"
    typography: "{typography.title}"
    width: 1008px
    height: 216px
  pennon:
    backgroundColor: "{colors.lead-white}"
    textColor: "{colors.ink}"
    typography: "{typography.option}"
    height: 92px
  pennon-raised:
    backgroundColor: "{colors.vermilion}"
    textColor: "{colors.lead-white}"
    typography: "{typography.chosen}"
    height: 120px
  record-pennon:
    backgroundColor: "{colors.gold}"
    textColor: "{colors.ink}"
    typography: "{typography.option}"
    height: 92px
  page-cloth:
    backgroundColor: "{colors.lead-white}"
    textColor: "{colors.ink}"
    typography: "{typography.line}"
  page-heading:
    backgroundColor: "{colors.lead-white}"
    textColor: "{colors.vermilion}"
    typography: "{typography.rubric}"
  scroll:
    backgroundColor: "{colors.parchment}"
    textColor: "{colors.ink}"
    typography: "{typography.line}"
  standard:
    backgroundColor: "{colors.night}"
    textColor: "{colors.lead-white}"
    typography: "{typography.sign}"
    width: 408px
    height: 920px
  standard-sword:
    backgroundColor: "{colors.vermilion}"
    textColor: "{colors.lead-white}"
  standard-shield:
    backgroundColor: "{colors.azurite}"
    textColor: "{colors.lead-white}"
  standard-bow:
    backgroundColor: "{colors.malachite}"
    textColor: "{colors.lead-white}"
  sword-lines:
    backgroundColor: "{colors.vermilion-weave}"
    width: 5px
  shield-lines:
    backgroundColor: "{colors.azurite-weave}"
    width: 5px
  bow-lines:
    backgroundColor: "{colors.malachite-weave}"
    width: 5px
  night-diaper:
    backgroundColor: "{colors.night-weave}"
    width: 5px
  seam:
    backgroundColor: "{colors.madder}"
    width: 9px
  helm:
    backgroundColor: "{colors.iron-grey}"
    textColor: "{colors.ink}"
  lance:
    backgroundColor: "{colors.oak}"
    width: 32px
  life-pennon:
    backgroundColor: "{colors.vermilion}"
    textColor: "{colors.lead-white}"
    width: 104px
    height: 152px
---

# The look of PoseKnight

## Overview

**Known by your arms.** In a closed helm every knight looks the same, so knights painted signs on their shields and were
recognised by their arms. In this game a camera recognises the players by what their arms do. Heraldry was made for
exactly this problem: to be read at a distance, in motion, in a second, by somebody who cannot see a face. That is why
the whole interface is heraldry and not a set of cards with icons.

The pictures come from one book, the [Codex Manesse](https://digi.ub.uni-heidelberg.de/diglit/cpg848), painted in Zürich
between about 1300 and 1340: flat colours, dark contours, a frame of lozenges around the page and flags on long lances.
The world of the game is painted the same way, so the interface does not lie on top of the game. Both are parts of the
same page.

Four ideas hold everything together:

1. **The page.** There is one frame and it never leaves the screen. Its lozenges turn to gold while the player keeps a
   combo, which can be seen without looking away from the road.
2. **The lance.** One lance carries every flag. It stands upright while the player chooses, and it is lowered when the
   charge begins.
3. **The standard.** The camera picture is a banner beside the game. The room of the player is never shown, only the
   player, painted in four tones, in a closed helm and with golden arms.
4. **The arms.** After every run the player is granted a coat of arms that tells what happened, and a line in the
   language of the heralds that describes it.

It should feel like a tournament day: loud colours, wind in the flags, a little proud, never solemn.

## Colors

The pigments were measured, not invented. The colours of six pages of the Codex Manesse (52r, 149v, 44r and the pictures
of Heinrich von Breslau, Ulrich von Liechtenstein and the Duke of Anhalt) were grouped by k-means in Lab space, then a
little of the strength that seven hundred years have taken was given back.

- **Lead white** is the cloth that carries words, **parchment** the scroll that somebody speaks on.
- **Gold** means *achieved* and nothing else: the title, the multiplier, a gilded lozenge, a new record, and the arms of
  the player, because in this game the arms are what counts.
- **Vermilion** is the sword, the lives and the one thing that is chosen at the moment.
- **Azurite** is the shield and the title banner.
- **Malachite** is the bow.
- **Night** is a standard on which nothing happens yet.
- **Madder** is the seam around a cloth. **Oak** is every pole. **Iron grey** is steel.
- **Ink** is the contour of everything. There is no black.

A *weave* is the darker thread in a cloth of the same colour.

**The rule of tincture** is the contrast rule of the heralds, and it is ours: a metal (white, gold) lies only on a
colour, a colour only on a metal. `Arms` in the game refuses to be created against this rule. Light letters on a cloth
have an ink contour as well, so they also hold on the painted world.

**No move is told by colour alone.** Engravers who had no colour drew red as upright lines, blue as level lines and green
as slanting lines. Every move uses all of it: its colour, its own outline and the direction of its lines.

| Move | Colour | Outline | Lines |
| --- | --- | --- | --- |
| Sword | vermilion | lozenge | upright |
| Shield | azurite | heater shield | level |
| Bow | malachite | roundel with twelve sides | slanting |

## Typography

Two typefaces by Omnibus-Type, both free under the Open Font License. They are one family: Grenze is half way between a
roman and a blackletter, Grenze Gotisch goes the whole way.

- **Grenze Gotisch, 800** for everything that is read in one glance: names, options, numbers, the recognised move.
- **Grenze, 700** for sentences.

The player stands about two metres from the screen. Whatever is needed while running is at least 72 pixels high on a page
of 1920 × 1080, sentences are read while standing still and start at 38. Numbers use lining figures, because old-style
figures look like letters at a distance. Headings on a page are red. The scribes did the same, and the word *rubric*
comes from it.

## Layout

The page is 1920 × 1080. On wider or taller screens it grows, nothing is scaled down and nothing moves together.

- **The frame** is 40 wide, its lozenges are 48 long. Only the lance, the rail of the standard and the flags may cross it.
- **The pole** of the lance is at 160 from the left. Flags fly from it to the right, their words begin 72 from the pole.
- **The standard** always hangs on the right, 408 wide. The road is moved to the left by the lens of the camera, so that
  the knight runs in the middle of what is left.
- **The road stays free.** While running there is nothing between the lance at the top left and the standard, except the
  signs above the enemies.

Pages such as the settings hang from the levelled lance as one large cloth. There are never two columns of boxes.

### Space

Every measure on a page is a multiple of 4, and the space between two things is one of six steps:

| Step | Size | Between |
| --- | --- | --- |
| thread | 8 | parts of one thing: a name and the line that explains it |
| stitch | 16 | neighbours on one line, a sign and its number |
| seam | 24 | neighbours in a list, a small cloth and its words |
| hem | 32 | a large cloth or a scroll and its words |
| fold | 48 | two groups |
| field | 64 | the edge of a page cloth and everything on it |

1. **Space is information.** What belongs together stands closer together. Between two groups there is always at least
   twice the space that is inside them: *Play* and *Learn to fight* are one group, the settings and the credits another.
2. **As much air above as below.** Words are centred on their capitals, from the cap line to the baseline. The boxes that
   a font brings along are not even, so they are never used for this. Only a name that stands alone is centred on its ink.
3. **The cloth follows the words.** A flag or a scroll is as long as its words and the air around them, in every
   language. Words are not made smaller to fit into a box. The one exception is the word on the standard, whose width is
   fixed.
4. **One leader.** Every page has exactly one thing that is larger than everything else: the name, the score, the lesson.
   What explains it is smaller and closer to it than to anything else.
5. **Everything has its place.** The title is at the top left, the way out at the bottom left, the camera on the right,
   on every page.

A test in the game measures all pages in both languages against these rules.

## Elevation & Depth

There are no shadows, no blur and no transparent panels. What is in front covers what is behind, and the ink contour
keeps them apart. Depth comes from two flat tones on every fold and facet: light from the left, shade on the right.

## Shapes

Straight cuts only. A pennon ends in a swallowtail, the standard in dags, a circle has twelve sides, a heart is a cut
stone. The lozenge is the smallest unit of the design: it is in the frame, in the knobs, on the armour, in the volume
control, in front of the chosen line and around the sword.

## Motion & Micro-interaction

Colours never blend into each other, because pigments do not. Things change by **unfurling, filling, turning and
falling**, and only sizes and places move.

- Every cloth moves in the same wind. The wind grows with the speed of the knight.
- A page opens by unfurling its flags from the pole, one after the other, and closes by rolling them up.
- The raised pennon grows longer and higher. There is always exactly one, for the mouse, the keys and a gamepad.
- The signs below the standard are black-and-white engravings that fill up with pigment as the recogniser becomes sure.
  Players see what the camera makes of them before it decides.
- The sign above an enemy grows with its approach, and a second outline closes in on it until the right moment.
- A lost life is a pennon that is torn off and falls. Its rag stays on the lance.
- The coat of arms is stamped onto the page.
- What is won throws gold flecks, a pennon that is torn off throws threads. They fall, turn and shrink.

Every answer to an action starts within 100 milliseconds and has a sound.

## Voice & Content Strategy

Short and direct, spoken by somebody who is on the side of the player. English and Spanish are written separately, not
translated word by word.

- Moves are named by what the player holds: *Sword, Shield, Bow*.
- Instructions describe the body, not the game: *Swing your arm like a sword*.
- The camera speaks in the first person, because it is the one who is looking: *I can't see you*.
- What happens to the picture is said before the camera is switched on: *The picture never leaves this computer*.
- Praise is one word on a small scroll.
- A coat of arms is described in correct blazon: *Gules, a chevron between three swords argent*, in Spanish *En campo de
  gules, un cabrio acompañado de tres espadas de plata*.

## Components

- **Pennon**: an option. White with ink letters, or raised: red, hatched, larger. The sign of the sword at the pole says
  that a swing of the arm chooses it too.
- **Title banner**: blue with a diaper of lozenges. It carries the name of the game or the score of a run.
- **Page cloth**: white with a madder seam. One line for each setting, a gold lozenge in the margin marks the line.
- **Scroll**: a strip between two rolls. Whoever speaks, speaks on a scroll: the teacher, the praise and the blazon.
- **Standard**: rail, cloth, the painted player, a ledge with the three signs, the word for the move. As long as the
  camera is off, the ledge shows the key for every move.
- **Life pennon**: red, with a white heart, hanging from the levelled lance.
- **Lozenge band**: ten lozenges that turn to gold, for volumes and for the progress of a lesson.
- **Coat of arms**: drawn from a description, never from a picture file. The field and the charge show the move that beat
  most enemies, the arrangement shows the best combo, gold stands for a record. In the credits everybody whose work is in
  the game has arms of their own.

Every component is a prefab in `game/Assets/_PoseKnight/Prefabs/UI`. All colours and letterings come from
`game/Assets/_PoseKnight/Data/UiTheme.asset`, and a test compares that asset with the values at the top of this file.

## Do's and Don'ts

- Do hang things from the lance, the rail or the frame. Nothing floats.
- Do check every new sign in black and white and at 72 pixels.
- Do keep the wind: a cloth that stands still looks like a rectangle.
- Do use gold only for what has been achieved.
- Don't use rounded cards, pills, soft shadows, glass or gradients.
- Don't dim the world behind a page.
- Don't use thin line icons. A sign is a filled shape with a contour.
- Don't show the room of the player, not even blurred.
- Don't write anything on the road.
- Don't put a colour on a colour.
