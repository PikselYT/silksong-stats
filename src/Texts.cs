using System.Collections.Generic;
using System.Linq;
using BepInEx.Bootstrap;
using TeamCherry.Localization;

namespace PikselytMod
{
    /// <summary>Wszystkie napisy moda we wszystkich językach gry. Słownictwo (igła, narzędzia, umiejętności, wł./wył.) pochodzi z oficjalnych tłumaczeń Silksonga.</summary>
    internal static class Texts
    {
        /// <summary>Kolejność napisów w wierszu języka.</summary>
        internal enum T { Mod, Colon, Damage, Blast, Hit, Total, Max, Off, On, Bar, Number, Both, Enemies, Bosses, Numbers, Needle, Tools, EnemiesInfo, BossesInfo, NumbersInfo, NeedleInfo, ToolsInfo }

        private static readonly Dictionary<string, string[]> all = new Dictionary<string, string[]>
        {
            ["pl"] = new[] { "Statystyki", ": ", "Obrażenia", "Wybuch", "Cios", "Łącznie", "Maks.", "Wyłączone", "Włączone", "Pasek", "Liczba", "Pasek i liczba",
                "Zdrowie przeciwników", "Zdrowie bossów", "Liczby obrażeń", "Obrażenia igły", "Obrażenia narzędzi i umiejętności",
                "Pojawia się nad trafionym przeciwnikiem i znika po kilku sekundach.",
                "Szeroki pasek z imieniem na górze ekranu, przez całą walkę.",
                "Ile zdrowia zabrało trafienie. Ciosy krytyczne są złote.",
                "Pod opisem igły: obrażenia na każdym poziomie ulepszenia, aktualne wyróżnione.",
                "Pod opisem narzędzi i umiejętności, na każdym poziomie ulepszenia, aktualne wyróżnione." },
            ["en"] = new[] { "Stats", ": ", "Damage", "Blast", "Hit", "Total", "Max", "Off", "On", "Bar", "Number", "Bar and Number",
                "Enemy Health", "Boss Health", "Damage Numbers", "Needle Damage", "Tool and Skill Damage",
                "Appears above an enemy you hit and fades after a few seconds.",
                "A wide bar with the boss name at the top of the screen, for the whole fight.",
                "How much health a hit took away. Critical hits are gold.",
                "Below the needle description: damage at every upgrade level, the current one highlighted.",
                "Below tool and skill descriptions, at every upgrade level, the current one highlighted." },
            ["de"] = new[] { "Statistiken", ": ", "Schaden", "Explosion", "Treffer", "Gesamt", "Max.", "Aus", "Ein", "Balken", "Zahl", "Balken und Zahl",
                "Leben der Gegner", "Leben der Bosse", "Schadenszahlen", "Nähnadelschaden", "Werkzeug- und Fertigkeitsschaden",
                "Erscheint über getroffenen Gegnern und verschwindet nach einigen Sekunden.",
                "Breiter Balken mit dem Namen des Bosses oben am Bildschirm, den ganzen Kampf über.",
                "Wie viel Leben ein Treffer gekostet hat. Kritische Treffer sind golden.",
                "Unter der Beschreibung der Nähnadel: Schaden auf jeder Stufe, die aktuelle hervorgehoben.",
                "Unter Werkzeugen und Fertigkeiten: Schaden auf jeder Stufe, die aktuelle hervorgehoben." },
            ["es"] = new[] { "Estadísticas", ": ", "Daño", "Explosión", "Golpe", "Total", "Máx.", "Desactivada", "Activada", "Barra", "Número", "Barra y número",
                "Salud de los enemigos", "Salud de los jefes", "Números de daño", "Daño de la aguja", "Daño de herramientas y habilidades",
                "Aparece sobre el enemigo golpeado y desaparece tras unos segundos.",
                "Una barra ancha con el nombre del jefe en la parte superior, durante todo el combate.",
                "Cuánta salud ha quitado un golpe. Los golpes críticos son dorados.",
                "Bajo la descripción de la aguja: daño en cada nivel de mejora, con el actual resaltado.",
                "Bajo las herramientas y habilidades: daño en cada nivel de mejora, con el actual resaltado." },
            ["fr"] = new[] { "Statistiques", " : ", "Dégâts", "Explosion", "Coup", "Total", "Max.", "Désactivé", "Activé", "Barre", "Nombre", "Barre et nombre",
                "Santé des ennemis", "Santé des boss", "Dégâts affichés", "Dégâts de l'aiguille", "Dégâts des outils et compétences",
                "Apparaît au-dessus de l'ennemi touché et disparaît après quelques secondes.",
                "Une large barre avec le nom du boss en haut de l'écran, pendant tout le combat.",
                "La santé retirée par chaque coup. Les coups critiques sont dorés.",
                "Sous la description de l'aiguille : dégâts à chaque niveau, l'actuel mis en évidence.",
                "Sous les outils et compétences : dégâts à chaque niveau, l'actuel mis en évidence." },
            ["it"] = new[] { "Statistiche", ": ", "Danni", "Esplosione", "Colpo", "Totale", "Max", "Off", "On", "Barra", "Numero", "Barra e numero",
                "Salute dei nemici", "Salute dei boss", "Numeri dei danni", "Danni dell'ago", "Danni di strumenti e abilità",
                "Appare sopra il nemico colpito e scompare dopo qualche secondo.",
                "Una barra larga con il nome del boss in cima allo schermo, per tutto lo scontro.",
                "Quanta salute ha tolto un colpo. I colpi critici sono dorati.",
                "Sotto la descrizione dell'ago: danni a ogni livello, con quello attuale in evidenza.",
                "Sotto strumenti e abilità: danni a ogni livello, con quello attuale in evidenza." },
            ["pt"] = new[] { "Estatísticas", ": ", "Dano", "Explosão", "Golpe", "Total", "Máx.", "Desligado", "Ligado", "Barra", "Número", "Barra e número",
                "Vida dos inimigos", "Vida dos chefes", "Números de dano", "Dano da agulha", "Dano de ferramentas e habilidades",
                "Aparece acima do inimigo atingido e some após alguns segundos.",
                "Uma barra larga com o nome do chefe no topo da tela, durante toda a luta.",
                "Quanta vida um golpe tirou. Golpes críticos são dourados.",
                "Abaixo da descrição da agulha: dano em cada nível de melhoria, com o atual em destaque.",
                "Abaixo das ferramentas e habilidades: dano em cada nível, com o atual em destaque." },
            ["ru"] = new[] { "Статистика", ": ", "Урон", "Взрыв", "Удар", "Всего", "Макс.", "Выкл", "Вкл", "Полоса", "Число", "Полоса и число",
                "Здоровье врагов", "Здоровье боссов", "Числа урона", "Урон иглы", "Урон инструментов и умений",
                "Появляется над врагом после удара и исчезает через несколько секунд.",
                "Широкая полоса с именем босса вверху экрана на протяжении всего боя.",
                "Сколько здоровья отнял удар. Критические удары золотые.",
                "Под описанием иглы: урон на каждом уровне улучшения, текущий выделен.",
                "Под инструментами и умениями: урон на каждом уровне улучшения, текущий выделен." },
            ["ja"] = new[] { "ステータス", "：", "ダメージ", "爆発", "1ヒット", "合計", "最大", "オフ", "オン", "バー", "数値", "バーと数値",
                "敵の体力", "ボスの体力", "ダメージ表示", "針のダメージ", "道具とスキルのダメージ",
                "攻撃した敵の上に表示され、数秒後に消える。",
                "戦闘中、画面上部にボスの名前と大きなバーを表示する。",
                "攻撃で減らした体力を表示する。クリティカルは金色。",
                "針の説明の下に各強化段階のダメージを表示する。現在の値を強調。",
                "道具とスキルの説明の下に各強化段階のダメージを表示する。現在の値を強調。" },
            ["ko"] = new[] { "통계", ": ", "피해", "폭발", "타격", "합계", "최대", "꺼짐", "켜짐", "막대", "숫자", "막대와 숫자",
                "적 체력", "보스 체력", "피해 숫자", "바늘 피해", "도구 및 기술 피해",
                "공격한 적 위에 나타났다가 몇 초 후 사라집니다.",
                "전투 내내 화면 위쪽에 보스 이름과 넓은 막대를 표시합니다.",
                "공격으로 깎은 체력입니다. 치명타는 금색으로 표시됩니다.",
                "바늘 설명 아래에 강화 단계별 피해를 표시하고 현재 단계를 강조합니다.",
                "도구와 기술 설명 아래에 강화 단계별 피해를 표시하고 현재 단계를 강조합니다." },
            ["zh"] = new[] { "数据统计", "：", "伤害", "爆炸", "单次", "总计", "最高", "关闭", "开启", "血条", "数字", "血条和数字",
                "敌人生命值", "Boss生命值", "伤害数字", "织针伤害", "工具和技能伤害",
                "显示在被击中的敌人上方，几秒后消失。",
                "战斗期间在屏幕顶部显示Boss名称和长血条。",
                "显示每次攻击扣除的生命值，暴击为金色。",
                "在织针说明下方显示各升级阶段的伤害，并突出当前数值。",
                "在工具和技能说明下方显示各升级阶段的伤害，并突出当前数值。" },
            ["zh_tw"] = new[] { "數據統計", "：", "傷害", "爆炸", "單次", "總計", "最高", "關閉", "開啟", "血條", "數字", "血條和數字",
                "敵人生命值", "Boss生命值", "傷害數字", "織針傷害", "工具和技能傷害",
                "顯示在被擊中的敵人上方，幾秒後消失。",
                "戰鬥期間在螢幕頂部顯示Boss名稱和長血條。",
                "顯示每次攻擊扣除的生命值，暴擊為金色。",
                "在織針說明下方顯示各升級階段的傷害，並突顯目前數值。",
                "在工具和技能說明下方顯示各升級階段的傷害，並突顯目前數值。" }
        };

