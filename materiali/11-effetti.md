# Lezione 11 — La gara degli effetti sul tetto di Capodanno: la guida

Questa è la guida da tenere aperta mentre gareggi. Ci ho messo le regole della gara, il trucco del mestiere di ogni round, le ricette dei cinque effetti, le stesse del tutorial, il laboratorio del flipbook, la finale sul visore e la consegna. E ci ho messo tutte le regole che Meta e Unity danno sugli effetti. Ogni regola ha il suo link, e in fondo trovi l'elenco completo delle fonti.

## 1. La gara e il budget
**Il posto.** È la notte di Capodanno, su un tetto in città. Tutto attorno c'è la città vera: il cielo è una foto a 360 gradi di Poly Haven, `rooftop_night`, e fa anche la luce dell'ambiente. Sul tetto ci sono un bidone-stufa, qualche barile, il condizionatore, un tubo dell'aria, una bombola del gas, uno sgabello e le lanterne. I modelli vengono da Poly Haven e sono CC0, cioè liberi: si possono usare e cambiare senza chiedere il permesso.

**Oggi crei tu.** Nelle lezioni scorse curavi il lavoro fatto male da uno studio. Oggi no: lo studio degli effetti sei tu. Un **effetto** è il fuoco, il fumo, la neve, le scintille, i fuochi d'artificio: cose fatte di tante **particelle**, piccole immagini che nascono, si muovono e muoiono. In Unity le crea il **Particle System**, un componente che si mette su un oggetto.

**La gara.** Si gareggia a round: tre round a tema e una finale.

| Round | Il tema | La sfida in più |
|---|---|---|
| 1 · Il fuoco | il fuoco nel bidone | la stellina, quella che si tiene in mano |
| 2 · L'aria | la neve attorno a chi guarda e il vapore che esce dal tubo | la neve col VFX Graph, sul PC |
| 3 · I fuochi | i fuochi d'artificio: i razzi, le scie, le esplosioni | la scritta di scintille |
| Finale · Mezzanotte | tutti i tuoi effetti insieme, sul visore | lo spettacolo più bello che resta a 90 |

Fra il round 2 e il round 3 ci sono la pausa e il laboratorio: il flipbook del fuoco, in Blender.

Ogni round dura 50 minuti:
1. **il trucco del mestiere**, 10 minuti: ti spiego la regola del round, con le parole di Meta e di Unity. La pagina del tutorial te la ricorda, coi link;
2. **la ricetta**, 5 minuti: i valori di partenza. Nel tutorial ogni compito ha la sua ricetta: se ti blocchi, la apri e parti da lì;
3. **la creazione**, 25 minuti: fai il tuo effetto col contatore acceso, dentro il budget;
4. **la passerella e il voto**, 10 minuti.

Se finisci presto, rifinisci il tuo effetto o fai la sfida in più. Da soli o a coppie lo decidiamo in aula.

**La passerella e i punti.** La passerella è un giro delle postazioni. Prima del giro guarda la pagina di verifica del round, nel tutorial: se è **Fatto**, il tuo effetto sta nel budget. Poi entra in Play, resta sul **Display 1** e porta il rig vicino alla tua postazione: chi passa vede il tuo effetto e, in alto a sinistra, il contatore, che si vede solo sul Display 1. Nel round 2 mettiti accanto allo sfiato: la neve ti segue, e si vedono tutti e due. Giriamo tutti per 5 minuti a guardare gli effetti degli altri, e alla fine si vota per alzata di mano. Ai primi tre del round vanno 3, 2 e 1 punto. Se il contatore del tuo effetto è rosso, cioè fuori budget, non vai in passerella e non si vota. La classifica la tengo io alla lavagna, e la finale vale doppio.

