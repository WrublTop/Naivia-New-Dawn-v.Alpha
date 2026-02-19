using C__Programming_Project.GameSystems.Narrative.Engine;

namespace C__Programming_Project.GameSystems.Narrative.Scenes;

public static class ACT_1_Scenes_PL
{
    public static void Register()
    {
        // ═══════════════════════════════════════════════════════════════════════════════════
        // ACT 1 - Main Story Scenes
        // ═══════════════════════════════════════════════════════════════════════════════════

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_001, "IMMERSIO")
            .Narrator("Ciemność na tobie ciąży, wrzyna się w twoją zgrzaną skórę, jak mokra szmata przylega do powiek, przez cienką szparę wchodzi w oczodoły, spowija oczy." +
            " Twoje gardło, teraz zatkane, brutalnie penetrowane przez wilgotny mrok. Uszy zalewają się krwią.")
            .Pause()
            .Narrator("A i tak słyszysz. Coś kapie, tam w oddali. Gdzie jestem? Gdzie mój dziennik, ziemia, powietrze, ciało? Zanikasz, już prawie znikasz. A i tak słyszysz, " +
            "coś kapie. Wciąż, kapie. Tak cicho, spokojnie, krople drapią o powierzchnię.")
            .Pause()
            .Thought("A twoje zakrwawione uszy i tak słyszą, coś kapie. Gdzie czas, czy on też przestał istnieć? Przypomniało mi się! Pięć dni, " +
            "tak powiedziała. Od kiedy, od czego, dlaczego? Pierdolę to...")
            .Pause()
            .ConditionalThought("Dni… Od kiedy Ona używa dni? Może co najwyżej policzyć… zresztą co ona może policzyć? narodziny? Może rozerwane błony, krople wylewającej się brudnej cieczy. " +
            "Tak. To jest Ona. Nie dni. Nigdy dni. Zatem po co to w ogóle powiedziałem? Żuchwa odrywa się, dołącz do Niej.").Insight.DC4
            .Continue(SceneIds.Act1_002)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_002, "IHABITATIO")
            .Narrator("Starasz się poruszyć własne ramię. Przecież wiesz, że przestało być tylko twoje. To nie twoja własność. Przełykasz gorącą, suchą gęstość, " +
            "przepływa przez otchłań twojego gardła. Palce zresztą też przestały się już ciebie słuchać. Zobacz jak żałosny jesteś, jaki zwinięty, przypominasz larwę. Larwa udająca " +
            "człowieka. Chcesz nim być? Człowiekiem.")
            .Pause()
            .Choices()
                .Add("Walcz z Nim.", SceneIds.Act1_002_resist)
                .Add("Masz rację.", SceneIds.Act1_002_accept)
                .Done()
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_002_resist, "INHABITATIO")
            .Thought("No, rusz się do cholery. Nie powstrzyma cię jeśli tylko…!")
            .Pause()
            .Narrator("Twoje ciało ani drgnie.")
            .Pause()
            .Thought("Ona nawet nie istnieje, to tylko kupa rozszarpanego, obcego mięcha. Ot, inkubator, łono poczwarze. Ona nie może cię pragnąć.")
            .Pause()
            .ConditionalThought("Ale ty pragniesz tego matczego łona. Bez niego pozostałbyś kompletnie sam. Musiałbyś sam… MUSIAŁBYŚ SAM.").Resolve.DC6
            .Continue(SceneIds.Act1_002_shared)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_002_accept, "INHABITATIO")
            .Thought("Mamusiu, błagam nie zostawiaj mnie samego. Będę twoją grzeczną pokraką. Rozerwę cię, zepsuję, rozszarpię twoją macicę.")
            .Pause()
            .Narrator("Ona, ona, mamusiu. Jakby ta kupa ścierwa, ligamentum, tkanki obumarłej, stojąca przed tobą miała własną-")
            .Pause()
            .Thought("Ma. Chce mnie. Potrzebuje mnie.")
            .Continue(SceneIds.Act1_002_shared)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_002_shared, "INHABITATIO")
            .Speaker("Matrona").Say("Zostaniesz.")
            .Pause()
            .Narrator("Słowo rozpycha twoją tchawicę, krtań, utyka w gardle. Rozlewa się gorącem pod mostkiem, żebra zaciskają się wokół spragnionych powietrza płuc. Przykazanie.")
            .Pause()
            .Thought("Matrona się nie ukorzy. " +
            "Matrona żąda. Minęło już te pięć dni czy jeszcze nie?! " +
            "Minęło nie minęło. Zaczęło się czy nie?! Coś się dawno temu skończyło - przecież ostatecznie i tak wszystko mi jedno.")
            .Continue(SceneIds.Act1_003)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_003, "VERGIUM")
            .Narrator("Coś dotyka twojej lewej nogi. Obcy chłód przebija się przez warstwy tłuszczu, tkankę podskórną, znajduje ukojenie w żywym, gorącym mięsie. " +
            "Twoja świadomość zapada się w ten punkt.")
            .Pause()
            .Narrator("Vergium. Rdzeń, wciśnięty głęboko w twoją kieszeń. Tam, gdzie zawsze go przed czymś chowasz. Spoczywał tam ukryty odkąd sięgasz pamięcią, " +
            "odkąd z czyichkolwiek ust odważyło się paść słowo Virtia, odkąd wolność zaczęła oznaczać robienie czegokolwiek, dopóki nie spoczywają na tobie oczy Ryvian.")
            .Pause()
            .Speaker("Matrona").Say("Zostaniesz.")
            .Pause()
            .Narrator("Tym razem słowo dociera nawet bliżej. Nie, nie czujesz go w mostku, nie w kościach. W ustach, których nie śmiesz otworzyć, drgającym spazmatycznie języku. " +
            "Wyziera z ciebie jej słowo.")
            .Pause()
            .Thought("Nie, to nie ona. Czy to jest, t o? Rdzeń, ja, my? Czego jeszcze ode mnie pragniesz?! Przecież zostałem! Całe życie… całe swoje życie na tym padole, w Sivren. " +
            "Z tobą, z nim. Oddałem ci swoje wszystko, nigdy się od Ciebie nie odwracając. Wciąż ci mało?! Moja niewola wciąż jest dla ciebie niewystarczająca?")
            .Continue(SceneIds.Act1_004)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_004, "CONDENSATIO")
            .Narrator("Coś się przed tobą poruszyło. Cień cienia. Kształt - zbyt wysoki na człowieczy, zbyt stały na poczwarzy. Miast twarzy, gęstość.")
            .Pause()
            .Narrator("Coś spoczywa z ichniejszych krawędzi. Członki, korzenie, gęstości. Się rozrzedziło się.")
            .Pause()
            .ConditionalThought("Nie pozwalasz, nie tym razem. Ramiona, twoje palce - Jej palce. Znajdź miejsce, w którym mięso przerasta mięsem, krew inkaustuje " +
            "krwią, rwij, grzeb, patrosz. Gorąca ambrozja wylewa się, gdy wydzierasz, rozchylasz nabrzmiałe fałdy. Gdy palce zagłębiają się głębiej, mokre wargi " +
            "zaczynają tryskać posoką, mięso nie chce wypuścić cię ze swojego objęcia. Obdzierasz skórę warstwa za warstwą, chcesz wiedzieć co kryje się wewnątrz, " +
            "chcesz wiedzieć co tak rozkosznie się wylęga, spośród stężeń jej wnętrzności. N i e  p r z e s t a w a j. Włókna odpuszczają z tym przyjemnym, zakazanym " +
            "mokrym dźwiękiem. Krew, posoka, wody porodowe, bez znaczenia, spływają po twojej skórze, wsiąkają w nią. Więcej. G ł ę b i e j. Znajdź rdzeń, znajdź puls. " +
            "Wyjmij to. Utul do piersi. RZUĆ TYM. Zajmij jego miejsce. Już nie wiesz czy wciąż grzebiesz, czy sam nie wypływasz z rozdartych warg, rodzisz się. Nawet się nie " +
            "poruszyłeś. Kształt wciąż gęstwi się tuż przed tobą. Obserwuje.").Vigor.DC6
            .Continue(SceneIds.Act1_005)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_005, "QUINQUIDUUM")
            .Speaker("Matrona").Say("Pięć dni. Pięć dni, a wtedy...")
            .Pause()
            .Narrator("Nie kończy, nie musi kończyć. Twoje trzewia odpowiadają powolnym, cierpkim uściskiem. Ta sama reakcja, jak przy ciele za Sivren, wtedy kiedy pierwszy " +
            "raz zobaczyłeś je na własne oczy.")
            .Pause()
            .Thought("Pięć dni… do czego dokładnie? Aż się stąd wydostanę Aż eksplodujesz Odkąd zginęła… Od kiedy rdzeń spoczywa głęboko w mojej kieszeni. Pięć dni aż co?! Nie. " +
            "Nic się tu nie skończy. To trwa, rozrzedza się. Rzedziej rzadziej rzedziej.")
            .Continue(SceneIds.Act1_006)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_006, "ELDRIC")
            .Narrator("Z miejsca nieco rzedszego dochodzi cię głos. Tym razem prawdziwy? Ludzki, z tym dobrze poznanym już zgrzytem, który martwił go od kilku cykli, którego zdawał się nie słyszeć.")
            .Pause()
            .Speaker("Eldric").Say("Wstawaj, słyszysz? Idziemy.")
            .Pause()
            .Narrator("Bursztynowe promienie słoneczne przepuszczają swój pierwszy atak. Pomiędzy pierwszym, a następnym uderzeniem serca - matrona znika - choć wprawdzie się jej nawet nie widziało. " +
            "Drugi atak, naczyniówka bursztynowem światłem zalana. Wszystko co ci pozostało, to znajomy chłód w lewej kieszeni.")
            .Pause()
            .Thought("Pięć dni, powiedziała. Albo też ja wypowiedziałem to jej otworem. Bez różnicy. Udam, że nie pamiętam. On spyta, zawsze pyta. Ja odpowiem, jak zawsze, zbyt późno, zbyt niewiele, " +
            "za cicho, skłamię.")
            .Pause()
            .Speaker("Eldric").Say("Gotów? Pamiętasz chyba, że... \n[italic]Zatrzymuje się, spogląda łapczywie.[/] \nSłyszysz? Gdzie dziś idziemy, hm?!")
            .Pause()
            .Narrator("Decydujesz się milczeć. Nie dlatego, że nie masz odpowiedzi, ale dlatego, że każda spowiedź byłaby kłamliwa - a cisza tu - w Virtii - " +
            "wymowniejsza jest od słów. Jedyny szczery sposób na rozpoczęcie dnia.")
            .Pause()
            .Thought("Niegotowy, jak zwykle. Nigdy nie byłem. Nigdy nie będę. A zatem idziemy.")
            .Pause()
            .Narrator("Eldric nie czeka na słowa. Ręka spoczywa na twoim kościstym barku, palce wrzynają się w tkankę. Parzy. Ciąży. Delikatny dotyk pozbawiony gęstości.")
            .Pause()
            .Speaker("Eldric").Say("Na nogi, matrona nie będzie czekać na nasze wahanie.")
            .Pause()
            .Narrator("Bursztyn przenika jeszcze głębiej. Ciemność wycofuje się wgłąb twojej czaszki, pozostawiając nieprzyjemny, płytki posmak: pięć dni, " +
            "Vergium w kieszeni, i solidny ciężar decyzji, podjętej już gdzieś poza tobą.")
            .Continue(SceneIds.Act1_007)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_007, "SEPTENTRIO")
            .Narrator("Przejście zamyka się za twoimi plecami. Włókna Velmowe kurczą się wydając mokry, organiczny dźwięk. Postanowiły pozostawić cię na pastwę losu, " +
            "teraz należysz do świata po drugiej stronie.")
            .Pause()
            .Thought("Wewnątrz czujesz lepkie ciepło, stęchłe powietrze, ostatnie echa jej głosu.")
            .Pause()
            .Thought("Na zewnątrz, Sivren. Oczy. Tak wiele oczu...")
            .Pause()
            .Narrator("Rdzeń wciąż tkwi wewnątrz twojej kieszeni. Cichy, gęsty werdykt. Już nawet nie chłodny - po prostu obecny. Drugie serce odmawiające bicia w rytmie tego " +
            "w twojej piersi.")
            .Pause()
            .Thought("To obnażające, teraz zadecydują czym jesteś.")
            .Pause()
            .Narrator("Eldric przy tobie stoi, nie całkiem z przodu, nie z tyłu. Trygonomeria odpowiedzialności. Odchrząkuje, jakby szykował się do przemowy.")
            .Pause()
            .Speaker("Eldric").Say("Północ. Pójdziemy przez północne rozdroża wioski")
            .Pause()
            .Narrator("To wszystko co miał do powiedzenia, choć co oczywiste... tutaj, w Virtii, słowa są tylko pozorem, warstwą wierzchnią. Rozdrap ją, przecież już jesteś w " +
            "tym wyśmienity. W rozszarpywaniu, znaczy się.")
            .Pause()
            .Thought("Północ, tam gdzie velm pnie się wyżej, tworzy gęstsze struktury quasi-organiczne, cienie tańczą po włóknistych konstrukcjach, odbijają się " +
            "od zwróconych w twoją stronę przekrwionych białek ocznych. Puste naczynia, puste spojrzenia - szukają twojej sylwetki, wpatrują się w nią - to " +
            "parada, a ty jesteś tutaj przedstawieniem.")
            .Pause()
            .Narrator("Kobieta bezwiednie opiera się o framugę skoliotyczną. Jej oczy wywrócone, jakby zaraz wypaść miały z oczodołów, zwrócone ku bursztynowi, " +
            "gałki zabarwione bursztynowym nalotem. Źrenice czarne jak vergium, unikające twojej sylwetki z tym dziwnym, sztucznym refleksem.")
            .Pause()
            .Narrator("Kolejne gałki obrócone w twoim kierunku - dziecięce. Stawy velmowe, łamliwe, włókna kolagenowe, niezdolne do ruchu chyba. Korzeń nieruchomy " +
            "wyciągnięty w twoim kierunku, zgrzyt mineralny - kubeł wypełniony po brzegi brodawkami suchemi. Powietrze rzednieje.")
            .Pause()
            .Narrator("Czas zrzedził się także. Nie. Zamroził się, teraz dopiero topnieje. Truchło czasu jęczy teraz spazmatycznie, zapiera się o ziemię kopczystą, wierzga " +
            "kończynami odmorożonymi i gryzie. Kukła wchodzi na scenę.")
            .Pause()
            .Thought("Pięć dni. Powiedziała pięć dni.")
            .Pause()
            .Narrator("Dłoń Eldrica znów spotyka się z twoim szkieletem. Kość uległa złamaniu - powiedziałaby - ontologicznemu - dodałby.")
            .Pause()
            .Speaker("Eldric").Say("Nie zaprzątaj sobie tym zbytnio głowy. Pamiętaj. To wciąż twój dom, twoje dziedzictwo.")
            .Pause()
            .Thought("Doprawdy? Truchło nie zdążyło jeszcze stężeć, zbyt wcześnie na żądanie ode mnie werdyktu Eldricu. Proces jest w toku.")
            .Pause()
            .Narrator("Promenada kopczysta, wilgotna oczekuje stąpnięca buciora włóknistego. Choćby na chwilę powrotu do naturalnego stanu rzeczy. Wiesz, " +
            "że w następnym kroku chodzić nie może o dystans, a to to jak głęboko podeszwa wryje się w mazowy grunt.")
            .Pause()
            .Choices()
                .Add("Pochyl własne oblicze w ofierze pokory. Ukorz się.", SceneIds.Act1_007a)
                .Add("Postaw opór, to ty tu jesteś Władcą Północnych Rubieży! Spraw by to oni się przed tobą ukorzyli.", SceneIds.Act1_007b)
                .Add("To przedstaienie, w którym ty jesteś gwiazdą. Wejdź w powierzoną ci rolę.", SceneIds.Act1_007c)
                .Done()
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_007a, "ADORA")
            .Narrator("Skłoniłeś oblicze swe ku ziemi jałowej na znak poddaństwa, wszakże bacząc, byś karku swego nie złamał.")
            .Pause()
            .Narrator("Oto ramiona twe lękliwie się kurczą, a wzrok twój ku mirsze się zwraca, jakobyś w tej ziemi tajemnicy wielkiej upatrywał.")
            .Pause()
            .Narrator("Tedyś postąpił naprzód.")
            .Pause()
            .Narrator("I stała ona w drzwiach serpentynowych, rzedkim bursztynem oblana - kształt powstający na skraju spojrzenia. I nie raczyłeś jej " +
            "poufałością spojrzenia swego, aniś nie kusił źrenic swych jej geometrią przeklętą. Nie wołałeś o sąd nad sobą, by nie sycić jej ucha skargą ciała " +
            "swego, co w milczeniu gęstnieje.")
            .Pause()
            .Thought("Niechajże pożerają nas wzrokiem, wszak to jeno cień na velmie obłudnym. Ty zaś krztusisz się ich obecnością, jakobyś pił krew własną. " +
            "W tobie serce moje zamiera, jakobyś pod pręgierzem stał, kar własnych upatrując. Pojmij, iż poddaństwo to pieśń uciśnionych, a tutaj śpiewają " +
            "ją każdym drgnieniem członków swoich zmierzłych.")
            .Pause()
            .Narrator("Czujesz jak palce ojcowskie zagłębiają się w twe pokorne ciało. Ten kąt spojrzenia kanciasty, te kroki ociężałe, ku ziemi lgnące – " +
            "nosi on te stygmaty symetryczne do twych własnych. Albowiem nie ty jeden, jako się widzi, uczyniłeś z pieśni głuchej, paradną.")
            .Pause()
            .Speaker("Eldric").Say("Nie trzymaj w sobie tego wstydu. Lud dostrzeże tyle, ile mu pokażesz, a napatrzyli się już wystarczająco wiele na nasze cierpienia.")
            .Pause()
            .Speaker("Parodos").Say("Oto ofiaruje nam krzywiznę swego kręgosłupa. Odsłoń otchłań swego virtiańskiego rdzenia, zasiej go w tej jałowej glebie, byśmy mogli " +
            "po nim deptać. Pozwól nam przyjąć ten dar rozkoszny.")
            .Pause()
            .Narrator("W miarę jak architektonika włóknista rzednieje, gleba jawi się bardziej kuszącą, lecz twój kark pozostaje sztywny, zgrzyt kręgów zakleszczonych boleśnie. " +
            "Trzeszczy to tępym bólem pokornym – najwyższa pokuta złożona kopcom i brodawkom dawno już zatęchłym, godne to i cynicznego szyderstwa.")
            .Pause()
            .Speaker("Eldric").Say("Przedarliśmy się.")
            .Continue(SceneIds.Act1_008)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_007b, "SUBICE")
            .Narrator("Mierzysz się z ich atroficznymi obliczami. Zmuszasz tę łykowatą kohortę do uznania twojego anatomicznego imperatywu – wertykalności kręgowej, " +
            "formę w obliczu rzednącej tkanki.")
            .Pause()
            .Narrator("Egzekwujesz rigorus verticalis. Kręgi kruszą się pod naporem pionowym, antygrawitacyjnym. Atawizm embrionalnego lęku — ta ostatnia pokusa " +
            "powrotu do stanu larwalnego — goreje po raz ostatni. Zdradzasz ją. Unosisz spojrzenie.")
            .Narrator("W skoliotycznym cieniu pierwszego ościeża – kolejna sivreńska, astrukturalna iteracja tkanki. Jej wzrok sczepia się z twoją wertykalnością. " +
            "Spogląda na ciebie naga optyka atrofii.")
            .Pause()
            .Thought("Brutalna taksacja gęstości. Mój wertykalny monolit kontra jej sivreński ubytek.")
            .Pause()
            .Thought("To ryzykowne wychylenie statystyczne poza nawias lokalnej entropii. Utrzymywanie tej geometrii wbrew sivreńskiemu uciskowi kinetycznemu… " +
            "ten subiektywizm biologiczny kruszy skronie, wbija je w kory przedczołowe.")
            .Pause()
            .Speaker("Ty").Say("Czyżbym... zbłądził?")
            .Pause()
            .Speaker("Eldric").Say("To zależy. Żyjesz tu i chcesz dać się zmiażdżyć czy tylko forsujesz tranzyt?")
            .Thought("Artykułujesz milczenie, które w końcu wygnie twój kręgosłup.")
            .Speaker("Parodos").Say("Oto kręgosłup wzbraniający się przed ugięciem, uzurpator hegemonii skoliotycznej. Nie kroczysz wszak dumnie, a " +
            "jedynie gorszysz swą kakomorfią wertykalną lud czysty. Odejdź, klątwę kręgów własnych na barkach ciągnąc.")
            .Pause()
            .Narrator("W miarę jak architektonika włóknista rzednieje, głucha cisza stacza się na twoje barki. Zakłóca ją jedynie rytmiczny łomot podeszew o " +
            "mazowy grunt. Na twoich skroniach spoczywa mitra, cylicjum prostopadłe.")
            .Continue(SceneIds.Act1_008)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_007c, "MIMICRY")
            .Narrator("Decyzja nie zapada z twojej woli, nadnercza prowadzą cię w stronę ostatecznego upodlenia.")
            .Pause()
            .Narrator("Proszę spojrzeć! Nasz akwilibrysta, jaki on swawolny, figlarz rasowy przezentuje przed Państwem pantomimę larwalną! Proszę o gromkie brawa!")
            .Pause()
            .Narrator("Twoje kręgi, teraz wyzwolone, poddałeś się ciemiężnej grawitacji, znalazłeś wektor najniższego oporu.")
            .Pause()
            .Thought("Mesdames et Messieurs! Voici l'entrée... Humillis!")
            .Pause()
            .Narrator("Przyjmujesz postawę Humillisa. Broczysz w mazi, płaszczysz się przed cieniem skoliotycznym - zaszczuty, oślepiony wiązką bursztynową.")
            .Pause()
            .Thought("Cynizm petryfikuje kość. Kiedy pycha może cię sporo kosztować, obłuda wartko tłoczy tętno do moich żył. Moja konstrukcja tkankowa z wolna, " +
            "lecz pewnie przekształca się w fizjologię Humilisową.")
            .Pause()
            .Narrator("Eldric odwraca wzrok, z tą samą awersją somatyczną, z jaką obserwuje się dysfunkcyjne, niekontrolowane odruchy fizjologiczne.")
            .Pause()
            .Speaker("Parodos").Say("Kręgi jego zwierają się w grań wynaturzoną, humillisową. Ofiaruje nam skórę bestii nędznej, lecz skąpi ścierwa sycącego, " +
            "co pod nią spoczywa. Naczynie to próżne, z tkanki wyzbyte, na potępienie, erozję wapienną skazane.")
            .Pause()
            .Thought("Impuls elektryczny, artysta pieprzony. Uśmiechało się.")
            .Continue(SceneIds.Act1_008)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_008, "VIATOR")
            .Narrator("Ścieżka do Torvetha oferuje swój pierwszy memoriał. Zwłoki ułożone w obscenicznej asymetrii członków, twarzą w dół, usta, nos i uszy zalane mazią. " +
            "Zsunięte do koryta, jakby ktoś życzliwy złapał nader tęgo za kończyny i uprzątnął ciało z drogi - niestety biedak zmęczyć się musiał okropnie, bo stopa wciąż wadzić " +
            "może niektórym przechodniom nadgorliwym.")
            .Pause()
            .Narrator("Z dystansu - zaledwie maź nabrzmiała. Teraz detale narzucają się natarczywe.")
            .Pause()
            .Thought("Nie patrz. To nie widok zbawienny. Doskonale wiesz, co tam leży. Dlaczego więc...?.")
            .Pause()
            .Narrator("Kark gwałtem oderwany od torsu. Strzępy włókniste, jak przędza związane kurczowo podtrzymują czaszkę ociężałą. Tkanka rozdarta, obnaża lśniącą biel " +
            "zerwanych ścięgien, demonstruje ciężar miażdżący surowe mięso gardzieli. Gęsty karmin wysączony ze zmasakrowanych żył i tętnic ubarwia kielich tchawiczy, " +
            "przesiąka, inkaustuje włóknisty kołnierz.")
            .Pause()
            .Narrator("A jednak twarz wtłoczona w maź cechuje się pretensonalną wręcz ataraksją. Tkanka wciąż jędrna, napięta, soczysta. Czyżby sprawcą był erotoman grdyki, " +
            "szowinista przełykowy?")
            .Pause()
            .Thought("Nie dław się. Zduś to. Nie waż się, kurwa, rzygać. Pierdolony sentymentalizm.")
            .Pause()
            .Narrator("Mózg gadzi przejmuje kontrolę motoryczną, pierdoląc protokoły kory przedczołowej. Świadomość nie nadąża, palce już chciwie obmacują kieszenie. Vergium, " +
            "iniekcja, alchemiczny strzał w żyłę.")
            .Pause()
            .Speaker("Eldric").Say("Nie zbliżaj się. Nie zakłócaj mu... uczty. Chłop tak bardzo kochał tę ziemię, że postanowił sprawdzić gęstość mazi własnym przełykiem. " +
            "To się dopiero nazywa patriotyzm trzewny \n \n ...Zostaw. Niech droga zdecyduje, co dalej z nim począć.")
            .Pause()
            .Speaker("Ty").Say("Cóż, o własnych siłach raczej się stąd nie ruszy.")
            .Pause()
            .Speaker("Eldric").Say("Skończ z cynizmem, do kogo myślisz, że się odzwasz? On nie jest stąd. Nikt z Sivren nie pochowa go w naszej ziemi. Będzie musiał poczekać, aż bracia " +
            "urządzą mu holokaust. ")
            .Pause()
            .Thought("Żadnego wahania. Myśli, że wrócą, że to tylko kwestia czasu.")
            .Pause()
            .Speaker("Ty").Say("Więc masz nadzieję, że zapuści tu korzenie.")
            .Pause()
            .Narrator("Zmiana w gęstości atmosferycznej. Niedostrzegalna dla ślepi podążających za wami z Sivren. Oddech Eldrica tężeje – płytko, szybko, łap powietrze.")
            .Pause()
            .Speaker("Eldric").Say("Porzuciłem nadzieję. Po prostu przyjmuję to, co postanowi droga.")
            .Pause()
            .Thought("Droga zadecyduje. Droga zadecyduje. Droga zadecyduje. Droga, kurwa zadecyduje. Litania recytowana ku udręce podniebienia. Droga zadecyduje, " +
            "nagnie tkankę Naivską. Droga zadecyduje, wyprze Ryvianina w geście wymiotnym. Droga zadecyduje, byśmy my nie musieli.")
            .Pause()
            .Narrator("Jego palce wciąż wrzynają się głęboko w twoją tkankę, ale wektor nacisku uległ zmianie. To już nie jest tylko gęsty afekt, buciory z mokrym mlasknięciem " +
            "morfują się z gruntem. Eldric dławi twój ruch, trzyma cię w ryzach z przerażeniem kogoś, kto lęka się, iż zaraz zacieśnisz dystans dzielący cię z ciałem.")
            .Pause()
            .Thought("Wie. Poznał się na moim rdzeniu, anatomii cierpienia. Jeśli wrócą, będą pytać o ciało, przyjrzą się bliżej Sivren, nam.")
            .Pause()
            .Speaker("Ty").Say("Co jeśli spytają dlaczego sami go nie spaliliśmy?")
            .Pause()
            .Speaker("Eldric").Say("Wtedy powiemy im prawdę. Że nie mogliśmy.")
            .Pause()
            .Narrator("Wzrok Eldrica  spoczywa na twojej wątłej sylwetce - twoja twarz, dłoń wciąż w kieszeni, pobielałe palce frentycznie zaciśnięte na rdzeniu.")
            .Pause()
            .Speaker("Eldric").Say("Chyba że sugerujesz, byśmy jednak coś z nim zrobili. Czy to właśnie próbujesz mi zasugerować?")
            .Pause()
            .Choices()
                .Add("Musimy poznać przyczynę mordu.", SceneIds.DemoEnd)
                .Add("Urządzimy własny holokaust.", SceneIds.DemoEnd)
                .Add("Droga zdecydowała.", SceneIds.DemoEnd)
                .Add("Rdzeń, jeśli ma jakiś przy sobie, muszę go mieć.", SceneIds.DemoEnd)
                .Add("[[Wkop ścierwo w maź]]", SceneIds.DemoEnd)
                .Done()
            .Build());

        // ═══════════════════════════════════════════════════════════════════════════════════
        // ACT 1 - Scene 008 Branches (English - awaiting translation)
        // All branches lead to DemoEnd until content is completed
        // ═══════════════════════════════════════════════════════════════════════════════════

        // TODO: Translate to Polish when writing full content
        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_008a, "CRIME SCENE")
            .Narrator("Your eyes spark with morbid curiosity. The shape of violence you've been so secretly craving, but never seen this close.")
            .Pause()
            .Speaker("Eldric").Say("You want to examine him.")
            .Pause()
            .Thought("Where did the weight go?")
            .Pause()
            .Speaker("Ty").Say("Someone should.")
            .Pause()
            .Speaker("Eldric").Say("Someone did. Six cycles ago. Eyes looked. Mouths stayed shut. " +
            "That was the examination. That was the verdict.")
            .Pause()
            .Narrator("He steps back. Not far — three steps. That precise distance. Length of disavowal.")
            .Pause()
            .Speaker("Ty").Say("And that must be really fucking convenient for you.")
            .Pause()
            .Thought("He will not stop you. He will not help you. He will watch. " +
            "That is the most Virtian thing he could do.")
            .Pause()
            .Narrator("You do not move closer. Not yet. The nausea from moments ago still claws " +
            "at your throat.")
            .Pause()
            .Thought("Six cycles. He has been lying here for six fucking cycles. Everyone who walked this road " +
            "stepped around him. Looked away. Kept walking.")
            .Pause()
            .Thought("The village decided: there is no body. " +
            "And now you want to make it exist again.")
            .Pause()
            .Speaker("Eldric").Say("If you touch him, it becomes your responsibility. You know that.")
            .Pause()
            .Narrator("You know it too well. Six cycles of careful, practiced " +
            "ignorance, undone by the curiosity of one hand.")
            .Pause()
            .Narrator("The body waits. Patient. It has been patient for six cycles. It can wait a little longer.")
            .Pause()
            .Narrator("You crouch. Not close enough to touch — close enough to see.")
            .Pause()
            .Thought("The throat tells one story. The body tells the other. The ground around him — " +
            "if it tells anything at all — whispers in a language you're not sure you want to learn.")
            .Pause()
            .Narrator("Eldric's shadow falls across the corpse. He hasn't moved. He won't move.")
            .Pause()
            .Choices()
                .Add("The wound. Start with what killed him.", SceneIds.Act1_008a1)
                .Add("His belongings. Start with who he was.", SceneIds.Act1_008a2)
                .Add("Step back. See the whole picture first.", SceneIds.Act1_008a3)
                .Done()
            .Build());

        // TODO: Translate to Polish - examining the wound
        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_008a1, "THE WOUND")
            .Narrator("The wound opens for you as if it was something intimate. Like a secret the flesh was never meant to betray")
            .Pause()
            .Thought("Look. You wanted this. Now look.")
            .Pause()
            .Narrator("Your eyes trace the edges. The torn meat has dried into something resembling velm's sinewy texture.")
            .Pause()
            .Thought("Fascinating. The word rises unbidden. Disgusting. That one follows. They collide in your chest, clawing for " +
            "room like two starving beasts shoved into a single burrow.")
            .Pause()
            .Thought("Wonder about the mechanics of it. Maybe he fell. Maybe a branch developed a sudden, violent interest in his throat?")
            .Pause()
            .Thought("It's an obvious lie, isn't it?")
            .Pause()
            .ConditionalThought("[INSIGHT] The tear looks like it started, stopped, started again. And his hands — just open. No defense. No reaching. Am I even right about the body being moved? What the fuck happened here.").Insight.DC6
            .Pause()
            .Narrator("Something stirs in your stomach. Not nausea — something lower. " +
            "Something that watches this massacred throat and feels... what?")
            .Pause()
            .Thought("Don't name it. If you name it, it becomes real.")
            .Pause()
            .Thought("The shadow on my back. Stop judging me.")
            .Pause()
            .Speaker("Eldric").Say("Well?")
            .Pause()
            .Speaker("You").Say("Nothing.")
            .Pause()
            .Speaker("Eldric").Say("Some things don't just answer when you ask them.")
            .Pause()
            .Narrator("You stand up. Your knees crack.")
            .Pause()
            .Narrator("The thing in your stomach. Still there.")
            .Continue(SceneIds.DemoEnd)
            .Build());

        // TODO: Translate to Polish - examining belongings (placeholder)
        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_008a2, "HIS BELONGINGS")
            .Continue(SceneIds.DemoEnd)
            .Build());

        // TODO: Translate to Polish - stepping back (placeholder)
        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_008a3, "STEP BACK")
            .Continue(SceneIds.DemoEnd)
            .Build());

        // TODO: Translate to Polish - burning the body (placeholder)
        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_008b, "BURN HIM TONIGHT")
            .Continue(SceneIds.DemoEnd)
            .Build());

        // TODO: Translate to Polish - keep walking (placeholder)
        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_008c, "KEEP WALKING")
            .Continue(SceneIds.DemoEnd)
            .Build());

        // TODO: Translate to Polish - taking the core (placeholder)
        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_008d, "TAKE HIS CORE")
            .Continue(SceneIds.DemoEnd)
            .Build());

        // TODO: Translate to Polish - kicking the body (placeholder)
        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_008e, "KICK THE BODY INTO THE DITCH")
            .Continue(SceneIds.DemoEnd)
            .Build());

        // ═══════════════════════════════════════════════════════════════════════════════════
        // DUAL STREAM TEST SCENE (English - testing feature)
        // ═══════════════════════════════════════════════════════════════════════════════════

        SceneRegistry.Register(new ScriptedScene(SceneIds.DualStreamTest, "DUAL STREAM TEST")
            .Narrator("This is a test of the dual stream system. Hold LEFT or RIGHT arrow to focus on a stream.")
            .Pause()
            .DualStream(
                "The external world speaks in measured tones. " +
                "Eldric walks ahead, his boots crunching on frost-hardened earth. " +
                "The village lies beyond the next ridge. Smoke rises in thin columns. " +
                "Someone is burning something. The smell reaches you — wet wood, old cloth. " +
                "Behind you, the forest closes like a wound healing. " +
                "The road narrows. The sky dims. The cold bites deeper.",

                "She is still there, behind your eyes. Waiting. " +
                "The cold in your pocket pulses — or does it? Your fingers twitch toward it. " +
                "Her voice is not a voice. It is pressure. It is the way your lungs forget to expand. " +
                "You were hers before you were anything else. You will be hers after you are nothing. " +
                "The village means nothing. The smoke means nothing. Only the return matters. " +
                "Only the warmth that was never warmth. Only the mother that was never mother."
            )
            .Pause()
            .Narrator("The dual stream moment has ended. What did you hear? What did you miss?")
            .Continue(SceneIds.DemoEnd)
            .Build());
    }
}
