# Arkanoid Joviat 26/27

Versió de Unity: 6000.3.25f1

## Controls

- A / D o fletxes: moure la pala.
- Espai: llançar la pilota.
- Botó PLAY per començar, Next Level per passar de nivell i Menu per tornar al menú quan perds.

## Menú i rècord

El menú mostra el Best i el botó PLAY. El rècord es guarda amb PlayerPrefs, així que no s'esborra quan tanques el joc. Cada partida nova comença amb 0 punts, 3 vides i al nivell 1.

## Puntuació

Quan trenques un brick sumes 10 × resistència del brick × nivell.

- Brick verd (1 cop): 10 punts per nivell.
- Brick taronja (2 cops): 20 punts per nivell.
- Brick vermell (3 cops): 30 punts per nivell.

Els punts només es donen quan el brick es trenca, no a cada cop. Si una pilota perforant el trenca, també dona els punts sencers.

## Pilota

- Surt cap avall amb una petita inclinació a l'inici i després de perdre una vida.
- Si toca la pala pel costat surt més inclinada, i si la pala s'està movent la inclina una mica més cap a aquell costat.
- L'angle està limitat perquè no faci trajectòries quasi horitzontals, i la velocitat és sempre la mateixa.

## Bricks

Hi ha bricks d'1, 2 i 3 cops amb colors diferents (verd, taronja i vermell). Quan un brick rep un cop i no es trenca, es torna més fosc i surten esquerdes.

## Power-ups

Cada brick té un 25% de probabilitat de deixar caure un power-up. S'agafa amb la pala, i si cau per baix desapareix.

- M (blau) Multibola: surten 2 pilotes més. Només perds vida quan cau l'última.
- +1 (verd) Vida extra: suma 1 vida.
- W (groc) Pala ampliada: la pala es fa 1.6 vegades més ampla durant 10 segons. Si n'agafes un altre mentre està actiu, el temps torna a començar (no es fa més gran).
- P (taronja) Pilota perforant: durant 8 segons les pilotes travessen els bricks i els trenquen sense rebotar. Continuen rebotant amb la pala i les parets. Si n'agafes un altre, el temps torna a començar.

Quan passes de nivell o perds la partida, els efectes s'acaben i les pilotes de més desapareixen.

## Nivells

Quan trenques tots els bricks surt Nivell superat i el botó Next Level. Cada nivell té una fila més de bricks (de 3 fins a 6) i més bricks resistents:

- Nivell 1: 80% verds, 20% taronges.
- Nivell 2: 60% verds, 30% taronges, 10% vermells.
- Nivell 3: 40% verds, 40% taronges, 20% vermells.
- Nivell 4: 30% verds, 40% taronges, 30% vermells.
- Nivell 5 o més: 20% verds, 40% taronges, 40% vermells.

Els punts i les vides es guarden entre nivells. Quan et quedes sense vides surt GAME OVER amb la puntuació i el botó Menu.

## Sons

Hi ha sons per rebotar a la pala, rebotar a les parets, cop a un brick, brick trencat, agafar power-up, llançar la pilota, perdre vida, passar de nivell i game over.
