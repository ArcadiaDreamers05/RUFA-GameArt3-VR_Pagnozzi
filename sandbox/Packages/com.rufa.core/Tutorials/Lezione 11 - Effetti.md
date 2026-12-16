Lezione 11 · La gara degli effetti sul tetto di Capodanno. Le note prima del primo capitolo non si vedono nella finestra. Parla Gianluca in prima persona e dà del tu allo studente. I numeri del contatore sono conti di geometria fatti sul PC (particelle, schermi ridipinti, memoria delle texture); i tempi veri li dà solo il visore. Ogni regola di Meta e di Unity ha il suo link; i nomi dei menu e dei campi sono quelli di Unity 6000.3.25f1 e URP 17.3.

# 0 · Prima di iniziare

## Cosa farai in questa lezione
Stasera lo studio degli effetti sei tu. Su un tetto in città, la notte di Capodanno, metti il fuoco nel bidone, la neve, il vapore dal tubo e i fuochi d'artificio.
Si gareggia in tre round e una finale. In ogni round hai un budget, cioè quanto può costare il tuo effetto sul visore, e un contatore che te lo dice mentre lavori.
Dopo la pausa, in Blender, fai il tuo fuoco in 16 fotogrammi. A mezzanotte, la finale sul visore.
> lavoro: 1 1

## Le regole della gara
Ogni round va così: dieci minuti in cui ti spiego un trucco del mestiere, poi venticinque minuti per creare il tuo effetto, poi la passerella.
La passerella è un giro delle postazioni: lasci il tuo effetto in Play, sul **Display 1**, col rig vicino alla tua postazione e il contatore in vista, e giri per l'aula a guardare quelli degli altri. Poi si vota per alzata di mano.
I primi tre di ogni round prendono 3, 2 e 1 punto. Se il contatore del tuo effetto è rosso, cioè fuori budget, non vai in passerella. La classifica la tengo io alla lavagna.
Se ti blocchi, ogni compito ha la sua ricetta: la apri e parti da lì. Se finisci presto, c'è la sfida in più.
> lavoro: 1 1

## I modelli nuovi
Questa pagina controlla che nel tuo progetto ci siano i modelli del tetto, in `Assets/Demo/Models/Tetto`.
Se qui sotto c'è scritto **Fatto**, vai avanti. Se resta **Da fare**, chiudi Unity, lancia `git aggiorna` un'altra volta nella cartella della tua copia e riapri il progetto. Il primo `git aggiorna` di oggi porta il comando nuovo, il secondo porta i file.
> verifica: asset-esiste Assets/Demo/Models/Tetto/barrel_stove.fbx

## Il rig del PC
Oggi in aula il visore resta spento fino alla finale: usiamo il rig del PC.
1. Dal menu in alto apri **RUFA ▸ Play mode**. Se accanto a **Simulatore VR** c'è la spunta, clicca la voce: la spunta sparisce.
In Play clicca nella Game view per guardare col mouse e cammina con **W A S D**. **Esc** ti ridà il mouse.
> verifica: simulatore-spento

## Apri il tetto
Premi il pulsante qui sotto. Unity copia il tetto nel tuo progetto, in `Assets/Samples/RUFA Core/Lezione 11 - Effetti`, e lo apre.
La copia è tua: puoi cambiarla quanto vuoi. Se la rovini, cancella quella cartella e premi di nuovo il pulsante.
> azione: Apri il tetto | apri-scena | Lezione 11 - Effetti | Tetto
> verifica: scena-aperta Tetto

## Le postazioni
Sul tetto ci sono cinque postazioni. In ognuna c'è un cartello col round e il budget, e un oggetto vuoto che riempi tu, sotto `Postazioni` nella Hierarchy:
- **Il bidone**: `Il tuo fuoco`, sopra il bidone;
- **La neve**: `La tua neve`, che in Play ti segue, così nevica attorno a te e non su tutto il tetto;
- **Lo sfiato**: `Il tuo vapore`, sulla bocca del tubo;
- **Il cielo**: `I tuoi fuochi`, il punto di lancio in fondo al tetto;
- **La stellina**: `La tua stellina`, sulla punta del bastoncino appoggiato sullo sgabello. In Play lo prendi col clic.
Ogni postazione ha una camera fissa, la camera del giudice. Il contatore misura da lì, così i numeri di tutti si confrontano alla pari.
> lavoro: 1 1

## Le camere del giudice
Per vedere quello che vede il giudice:
1. Clicca la linguetta **Game** per mettere la Game view davanti.
2. In alto a sinistra nella Game view c'è il menu con scritto **Display 1**. Scegli **Display 2**: è la camera del bidone. Il **Display 3** è la neve, il **4** lo sfiato, il **5** il cielo, il **6** la stellina.
3. Accanto c'è il menu delle proporzioni. Scegli **16:9 Aspect**; se l'editor è su Android, la voce si chiama **16:9 Landscape**. Così l'inquadratura è la stessa su tutti i PC.
4. Torna al **Display 1** per il Play col rig.
> lavoro: 1 1

