using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BotNameData : MonoBehaviour
{
    public static BotNameData instance;
    private List<string> nameList;
    private List<string> lastNameTaken;
    public int maxPlayers = 4;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);
            instance = this;
        }
    }

    void Start()
    {
        nameList = new List<string>()
        {
            "BlockchainBieber",
            "NFTNarwhal",
            "EtherElvis",
            "BitBumblebee",
            "DeFiDinosaur",
            "CryptoCupcake",
            "SatoshiSnuggles",
            "MetaMuffin",
            "ChainChinchilla",
            "PixelPegasus",
            "MoonMarigold123",
            "GasGiraffe",
            "ZedZucchini",
            "CoinCorgi",
            "NiftyNightingale",
            "Web3Walrus",
            "BitBaboon",
            "EtherEggplant",
            "PunkPanda",
            "MetaMarshmallow",
            "DeFiDolphin",
            "SatoshiSparrow",
            "GasGazelle",
            "NFTNaruto",
            "LootLlama",
            "CryptoCanary",
            "ChainCherub",
            "CoinCoyote",
            "DeFiDaffodil",
            "EtherErmine",
            "PunkPeacock",
            "Web3Weasel",
            "SatoshiSalamander",
            "PixelPineapple",
            "CryptoCrayfish",
            "ChainChimp",
            "BitBunny",
            "NiftyNutmeg",
            "GasGuppy",
            "LootLemur",
            "EtherEwok",
            "Web3Wombat",
            "PixelPenguin",
            "SatoshiStarfish",
            "MetaMoose",
            "ChainChameleon",
            "BitButterfly",
            "CryptoKoala",
            "ZedZebra",
            "NiftyNewt",
            "BlockchainBieber",
            "NFTNarwhal",
            "EtherElvis",
            "BitBumblebee",
            "DeFiDinosaur",
            "CryptoCupcake",
            "SatoshiSnuggles",
            "MetaMuffin",
            "ChainChinchilla",
            "PixelPegasus",
            "MoonMarigold123",
            "GasGiraffe",
            "ZedZucchini",
            "CoinCorgi",
            "NiftyNightingale",
            "Web3Walrus",
            "BitBaboon",
            "EtherEggplant",
            "PunkPanda",
            "MetaMarshmallow",
            "DeFiDolphin",
            "SatoshiSparrow",
            "GasGazelle",
            "NFTNaruto",
            "LootLlama",
            "CryptoCanary",
            "ChainCherub",
            "CoinCoyote",
            "DeFiDaffodil",
            "EtherErmine",
            "PunkPeacock",
            "Web3Weasel",
            "SatoshiSalamander",
            "PixelPineapple",
            "CryptoCrayfish",
            "ChainChimp",
            "BitBunny",
            "NiftyNutmeg",
            "GasGuppy",
            "LootLemur",
            "EtherEwok",
            "Web3Wombat",
            "PixelPenguin",
            "SatoshiStarfish",
            "MetaMoose",
            "ChainChameleon",
            "BitButterfly",
            "CryptoKoala",
            "ZedZebra",
            "NiftyNewt",
            "xX_BitBlaster_Xx",
            "iLoveCrypto2009",
            "SwagSatoshi420",
            "PwnagePunkPrincess",
            "NoobMaster69",
            "ImUrWeb3WorstNightmare",
            "EtherEmoKid",
            "DeFiDabber",
            "H8tersGonnaH8",
            "NinjaLootLover1337",
            "UnstoppableChainChamp",
            "L33t_Hackerz",
            "RawrXDnT",
            "EpicFailEther",
            "BroDoYouEvenCrypto",
            "BitBae",
            "CryptoCutie14",
            "NotUrAverageNFT",
            "MooningMarvin07",
            "ZedZodiacZombie",
            "MasterOfDisaster69",
            "ChainlinkCheetos",
            "GucciGamerGurl",
            "FortniteFanatic420",
            "DeFiDramaQueen",
            "NFTs4Lyfe",
            "GasGuzzler360",
            "XoXoCrypto",
            "CoinCrusher2k23",
            "PixelPandaPrincess",
            "N00bSlayer9000",
            "EgirlEther",
            "GasGoblinGamer",
            "Web3Wannabe",
            "SatoshiSwagger",
            "BitCoinBoi",
            "DeFiDiva",
            "BlockchainBlunder",
            "CryptoCringeKing",
            "NFTNeckbeard",
            "GasGuzzlinGamer",
            "MetaMemeMaster",
            "EtherEdgeLord",
            "CoinCringeKid",
            "PunkPrincezz",
            "ChainChampionChad",
            "L33tcoinLover",
            "SatoshiSpamSlayer",
            "XxNiftyNinjaXx",
            "CoinCrazyCarl",
            "xX_KriptoKral_Xx",
            "InternetImparatoru69",
            "FirtinaFeneri420",
            "PrensPunk",
            "SatoshiSerseri",
            "AyYildizAsigi",
            "YikimYildizi1337",
            "AyrolduBeybi",
            "ZirveZalim",
            "DerinWebDelikanli",
            "KanliKoin",
            "NFTNefret",
            "GaspciGas",
            "EtherErkek",
            "KriptoKaosKral",
            "TekBilgiTosbaga",
            "DijitalDalavere",
            "Web3Vahsi",
            "KiyametKralicesi",
            "GanimetGunlukleri",
            "ZirhZorba",
            "PunkPrens",
            "KoinKaos",
            "EtherEnkaz",
            "YasakZehir",
            "DijitalDeli",
            "GaspGulyabani",
            "KriptoKukreme",
            "ZirveZirzop",
            "SatoshiSorfcu",
            "EtherEjderha",
            "GasGangster",
            "AnarsiAslan",
            "PunkPanter",
            "YikimYunus",
            "KriptoKazulet",
            "SatoshiSerseri",
            "Web3Wolverine",
            "GasGoblin",
            "DijitalDram",
            "EtherEskiya",
            "YasakYengec",
            "KriptoKilic",
            "ZedZimbirti",
            "AyYildizAtmaca",
            "GasGoronmez",
            "Web3Wolverine",
            "PunkPanter",
            "YIKIMYILAN"
        };
        lastNameTaken = new List<string>();
        BeginBotMatch();
    }

    public void BeginBotMatch()
    {
        lastNameTaken.Clear();
        for (var i = 0; i < maxPlayers; i++)
        {
            lastNameTaken.Add(nameList[Random.Range(0, nameList.Count)]);
        }
    }

    public string GetRandomName(int botID)
    {
        //Debug.Log("Jyo " + botID);
        return lastNameTaken[botID];
    }

}