**Perché un budget.** Il costo di un effetto, su un visore, sta quasi tutto nei pixel. Ogni particella è un quadrato con un'immagine, la **texture**, sempre girato verso chi guarda. La scheda video del visore, la **GPU**, colora ogni pixel del quadrato, anche quelli trasparenti. E lo fa una volta per ogni strato: dove dieci particelle si sovrappongono, quel pixel lo colora dieci volte. Il disegno in più si chiama **overdraw**: l'hai visto coi vetri della lezione 7. Il Quest 3S, 90 volte al secondo, disegna un **frame**: due immagini, una per occhio. A 90 Hz ogni frame ha **11,1 ms** ([Meta, Basic Optimization Workflow](https://developers.meta.com/vr/documentation/unity/po-perf-opt-mobile/)). Per questo pochi quadrati grandi davanti agli occhi costano più di migliaia di scintille piccole.

**Il budget.** Ogni postazione ha il suo, scritto sul cartello. Sono tre numeri:
- **le particelle**: quante ne vivono insieme, al massimo;
- **gli schermi**: quante volte l'effetto ridipinge l'immagine intera, visto dalla camera del giudice. 1 vuol dire «tutta l'immagine, una volta in più». 0,5 vuol dire metà dell'immagine una volta in più, oppure un quarto due volte;
- **la memoria delle texture sul visore**, in MB, come nella lezione 9.

| Effetto | Particelle | Schermi | Texture sul visore |
|---|---|---|---|
| Il fuoco | 40 | 0,15 | 1 MB |
| Il fuoco col flipbook (il laboratorio) | 10 | 0,2 | 1 MB |
| La neve | 400 | 0,05 | 0,5 MB |
| Il vapore | 25 | 0,6 | 0,5 MB |
| I fuochi, al culmine | 600 | 0,05 | 0,5 MB |
| La stellina | 150 | 0,05 | 0,5 MB |

I budget vengono dalle mie versioni dei cinque effetti, belle e oneste: le mie ci stanno dentro con margine. Se un cartello dice un numero diverso da questa tabella, vale il cartello.

Guarda la neve e il vapore: 400 particelle contro 25, ma il vapore può ridipingere tre volte tanto. Te lo spiego nel round 2.

**Le regole di Meta.**
- [Meta, Basic Optimization Workflow](https://developers.meta.com/vr/documentation/unity/po-perf-opt-mobile/): a 90 Hz ogni frame dura 11,1 ms. È la pagina dei due test della lezione 5. Nel secondo si abbassa di molto la risoluzione: se l'app va meglio, il lavoro sta nei pixel. Meta la chiama «fragment-bound», o «fill-bound».
- [Meta, Android Development](https://developers.meta.com/vr/documentation/unity/unity-mobile-performance-intro/): gli oggetti trasparenti si disegnano dal più lontano al più vicino, e pagano l'overdraw. Evita la geometria trasparente sovrapposta, «per esempio effetti di particelle densi». Tieni la trasparenza al minimo. Fai attenzione al **fillrate**, cioè a quanti pixel la GPU deve colorare.
- [Meta, le pipeline della GPU](https://developers.meta.com/vr/documentation/unity/po-advanced-gpu-pipelines/): quando un colore si mescola a quello di sotto, la GPU deve anche rileggere il colore che c'era. Più geometria sovrapposta vuol dire più letture e più scritture.
- [Meta, le prestazioni nel WebXR](https://developers.meta.com/vr/documentation/web/webxr-perf-bp/): le particelle possono essere la versione estrema dell'overdraw. E una cosa che sfuma fino a sparire, finché la disegni, probabilmente la paghi per intero.
- [Meta, l'analisi dei draw call](https://developers.meta.com/vr/documentation/unity/po-draw-call-analysis/): la trasparenza «non è economica».
- [Meta, Balancing art and performance](https://developers.meta.com/vr/design/art-and-performance/): tutto, anche gli effetti di particelle, deve stare nel budget dei triangoli. Gli effetti che coprono lo schermo intero aggiungono un costo di fillrate importante.
- [Meta, Best practices for VR](https://developers.meta.com/vr/documentation/unity/unity-best-practices-intro/): sui dispositivi mobili, come il Quest, una texture più grande di 2048 × 2048 è eccessiva.
- [Meta, il confronto dei visori](https://developers.meta.com/vr/resources/compare-devices/): il Quest 3S ha uno schermo da 1832 × 1920 pixel per occhio, e un sistema Android.

**Le regole di Unity.**
- [Unity, l'e-book sulle prestazioni](https://cdn.bfldr.com/S5BC9Y64/at/3mp8w3wk36k2k6mmj5pbbr/Optimize_your_game_performance_for_mobile__XR__and_the_web_in_Unity_Unity_6_edition_e-book.pdf): non disegnare immagini trasparenti o semitrasparenti che non servono, e non sovrapporre immagini o effetti che si vedono appena: sulle piattaforme mobili l'overdraw e la trasparenza si pagano. Gli effetti a schermo intero, come i bagliori, possono rallentare tutto in modo drammatico. In VR, a 90 fps, il frame ha 11,11 ms. E sui dispositivi mobili, che si scaldano, conviene usarne in genere solo circa il 65%, per lasciarli raffreddare fra un frame e l'altro.
- [Unity, il modulo principale](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-main-module): fermare la simulazione quando l'effetto è fuori dalla vista è la scelta più efficiente. **Always Simulate** è utile per gli effetti che partono una volta, come i fuochi d'artificio. **Max Particles** è il numero massimo di particelle vive insieme. **Ring Buffer Mode** tiene vive le particelle finché non arrivano a **Max Particles**, invece di farle morire a fine vita.
- [Unity, la modalità Pause and Catch-up](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/particlesystemcullingmode/pauseandcatchup): se il sistema si muove, soprattutto con la **Simulation Space** su **World**, usa **Always Simulate**.
- [Unity, il modulo Renderer](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-renderer-module): **Max Particle Size** è la grandezza massima di una particella, come frazione dell'immagine. Spegnere **Allow Roll** può essere particolarmente utile in VR.
- [Unity, le luci e le scie delle particelle](https://docs.unity.com/en-us/engine/6000.3/manual/particle-lights-trails): le luci in tempo reale costano molto, e con le ombre ancora di più.
- [Unity, le collisioni delle particelle](https://docs.unity.com/en-us/engine/6000.3/manual/particle-collisions): **Planes** costa meno di **World**.
- [Unity, il modulo Collision](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-collision-module): la qualità **High** è la più pesante.
- [Unity, il modulo Noise](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-noise-module): ogni **Octave** in più aggiunge molto al costo; una **Quality** più bassa lo riduce molto.
- [Unity, il modulo Sub Emitters](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-sub-emit-module): un sotto-emettitore su **Death** usa una raffica sola.
- [Unity, lo shader Particles Unlit di URP](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/built-in/shaders-in-universalrp/reference/particles-unlit-shader): **Flip-Book Blending** può ridurre le prestazioni. Se servono altri **Vertex Streams**, si preme **Fix Now**.
- [Unity, i visori autonomi](https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/untethered-device-optimization): spegni la **Depth Texture** e la **Opaque Texture**: accese, fanno delle copie di texture in più.
- [Unity, il rendering sul riquadro](https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/on-tile-rendering): sui visori evita la Depth Texture e la Opaque Texture.
- [Unity, scegliere il sistema di particelle](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/choosing-your-particle-system): il Particle System regge migliaia di particelle, il VFX Graph milioni.
- [Unity, i requisiti del VFX Graph 17.3](https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.3/manual/System-Requirements.html): sulle piattaforme mobili il VFX Graph è ancora in anteprima, e con URP regge solo alcune piattaforme. Vuole i compute shader.

Quanti millisecondi costa un effetto, o quante particelle si possono avere sul Quest? Nelle pagine che ho letto, né Meta né Unity danno un numero: dipende da quanti pixel l'effetto copre, e da quanto è vicino agli occhi. Per questo si misura: il contatore sul PC, durante i round, e il visore in finale. Ne parliamo nella sezione 12.

## 2. Il tetto
**I modelli nuovi.** La prima pagina del tutorial controlla che nel progetto ci siano i modelli del tetto, in `Assets/Demo/Models/Tetto`. Se resta **Da fare**, chiudi Unity, lancia `git aggiorna` un'altra volta nella cartella della tua copia e riapri il progetto. Il primo `git aggiorna` di oggi porta il comando nuovo, il secondo porta i file. Unity Hub deve essere aperto, perché il progetto riscarica i suoi package.

**Il rig del PC.** In aula il visore resta spento fino alla finale. Dal menu **RUFA ▸ Play mode**, se accanto a **Simulatore VR** c'è la spunta, clicca la voce: la spunta sparisce. In Play clicca nella Game view per guardare col mouse e cammina con **W A S D**. **Esc** ti ridà il mouse.

**La piattaforma dell'editor.** Non serve cambiarla per i round: il Play funziona sia col PC sia con Android, e il contatore dà gli stessi numeri. Se dopo la lezione 10 l'editor è rimasto su Android, lascialo lì. Prima della pausa lo porterai su Android, per la finale: è la prima pagina del laboratorio, nella sezione 7.

**Apri il tetto.** Il pulsante **Apri il tetto** del tutorial copia il tetto nel tuo progetto, in `Assets/Samples/RUFA Core/Lezione 11 - Effetti`, e apre la scena `Tetto`. La copia è tua: puoi cambiarla quanto vuoi, e `git aggiorna` non la tocca. Se la rovini, cancella quella cartella e premi di nuovo il pulsante.

**Com'è fatto.** Un tetto piatto di circa 14 × 18 metri, con la guaina di bitume. Tutto attorno c'è il parapetto, alto 1,1 m: sul visore un bordo libero dà la vertigine. Il cielo della città fa da sfondo e da luce dell'ambiente. Lo sfiato è un tubo dell'aria messo in piedi.

La luce è quella di una notte. La luna è una luce debole, senza ombre. Il bidone-stufa ha una luce calda che tremola, una sola: la luce del fuoco è una luce, non una per ogni particella. Le lanterne brillano col loro materiale, che emette luce nel colore, come nella lezione 8. Senza effetti il tetto costa poco: il costo lo fanno solo i tuoi effetti.

**Le postazioni.** Sono cinque, una per effetto, sotto `Postazioni` nella Hierarchy. Ognuna ha un cartello col round e il budget, e un oggetto vuoto da riempire: i tuoi effetti vanno sotto quell'oggetto. L'oggetto ha il componente `Effect Budget`, col budget della postazione e la sua camera del giudice. Il contatore conta tutti i Particle System che ci stanno sotto.

| Postazione | Round | L'oggetto da riempire | Dove sta | La camera del giudice |
|---|---|---|---|---|
| Il bidone | 1 | `Il tuo fuoco` | sopra il bidone-stufa | `Camera del bidone`, **Display 2** |
| La stellina | 1, sfida in più | `La tua stellina` | sulla punta del bastoncino appoggiato sullo sgabello | `Camera della stellina`, **Display 6** |
| La neve | 2 | `La tua neve` | ti segue | `Camera della neve`, **Display 3** |
| Lo sfiato | 2 | `Il tuo vapore` | sulla bocca del tubo | `Camera dello sfiato`, **Display 4** |
| Il cielo | 3 | `I tuoi fuochi` | il punto di lancio, in fondo al tetto | `Camera del cielo`, **Display 5** |

`La tua neve` ha anche il componente `Follow Viewer`: in Play segue chi guarda, in orizzontale, così nevica attorno a te e non su tutto il tetto. La sua camera del giudice le sta sotto, e la segue: i numeri della neve, in Play, non dipendono da dove sei.

La stellina in Play si prende col clic: sul PC la guardi col mirino e tieni premuto il tasto sinistro del mouse, come le cose della lezione 8; sul visore la prendi col controller. La sua camera del giudice invece resta ferma, puntata sullo sgabello: i numeri della stellina valgono solo quando è appoggiata lì. La pagina di verifica la misura così, ferma sullo sgabello.

**Le camere del giudice.** Ogni postazione ha la sua camera del giudice. Il contatore misura da lì, così i numeri di tutti si confrontano alla pari. Le camere hanno il tag `EditorOnly`: nell'app per il visore non ci sono.
1. Clicca la linguetta **Game**.
2. In alto a sinistra nella Game view apri il menu **Display 1** e scegli **Display 2**: è la camera del bidone. Il **Display 3** è la neve, il **4** lo sfiato, il **5** il cielo, il **6** la stellina.
3. Accanto c'è il menu delle proporzioni: scegli **16:9 Aspect**. Se l'editor è su Android, la voce si chiama **16:9 Landscape**: ogni piattaforma ha il suo elenco. Così l'inquadratura è la stessa su tutti i PC.
4. Torna al **Display 1** per il Play col rig.

Sui Display dal 2 al 6 guardi come il giudice, ma senza il contatore: il contatore si vede solo sul Display 1.

**Per partire.** Nella cartella `Texture` della tua copia ci sono le texture delle particelle, dal **Particle Pack** di Kenney, anche quelle CC0: `morbida`, `scintilla`, `fumo`, `fiocco`, `stella`, `alone` e `fiamma`. Sono bianche, e il colore lo dà il materiale. Nel progetto sono importate a 128 pixel, e `fumo` e `fiamma` a 256. E sono già importate come vuole il visore: piccole, compresse e con le mipmap. Nella cartella `Materiali` ci sono quattro materiali pronti, con lo shader delle particelle di URP, **Particles/Unlit**:
- `Fuoco additivo` e `Scintilla`, in **Additive**;
- `Fumo` e `Neve`, in **Alpha**.

Cosa vuol dire te lo spiego nel round 1. Nei round li usi così come sono. Se vuoi cambiarne uno, per esempio il colore, prima duplicalo con **Ctrl+D** e cambia la copia: l'originale lo usano anche gli altri tuoi effetti. Nel laboratorio lo fai per il fuoco.

**`Docente`.** In cima alla Hierarchy c'è `Docente`. Sotto ci sono `Versione cinema`, coi cinque effetti esagerati del gancio, ognuno spento, e `Vento`, spento, una carta a sorpresa del round 2. Lasciali spenti finché non te lo dico io. Ogni effetto della versione cinema ha il suo budget: se ne accendi uno, il contatore ne mostra la riga, rossa.

**Il file delle misure.** Il pulsante del tutorial crea `Consegne/L11/misure.md` e lo apre nel blocco note. Tienilo aperto: lo riempi un po' alla volta, durante la gara. Com'è fatto lo trovi nella sezione 11.

## 3. Come si misura
**Il contatore.** Premi Play. In alto a sinistra nella Game view, sul **Display 1**, compare il contatore: una riga per postazione.
- **particelle**: quante sono vive adesso, e fra parentesi il massimo degli ultimi secondi e il budget;
- **schermi**: quante volte il tuo effetto ridipinge l'immagine intera, visto dalla camera del giudice, adesso e fra parentesi al massimo, col budget. Il contatore prende le particelle e le scie del tuo effetto come le vede la camera del giudice, somma la loro area sull'immagine e la divide per l'area dell'immagine. Conta anche i pixel trasparenti dei quadrati, perché la GPU li colora lo stesso;
- **MB**: quanta memoria prendono le sue texture sul visore, col conto della lezione 9.

La riga è verde dentro il budget e rossa fuori. Il contatore conta tutti i Particle System sotto l'oggetto della postazione, anche i sotto-emettitori del round 3. Gli schermi li conta sempre dalla camera del giudice, non dai tuoi occhi.

Il contatore si vede solo sul **Display 1**: Unity lo disegna solo lì. Sui Display dal 2 al 6 guardi come il giudice, senza i numeri.

**Gli avvisi.** Sotto le righe, in arancio, il contatore scrive anche quello che i numeri non dicono:
- il modulo **Lights** acceso, cioè una luce vera per le particelle;
- il modulo **Collision** sul mondo, cioè col **Type** su **World**;
- il **Noise** in qualità alta;
- le **Soft Particles** o la **Distortion** accese nel materiale.

Ogni avviso viene da una regola di Unity: le trovi nei round.

**Il conto fuori dal Play.** Dal menu **RUFA ▸ Strumenti ▸ Effetti: il conto (scena aperta)**. Nella **Console** compare una tabella, una riga per ogni oggetto col suo `Effect Budget`: Unity fa andare ogni effetto per qualche secondo e prende il massimo. La pagina di verifica del tutorial usa lo stesso conto. Nel file delle misure scrivi i numeri del contatore; la tabella della Console è lo stesso conto, fuori dal Play.

**Quello che cambi in Play sparisce.** Come nella lezione 7: quando esci dal Play, Unity rimette tutto com'era. Nel Play guardi e misuri; i valori li cambi fuori dal Play. Se in Play trovi un valore che ti piace, scrivitelo e rimettilo dopo.

**L'overdraw nel Rendering Debugger.** Il contatore dice quanto. Dove, lo dice il **Rendering Debugger** di URP, come coi vetri della lezione 7.
1. Entra in Play e scegli il Display della tua postazione.
2. Dal menu in alto apri **Window ▸ Analysis ▸ Rendering Debugger**.
3. Nella colonna di sinistra clicca **Rendering**.
4. Nella riga **Overdraw Mode** scegli **Transparent**: guarda gli strati delle cose trasparenti, come le particelle. **Opaque** guarda gli oggetti opachi, **All** tutto.
5. La Game view diventa una mappa a colori, con la legenda in basso: nero dove non c'è niente di trasparente, blu dove c'è uno strato, poi azzurro, verde, giallo, rosso e viola man mano che gli strati aumentano, fino al bianco, che vuol dire **Max Overdraw Count** strati o più. Sul tetto vuoto è quasi tutta nera: per vederla al lavoro, in Play accendi `Cinema · Il bidone`, sotto `Docente ▸ Versione cinema`.
6. Rimetti **Overdraw Mode** su **None** ed esci dal Play.

Su qualche pagina, anche di Meta, trovi la vista **Overdraw** della Scene view. In URP non c'è: in URP si usa il Rendering Debugger.

**Sul visore.** Il tempo vero si misura in finale, con un pannello sul polso: i frame al secondo e il tempo della GPU. Lo trovi nella sezione 9. Sul PC il tempo non conta: la GPU del PC è un'altra macchina, molto più forte, come hai visto nella lezione 10.

## 4. Come nasce un effetto
Prima del primo round, i gesti che ti servono sempre.

**Il Particle System.**
1. Nella Hierarchy fai clic col tasto destro sull'oggetto della postazione, per esempio `Il tuo fuoco`, e scegli **Effects ▸ Particle System**. Il sistema nuovo sta sotto la postazione. Quando crea un figlio, Unity gli mette la **Rotation** a 0, 0, 0, e il suo cono spara di lato: per il fuoco, il vapore e il razzo, nel **Transform** metti la **Rotation** X a -90, e il cono punta in su. Rinominalo, per esempio `Fuoco`.
2. Nell'Inspector ci sono i **moduli**: ogni modulo è un gruppo di impostazioni, col suo nome e la sua spunta. Il primo, col nome dell'oggetto, è il modulo principale, sempre acceso. Clicca il nome di un modulo per aprirlo, e la spunta per accenderlo o spegnerlo.
3. Nel modulo **Renderer**, nella casella **Material**, trascina il materiale della ricetta, per esempio `Fuoco additivo`, dalla cartella `Materiali` della tua copia.
4. Salva la scena con **Ctrl+S**.

**I valori.** Molti campi hanno una freccina a destra. Lì scegli se il valore è fisso, **Constant**, a caso fra due numeri, **Random Between Two Constants**, o una curva, **Curve**. Nelle ricette «fra 0,7 e 1,1» vuol dire **Random Between Two Constants**, coi due numeri. Le curve si cambiano in fondo all'Inspector, nel riquadro **Particle System Curves**: in basso ci sono le curve già pronte. I colori si cambiano nel **Gradient Editor**, che si apre cliccando la barra del colore. I segnaposti sotto la barra sono il colore; quelli sopra sono l'**alfa**, cioè quanto la particella si vede: a zero è invisibile.

**Le particelle vive.** Quante particelle vivono insieme? Più o meno quante ne nascono al secondo per quanto vivono, in media. 30 al secondo per una vita di un secondo fanno circa 30 particelle. Se dimezzi la vita, dimezzi le particelle. Per questo le ricette hanno vite corte.

**Max Particles, il tetto.** Nel modulo principale, **Max Particles** è il numero massimo di particelle vive insieme ([Unity, il modulo principale](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-main-module)). Quando lo raggiungi, Unity non fa nascere particelle nuove finché qualcuna non muore: l'effetto va a buchi, a ondate. Mettilo al numero che ti serve, non di più. E se la tua emissione ci arriva, meglio far nascere meno particelle.

**Provare.** Entra in Play: il contatore è in alto a sinistra, sul Display 1. Per guardare l'effetto come il giudice, scegli il Display della postazione: lì il contatore non c'è. Ricordati: i valori si cambiano fuori dal Play.

## 5. Round 1 · Il fuoco
**La sfida.** Il fuoco nel bidone, quello attorno a cui ci si scalda aspettando la mezzanotte. L'oggetto da riempire è `Il tuo fuoco`, la camera del giudice è `Camera del bidone`, sul **Display 2**. Il budget: 40 particelle, 0,15 schermi, 1 MB.

**Il trucco del mestiere · il quadrato.** Una particella è un quadrato con una texture, girato verso la camera. Il fuoco che vedi è fatto di quadrati sovrapposti, e la GPU colora tutti i loro pixel, anche quelli trasparenti, uno strato sopra l'altro. Meta lo scrive così: le particelle possono essere la versione estrema dell'overdraw; e una cosa che sfuma fino a sparire, finché la disegni, probabilmente la paghi per intero ([Meta, le prestazioni nel WebXR](https://developers.meta.com/vr/documentation/web/webxr-perf-bp/)). Quando un colore trasparente si mescola a quello di sotto, la GPU deve anche rileggere il colore che c'era: più strati, più letture e più scritture ([Meta, le pipeline della GPU](https://developers.meta.com/vr/documentation/unity/po-advanced-gpu-pipelines/)). E le cose trasparenti si disegnano dalla più lontana alla più vicina, e pagano tutte l'overdraw ([Meta, Android Development](https://developers.meta.com/vr/documentation/unity/unity-mobile-performance-intro/)): non scrivono la profondità, quindi non si nascondono fra loro ([Unity, il comando ZWrite](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/shaders/reference/sl-reference/sl-commands/sl-zwrite)).

Meta e Unity dicono la stessa cosa: evita le trasparenze sovrapposte, «per esempio effetti di particelle densi», tieni la trasparenza al minimo, e non sovrapporre effetti che si vedono appena ([Meta, Android Development](https://developers.meta.com/vr/documentation/unity/unity-mobile-performance-intro/), [Unity, l'e-book sulle prestazioni](https://cdn.bfldr.com/S5BC9Y64/at/3mp8w3wk36k2k6mmj5pbbr/Optimize_your_game_performance_for_mobile__XR__and_the_web_in_Unity_Unity_6_edition_e-book.pdf)). Quindi conta quanto spazio occupano i quadrati, più di quanti sono.

Prova col Rendering Debugger, sezione 3: guarda dove il tuo fuoco si accende.

**Il trucco del mestiere · il Blending Mode.** Nel materiale delle particelle, **Blending Mode** dice come il colore della particella si mescola con quello che c'è dietro. Le scelte sono **Alpha**, **Premultiply**, **Additive** e **Multiply**. **Additive** somma il colore della particella a quello di dietro, e lo schiarisce: il fuoco è luce, e la luce si somma. Il nero di una texture additiva non aggiunge niente. **Alpha** è la trasparenza normale: il fumo copre quello che ha dietro. Per questo `Fuoco additivo` e `Scintilla` sono in **Additive**, `Fumo` e `Neve` in **Alpha**.

**Il trucco del mestiere · due spunte del Renderer per il visore.**
- **Max Particle Size**: quanto può diventare grande una particella sullo schermo, come frazione dell'immagine: 1 è tutta l'immagine, 0,5 metà ([Unity, il modulo Renderer](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-renderer-module)). Sul visore puoi mettere il naso dentro il fuoco: con **Max Particle Size** basso, le particelle smettono di crescere e non ti riempiono la vista. Vale per le particelle girate verso la camera, i **Billboard**.
- **Allow Roll**: dice se le particelle girate verso la camera possono ruotare quando la camera ruota su se stessa. Sul visore la camera è la tua testa: se la inclini di lato, le fiamme si inclinano con te. Unity: spegnerlo può essere particolarmente utile in VR, dove l'inclinazione del visore può far ruotare le particelle in un modo che non vuoi ([Unity, il modulo Renderer](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-renderer-module)).

**Il trucco del mestiere · le texture.** Le texture delle particelle seguono le regole della lezione 9: piccole, compresse e con le mipmap. Sui dispositivi mobili, come il Quest, una texture più grande di 2048 × 2048 è eccessiva ([Meta, Best practices for VR](https://developers.meta.com/vr/documentation/unity/unity-best-practices-intro/)). Il contatore pesa le texture del tuo effetto come le tiene il visore. Quelle del tetto sono già a posto. Se ne aggiungi una tua, importala come nella lezione 9.

**La ricetta · il fuoco.** Sotto `Il tuo fuoco`, un Particle System col materiale `Fuoco additivo`.

| Modulo | Campo | Valore di partenza |
|---|---|---|
| **Transform** | **Rotation** | -90, 0, 0: il cono spara verso l'alto |
| principale | **Start Lifetime** | fra 0,7 e 1,1 |
| | **Start Speed** | fra 0,3 e 0,7 |
| | **Start Size** | fra 0,25 e 0,45 |
| | **Simulation Space** | **World** |
| | **Max Particles** | 40 |
| **Emission** | **Rate over Time** | 26 |
| **Shape** | **Shape** | **Cone** |
| | **Angle** | 8 |
| | **Radius** | 0,18 |
| **Color over Lifetime** | **Color** | un giallo all'inizio, un rosso scuro alla fine, e l'alfa che scende a zero |
| **Size over Lifetime** | **Size** | una curva che scende |
| **Noise** | **Strength** | 0,3 |
| | **Frequency** | 1,2 |
| | **Quality** | **Low (1D)**: le fiamme tremano |
| **Renderer** | **Material** | `Fuoco additivo` |

Le particelle vive: 26 al secondo, per una vita fra 0,7 e 1,1 secondi, in media 0,9: circa 23, su 40. Con la **Rotation** X a -90 il sistema spara verso l'alto: guardalo nella Scene view, sulla bocca del bidone. Per il **Noise**, Unity consiglia la qualità più bassa che ti dà il movimento che vuoi ([Unity, il modulo Noise](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-noise-module)). E non aggiungere **Octaves**: ognuna in più aggiunge molto al costo.

Le due spunte del visore, **Max Particle Size** e **Allow Roll**, non sono nella ricetta: provale tu, e guarda cosa cambia.

**La sfida in più · la stellina.** La stellina che si tiene in mano a Capodanno: scintille corte che volano via. In Play la prendi col clic e la muovi: le scintille restano dove le hai lasciate, e disegnano la scia. Sotto `La tua stellina`, un Particle System col materiale `Scintilla`.

| Modulo | Campo | Valore di partenza |
|---|---|---|
| principale | **Start Lifetime** | fra 0,25 e 0,45 |
| | **Start Speed** | fra 1 e 2,5 |
| | **Start Size** | fra 0,01 e 0,025 |
| | **Gravity Modifier** | 0,6 |
| | **Simulation Space** | **World** |
| | **Max Particles** | 80 |
| | **Culling Mode** | **Always Simulate** |
| **Emission** | **Rate over Time** | 120 |
| **Shape** | **Shape** | **Sphere** |
| | **Radius** | 0,005 |
| **Renderer** | **Material** | `Scintilla` |
| | **Render Mode** | **Stretched Billboard** |
| | **Speed Scale** | 0,04 |

Le particelle vive: 120 al secondo, per una vita fra 0,25 e 0,45 secondi, in media 0,35: circa 42, su 150. Con **Stretched Billboard** e **Speed Scale** ogni scintilla si allunga nella direzione in cui vola: più va veloce, più è lunga. Nel manuale di Unity lo stesso campo si chiama **Velocity Scale** ([Unity, il modulo Renderer](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-renderer-module)). **Gravity Modifier** scala la gravità: a zero la spegne. Con la **Simulation Space** su **World** le scintille già nate restano nel mondo, dove sono nate, invece di seguire il bastoncino: se lo muovi, disegnano la scia ([Unity, il modulo principale](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-main-module)). Il **Culling Mode** su **Always Simulate**: la stellina si sposta con la tua mano, e Unity chiede così per un sistema che si sposta nello spazio del mondo. Te lo spiego meglio nel round 2.

Il giudice della stellina è fermo, puntato sullo sgabello: in Play i numeri valgono solo con la stellina appoggiata lì. La pagina di verifica la misura così.

## 6. Round 2 · L'aria
**La sfida.** L'aria di Capodanno: la neve che cade attorno a te e il vapore che esce dal tubo. La neve: `La tua neve`, `Camera della neve` sul **Display 3**, budget 400 particelle, 0,05 schermi, 0,5 MB. Lo sfiato: `Il tuo vapore`, `Camera dello sfiato` sul **Display 4**, budget 25 particelle, 0,6 schermi, 0,5 MB. A metà round, una sorpresa.

**Il trucco del mestiere · grandi e piccoli.** Pochi quadrati grandi costano più di tanti piccoli. Il conto a mano: 400 fiocchi da 3 cm coprono 400 × 0,03 × 0,03 = 0,36 metri quadrati. 20 sbuffi di vapore da 1 m coprono 20 × 1 × 1 = 20 metri quadrati: più di cinquanta volte tanto, con venti volte meno particelle. Un fiocco è minuscolo, uno sbuffo è grande. La neve è economica, il vapore no. Per questo la neve ha tante particelle e pochissimi schermi, il vapore poche particelle e tanti schermi.

E la neve solo attorno a chi guarda. La neve su tutto il tetto spreca particelle dove nessuno guarda. `La tua neve` ti segue: la neve cade da un soffitto di 10 per 10 metri sopra di te, e il soffitto ti viene dietro. Con la **Simulation Space** su **World**, i fiocchi già nati cadono dove sono nati.

**Il trucco del mestiere · il Culling Mode.** Il **culling** è lo scarto: non fare il lavoro per quello che non si vede. Nel modulo principale, **Culling Mode** dice cosa fa l'effetto quando nessuna camera lo vede ([Unity, il modulo principale](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-main-module)):
- **Automatic**: un sistema che si ripete, cioè con **Looping** acceso, si ferma; gli altri vanno sempre. Unity: fermarsi fuori dalla vista è la scelta più efficiente;
- **Pause and Catch-up**: si ferma, e quando torna in vista fa un passo grande per recuperare. Nei sistemi complessi può dare dei picchi;
- **Pause**: si ferma;
- **Always Simulate**: va sempre. Unity lo consiglia per gli effetti che partono una volta, come i fuochi d'artificio. E anche per i sistemi che si muovono, soprattutto con la **Simulation Space** su **World**: se no, i confini che Unity usa per capire se l'effetto è in vista possono essere sbagliati ([Unity, la modalità Pause and Catch-up](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/particlesystemcullingmode/pauseandcatchup)).

Quindi: il fuoco e il vapore stanno fermi e si ripetono, e per loro va bene **Automatic**. I fuochi d'artificio, come dice Unity, vanno su **Always Simulate**. E anche la stellina, che si sposta con la tua mano, e la neve, che si sposta con te.

**Il trucco del mestiere · le copie che il materiale chiede.** Nel materiale delle particelle ci sono tre opzioni che sembrano uguali, e non lo sono:
- **Soft Particles** sfuma la particella dove tocca un altro oggetto, per esempio il fumo contro il muro, senza il taglio netto. Per farlo legge la **Depth Texture**, la copia della profondità della lezione 10.
- **Distortion** deforma quello che sta dietro la particella, come l'aria calda sopra il fuoco. Per farlo legge la **Opaque Texture**, la copia dell'immagine della lezione 10.
- **Camera Fading** sfuma le particelle quando arrivano vicino alla camera. Non legge nessuna copia: le basta la distanza della particella.

Sul PC, fuori dal Play, la Scene view le Soft Particles e la Distortion te le mostra: l'asset di URP del PC, `PC_RPAsset`, ha la Depth Texture e la Opaque Texture accese. In Play il tetto disegna con l'asset del visore, come sul Quest, e lì non funzionano. Sul visore no: `Mobile_RPAsset` le ha spente, dalla lezione 10, e Unity chiede di tenerle spente, perché accese fanno delle copie in più ([Unity, i visori autonomi](https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/untethered-device-optimization), [Unity, il rendering sul riquadro](https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/on-tile-rendering)). Sul visore del corso le Soft Particles non funzionano. Per questo il contatore te le segnala anche sul PC. Quando l'asset attivo è quello del visore, cioè con l'editor su Android e, in Play, anche sul PC, lo scrive anche il materiale: «Soft Particles require depth texture». Quindi niente Soft Particles e niente Distortion.

Il **Camera Fading**, invece, puoi usarlo. Se vuoi provarlo nella neve, duplica `Neve`, accendi **Camera Fading** nella copia e mettila nel **Renderer**. **Near** è la distanza dalla camera a cui la particella sparisce del tutto, **Far** quella a cui torna piena.

Attenzione a una cosa. La pagina di Unity sullo shader delle particelle di URP scrive che tutte e tre vogliono la Depth Texture ([Unity, lo shader Particles Unlit di URP](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/built-in/shaders-in-universalrp/reference/particles-unlit-shader)). Per due su tre non è così. Lo dice il codice dello shader, che hai nel progetto: nella finestra **Project**, **Packages ▸ Universal Render Pipeline ▸ ShaderLibrary ▸ Particles.hlsl**. Le Soft Particles leggono la profondità, la Distortion legge l'immagine, il Camera Fading non legge niente.

**La ricetta · la neve.** Tanti fiocchi piccoli, attorno a te. Sotto `La tua neve`, un Particle System col materiale `Neve`.

| Modulo | Campo | Valore di partenza |
|---|---|---|
| principale | **Start Lifetime** | 5 |
| | **Start Speed** | 0 |
| | **Start Size** | fra 0,03 e 0,06 |
| | **Gravity Modifier** | 0,04 |
| | **Simulation Space** | **World** |
| | **Max Particles** | 400 |
| | **Prewarm** | acceso: quando parte il Play, nevica già |
| | **Culling Mode** | **Always Simulate**: la neve si sposta con te |
| **Emission** | **Rate over Time** | 60 |
| **Shape** | **Shape** | **Box** |
| | **Scale** | 10, 0,1 e 10: un soffitto di neve di 10 per 10 metri |
| **Transform** | **Rotation** | 0, 0, 0 |
| **Renderer** | **Material** | `Neve` |

Le particelle vive: 60 al secondo per 5 secondi, 300, su 400. Con **Start Speed** a 0 i fiocchi li muove solo la gravità, scalata da **Gravity Modifier**.

La rotazione. Creato col tasto destro sotto `La tua neve`, il sistema nasce con la **Rotation** a 0, 0, 0: per la neve va bene, la **Box** sta piatta, è il soffitto di neve, e i fiocchi partono da lì e cadono. Per il fuoco, il vapore e il razzo no: lì il cono sparerebbe di lato, e serve la **Rotation** X a -90.

**La ricetta · il vapore.** Poche nuvolette lente che salgono dal tubo e si allargano. Sotto `Il tuo vapore`, un Particle System col materiale `Fumo`.

| Modulo | Campo | Valore di partenza |
|---|---|---|
| **Transform** | **Rotation** | -90, 0, 0: il cono spara verso l'alto |
| principale | **Start Lifetime** | fra 2,5 e 3,5 |
| | **Start Speed** | fra 0,4 e 0,7 |
| | **Start Size** | fra 0,3 e 0,5 |
| | **Start Color** | bianco, con l'alfa a un terzo |
| | **Simulation Space** | **World** |
| | **Max Particles** | 20 |
| **Emission** | **Rate over Time** | 5 |
| **Shape** | **Shape** | **Cone** |
| | **Angle** | 15 |
| | **Radius** | 0,1 |
| **Size over Lifetime** | **Size** | una curva che sale: la nuvoletta si allarga mentre sale |
| **Color over Lifetime** | **Color** | l'alfa che parte da zero, sale e torna a zero: la nuvoletta appare e sparisce senza scatti |
| **Renderer** | **Material** | `Fumo` |

Le particelle vive: 5 al secondo, per una vita fra 2,5 e 3,5 secondi, in media 3: circa 15, su 25. Lo sfiato è un tubo in piedi: con la **Rotation** X a -90 il sistema spara verso l'alto. Guardalo nella Scene view, sulla bocca del tubo. Se il contatore va in rosso sugli schermi, rimpicciolisci le nuvolette o accorcia la loro vita.

**La carta a sorpresa.** A metà round arriva una carta a sorpresa. Se ti piacciono le sorprese, non leggere questo paragrafo prima che arrivi.

Arriva il vento. Quando te lo dico, nella Hierarchy apri `Docente`, seleziona `Vento` e accendilo: nell'Inspector, la spunta accanto al nome. `Vento` è una **Wind Zone**, il vento di Unity. Da quel momento il tuo vapore deve piegarsi. Un sistema di particelle sente il vento solo se glielo chiedi, col modulo **External Forces**: è il modulo che applica alle particelle le Wind Zone ([Unity, il modulo External Forces](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-ext-force-module)). **Multiplier** dice quanto: più è alto, più vento senti. La pagina del tutorial controlla che il vapore abbia **External Forces** acceso. Se vuoi, fallo sentire anche alla neve: cadrà di traverso.

**La sfida in più del PC · la neve col VFX Graph.** Unity ha due modi di fare le particelle. Il **Particle System**, quello di oggi, regge migliaia di particelle. Il **VFX Graph** ne regge milioni ([Unity, scegliere il sistema di particelle](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/choosing-your-particle-system)). Il VFX Graph fa muovere le particelle alla GPU, e per farlo usa i **compute shader**: programmi che fanno calcolare alla GPU cose che non sono disegni.

Ma sul visore no. Nella guida del VFX Graph 17.3, la versione del tuo progetto, Unity scrive che il VFX Graph «isn't out of preview for mobile platforms»: sulle piattaforme mobili non è ancora uscito dall'anteprima ([Unity, i requisiti del VFX Graph 17.3](https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.3/manual/System-Requirements.html)). Il Quest è un dispositivo Android, cioè una piattaforma mobile. I compute shader il Quest li ha, con Vulkan: il limite è l'anteprima, non la scheda video. Anche con URP la stessa pagina lo dà in anteprima, senza dire su quali piattaforme funziona: sul PC del corso, in Play sul tetto, funziona. Per questo sul visore si usa il Particle System, e il VFX Graph resta una cosa da PC.
1. Nella finestra **Project**, nella cartella della tua copia, tasto destro ▸ **Create ▸ Visual Effects ▸ Visual Effect Graph**.
2. Unity apre la finestra dei modelli. Scegli **Simple Loop**: Unity lo propone come punto di partenza per i flussi continui, come la pioggia. Chiama l'asset `Neve del PC`.
3. Trascina il file nella scena, fuori da `La tua neve`: nasce un oggetto col componente **Visual Effect**. Premi Play.
4. Fai doppio clic sull'asset: si apre il grafo. È diviso in quattro riquadri, i **contesti**, dall'alto in basso: **Spawn**, quante particelle nascono; **Initialize**, come nascono; **Update**, come si muovono; **Output**, come si disegnano. Dentro ogni contesto, le righe sono i **blocchi**. Cambia i numeri finché diventa neve: più particelle, che cadono piano invece di salire, piccole e bianche.

Il contatore non la conta: conta solo i Particle System. Chi ha ancora tempo prova anche il modello **Firework**. Prima della build della finale, cancella dalla scena l'oggetto `Neve del PC`: il tetto va sul visore.

## 7. Il laboratorio: il flipbook del fuoco
**Prima della pausa · il cambio di piattaforma.** Il laboratorio comincia prima della pausa. Per la finale l'editor passa ad Android: Unity reimporta le texture per il visore e ci mette parecchio, quindi lo fa mentre sei in pausa e in Blender.
1. Dal menu in alto apri **File ▸ Build Profiles**.
2. A sinistra scegli **Android** e premi **Switch Platform**.

Non chiudere Unity a metà. Il Play funziona anche così: il contatore e i tuoi effetti restano uguali. Ogni piattaforma ricorda le sue proporzioni della Game view: se dopo il cambio è tornata su **Free Aspect**, rimetti **16:9 Landscape**.

**Il flipbook.** Un **flipbook** è una texture con tanti **fotogrammi**, le immagini di un'animazione, messi in fila in una griglia. Una particella li sfoglia, uno dopo l'altro, mentre vive: come un blocchetto di carta che sfogli col pollice. Gli studi fanno spesso così: poche particelle grandi, e su ognuna una fiamma vera, già disegnata, che si muove. È il modo di fare il fuoco, il fumo e le esplosioni con poche particelle: invece di tanti quadrati sovrapposti, pochi quadrati che si muovono già da soli. Meno strati, meno overdraw.

Oggi il flipbook lo fai tu. In Blender simuli il fuoco, e renderizzi 16 fotogrammi sullo sfondo nero. In Unity uno strumento li unisce in una texture sola, una griglia di 4 × 4. Il fuoco si somma (**Additive**): il nero non aggiunge niente, e resta solo la fiamma. Poi il tuo fuoco passa da decine di particelle a una decina, con più dettaglio.

Perché il nero e non lo sfondo trasparente? Il fuoco in Blender è luce, non materia: con lo sfondo trasparente la fiamma esce quasi trasparente anche lei, e in Unity l'Additive la somma per la sua trasparenza, cioè quasi niente. Sul nero la fiamma è piena, e Unity somma esattamente quello che ha disegnato Blender.

**In Blender.** Il file è `fuoco.blend`, in `Laboratorio/Blender~` nella tua copia del tetto. La cartella finisce con ~: Unity non la guarda, quindi nella finestra **Project** non la vedi, e Unity non prova a importare il file di Blender. Per aprirla: tasto destro sulla cartella `Laboratorio` ▸ **Show in Explorer**, poi entra in `Blender~`. La camera è già inquadrata, il render è già impostato: 256 × 256 pixel, lo sfondo nero, i PNG. I fotogrammi escono in `Laboratorio/fotogrammi`. Quelle impostazioni non le tocchi.
1. Apri `fuoco.blend`. Nell'**Outliner** clicca `Fonte del fuoco`: è già nascosta dal render, e deve restarlo. Dal menu **Object ▸ Quick Effects ▸ Quick Smoke**, e nel pannello dell'operazione metti **Smoke Style** su **Fire** ([Blender, Quick Smoke](https://docs.blender.org/api/4.0/bpy.ops.object.html#bpy.ops.object.quick_smoke)). Col fumo, **Smoke & Fire**, la fiamma viene marrone e spenta. Blender crea `Smoke Domain`, la scatola dove si simula il fuoco, e lo seleziona.
2. Sul dominio, linguetta **Physics ▸ Fluid ▸ Settings**: **Resolution Divisions** 64, **CFL Number** 4: dalla 4.2 lo trovi sotto la spunta **Adaptive Time Steps**. Dalla 4.3 il 4 lo mette Blender da solo; nella 4.2 il dominio nasce col 2 ([Blender, le impostazioni del dominio](https://docs.blender.org/manual/en/4.0/physics/fluid/type/domain/settings.html)).
3. Le tue scelte da artista, una alla volta: in **Gas**, **Vorticity** fra 0,1 e 0,3, quanto la fiamma si arriccia. Questa non saltarla: Quick Smoke la lascia a 0, e a 0 la fiamma sta ferma e i 16 fotogrammi escono uguali. È la **Vorticity** di **Gas**, non quella dentro **Fire**; in **Gas ▸ Fire**, **Reaction Speed** fra 0,75 e 1,5, più è bassa più le fiamme sono alte; nella linguetta **Material**, sezione **Volume**, **Temperature** fra 800 e 1300, il colore dall'arancio scuro al giallo, che non chiede di cuocere di nuovo.
4. Nel dominio, **Cache**: **End** a 91, **Type** su **All**, poi **Bake All**: Blender calcola tutta la simulazione, in pochi secondi ([Blender, la cache del dominio](https://docs.blender.org/manual/en/4.0/physics/fluid/type/domain/cache.html)). Con la cache di serie, **Replay**, la simulazione si riempie solo mentre la riproduci: per renderizzare un fotogramma ogni due serve **All**, cotta tutta prima. Con **End** a 250, quello di serie, Blender cuocerebbe il triplo.
5. **Render ▸ Render Animation**: 16 fotogrammi, dal 61 al 91 uno ogni due, nella cartella `Laboratorio/fotogrammi`. I nomi dei file tengono il numero vero del fotogramma, quindi saltano di due: 0061, 0063 e così via.

Fra Blender 4.0 e le versioni dopo, i pannelli del fuoco e Quick Smoke hanno gli stessi nomi; dalla 4.2 cambia il posto del **CFL Number** del punto 2, e nella 4.2 il suo valore. Nelle versioni nuove la fiamma è più calma, e il render dura qualche secondo in più. Il render è già impostato nel file: i pannelli del render che cambiano dalla 4.2 non ti servono.

Blender non ha un comando che mette i fotogrammi in una griglia. Si può fare a mano, ma è lungo: per questo c'è lo strumento in Unity.

**In Unity · il foglio.**
1. Torna in Unity. Nella finestra **Project**, nella cartella `Laboratorio`, c'è la cartella `fotogrammi`, coi 16 PNG. Nella cartella devono esserci solo quelli.
2. Clicca la cartella `fotogrammi`.
3. Dal menu in alto **RUFA ▸ Strumenti ▸ Flipbook: unisci i fotogrammi (cartella selezionata)**.

Accanto alla cartella compare `fotogrammi 4x4.png`. Lo strumento mette i PNG in ordine di nome in una texture quadrata: 16 fotogrammi da 256 pixel fanno una texture da 1024, 4 × 4. Il primo fotogramma va in alto a sinistra, poi riga per riga: è l'ordine in cui la **Texture Sheet Animation** li sfoglia. Unity lo mostra con un esempio di otto numeri: «la prima riga contiene i numeri da 1 a 4, la seconda da 5 a 8» ([Unity, la Texture Sheet Animation negli script](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/particlesystem/texturesheetanimationmodule)). Lo strumento la importa compressa e con le mipmap, come le texture del tetto.

**In Unity · il materiale del flipbook.**
1. Nella cartella `Materiali` della tua copia, seleziona `Fuoco additivo` e premi **Ctrl+D**: è la tua copia del materiale. Chiamala `Il mio fuoco`.
2. Nella sua **Base Map** trascina `fotogrammi 4x4`.

**In Unity · il fuoco col flipbook.** Sul sistema del tuo fuoco:
1. Nel **Renderer**, il **Material** diventa `Il mio fuoco`.
2. Spunta il modulo **Texture Sheet Animation**: **Mode** su **Grid**, **Tiles** 4 e 4, **Animation** su **Whole Sheet**, cioè tutta la griglia, non una riga sola ([Unity, il modulo Texture Sheet Animation](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-tex-sheet-anim-module)). La curva **Frame over Time** dice come avanzano i fotogrammi mentre la particella vive.
3. Ora le particelle sono fiamme intere: falle poche e grandi. **Rate over Time** 8, **Start Size** fra 0,5 e 0,7, **Max Particles** 10, e una **Start Rotation** a caso fra 0 e 360, così le fiamme non sono tutte uguali.

Le particelle vive: 8 al secondo, con la vita del round 1, in media 0,9 secondi: circa 7.

**Nel budget del laboratorio.** Il budget del laboratorio: 10 particelle e 0,2 schermi, con lo stesso 1 MB. Meno particelle del round 1, e un po' più di schermo, perché le fiamme del flipbook sono poche e grandi. Il cartello e il contatore restano col budget del round 1: quello del laboratorio lo controlla la pagina del tutorial. Guarda i numeri, non il colore. Scrivi nel file delle misure il fuoco di prima e quello di adesso.

**Flip-Book Blending.** Tra un fotogramma e l'altro il flipbook scatta. Nel materiale, **Flip-Book Blending** sfuma un fotogramma nel successivo. Costa un po': Unity scrive che può ridurre le prestazioni. E vuole dati in più dalle particelle, i **Vertex Streams**: quando il materiale è su un Particle System, nella sua sezione **Vertex Streams** compare l'avviso, e tu premi **Fix Now** ([Unity, lo shader Particles Unlit di URP](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/built-in/shaders-in-universalrp/reference/particles-unlit-shader)). Accendilo solo se lo scatto si vede.

**Se resti indietro.** Nella cartella `Laboratorio` c'è `fuoco di riserva 4x4.png`, un flipbook già fatto. Usalo al posto di `fotogrammi 4x4`, e il resto lo fai uguale.

**La sfida in più · il fuoco col fumo.** Il fumo che sale da solo, sopra la fiamma: due Particle System sotto `Il tuo fuoco`, il fuoco e il fumo. Il fumo come il vapore del round 2, col materiale `Fumo`. E tutti e due insieme dentro il budget del laboratorio: 10 particelle.

## 8. Round 3 · I fuochi
**La sfida.** I fuochi d'artificio di mezzanotte, sopra la città. L'oggetto da riempire è `I tuoi fuochi`, la camera del giudice è `Camera del cielo`, sul **Display 5**. Il budget: 600 particelle al culmine, 0,05 schermi, 0,5 MB. E una regola: niente luci vere. Il tuo fuoco d'artificio parte da `I tuoi fuochi`, sale con la sua scia, esplode in alto. A mezzanotte, nella finale, il pannello fa ripartire da capo i tuoi fuochi: pensali anche per quel momento.

**Il trucco del mestiere · le raffiche, i sotto-emettitori, le scie.**
- Una **raffica**, in **Emission ▸ Bursts**, fa nascere tante particelle in un colpo solo, invece che un po' alla volta.
- Un **sotto-emettitore**, nel modulo **Sub Emitters**, è un altro Particle System che nasce da una particella: per tutta la vita della particella, **Birth**, o quando muore, **Death**. Il razzo muore in cielo, e dalla sua morte nasce l'esplosione. Su **Death** il sotto-emettitore usa una raffica sola ([Unity, il modulo Sub Emitters](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-sub-emit-module)).
- Una **scia**, nel modulo **Trails**, è una striscia che la particella si lascia dietro. Il suo materiale si mette nel **Renderer**, nel campo **Trail Material**, che compare solo col modulo **Trails** acceso ([Unity, il modulo Renderer](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-renderer-module)).

Ogni esplosione moltiplica le particelle: dieci razzi per cento scintille fanno mille particelle. Per questo il budget conta il culmine. E la scia aggiunge geometria: altri triangoli da disegnare, altri pixel. Il contatore conta tutto: le particelle dei sotto-emettitori e le scie.

**Il trucco del mestiere · la luce finta.** Il modulo **Lights** attacca delle luci vere alle particelle: a quante, lo decide **Ratio**, fino a **Maximum Lights**. Unity: le luci in tempo reale costano molto, e con le ombre ancora di più ([Unity, le luci e le scie delle particelle](https://docs.unity.com/en-us/engine/6000.3/manual/particle-lights-trails)). Sul Quest no: la luce si finge. Un alone additivo che si accende e si spegne, con la texture `alone`, attorno a quello che brilla. Sul tetto la luce del bidone è una sola, e tremola: la luce del fuoco è una luce, non una per particella. Se **Lights** è acceso, il contatore ti avvisa e la pagina di verifica non passa.

**Il trucco del mestiere · le collisioni.** Il modulo **Collision** fa rimbalzare le particelle. Col **Type** su **Planes** rimbalzano sui piani che scegli tu; su **World**, su tutto il mondo. Unity: **Planes** costa meno di **World** ([Unity, le collisioni delle particelle](https://docs.unity.com/en-us/engine/6000.3/manual/particle-collisions)), e la qualità **High** è la più pesante ([Unity, il modulo Collision](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-collision-module)). Le collisioni col mondo, oggi, non servono: il contatore le segnala.

**La ricetta · il razzo.** Sotto `I tuoi fuochi`, un Particle System col materiale `Scintilla`: è il razzo. Chiamalo `Razzo`.

| Modulo | Campo | Valore di partenza |
|---|---|---|
| **Transform** | **Rotation** | -90, 0, 0: il razzo parte verso l'alto |
| principale | **Duration** | 2 |
| | **Start Lifetime** | 1,3 |
| | **Start Speed** | fra 16 e 19 |
| | **Start Size** | 0,12 |
| | **Gravity Modifier** | 0,5 |
| | **Simulation Space** | **World** |
| | **Culling Mode** | **Always Simulate** |
| **Emission** | **Rate over Time** | 0 |
| | **Bursts** | premi **+**: un colpo da 1 al tempo 0 |
| **Shape** | **Shape** | **Cone** |
| | **Angle** | 12 |
| | **Radius** | 0,05 |
| **Trails** | (spunta) | **Lifetime** 0,35 |
| **Renderer** | **Material** | `Scintilla` |
| | **Trail Material** | `Scintilla` |
| **Sub Emitters** | (spunta) | premi **+**, poi cambia **Birth** in **Death** |

**Duration** 2 e un colpo da 1 al tempo 0: il sistema ricomincia ogni 2 secondi, e ogni volta spara un razzo. **Lifetime** della scia è una frazione della vita del razzo: 0,35 vuol dire che ogni pezzo di scia dura il 35% della vita del razzo, poco meno di mezzo secondo ([Unity, il modulo Trails](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-trails-module)). Il **+** dei **Sub Emitters** crea un sistema figlio del razzo: rinominalo `Esplosione`. Con **Death** l'esplosione nasce quando il razzo muore.

**La ricetta · l'esplosione.** Sul figlio, `Esplosione`:

| Modulo | Campo | Valore di partenza |
|---|---|---|
| principale | **Looping** | spento |
| | **Start Lifetime** | fra 1 e 1,5 |
| | **Start Speed** | fra 5 e 8 |
| | **Start Size** | fra 0,12 e 0,2 |
| | **Gravity Modifier** | 0,3 |
| | **Start Color** | **Random Between Two Colors**: due colori a caso |
| **Emission** | **Rate over Time** | 0 |
| | **Bursts** | un colpo da 80 |
| **Shape** | **Shape** | **Sphere** |
| **Color over Lifetime** | **Color** | l'alfa che si spegne |

Il figlio nasce col materiale di serie delle particelle: nel suo **Renderer** metti `Scintilla`, come nel razzo.

Il conto al culmine: un razzo ogni 2 secondi, che vive 1,3 secondi. Ogni esplosione vive al massimo un secondo e mezzo, e finisce prima che muoia il razzo dopo: in cielo c'è un'esplosione alla volta, 80 scintille, più un razzo. Circa 81, su 600: hai spazio per esplosioni più ricche, o per la sfida in più. Se sei oltre, guarda il contatore: troppe particelle vuol dire esplosioni troppo grandi o troppo lunghe, quindi abbassa il colpo delle **Bursts** o lo **Start Lifetime** dell'esplosione; troppi schermi vuol dire scintille troppo grandi.

**La sfida in più · la scritta di scintille.** A mezzanotte, nel cielo, la scritta AUGURI fatta di scintille.
1. Crea un sistema nuovo sotto `I tuoi fuochi` e alzalo di 15 metri: nel **Transform**, **Position** Y a 15, e **Rotation** 0, 180, 0, così la scritta guarda verso di te. A 0, 0, 0, come nasce, la vedresti da dietro, scritta al contrario.
2. Nel modulo **Shape**: **Shape** su **Mesh**, **Type** su **Vertex**, e nella casella **Mesh** la mesh di `AUGURI`, nella cartella `Laboratorio`. **Scale** 5, 5, 5: la scritta diventa larga 10 metri.
3. Le scintille nascono sulle lettere, sui vertici della mesh. **Start Speed** basso, così restano lì.

Nel **Renderer** metti `Scintilla`, come agli altri fuochi. E tutto deve stare nei 600 del culmine.

## 9. La finale · Mezzanotte
**La build.** L'editor è su Android da prima della pausa. Ognuno fa la build del suo tetto.
1. Apri il tetto col pulsante della pagina del tutorial.
2. Se hai fatto la neve col VFX Graph, cancella dalla scena l'oggetto `Neve del PC`, e salva con **Ctrl+S**.
3. Dal menu in alto scegli **RUFA ▸ Build ▸ Scena aperta (APK)** e aspetta la fine della build. Se Unity chiede di salvare la scena, rispondi **Save**: la build legge la scena dal disco. L'app si chiama **RUFA Scena**, e il file va in `Builds/Quest/RUFA_Scena.apk`. Se l'editor non era su Android, il menu fa lo **Switch Platform** e si ferma: quando ha finito, lancialo di nuovo.
4. Collega il visore col cavo. Nel terminale, dalla cartella `sandbox` della tua copia:

       adb install -r "Builds/Quest/RUFA_Scena.apk"

   `-r` sostituisce la versione che c'è già sul visore.
5. Metti il visore e apri **Libreria ▸ Origini sconosciute ▸ RUFA Scena**.

**Il pannello sul polso.** Sul visore sta sul polso sinistro, e si usa col raggio della mano destra: punti un pulsante e premi il grilletto, come il pannello delle prove della lezione 10. Puoi vederlo anche sul PC, in Play, con **F1**: capisci cosa fa ogni pulsante, ma i tempi del PC non contano.
- In alto ci sono i frame al secondo e il tempo della GPU, la media dell'ultimo secondo. Se al posto del tempo c'è scritto **n/d**, il visore non lo dà all'app: leggi **App GPU Time** in OVR Metrics, come nella lezione 5.
- Sotto, un pulsante per ogni effetto, con scritto **ON** o **OFF**: lo premi, e l'effetto si spegne e si riaccende. Ci sono anche gli effetti della versione cinema, quelli che cominciano con «Cinema»: accendine uno e senti cosa succede. Per le misure tienili spenti.
- In fondo, **Mezzanotte!**: nel cielo parte il conto alla rovescia di 10 secondi, in grande, e a zero ripartono i tuoi fuochi.

**Le misure.**
1. Guarda il bidone e il cielo, e resta fermo: il tempo della GPU dipende da quello che hai davanti.
2. Con tutti i tuoi effetti accesi, scrivi nel file gli FPS e il tempo della GPU.
3. Spegni un effetto alla volta, aspetta due secondi, scrivi il tempo, e riaccendilo: la differenza è quanto costa.
4. Premi **Mezzanotte!**, e guarda gli FPS e il tempo quando esplodono i fuochi.

Fra una misura e l'altra alza il visore e scrivi il numero. O lavora in coppia: uno prova e legge ad alta voce, l'altro scrive. Se il visore va a scatti e ti dà fastidio, toglilo subito.

A 90 Hz il frame ha 11,1 ms: «90 FPS = 11.1 milliseconds per frame» ([Meta, Basic Optimization Workflow](https://developers.meta.com/vr/documentation/unity/po-perf-opt-mobile/)). Se il tempo della GPU li supera, il visore non fa più 90 immagini al secondo. Per i dispositivi mobili, che si scaldano, Unity consiglia di tenersi larghi, a circa il 65% del frame ([Unity, l'e-book sulle prestazioni](https://cdn.bfldr.com/S5BC9Y64/at/3mp8w3wk36k2k6mmj5pbbr/Optimize_your_game_performance_for_mobile__XR__and_the_web_in_Unity_Unity_6_edition_e-book.pdf)). Quando spegni un effetto e il tempo scende di molto, hai trovato chi costa.

**Chi va in finale.** Chi, con tutti i suoi effetti accesi, anche a mezzanotte, resta a 90 frame al secondo. I finalisti mostrano il loro spettacolo, e vota la classe. La finale vale doppio: 6, 4 e 2 punti.

## 10. Trucchi del mestiere
Quello che usano gli artisti degli effetti, oggi e nel tuo progetto:
- **La luce finta.** Niente modulo **Lights**: le luci in tempo reale costano molto ([Unity, le luci e le scie delle particelle](https://docs.unity.com/en-us/engine/6000.3/manual/particle-lights-trails)). Gli studi la fingono: un alone additivo, con la texture `alone`, che nasce con l'esplosione e si spegne in un attimo; oppure una luce sola per tutto l'effetto, come quella del bidone, che è una luce sola per tutto il fuoco. E nel tuo progetto, dove si può, la luce cotta della lezione 8. Niente bagliori a schermo intero: Unity scrive che possono rallentare tutto in modo drammatico ([Unity, l'e-book sulle prestazioni](https://cdn.bfldr.com/S5BC9Y64/at/3mp8w3wk36k2k6mmj5pbbr/Optimize_your_game_performance_for_mobile__XR__and_the_web_in_Unity_Unity_6_edition_e-book.pdf)).
- **Il flipbook al posto di cento particelle.** Fuoco, fumo, esplosioni: dieci particelle con un flipbook disegnato bene fanno più di cento particelle vuote, e coprono meno schermo. Il dettaglio lo metti nella texture, non nel numero di particelle. Il laboratorio di oggi.
- **La mesh al posto delle particelle.** Un raggio di luce, un'onda d'urto, un portale: spesso non sono particelle, ma una mesh semplice, un cono o un anello, con una texture trasparente che scorre. Una mesh sola, poco schermo, nessun calcolo per particella. Se modelli, puoi farla in Blender in dieci minuti. Come far scorrere la texture oggi non lo vediamo: ti basta sapere che si fa.
- **Piccole e brevi.** **Max Particles** al numero che ti serve, non di più. **Ring Buffer Mode** su **Disabled**: acceso, tiene vive le particelle fino al tetto, e non fa risparmiare ([Unity, il modulo principale](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-main-module)). Una vita breve costa meno, perché ci sono meno particelle insieme. E texture piccole: per una scintilla bastano 64 o 128 pixel, compresse e con le mipmap, come nella lezione 9.
- **Max Particle Size e Allow Roll.** Sul visore si mette il naso dentro gli effetti: **Max Particle Size** basso, e **Allow Roll** spento.
- **Il culling giusto.** **Automatic** per quello che sta fermo e si ripete, **Always Simulate** per quello che parte una volta o si sposta con te.
- **Niente copie.** Niente **Soft Particles** e niente **Distortion** sul visore. Il **Camera Fading** sì.
- **Fuori da oggi.** Gli shader fatti con lo Shader Graph; il VFX Graph sul visore; le collisioni col mondo e le luci per particella, che oggi hai visto solo come un costo.

## 11. La consegna
**Due effetti nel tuo progetto.** Due effetti che servono al tuo walking simulator o alla tua escape room: polvere nella luce, nebbia a terra, foglie, fuoco, scintille. Rifai quello che hai imparato oggi: budget piccolo, texture piccole, nessuna luce vera per particella. Puoi farli da zero, o portare un effetto del tetto e adattarlo.
1. Il pulsante del tutorial apre la tua scena.
2. Se porti un effetto del tetto: nella copia del tetto trascina l'oggetto della postazione, per esempio `Il tuo fuoco`, dalla Hierarchy alla cartella `Assets/Progetto` della finestra **Project**. Diventa un prefab, cioè un modello riutilizzabile, coi suoi Particle System e il suo `Effect Budget`. Poi trascina il prefab nella tua scena, dove serve.
3. Per misurarli, porta una camera dove li guarderà il giocatore: la `Camera foto` delle lezioni precedenti. Se non c'è, rifalla: nella Scene view inquadra il punto che conta, poi **GameObject ▸ Camera**, rinominala `Camera foto`, **GameObject ▸ Align With View**, e nell'Inspector **Target Display** su **Display 2**.
4. Il conto vede solo gli oggetti col componente `Effect Budget`. Sull'oggetto che tiene il tuo effetto, se non c'è già, premi **Add Component** e scegli **Effect Budget**. Scrivi il budget, **Particles**, **Screens** e **Megabytes**: prendi quello dell'effetto del tetto che somiglia di più al tuo. Nella casella **Judge** metti la `Camera foto`.
5. Lancia **RUFA ▸ Strumenti ▸ Effetti: il conto (scena aperta)** e scrivi nel file i numeri dei due effetti. Oppure guardali col Rendering Debugger, come nella sezione 3.

La pagina del tutorial controlla che nella tua scena ci siano almeno due Particle System, e nessuno col modulo **Lights** acceso. Un'altra controlla che nel file delle misure non resti nessun «da scrivere».

Tutto in `Consegne/L11/`: il file `misure.md`, dal pulsante del tutorial. La tua copia del tetto, coi tuoi effetti e il flipbook del laboratorio, e i due effetti nel tuo progetto stanno nel progetto: a fine lezione chiudi Unity e, nella cartella della tua copia, lancia `git salva "Lezione 11"`.

Il file delle misure è fatto così:

```
# Le misure della lezione 11

Al posto di ogni segnaposto tra « » scrivi il tuo numero o il tuo testo. I numeri li dà il contatore, in alto a sinistra nella Game view.

## La gara
Il fuoco: particelle, schermi e MB al momento della passerella: «da scrivere»
La neve: «da scrivere»
Il vapore: «da scrivere»
I fuochi d'artificio, al culmine: «da scrivere»
I tuoi punti nella classifica: «da scrivere»

## Il laboratorio
Il fuoco prima del flipbook, particelle e schermi: «da scrivere»
Il fuoco col flipbook, particelle e schermi: «da scrivere»
Le tue scelte da artista nel fuoco di Blender: «da scrivere»

## La finale sul visore
FPS e tempo della GPU con tutto acceso: «da scrivere»
Il tempo della GPU con ogni effetto spento, uno alla volta: «da scrivere»

## Il tuo progetto
I due effetti che hai messo, e dove: «da scrivere»
Il loro conto: particelle, schermi, MB: «da scrivere»
```

## 12. I budget nella vita vera
- **Il budget è il frame.** A 90 Hz hai 11,1 ms per frame ([Meta, Basic Optimization Workflow](https://developers.meta.com/vr/documentation/unity/po-perf-opt-mobile/)), per tutto: la scena, la luce, le texture e gli effetti. Per i dispositivi mobili, che si scaldano, Unity consiglia di usarne circa il 65% ([Unity, l'e-book sulle prestazioni](https://cdn.bfldr.com/S5BC9Y64/at/3mp8w3wk36k2k6mmj5pbbr/Optimize_your_game_performance_for_mobile__XR__and_the_web_in_Unity_Unity_6_edition_e-book.pdf)).
- **Nessun numero di particelle.** Nelle pagine che ho letto, né Meta né Unity danno un budget di particelle per il Quest. Unity dice quante ne regge ogni sistema: migliaia il Particle System, milioni il VFX Graph ([Unity, scegliere il sistema di particelle](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/choosing-your-particle-system)). È quello che il sistema sa fare, non quello che il visore si può permettere. Conta quanti pixel colori, e quante volte.
- **La versione per il PC.** Il PC si può permettere di più: il VFX Graph, la Depth Texture per le Soft Particles. Il visore no.
- **Lo studio.** La guida di stile dirà quanto può costare ogni effetto, e quali moduli non si usano. È un budget come i triangoli, i materiali, le lightmap e le texture. Come i nostri cartelli.

## 13. Problemi comuni
- **Il primo compito resta Da fare.** I modelli del tetto non ci sono ancora: chiudi Unity, lancia `git aggiorna` un'altra volta e riapri. Unity Hub deve essere aperto.
- **Il tetto non è come lo descrive il tutorial.** Forse la tua copia è più vecchia di quella del corso. Cancella la cartella `Assets/Samples/RUFA Core/Lezione 11 - Effetti` e premi di nuovo **Apri il tetto**. I tuoi effetti lì dentro si perdono; il file delle misure resta.
- **Il contatore non c'è.** Non sei in Play, o la Game view non è sul **Display 1**: il contatore c'è solo in Play, e si vede solo sul Display 1. Fuori dal Play usa **RUFA ▸ Strumenti ▸ Effetti: il conto (scena aperta)**.
- **La riga della mia postazione resta a zero.** Il tuo Particle System non sta sotto l'oggetto della postazione. Trascinalo sotto, nella Hierarchy.
- **Quello che ho cambiato è sparito.** L'hai cambiato in Play, e quando esci dal Play Unity rimette tutto com'era.
- **Le particelle sono quadrati pieni.** Il materiale non ha la texture nella **Base Map**. Usa i materiali del tetto, nella cartella `Materiali`.
- **Il fumo brilla come il fuoco.** Il suo materiale è in **Additive**: usa `Fumo`, in **Alpha**.
- **Il fuoco, il vapore o il razzo escono di lato.** Creato col tasto destro, il sistema nasce con la **Rotation** a 0, 0, 0, e il cono spara di lato: nel **Transform** metti la **Rotation** X a -90.
- **La neve nasce da un muro, o non cade dall'alto.** La **Rotation** del **Transform** non è 0, 0, 0: rimettila a 0, 0, 0.
- **I fiocchi già nati mi seguono.** La **Simulation Space** è su **Local**: mettila su **World**.
- **La stellina non lascia la scia.** Anche qui: **Simulation Space** su **World**.
- **I numeri della stellina cambiano quando la prendo.** È giusto: il suo giudice è fermo sullo sgabello. Misura con la stellina appoggiata lì: la verifica fa così.
- **Il contatore avvisa delle Soft Particles, o il materiale scrive «Soft Particles require depth texture».** Spegni **Soft Particles** nel materiale: sul visore la Depth Texture non c'è.
- **Il vento non piega il vapore.** Manca **External Forces** nel sistema del vapore, o il suo **Multiplier** è a 0, o `Vento` sotto `Docente` è spento.
- **Esce un razzo solo.** Il razzo ha **Looping** spento. Il razzo lo vuole acceso: con **Duration** 2 spara un colpo ogni 2 secondi. Spento va solo il **Looping** dell'esplosione.
- **La scia del razzo non si vede.** Manca il **Trail Material**: il modulo **Trails** te lo scrive, «Assign a Trail Material in the Renderer Module». Mettilo nel **Renderer**.
- **L'esplosione non c'è.** Nell'`Esplosione`, in **Emission**, manca la raffica: su **Death** il sotto-emettitore usa una raffica sola, e senza raffica non fa niente. Oppure nei **Sub Emitters** del razzo è rimasto **Birth**: cambialo in **Death**.
- **Unity dice che il sotto-emettitore non è figlio del sistema.** L'`Esplosione` sta fuori dal razzo. Accetta di spostarla sotto: deve stare sotto `Razzo`, se no non fa parte dell'effetto, e il contatore non la conta sotto `I tuoi fuochi`.
- **I fuochi si fermano quando non li guardo.** Il **Culling Mode** è su **Automatic**, e un sistema che si ripete fuori dalla vista si ferma: mettilo su **Always Simulate**.
- **Il contatore avvisa del modulo Lights.** Spegnilo, e fai la luce finta dei trucchi.
- **Il fuoco col flipbook è verde nel contatore, ma la verifica non passa.** Il contatore misura col budget del cartello, quello del round 1. La pagina del laboratorio vuole 10 particelle e 0,2 schermi: guarda i numeri, non il colore.
- **In Blender i fotogrammi sono neri, tutti o solo gli ultimi.** La cache è rimasta su **Replay**: mettila su **All**, premi **Bake All** e renderizza di nuovo.
- **In Blender i 16 fotogrammi sono tutti uguali.** La **Vorticity** di **Gas** è rimasta a 0, come la lascia Quick Smoke: la fiamma sta ferma. Premi **Free All**, metti la **Vorticity** fra 0,1 e 0,3, premi **Bake All** e renderizza di nuovo.
- **In Blender, alla base della fiamma c'è un disco scuro.** È `Fonte del fuoco`, tornata visibile nel render. Cliccala nell'**Outliner**, poi linguetta **Object**, sezione **Visibility**, e togli la spunta a **Renders**. Renderizza di nuovo: non serve cuocere.
- **Lo strumento del flipbook scrive nella Console «nella finestra Project seleziona la cartella dei fotogrammi».** Hai selezionato un'altra cosa: clicca la cartella `fotogrammi` e rilancialo.
- **Il flipbook salta o va al contrario.** Nella cartella `fotogrammi` ci sono altri file oltre ai 16 PNG, o **Tiles** non è 4 × 4.
- **Il materiale col Flip-Book Blending scrive «The following Particle System Renderers are using this material with incorrect Vertex Streams».** Il Particle System non manda alla GPU i dati che il materiale vuole: premi **Fix Now**.
- **La build cambia piattaforma e si ferma.** L'editor non era su Android: il menu ha fatto lo **Switch Platform**. Quando ha finito, lancia di nuovo **RUFA ▸ Build ▸ Scena aperta (APK)**.
- **adb non trova il visore, o l'app non compare in Origini sconosciute.** Rileggi la lezione 1: il cavo, `adb devices`, la modalità sviluppatore, e l'output di `adb install`.
- **Sul visore non trovi il pannello.** Guarda il polso sinistro. Se non c'è, la scena della build non era il tetto: apri `Tetto` e rifai la build.
- **Il pannello scrive n/d al posto del tempo della GPU.** Il visore non dà il tempo all'app: leggi **App GPU Time** in OVR Metrics, come nella lezione 5.
- **Il compito resta Da fare, e l'effetto è giusto.** Rilancia il conto fuori dal Play e guarda la riga della postazione: forse un numero è appena sopra il budget, o un avviso è acceso. Se non capisci, chiamami.

## Fonti
**Meta**
- Meta, Basic Optimization Workflow: 90 Hz e 11,1 ms, il test della risoluzione e il «fill-bound»: https://developers.meta.com/vr/documentation/unity/po-perf-opt-mobile/
- Meta, «Android Development»: le trasparenze, l'overdraw, gli effetti di particelle densi, il fillrate: https://developers.meta.com/vr/documentation/unity/unity-mobile-performance-intro/
- Meta, le pipeline della GPU: il colore rimescolato, le letture e le scritture in più: https://developers.meta.com/vr/documentation/unity/po-advanced-gpu-pipelines/
- Meta, le prestazioni nel WebXR: le particelle e l'overdraw, il costo dei pixel trasparenti: https://developers.meta.com/vr/documentation/web/webxr-perf-bp/
- Meta, «Draw Call Cost Analysis»: la trasparenza non è economica: https://developers.meta.com/vr/documentation/unity/po-draw-call-analysis/
- Meta, «Balancing art and performance»: le particelle nel budget dei triangoli, gli effetti a schermo intero: https://developers.meta.com/vr/design/art-and-performance/
- Meta, «Best practices for VR»: le texture oltre 2048: https://developers.meta.com/vr/documentation/unity/unity-best-practices-intro/
- Meta, il confronto dei visori: lo schermo e il sistema del Quest 3S: https://developers.meta.com/vr/resources/compare-devices/

**Unity**
- Unity, l'e-book «Optimize your game performance for mobile, XR, and the web», edizione Unity 6: le trasparenze sovrapposte (p. 63), i bagliori a schermo intero (p. 64), il frame e il 65% (pp. 18–19): https://cdn.bfldr.com/S5BC9Y64/at/3mp8w3wk36k2k6mmj5pbbr/Optimize_your_game_performance_for_mobile__XR__and_the_web_in_Unity_Unity_6_edition_e-book.pdf
- Unity 6.3, i moduli del Particle System: https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/
- Unity 6.3, il modulo principale: Culling Mode, Max Particles, Ring Buffer Mode, Simulation Space, Gravity Modifier: https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-main-module
- Unity 6.3, la modalità Pause and Catch-up: Always Simulate per i sistemi che si muovono: https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/particlesystemcullingmode/pauseandcatchup
- Unity 6.3, Ring Buffer Mode negli script: le particelle che non muoiono a fine vita: https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/particlesystem/mainmodule/ringbuffermode
- Unity 6.3, il modulo Renderer: Max Particle Size, Allow Roll, Stretched Billboard e Velocity Scale, Trail Material: https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-renderer-module
- Unity 6.3, le luci e le scie delle particelle: https://docs.unity.com/en-us/engine/6000.3/manual/particle-lights-trails
- Unity 6.3, il modulo Trails: https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-trails-module
- Unity 6.3, le collisioni delle particelle: Planes e World: https://docs.unity.com/en-us/engine/6000.3/manual/particle-collisions
- Unity 6.3, il modulo Collision: la qualità High: https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-collision-module
- Unity 6.3, il comando ZWrite: le cose trasparenti non scrivono la profondità: https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/shaders/reference/sl-reference/sl-commands/sl-zwrite
- Unity 6.3, il modulo Noise: https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-noise-module
- Unity 6.3, il modulo Sub Emitters: https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-sub-emit-module
- Unity 6.3, il modulo External Forces: https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-ext-force-module
- Unity 6.3, il modulo Texture Sheet Animation: https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-tex-sheet-anim-module
- Unity 6.3, la Texture Sheet Animation negli script: l'ordine dei fotogrammi: https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/particlesystem/texturesheetanimationmodule
- Unity 6.3, scegliere il sistema di particelle: migliaia e milioni: https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/choosing-your-particle-system
- Unity 6.3, lo shader Particles Unlit di URP: Flip-Book Blending, Vertex Streams, Fix Now: https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/built-in/shaders-in-universalrp/reference/particles-unlit-shader
- Unity 6.3, i visori autonomi: la Depth Texture e la Opaque Texture: https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/untethered-device-optimization
- Unity 6.3, il rendering sul riquadro: https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/on-tile-rendering
- Unity, i requisiti del VFX Graph 17.3: l'anteprima per URP e per le piattaforme mobili, i compute shader: https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.3/manual/System-Requirements.html

**Blender**
- Blender 4.0, i fluidi: https://docs.blender.org/manual/en/4.0/physics/fluid/introduction.html
- Blender 4.0, Quick Smoke e Smoke Style: https://docs.blender.org/api/4.0/bpy.ops.object.html#bpy.ops.object.quick_smoke
- Blender 4.0, le impostazioni del dominio: CFL Number: https://docs.blender.org/manual/en/4.0/physics/fluid/type/domain/settings.html
- Blender 4.0, la cache del dominio: Replay, All, Bake All: https://docs.blender.org/manual/en/4.0/physics/fluid/type/domain/cache.html