## Il contatore
Premi Play. In alto a sinistra nella Game view compare il contatore, una riga per postazione:
- **particelle**: quante sono vive adesso, e fra parentesi il massimo degli ultimi secondi e il budget;
- **schermi**: quante volte il tuo effetto ridipinge l'immagine intera, visto dalla camera del giudice. 1 vuol dire «tutta l'immagine, una volta in più»;
- **MB**: quanta memoria prendono le sue texture sul visore, col conto della lezione 9.
La riga è verde dentro il budget e rossa fuori. Sotto, in arancio, il contatore scrive anche quello che i numeri non dicono, per esempio le luci vere sulle particelle.
Fuori dal Play lo stesso conto si stampa nella Console da **RUFA ▸ Strumenti ▸ Effetti: il conto (scena aperta)**.
Esci dal Play.
> lavoro: 2 1

## Dove si accumula
Il contatore dice quanto. Dove, lo dice il Rendering Debugger di URP.
1. Dal menu in alto apri **Window ▸ Analysis ▸ Rendering Debugger**.
2. Nel pannello **Rendering**, alla voce **Overdraw Mode**, scegli **Transparent**.
La Game view diventa una mappa a colori, con la legenda in basso: nero dove non c'è niente di trasparente, blu dove c'è uno strato, poi azzurro, verde, giallo, rosso e viola man mano che gli strati aumentano, fino al bianco, che vuol dire **Max Overdraw Count** strati o più.
Sul tetto vuoto la mappa è quasi tutta nera. Per vederla al lavoro, entra in Play e, nella Hierarchy, sotto `Docente ▸ Versione cinema`, accendi `Cinema · Il bidone`: guarda il bidone. Poi spegnilo, esci dal Play e rimetti **Overdraw Mode** su **None**.
In URP la vista Overdraw della Scene view non c'è: si usa questa.
> lavoro: 2 1

## Il file delle misure
Premi il pulsante: crea il file delle misure di oggi, `Consegne/L11/misure.md`. Lo riempi un po' alla volta, durante la gara.
> azione: Crea il file delle misure | crea-misure | Consegne/L11/misure.md
> verifica: file-esiste Consegne/L11/misure.md

# 1 · Round 1 · Il fuoco

## La sfida
Il fuoco nel bidone, quello attorno a cui ci si scalda aspettando la mezzanotte.
Postazione **Il bidone**, oggetto `Il tuo fuoco`, camera del giudice sul **Display 2**.
Budget: **40 particelle**, **0,15 schermi**, **1 MB** di texture.
Hai venticinque minuti. Poi la passerella.
> lavoro: 1 1