        /// <summary>Spolszczenie podmienia angielską wersję gry, więc polski jest wtedy, gdy gra jest ustawiona na angielski, a spolszczenie włączone.</summary>
        public static string Current
        {
            get
            {
                string code = Language.CurrentLanguage().ToString().ToLowerInvariant();
                if (code == "en") return PolishOn() ? "pl" : "en";
                return all.ContainsKey(code) ? code : "en";
            }
        }

        public static string Get(T text) => all[Current][(int)text];

        /// <summary>Tagi opcji dla wspólnego menu, we wszystkich językach naraz: menu samo wybiera właściwy.</summary>
        public static object[] Tags(T name, T info, params T[] values) => all.SelectMany(l =>
        {
            string dot = l.Key == "pl" ? "" : "." + l.Key;
            string[] t = l.Value;
            var tags = new List<string> { "nazwa" + dot + "=" + t[(int)name], "wartosci" + dot + "=" + string.Join("|", values.Select(v => t[(int)v]).ToArray()) };
            if (dot != "") { tags.Add("opis" + dot + "=" + t[(int)info]); tags.Add("mod" + dot + "=" + t[(int)T.Mod]); }
            return tags;
        }).Cast<object>().ToArray();

        public static string Polish(T text) => all["pl"][(int)text];

        private static bool PolishOn() => Chainloader.PluginInfos.TryGetValue("pikselyt.silksong.pl", out var info) && (object)info.Instance != null
            && info.Instance.Config.TryGetEntry<bool>("Spolszczenie", "Wlaczone", out var on) && on.Value;
    }
}
