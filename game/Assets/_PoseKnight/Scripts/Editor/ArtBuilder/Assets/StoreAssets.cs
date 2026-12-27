namespace PoseKnight.Editor.ArtBuilder.Assets
{
    /// <summary>Everything that the game takes from the Asset Store. All packages are free.</summary>
    public static class StoreAssets
    {
        public static class Hero
        {
            private const string Package = "RPG Hero PBR HP Polyart";
            private const string Duo = "RPG Tiny Hero Duo PBR Polyart";
            private const string Archer = "Human Archer Animations FREE";

            public static readonly StoreAsset Model = new StoreAsset(Package, "c647a6e9ba715004ebbf4dc6d7bd1e7a");
            public static readonly StoreAsset Idle = new StoreAsset(Package, "cce17be549d0ed844b495457cb439221");
            public static readonly StoreAsset Run = new StoreAsset(Package, "a31a0783d74a6e2418171bf2033b89c0");
            public static readonly StoreAsset Hurt = new StoreAsset(Package, "6d32045a77b90ed4d818b2bfcfa1476f");
            public static readonly StoreAsset Die = new StoreAsset(Package, "4e411f2f6d5b81e4b9aeb8cae68c84b5");
            public static readonly StoreAsset Victory = new StoreAsset(Duo, "03bef14f938475e429e87b9e986bc32c");
            public static readonly StoreAsset Slash = new StoreAsset(Duo, "db509ad77f9b4f84a8eb1989f589b24c");
            public static readonly StoreAsset Block = new StoreAsset(Duo, "61f2c64d4f97d9f459a1d367eb16fb13");
            public static readonly StoreAsset Shoot = new StoreAsset(Archer, "ddaf42e3f94093e47aa6cd529ba439aa");
        }

        public static class Raider
        {
            private const string Package = "Mini Legion Grunt PBR HP Polyart";

            public static readonly StoreAsset Model = new StoreAsset(Package, "7df524699deb44341b3693c8538df185");
            public static readonly StoreAsset Idle = new StoreAsset(Package, "8662c5c621c785c4b8030eac9758e764");
            public static readonly StoreAsset Run = new StoreAsset(Package, "d71581b97fb501e488eb778f198bb010");
            public static readonly StoreAsset Attack = new StoreAsset(Package, "f10541572d6d93144ab62d62774e6af5");
            public static readonly StoreAsset Die = new StoreAsset(Package, "8cf19caeee9bb3c43a09d57a2a2ba09d");
        }

        public static class Mage
        {
            private const string Package = "Mini Legion Lich PBR HP Polyart";

            public static readonly StoreAsset Model = new StoreAsset(Package, "cc2904f8420d54e45b80616562ff859c");
            public static readonly StoreAsset Idle = new StoreAsset(Package, "d01821c0731788843bdef98c31b20722");
            public static readonly StoreAsset Run = new StoreAsset(Package, "6022850e50f6d834bb396db8945e2992");
            public static readonly StoreAsset Attack = new StoreAsset(Package, "ce43f40fc2027a949a58e385c6a2cd1f");
            public static readonly StoreAsset Die = new StoreAsset(Package, "b161d64d0b842484a8dfe278b2bc0b7a");
        }

        public static class Flyer
        {
            private const string Package = "RPG Monster Partners PBR Polyart";

            public static readonly StoreAsset Model = new StoreAsset(Package, "c73a559184154c75991d095521bdea87");
            public static readonly StoreAsset Idle = new StoreAsset(Package, "d7a9297b2394411eb911484794b32687");
            public static readonly StoreAsset Attack = new StoreAsset(Package, "a5aa3ce397c24155845dba13bc634b36");
            public static readonly StoreAsset Die = new StoreAsset(Package, "97c47bfed40c4af58abfab0182f75594");
        }

        public static class Nature
        {
            private const string Forest = "RPG Tiny Fantasy Forest PBR";
            private const string Essentials = "Low Poly Nature: Essentials";

            public static readonly StoreAsset SmallTree = new StoreAsset(Forest, "a90bc75212a7dce42b961e277b470f8e");
            public static readonly StoreAsset RoundTree = new StoreAsset(Essentials, "667b5a9e049a14242ab66dcd62d18342");
            public static readonly StoreAsset TallTree = new StoreAsset(Essentials, "a693a12506736c54dae9175f1c04ac3e");
            public static readonly StoreAsset Oak = new StoreAsset(Essentials, "f092fcd3cb640fd4885a0887618a20d8");
            public static readonly StoreAsset Grass = new StoreAsset(Forest, "d71fb8fdd7564124591ae9173367da6e");
            public static readonly StoreAsset Flower = new StoreAsset(Forest, "473e58a45cf2c5b46a6172709dec44b5");
            public static readonly StoreAsset Bush = new StoreAsset(Essentials, "5e3ef3d165fc94440b844484f7abd524");
            public static readonly StoreAsset Stone = new StoreAsset(Essentials, "db1a1ba10891cdc4cac435945dcc40b0");
            public static readonly StoreAsset Ruin = new StoreAsset(Essentials, "b7e72b2b99e757143846e12dc66116f2");
            public static readonly StoreAsset Rock = new StoreAsset(Forest, "41e7419f7d451bf499c81662ce079949");
            public static readonly StoreAsset Stump = new StoreAsset(Forest, "a0adec37576c4c941857686854a52dd0");
        }

        public static class Sounds
        {
            private const string Music = "Fantasy Soundtrack Pack Free for all";
            private const string Jingles = "Casual Jingles - 022420";
            private const string Essentials = "RPG Essentials Sound Effects - FREE!";
            private const string Casual = "FREE CASUAL PACK SFX";
            private const string Bow = "Bow and Hammer Sound Effects";
            private const string Clicks = "Free UI Click Sound Pack";

            public static readonly StoreAsset MenuMusic = new StoreAsset(Music, "9cecc78ef810b8843bdc76636f58f1ee");
            public static readonly StoreAsset RunMusic = new StoreAsset(Music, "1724b2961c74aa8458778ecc251def2a");
            public static readonly StoreAsset Fanfare = new StoreAsset(Jingles, "81a2adf69a937ba4888ee072491ee303");
            public static readonly StoreAsset Swing = new StoreAsset(Essentials, "88b1cbe3caa3fee4b8b103b5edd7aba9");
            public static readonly StoreAsset Clang = new StoreAsset(Casual, "4e4c3c3b9f4ad354187ca70e2fe86f4f");
            public static readonly StoreAsset Thud = new StoreAsset(Essentials, "7c47b20bb9874304a809dc5580d403ba");
            public static readonly StoreAsset Whoosh = new StoreAsset(Essentials, "f11db4559b3ffff45b62e9327fc5535d");
            public static readonly StoreAsset Block = new StoreAsset(Essentials, "b7b5a6156961bac44a67504d42ce6fcf");
            public static readonly StoreAsset BowShot = new StoreAsset(Bow, "522e3ab7bac86e443bd5721d8933b455");
            public static readonly StoreAsset ArrowHit = new StoreAsset(Bow, "29087d7031d2abc4991376b3c22a770a");
            public static readonly StoreAsset Spell = new StoreAsset(Essentials, "d1afd3f4d23c24f418ffc315afb04965");
            public static readonly StoreAsset Punch = new StoreAsset(Essentials, "8b23b175a78d6b5458322e3a6c9905d0");
            public static readonly StoreAsset Fall = new StoreAsset(Essentials, "566d2ea6240b489479a6e9fd608c2621");
            public static readonly StoreAsset Bright = new StoreAsset(Casual, "489b52e5dcbb45e49934ee84c17b159b");
            public static readonly StoreAsset Click = new StoreAsset(Clicks, "60ba0d72e381ffd41b522bd69f5ef159");
        }
    }
}