## Il trucco del mestiere
Una particella è un quadrato con sopra una texture, sempre girato verso di te. La GPU colora ogni pixel di quel quadrato, anche quelli trasparenti. Se i quadrati si sovrappongono, lo stesso pixel si colora più volte: si chiama overdraw. Con la trasparenza costa ancora di più, perché la GPU deve leggere il colore che c'è già e mescolarlo. Meta: «In the case of color blending, there would be an extra color read as well to compute the final color value. More overlapping geometry means that more reads and writes occur» ([Meta, la pipeline della GPU](https://developers.meta.com/vr/documentation/unity/po-advanced-gpu-pipelines/)).
Unity dice lo stesso per i telefoni e i visori: «Avoid drawing unnecessary transparent or semi-transparent images, and do not overlap barely visible images or effects. Mobile platforms are impacted by the resulting overdraw and alpha blending» ([Unity, l'e-book sulle prestazioni per mobile, XR e web, edizione Unity 6](https://cdn.bfldr.com/S5BC9Y64/at/3mp8w3wk36k2k6mmj5pbbr/Optimize_your_game_performance_for_mobile__XR__and_the_web_in_Unity_Unity_6_edition_e-book.pdf), p. 63).
Quindi conta quanto spazio occupano i quadrati, più di quanti sono. Tre trucchi:
- il materiale delle particelle ha **Blending Mode**: il fuoco è luce, e la luce si somma, quindi **Additive**. Il nero di una texture additiva non aggiunge niente; il fumo invece copre, quindi **Alpha**;
- nel modulo **Renderer**, **Max Particle Size** è la grandezza massima di una particella sullo schermo, una frazione dell'immagine: anche se ti avvicini al fuoco, non ti riempie la vista ([Unity, il modulo Renderer](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-renderer-module));
- le texture delle particelle sono piccole, compresse e con le mipmap, come nella lezione 9. Quelle del tetto sono già così.
> lavoro: 2 1

# Da soli · Round 1 · Il fuoco

## Il tuo fuoco
Il fuoco nel bidone, dentro il budget del cartello. Lo crei sotto `Il tuo fuoco`, e il contatore lo misura dalla camera del bidone.
> verifica: effetto-nel-budget Il tuo fuoco
> lavoro: 20 12
> soluzione: Nella Hierarchy, tasto destro su `Il tuo fuoco` ▸ **Effects ▸ Particle System**. Il sistema nuovo sta sotto `Il tuo fuoco`, ma nasce con la **Rotation** a 0, 0, 0, e il suo cono spara di lato: nel **Transform** metti la **Rotation** X a -90, e spara verso l'alto.
> soluzione: Nel modulo **Renderer**, nella casella **Material**, metti `Fuoco additivo` (cartella `Materiali` della tua copia).
> soluzione: In cima all'Inspector: **Start Lifetime** fra 0,7 e 1,1 (la freccina a destra del campo ▸ **Random Between Two Constants**), **Start Speed** fra 0,3 e 0,7, **Start Size** fra 0,25 e 0,45, **Simulation Space** su **World**, **Max Particles** a 40.
> soluzione: Modulo **Emission**: **Rate over Time** 26.
> soluzione: Modulo **Shape**: **Shape** su **Cone**, **Angle** 8, **Radius** 0,18.
> soluzione: Modulo **Color over Lifetime**: spunta, poi nel **Color** un giallo all'inizio, un rosso scuro alla fine, e l'alfa che scende a zero.
> soluzione: Modulo **Size over Lifetime**: spunta, poi una curva che scende.
> soluzione: Modulo **Noise**: spunta, **Strength** 0,3, **Frequency** 1,2, **Quality** su **Low (1D)**: le fiamme tremano.

## Extra · La stellina
La stellina che si tiene in mano a Capodanno: scintille corte che volano via. In Play la prendi col clic e la muovi: le scintille restano dove le hai lasciate, e disegnano la scia.
> verifica: effetto-nel-budget La tua stellina
> lavoro: 10 8
> soluzione: Tasto destro su `La tua stellina` ▸ **Effects ▸ Particle System**; nel **Renderer** il materiale `Scintilla`.
> soluzione: **Start Lifetime** fra 0,25 e 0,45, **Start Speed** fra 1 e 2,5, **Start Size** fra 0,01 e 0,025, **Gravity Modifier** 0,6, **Simulation Space** su **World**, **Max Particles** 80.
> soluzione: **Culling Mode** su **Always Simulate**: la stellina si muove con la tua mano, e Unity chiede così per un sistema che si sposta, soprattutto nello spazio del mondo ([Unity, la modalità Pause and Catch-up](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/particlesystemcullingmode/pauseandcatchup)).
> soluzione: **Emission**, **Rate over Time** 120; **Shape** su **Sphere**, **Radius** 0,005.
> soluzione: Nel **Renderer**, **Render Mode** su **Stretched Billboard** e **Speed Scale** 0,04: ogni scintilla si allunga nella direzione in cui vola.

# 2 · Round 2 · L'aria

## La sfida
L'aria di Capodanno: la neve che cade attorno a te e il vapore che esce dal tubo.
Postazione **La neve**, oggetto `La tua neve`, camera sul **Display 3**. Budget: **400 particelle**, **0,05 schermi**, **0,5 MB**.
Postazione **Lo sfiato**, oggetto `Il tuo vapore`, camera sul **Display 4**. Budget: **25 particelle**, **0,6 schermi**, **0,5 MB**.
A metà round, una sorpresa.
> lavoro: 1 1

## Il trucco del mestiere
Guarda i due budget. Per la neve ti do tante particelle e pochissimi schermi; per il vapore poche particelle e tanti schermi. Un fiocco è minuscolo: mille fiocchi coprono poco. Uno sbuffo di vapore è grande: venti sbuffi coprono metà dell'immagine, uno sopra l'altro.
La neve cade solo attorno a te: `La tua neve` ti segue, e il sistema in **Simulation Space** **World** lascia cadere i fiocchi dove sono nati.
Quando nessuno lo guarda, un sistema si può fermare. È il **Culling Mode** del modulo principale. Unity: «Culling when offscreen is most efficient»; con **Automatic**, «Looping systems use Pause, and all other system use Always Simulate» ([Unity, il modulo principale](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-main-module)).
Tre caselle del materiale costano sul visore:
- **Soft Particles** sfuma la particella dove tocca un oggetto, ma vuole la Depth Texture;
- **Distortion** piega l'immagine dietro la particella, ma vuole la Opaque Texture;
- **Camera Fading** sfuma le particelle vicine agli occhi, e non vuole niente.
Unity, per i visori: «Disable the Opaque Texture and Depth Texture properties to improve performance. Enabling those options causes extra texture copy operations, which requires extra GMEM loads» ([Unity, i visori senza cavo](https://docs.unity.com/en-us/engine/6000.3/manual/xr/graphics/untethered-device-optimization)). Sul visore del corso sono spente dalla lezione 10: le Soft Particles lì non funzionano.
> lavoro: 2 1

# Da soli · Round 2 · L'aria

## La tua neve
Tanti fiocchi piccoli, attorno a te, dentro il budget del cartello.
> verifica: effetto-nel-budget La tua neve
> lavoro: 12 8
> soluzione: Tasto destro su `La tua neve` ▸ **Effects ▸ Particle System**; nel **Renderer** il materiale `Neve`.
> soluzione: **Start Lifetime** 5, **Start Speed** 0, **Start Size** fra 0,03 e 0,06, **Gravity Modifier** 0,04, **Simulation Space** su **World**, **Max Particles** 400, e **Prewarm** acceso: quando parte il Play, nevica già. **Culling Mode** su **Always Simulate**: anche la neve si sposta con te.
> soluzione: **Emission**, **Rate over Time** 60.
> soluzione: **Shape** su **Box**, e nella **Scale** 10, 0,1, 10: un soffitto di neve di 10 per 10 metri.
> soluzione: Creato col tasto destro sotto `La tua neve`, il sistema ha la **Rotation** a 0, 0, 0: la **Box** sta piatta, ed è il soffitto da cui cadono i fiocchi. Se l'hai girata, rimettila a 0, 0, 0.

## Il tuo vapore
Poche nuvolette lente che salgono dal tubo e si allargano.
> verifica: effetto-nel-budget Il tuo vapore
> lavoro: 12 8
> soluzione: Tasto destro su `Il tuo vapore` ▸ **Effects ▸ Particle System**; nel **Transform** la **Rotation** X a -90, così il cono spara verso l'alto; nel **Renderer** il materiale `Fumo`.
> soluzione: **Start Lifetime** fra 2,5 e 3,5, **Start Speed** fra 0,4 e 0,7, **Start Size** fra 0,3 e 0,5, **Start Color** bianco con l'alfa a un terzo, **Simulation Space** su **World**, **Max Particles** 20.
> soluzione: **Emission**, **Rate over Time** 5; **Shape** su **Cone**, **Angle** 15, **Radius** 0,1.
> soluzione: **Size over Lifetime**: una curva che sale, così la nuvoletta si allarga mentre sale.
> soluzione: **Color over Lifetime**: l'alfa che parte da zero, sale e torna a zero, così la nuvoletta appare e sparisce senza scatti.

## La carta a sorpresa · Il vento
Arriva il vento. Quando te lo dico, nella Hierarchy apri `Docente` e accendi `Vento`: è una **Wind Zone**, il vento di Unity.
Il tuo vapore deve piegarsi. Un sistema di particelle sente il vento solo se glielo chiedi.
> verifica: sente-il-vento Il tuo vapore
> lavoro: 3 2
> soluzione: Sul sistema del vapore spunta il modulo **External Forces**. Con **Multiplier** cambi quanto lo sente.

## Extra · La neve del PC
Il VFX Graph fa muovere le particelle alla GPU: Unity parla di migliaia di particelle per il Particle System e di milioni per il VFX Graph ([Unity, scegliere il sistema di particelle](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/choosing-your-particle-system)). Sul visore però no: per Unity il VFX Graph «isn't out of preview for mobile platforms», cioè sulle piattaforme mobili, come il Quest, è ancora in anteprima ([Unity, i requisiti del VFX Graph 17.3](https://docs.unity3d.com/Packages/com.unity.visualeffectgraph@17.3/manual/System-Requirements.html)). Quindi è una cosa da PC.
Prova la neve del PC:
1. Nella finestra **Project**, nella cartella della tua copia: tasto destro ▸ **Create ▸ Visual Effects ▸ Visual Effect Graph**, e scegli il modello **Simple Loop**.
2. Trascina il file nella scena e premi Play.
Prima della build della finale toglilo dalla scena: il tetto va sul visore.
> lavoro: 10 8

# 3 · Laboratorio · Il flipbook del fuoco

## Prima della pausa · il cambio di piattaforma
Per la finale l'editor passa ad Android. Unity reimporta le texture per il visore e ci mette parecchio: lo fa mentre sei in pausa e in Blender.
1. Dal menu in alto apri **File ▸ Build Profiles**.
2. A sinistra scegli **Android** e premi **Switch Platform**.
Il Play funziona anche così: il contatore e i tuoi effetti restano uguali. Se dopo il cambio la Game view è tornata su **Free Aspect**, rimetti **16:9 Landscape**.
> attesa: 300 cambio di piattaforma
> lavoro: 1 1

## Il flipbook
Il tuo fuoco ha tante particelle piccole. Gli studi fanno spesso il contrario: poche particelle grandi, e su ognuna una fiamma vera, già disegnata, che si muove. È un flipbook: tanti fotogrammi in una sola texture, e la particella li sfoglia mentre vive.
Oggi il flipbook lo fai tu: una simulazione di fuoco in Blender, 16 fotogrammi sullo sfondo nero, e uno strumento che li mette in una texture 4 × 4. In Unity il fuoco si somma (**Additive**): il nero non aggiunge niente, e resta solo la fiamma. Il tuo fuoco passa da decine di particelle a una decina, con più dettaglio.
Nel materiale c'è anche **Flip-Book Blending**, che sfuma un fotogramma nell'altro. Costa un po': Unity scrive che «might reduce performance». E vuole dati in più dalle particelle: quando il materiale è su un Particle System, nella sua sezione **Vertex Streams** compare l'avviso, e premi **Fix Now** ([Unity, lo shader Particles Unlit](https://docs.unity.com/en-us/engine/6000.3/manual/materials-and-shaders/built-in/shaders-in-universalrp/reference/particles-unlit-shader)).
> lavoro: 1 1

## Apri il file del fuoco
Il file è nella tua copia, in una cartella che Unity non guarda: `Laboratorio/Blender~`. La tilde finale dice a Unity di non importarla, così il file di Blender e la sua simulazione non finiscono nel progetto.
1. Nella finestra **Project** apri `Assets/Samples/RUFA Core/Lezione 11 - Effetti`.
2. Tasto destro sulla cartella `Laboratorio` ▸ **Show in Explorer**.
3. Si apre Esplora file: entra nella cartella `Laboratorio`, se non ci sei già, poi in `Blender~`, e apri `fuoco.blend` con Blender.
La camera e le impostazioni del render sono già pronte: non toccarle. Tu fai il fuoco.
> lavoro: 2 1

## Il fuoco
1. Nell'**Outliner**, in alto a destra, clicca `Fonte del fuoco`: è la sorgente da cui nasce il fuoco.
2. Nella vista 3D, dal menu **Object ▸ Quick Effects ▸ Quick Smoke**.
3. In basso a sinistra si apre il pannello dell'operazione: in **Smoke Style** scegli **Fire**.
Blender crea `Smoke Domain`, il cubo dentro cui vive la simulazione, e lo seleziona.
> lavoro: 2 1

## Il dominio
Con `Smoke Domain` selezionato, nelle proprietà apri la linguetta **Physics**, poi **Fluid ▸ Settings**:
1. **Resolution Divisions** a 64: quanto è fitta la griglia della simulazione.
2. **CFL Number** a 4: dalla 4.2 lo trovi sotto la spunta **Adaptive Time Steps**. Dalla 4.3 Blender lo mette già a 4; nella 4.2 il dominio nasce col 2, e la simulazione viene male.
> lavoro: 1 1

## Le tue scelte
Qui fai l'artista. Sempre su `Smoke Domain`, prova una cosa alla volta:
- in **Physics ▸ Fluid ▸ Gas**, **Vorticity** fra 0,1 e 0,3: quanto la fiamma si arriccia. Questa non saltarla: Quick Smoke la lascia a 0, e a 0 la fiamma sta ferma e i 16 fotogrammi escono uguali. È la **Vorticity** di **Gas**, non quella dentro **Fire**. In Blender 4.0, sopra 0,3 la fiamma esce dall'inquadratura;
- in **Gas ▸ Fire**, **Reaction Speed** fra 0,75 e 1,5: più è bassa, più le fiamme sono alte;
- nella linguetta **Material**, sezione **Volume**, **Temperature** fra 800 e 1300: il colore, dall'arancio scuro al giallo. Questa non chiede di cuocere di nuovo.
Per vedere la simulazione prima di cuocerla, torna al fotogramma 1 con **Maiusc+Freccia sinistra** e premi Play nella **Timeline**: Blender la calcola mentre la riproduce, quindi la prima volta va lenta. Ogni volta che cambi un valore la simulazione si cancella: torna al fotogramma 1 e premi di nuovo Play. Quando ti piace, fermala e passa alla cottura.
> lavoro: 6 4

## La cottura
La simulazione va cotta, cioè calcolata e salvata, prima del render.
1. Sempre in **Physics ▸ Fluid**, apri **Cache**.
2. **End** a 91: i fotogrammi che servono. Se lo lasci a 250, Blender cuoce il triplo.
3. **Type** su **All**, poi premi **Bake All**. Aspetta che finisca: pochi secondi.
Dopo la cottura le impostazioni del dominio sono bloccate. Per cambiare una scelta premi **Free All**, cambia, e premi di nuovo **Bake All**.
> attesa: 60 cottura della simulazione
> lavoro: 1 1

## I 16 fotogrammi
1. Dal menu in alto **Render ▸ Render Animation**.
Blender renderizza 16 fotogrammi, dal 61 al 91, uno ogni due, nella cartella `fotogrammi` accanto a `Blender~`: in Unity è la cartella `Laboratorio/fotogrammi` della tua copia.
Quando ha finito chiudi la finestra del render, salva il file e torna a Unity.
> attesa: 30 render dei fotogrammi
> lavoro: 1 1

## In Unity, il foglio
1. Nella finestra **Project**, nella cartella `Laboratorio`, clicca la cartella `fotogrammi`.
2. Dal menu in alto **RUFA ▸ Strumenti ▸ Flipbook: unisci i fotogrammi (cartella selezionata)**.
Accanto alla cartella compare `fotogrammi 4x4.png`: i 16 fotogrammi in una texture, il primo in alto a sinistra, poi riga per riga. È l'ordine in cui Unity li sfoglia: «The first row contains the numbers 1-4 and the second row contains the numbers 5-8» ([Unity, la Texture Sheet Animation nello scripting](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/particlesystem/texturesheetanimationmodule)).
Se in Blender qualcosa è andato storto, usa `fuoco di riserva 4x4.png`, nella stessa cartella.
> lavoro: 2 1

## Il materiale del flipbook
1. Nella cartella `Materiali` della tua copia, seleziona `Fuoco additivo` e premi **Ctrl+D**: è la tua copia del materiale. Chiamala `Il mio fuoco`.
2. Nella sua **Base Map** trascina `fotogrammi 4x4`.
> lavoro: 2 1

## Il fuoco col flipbook
Sul sistema del tuo fuoco:
1. Nel **Renderer**, il **Material** diventa `Il mio fuoco`.
2. Spunta il modulo **Texture Sheet Animation**: **Mode** su **Grid**, **Tiles** 4 e 4, **Animation** su **Whole Sheet**.
3. Ora le particelle sono fiamme intere: falle poche e grandi. **Rate over Time** 8, **Start Size** fra 0,5 e 0,7, **Max Particles** 10, e una **Start Rotation** a caso fra 0 e 360, così le fiamme non sono tutte uguali.
> verifica: flipbook Il tuo fuoco
> lavoro: 4 2

## Nel budget del laboratorio
Il budget del laboratorio: **10 particelle** e **0,2 schermi**. Meno particelle del round 1, e un po' più di schermo, perché le fiamme del flipbook sono poche e grandi. Scrivi nel file delle misure il fuoco di prima e quello di adesso.
> verifica: effetto-nel-budget Il tuo fuoco | 10 | 0.2
> lavoro: 3 2

# 4 · Round 3 · I fuochi d'artificio

## La sfida
I fuochi d'artificio di mezzanotte, sopra la città.
Postazione **Il cielo**, oggetto `I tuoi fuochi`, camera sul **Display 5**.
Budget: **600 particelle** al culmine, **0,05 schermi**, **0,5 MB**. E una regola: niente luci vere.
Il tuo fuoco d'artificio parte da `I tuoi fuochi`, sale con la sua scia, esplode in alto.
> lavoro: 1 1

## Il trucco del mestiere
Un fuoco d'artificio sono due sistemi: il razzo, e l'esplosione che nasce quando il razzo muore. In Unity è il modulo **Sub Emitters**: un sistema figlio che emette per tutta la vita di ogni particella del padre (**Birth**), quando la particella muore (**Death**) o in altri momenti. Unity: «Collision, Death, Trigger, and Manual conditions support only a single burst» ([Unity, il modulo Sub Emitters](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-sub-emit-module)).
Le **Bursts** del modulo **Emission** sparano tante particelle in un colpo solo. Il modulo **Trails** aggiunge a ogni particella una scia, e la scia è geometria in più da disegnare; il suo materiale va nel **Renderer**, alla voce **Trail Material**.
Ogni esplosione moltiplica le particelle: dieci razzi per cento scintille fanno mille particelle. Per questo il budget conta il culmine.
E la luce. Il modulo **Lights** attacca delle luci vere alle particelle: a quante, lo decide **Ratio**, fino a **Maximum Lights**. Unity: «real-time lights have a high performance cost, especially in Forward Rendering mode. If the lights also cast shadows, the performance cost is even higher» ([Unity, luci e scie delle particelle](https://docs.unity.com/en-us/engine/6000.3/manual/particle-lights-trails)). La luce di un'esplosione si finge: un alone additivo che si accende e si spegne, con la texture `alone`.
Per i fuochi il **Culling Mode** giusto è **Always Simulate**, che secondo Unity è «useful for one-shot effects such as fireworks» ([Unity, il modulo principale](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-main-module)).
> lavoro: 2 1

# Da soli · Round 3 · I fuochi d'artificio

## Il razzo e l'esplosione
Un razzo che sale con la scia, e un'esplosione quando muore. Niente luci vere.
> verifica: fuochi-veri I tuoi fuochi
> lavoro: 15 10
> soluzione: Tasto destro su `I tuoi fuochi` ▸ **Effects ▸ Particle System**: è il razzo. Nel **Transform** la **Rotation** X a -90, così parte verso l'alto. Nel **Renderer** il materiale `Scintilla`.
> soluzione: Il razzo: **Duration** 2, **Start Lifetime** 1,3, **Start Speed** fra 16 e 19, **Start Size** 0,12, **Gravity Modifier** 0,5, **Simulation Space** su **World**, **Culling Mode** su **Always Simulate**.
> soluzione: **Emission**: **Rate over Time** 0; in **Bursts** premi **+**: un colpo da 1 al tempo 0. Un razzo ogni 2 secondi.
> soluzione: **Shape** su **Cone**, **Angle** 12, **Radius** 0,05.
> soluzione: Spunta **Trails**: **Lifetime** 0,35. Nel **Renderer**, **Trail Material** su `Scintilla`.
> soluzione: Spunta **Sub Emitters** e premi **+**: Unity crea un sistema figlio. Cambia **Birth** in **Death**.
> soluzione: Sul figlio, l'esplosione: nel **Renderer** il materiale `Scintilla`, **Looping** spento, **Start Lifetime** fra 1 e 1,5, **Start Speed** fra 5 e 8, **Start Size** fra 0,12 e 0,2, **Gravity Modifier** 0,3, **Start Color** fra due colori a caso; **Emission** con **Rate over Time** 0 e un colpo da 80 in **Bursts**; **Shape** su **Sphere**; **Color over Lifetime** con l'alfa che si spegne.

## Nel budget
I fuochi dentro il budget del cartello, contati al culmine.
> verifica: effetto-nel-budget I tuoi fuochi
> lavoro: 5 3
> soluzione: Se sei oltre, guarda il contatore: troppe particelle vuol dire esplosioni troppo grandi o troppo lunghe (abbassa il colpo delle **Bursts** o lo **Start Lifetime** dell'esplosione); troppi schermi vuol dire scintille troppo grandi.

## Extra · La scritta di scintille
A mezzanotte, nel cielo, la scritta AUGURI fatta di scintille.
1. Crea un sistema nuovo sotto `I tuoi fuochi`. Nel **Transform**: **Position** Y a 15, **Rotation** 0, 180, 0, così la scritta guarda verso di te.
2. Nel modulo **Shape**: **Shape** su **Mesh**, **Type** su **Vertex**, e nella casella **Mesh** la mesh di `AUGURI`, nella cartella `Laboratorio`. **Scale** 5, 5, 5: la scritta diventa larga 10 metri.
3. Le scintille nascono sulle lettere. **Start Speed** basso, così restano lì; il materiale `Scintilla`.
> lavoro: 8 6

# 5 · Finale · Mezzanotte

## La build
Il tetto, coi tuoi effetti, diventa un'app.
1. Apri il tetto: premi il pulsante qui sotto.
2. Dal menu in alto scegli **RUFA ▸ Build ▸ Scena aperta (APK)** e aspetta la fine della build.
3. Collega il visore col cavo e, nel terminale, dalla cartella `sandbox`: `adb install -r "Builds/Quest/RUFA_Scena.apk"`.
> azione: Apri il tetto | apri-scena | Lezione 11 - Effetti | Tetto
> verifica: scena-aperta Tetto
> attesa: 300 build per il visore

## Sul visore
Metti il visore e apri l'app `RUFA Scena`. Sul polso sinistro c'è il pannello: in alto i frame al secondo e il tempo della GPU, la media dell'ultimo secondo. Se il visore non lo dà, il pannello scrive **n/d**: allora leggi **App GPU Time** in OVR Metrics, come nella lezione 5.
Sotto, un pulsante per ogni effetto: lo premi col raggio della mano destra, e l'effetto si spegne e si riaccende. Ci sono anche gli effetti «cinema» del docente: accendine uno e senti cosa succede.
A 90 Hz il visore ha 11,1 millisecondi per frame: «90 FPS = 11.1 milliseconds per frame» ([Meta, ottimizzare le app per il visore](https://developers.meta.com/vr/documentation/unity/po-perf-opt-mobile/)).
1. Guarda il bidone e il cielo, e resta fermo. Scrivi nel file il tempo della GPU con tutti i tuoi effetti accesi.
2. Spegni un effetto alla volta e scrivi il tempo: è quanto costa.
> lavoro: 10 8

## Mezzanotte
Premi **Mezzanotte!**: nel cielo parte il conto alla rovescia, e a zero ripartono i tuoi fuochi.
Va in finale chi, con tutti i suoi effetti accesi, resta a 90 frame al secondo. Poi si vota.
> lavoro: 3 3

# 6 · I trucchi del mestiere

## La luce finta
Le luci vere sulle particelle costano care. Gli studi fingono la luce: un alone additivo (la texture `alone`) che nasce con l'esplosione e si spegne in un attimo, oppure una sola luce per tutto l'effetto, come quella del bidone, che è una luce sola per tutto il fuoco.
> lavoro: 1 1

## Il flipbook al posto di cento particelle
Fuoco, fumo, esplosioni: dieci particelle con un flipbook disegnato bene fanno più di cento particelle vuote, e coprono meno schermo. Il dettaglio lo metti nella texture, non nel numero di particelle.
> lavoro: 1 1

## Le mesh al posto delle particelle
Un raggio di luce, un'onda d'urto, un portale: spesso non sono particelle, ma una mesh semplice, un cono o un anello, con una texture che scorre. Una mesh sola, poco schermo, nessun calcolo per particella. Se modelli, puoi farla in Blender in dieci minuti.
> lavoro: 1 1

## Piccole e brevi
- **Max Particles** è un tetto: quando lo raggiungi, Unity non fa nascere particelle nuove finché qualcuna non muore, e l'effetto va a buchi. Mettilo al numero che ti serve, non di più.
- **Ring Buffer Mode** lascialo su **Disabled**. Acceso, «Keeps particles alive until they reach the Max Particles count»: le particelle non muoiono a fine vita, e restano lì fino al tetto. Non fa risparmiare.
- Vita breve: una particella che vive meno costa meno, perché ce ne sono meno insieme.
- Texture piccole: per una scintilla bastano 64 o 128 pixel.
Le frasi di Unity vengono dal [modulo principale](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-main-module).
> lavoro: 1 1

## Nel visore
- **Allow Roll**, nel **Renderer**: lascia che le particelle ruotino con la tua testa. Unity: «Disabling this can be particularly useful for VR applications» ([Unity, il modulo Renderer](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-renderer-module)).
- **Collision**: col **Type** su **Planes** costa meno che su **World** ([Unity, le collisioni delle particelle](https://docs.unity.com/en-us/engine/6000.3/manual/particle-collisions)).
- **Noise**: con una **Quality** più bassa costa molto meno ([Unity, il modulo Noise](https://docs.unity.com/en-us/engine/6000.3/manual/visual-effects/particle-systems/particle-system-modules/part-sys-noise-module)).
- Il bloom e gli effetti a schermo intero non sono particelle, ma pesano sull'overdraw allo stesso modo: Meta, «These effects add significant fill-rate overhead» ([Meta, arte e prestazioni](https://developers.meta.com/vr/design/art-and-performance/)).
> lavoro: 1 1

# Da soli · Il tuo progetto

## La tua scena
Ora il tuo progetto. Apri la tua scena: il pulsante qui sotto.
> azione: Apri la tua scena | apri-scena-progetto | Progetto
> verifica: scena-aperta Progetto
> soluzione: Premi il pulsante. Oppure, nella finestra **Project**, fai doppio clic sulla scena del tuo progetto.

## Due effetti
Due effetti che servono al tuo walking simulator o alla tua escape room: polvere nella luce, nebbia a terra, foglie, fuoco, scintille. Rifai quello che hai imparato oggi: budget piccolo, texture piccole, nessuna luce vera per particella.
Per misurarli col contatore: sull'oggetto che contiene l'effetto premi **Add Component** e scegli `Effect Budget`. Scrivi il budget e, nella casella **Judge**, metti una camera che guarda l'effetto da dove lo guarderà il giocatore. Poi **RUFA ▸ Strumenti ▸ Effetti: il conto (scena aperta)**. Per il contatore in Play, aggiungi alla scena un oggetto vuoto col componente `Effects Meter`. Dove si accumula, te lo dice il Rendering Debugger.
> verifica: effetti-nel-progetto 2
> soluzione: Due **Particle System** nella tua scena, ognuno col suo materiale delle particelle e con il modulo **Lights** spento.

## Le misure
Completa il file delle misure: ogni segnaposto tra « » diventa un numero o una frase.
> verifica: file-compilato Consegne/L11/misure.md | «da scrivere»
> soluzione: Apri `Consegne/L11/misure.md` e scrivi i numeri del contatore, quelli del visore e i tuoi due effetti.

## A fine lezione
Salva il lavoro nel tuo repository. Chiudi Unity e, nella cartella della tua copia, lancia:
`git salva "Lezione 11"`
> soluzione: Chiudi Unity e lancia `git salva "Lezione 11"` nella cartella della tua copia.
