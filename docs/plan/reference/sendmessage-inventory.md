# sendMessage inventory

Regenerated 2026-12-23 by T-204 from the five scenes that hold `sendMessage`.
Count: **55 components, 125 lines**. Matches `_sendmessage_inventory.json` at the repository root.
The root report is kept; this file adds hierarchy path and whether the message can play.

Reachable means a shipped-scene caller, button, or `instaPlay` activation can fire it.
StartScene is in this list because the components exist; the scene is disabled in the build.

## End_Scene_Alpha.unity — `GameOverMessage3`
- Path: `Dialog Canvas/GameOverMessage3`
- nameID: `GameOverMessage3`
- Flags: instaPlay=True, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable, but also instaPlay: all four game-over objects are active, so every line queues on load, then endScreenDisplay plays one more (F04-09).
- Lines (1):
  1. I need time to gather my thoughts, I\u2019ll try again another time. 

## End_Scene_Alpha.unity — `GameOverMessage4`
- Path: `Dialog Canvas/GameOverMessage4`
- nameID: `GameOverMessage4`
- Flags: instaPlay=True, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable, but also instaPlay: all four game-over objects are active, so every line queues on load, then endScreenDisplay plays one more (F04-09).
- Lines (1):
  1. I do not think in my right mind the order of events were right, I shall stop and try again later.

## End_Scene_Alpha.unity — `GameOverMessage1`
- Path: `Dialog Canvas/GameOverMessage1`
- nameID: `GameOverMessage1`
- Flags: instaPlay=True, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable, but also instaPlay: all four game-over objects are active, so every line queues on load, then endScreenDisplay plays one more (F04-09).
- Lines (1):
  1. I have failed again trying to remember that night.

## End_Scene_Alpha.unity — `GameOverMessage2`
- Path: `Dialog Canvas/GameOverMessage2`
- nameID: `GameOverMessage2`
- Flags: instaPlay=True, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable, but also instaPlay: all four game-over objects are active, so every line queues on load, then endScreenDisplay plays one more (F04-09).
- Lines (1):
  1. With my forgetfulness I am doomed to not know what happened. 

## Ending.unity — `Ending 1 message`
- Path: `Dialog Canvas/Ending 1 message`
- nameID: `Ending Message1`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: EndingFade.PlayOnlyOnceTrigger after ending 1.
- Lines (5):
  1. Greed, an excessive desire to acquire or possess more than one needs or deserves. There are things out there that can turn even the most upstanding individuals into abominations. I  found the heirloom and made it my own. '
  2. Though it was selfish of me, I found it and it is mine. There is little reason for it to collect dust in that accursed place when it could be lining my pockets with riches.
  3. Father, you left me and mother to fend for ourselves. I value mothers life and my own. I know you would understand.. .
  4. Just being in that place eats away at my sanity. \nThere was something there, I don\u2019t know what it is, but walking those halls felt as though something was pulling at me, something else\u2026 something  malicious."
  5. Even after all this time, even when I completely remember what I did, I feel as if there are pieces of my memory that are missing.

## Ending.unity — `Ending 3 message`
- Path: `Dialog Canvas/Ending 3 message`
- nameID: `Ending Message3`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: EndingFade.PlayOnlyOnceTrigger after ending 3.
- Lines (6):
  1. I solved the mystery of the house and the curse of the family heirloom. The necklace was cursed by this place and lured Russell to protect it.
  2. I can\u2019t help but wonder how everything would have been if  I came sooner. Maybe my father would have been alive, maybe this curse would have been lifted."
  3. I do not know how many died trapped in this place, but I do not wish to be one of them.. '
  4. This final message is to my father. I miss you, and I hope that whatever is left of you is no longer cursed to be in the mansion. Rest in peace father.
  5. For those reading my notes and contemplating the idea of entering the mansion, know that I found the heirloom and destroyed it. There is no purpose to return to the house anymore.
  6. Elliott B. Wright

## Ending.unity — `Ending 2 message`
- Path: `Dialog Canvas/Ending 2 message`
- nameID: `Ending Message2`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: EndingFade.PlayOnlyOnceTrigger after ending 2.
- Lines (5):
  1. Father, I am sorry I was not able to see it before. The truth was here all along, and I was blind to it.
  2. I am blessed to spend the rest of my days here in this mansion with all of you. Until the One comes to rest our eyes in the darkness I will serve him. Forever.'
  3. Fall into darkness the eyes of those who see cannot behold through the veil of immortality'
  4. it is not for the weak of heart it is not for the sane but I allowed myself be'
  5. and I was blessed with new eyes I shall not be what I once was I shall be a servant of the one'

## Ending.unity — `Start Message`
- Path: `Dialog Canvas/Start Message`
- nameID: `Ending Start Message`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: EndingFade.Awake PlayOnlyOnceTrigger.
- Lines (1):
  1. Today I rest with the knowledge of what happened that night.

## hub.unity — `1 am`
- Path: `Player2/Time based Messages/1 am`
- nameID: `1am`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: clockCntrl Message1am when the pocket watch is solved.
- Lines (2):
  1. It was 1 A.M when I started feeling sick. I can feel it even now just writing about it.
  2. My hands are shaking and I know now the lurking horror is coming to greet me in 2 hours.

## hub.unity — `7 pm`
- Path: `Player2/Time based Messages/7 pm`
- nameID: `7pm`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: clockCntrl, skipped while tutorial notes are off.
- Lines (2):
  1. At 7 PM I could feel the winter creep in my bones. 
  2. But that was not all, there was someone in the house with me. I could hear him breathing.

## hub.unity — `Message CoinPuzzle Intro`
- Path: `WestHallway/New PuzzleTable/Message CoinPuzzle Intro`
- nameID: `coinPuzzle into`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: PuzzleOpenerGA on New PuzzleTable, first missing-coin hint. Old report listed this as component-only.
- Lines (2):
  1. At the second floor, there was an interesting table with a box and magnet that required 4 unique coins to spin it, but the coins were missing.
  2. I do not fully remember how I solved that puzzle box, however I know that inside I was repaid with a few pieces of an old ladder that I used later. '

## hub.unity — `Low sanity`
- Path: `Player2/Sanity Based Messages/Low sanity`
- nameID: `LowSanity`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=True
- Reachability: Reachable: SanityManager once per run (T-104).
- Lines (1):
  1. I feel numb with the amount of pain I\u2019m experiencing. My head is on fire and this indescribable sharp pain in my head grows at every minute it passes. I wish I could rip it out of my head."

## hub.unity — `Message intro No Photo` (1)
- Path: `LivingRoom/Photo Frame/Message intro No Photo`
- nameID: `photoPuzzleIntro`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Orphaned leftover: child of inactive Photo Frame. Old PuzzleOpenerScript still points here; GameObject.Find cannot see the inactive object.
- Lines (2):
  1. I found a photo frame with a missing collection of 6 total photos and only 2 in place. The other photos were hidden in the first floor inside old cabinets and drawers.
  2. I do not remember where...

## hub.unity — `BCMessage1`
- Path: `TheBlindCreep/BCMessage1`
- nameID: `BCMessage1`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=True
- Reachability: Orphaned: NPC fields on TheBlindCreep are fileID 0, and messageOrder starts at 0 (F04-12, F07-02).
- Lines (1):
  1. I never should have come here, I miss my family even though they are dead.

## hub.unity — `1 am No pocketWatch`
- Path: `Player2/Time based Messages/1 am No pocketWatch`
- nameID: `3am`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: clockCntrl Message1amNoClock when the watch is not solved.
- Lines (2):
  1. I started feeling sick, I can feel it even now remembering that night. My hands are shaking and I know now the lurking horror is coming to greet me soon. '
  2. I wish I had my pocket watch with me, I just needed to fix the gears in one of those benches.

## hub.unity — `10pm`
- Path: `Player2/Time based Messages/10pm`
- nameID: `10pm`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: clockCntrl, skipped while tutorial notes are off.
- Lines (2):
  1. It was 10 P.M and time was passing by fast.
  2. At this point I was hastily losing track of time, and I was naive enough to think it could not get worse than what already was.\r"

## hub.unity — `WatcherMessages3`
- Path: `Watcher/WatcherMessages3`
- nameID: `WatcherMessage3`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=True
- Reachability: Reachable: WatcherAI.TriggerCreepyFont.
- Lines (1):
  1. Do you like my paintings? I did them myself.

## hub.unity — `Esc Menu Leave message`
- Path: `EscMenu/Esc Menu Leave message`
- nameID: `Esc Menu Leave`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: EscCntrl.TriggerCreepyFont after an ending. Object starts inactive; method calls still run.
- Lines (1):
  1. "It is useless my son, you can''t leave now."

## hub.unity — `Message intro No Photo` (2)
- Path: `LivingRoom/New Photo Frame/Message intro No Photo`
- nameID: `photoPuzzleIntro`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: PhotoPuzzleOpenerGA first hint on New Photo Frame.
- Lines (2):
  1. I found a photo frame with a missing collection of 6 total photos and only 2 in place. The other photos were hidden in the first floor inside old cabinets and drawers.
  2. I do not remember where...

## hub.unity — `Message Redbook Intro`
- Path: `Message Redbook Intro`
- nameID: `RedBookIntro`
- Flags: instaPlay=True, playOnlyOnce=True, destroyMessage=True
- Reachability: Reachable: red-book close button SetActive(true); instaPlay.
- Lines (3):
  1. There was a blasphemous red book in the basement, full of rituals and symbols. I wish I never had touched that thing, but it was the only way to find more answers about my father.  '
  2. I remember his fate was written on the second page\u2026 My father\u2019s fate."
  3. If I wanted to know more about what happened I would have to open the basement door and investigate further.

## hub.unity — `RedBook Progression Message`
- Path: `RedBook/RedBook Progression Message`
- nameID: `RedBookProgressionMessage`
- Flags: instaPlay=True, playOnlyOnce=True, destroyMessage=True
- Reachability: Orphaned: instaPlay, starts inactive, nothing sets it active. redbookOpener only opens the book canvas (F04-13).
- Lines (2):
  1. It was written on the second page\u2026 My father\u2019s fate.
  2. A part of me wanted to believe he was still alive, however that did not matter, if I wanted to know more about what happened I would have to open the basement door and investigate further.

## hub.unity — `3 am`
- Path: `Player2/Time based Messages/3 am`
- nameID: `3am`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: clockCntrl Message3am.
- Lines (2):
  1. I could not see the answers. My mind is accursed, and It comes for me.
  2. Open my eyes

## hub.unity — `6 pm`
- Path: `Player2/Time based Messages/6 pm`
- nameID: `6pm`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: clockCntrl, skipped while tutorial notes are off.
- Lines (2):
  1. Time passed fast and it was 6 PM already. 
  2. I was always paying close attention to my pocket watch to keep track of time. I also kept notes on what I was carrying, so I would not forget.

## hub.unity — `Message FinishPuzzle`
- Path: `StatueRoom/Message FinishPuzzle`
- nameID: `FinishPuzzle`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: UpdatePillarStage.TriggerMessage. Also has a collider that only fires for tag Message (F04-14).
- Lines (1):
  1. It was done. I heard a sound coming from the first floor as if the old furniture squealed and moved. I went to check right away.

## hub.unity — `Complete Ending Message`
- Path: `RightEnding/DiamondEnding/Complete Ending Message`
- nameID: `CompleteEnding`
- Flags: instaPlay=True, playOnlyOnce=True, destroyMessage=True
- Reachability: Orphaned: instaPlay, starts inactive, AltarCntrl activates parent DiamondEnding but not this child (F04-13).
- Lines (3):
  1. Father, I have succeeded. With your help, I was able to finally solve the mystery behind the home and the curse of the family heirloom.
  2. The gem and the diamond were cursed by this place and Russel was the first to be afflicted by the curse.
  3. This place has taken many unfortunate souls, but now that I have destroyed the source of the curse, maybe these poor souls can be finally laid to rest.

## hub.unity — `Mid sanity`
- Path: `Player2/Sanity Based Messages/Mid sanity`
- nameID: `Mid Sanity`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=True
- Reachability: Reachable: SanityManager once per run (T-104).
- Lines (1):
  1. I started to feel an uncomfortable pressure in my head, and a slight dizziness. At the time it was nothing major and I could continue on.

## hub.unity — `Reminder`
- Path: `WestHallway/New PuzzleTable/Reminder`
- nameID: `?`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: PuzzleOpenerGA on New PuzzleTable, later missing-coin hint. Old report listed this as component-only.
- Lines (2):
  1. The box required 4 unique coins.
  2. They were distributed to the rooms in the hallway.

## hub.unity — `Message CoinHint`
- Path: `LadderRoom/LadderToF3/Message CoinHint`
- nameID: `CoinHint`
- Flags: instaPlay=False, playOnlyOnce=False, destroyMessage=True
- Reachability: Orphaned in the shipped flow: only PickUpLadder calls it, and that component is disabled on LadderToF3 (F04-16).
- Lines (2):
  1. Since the stairs to the third floor collapsed, I needed to be creative to go up. I saw that someone had already made their way up with a ladder, but that one also collapsed.
  2. With 2 pieces of broken ladder I knew how to mend a full one. That way I could use it to climb to the third floor.

## hub.unity — `Message intro With Photo` (1)
- Path: `LivingRoom/Photo Frame/Message intro With Photo`
- nameID: `photoPuzzleIntro`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Orphaned leftover: child of inactive Photo Frame. Old PuzzleOpenerScript still points here; GameObject.Find cannot see the inactive object.
- Lines (2):
  1. I found a photo frame with a missing collection of photos. I was lucky to find a few wandering inside the house, but there were some missing.
  2. I found the other photos hidden on the first floor inside old cabinets and drawers.

## hub.unity — `Mesage Redbook hint locked Door`
- Path: `BasementMainRoom/Door/Mesage Redbook hint locked Door`
- nameID: `RedBookHint`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: rightendingdoor.PlayOnlyOnceTrigger.
- Lines (2):
  1. There was a connection with the book and door and the symbols around the house was the answer, but that was not all.
  2. It seems that someone had locked the door and the key looked similar to a crucifix. I knew I would find it somewhere upstairs.

## hub.unity — `WatcherMessages1`
- Path: `Watcher/WatcherMessages1`
- nameID: `WatcherMessage1`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=True
- Reachability: Reachable: WatcherAI.TriggerCreepyFont.
- Lines (1):
  1. I did not believe it at first, and I regret it father. Forgive me.\r

## hub.unity — `Message All Photo Found` (1)
- Path: `LivingRoom/New Photo Frame/Message All Photo Found`
- nameID: `photoPuzzleIntro`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=True
- Reachability: Orphaned: child of live New Photo Frame, but PhotoPuzzleOpenerGA.SendMessageList does not include it (F04-15).
- Lines (2):
  1. After checking the missing collection of photos with the photos I had from the mansion I noticed 4 roman numerals that were written in the photos.
  2. It did not seem important to me at the time, but I have come to use them later.

## hub.unity — `Message Padlock Hint`
- Path: `Clock/Pocketwatch Puzzle/Message Padlock Hint`
- nameID: `PadlockHint`
- Flags: instaPlay=True, playOnlyOnce=True, destroyMessage=True
- Reachability: Reachable: pocket-watch puzzle button SetActive(true); instaPlay.
- Lines (2):
  1. It was like someone was trying to keep me out of certain rooms. 
  2. My way to the second floor hallway was locked, however there was an old padlock with roman numerals that had caught my attention

## hub.unity — `'Message Enter Statue room '`
- Path: `StatueRoom/'Message Enter Statue room '`
- nameID: `StatueRoomEnterMessage`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=True
- Reachability: Orphaned unless a tag-Message collider enters it. Player2 is tagged Player. No code calls it (F04-14).
- Lines (1):
  1. I found myself in a room that could only be described as the work of an overly protective mad man. I knew by solving these riddles I would have access to the diamond\r."

## hub.unity — `midnight`
- Path: `Player2/Time based Messages/midnight`
- nameID: `midnight`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: clockCntrl, not gated by tutorial notes.
- Lines (3):
  1. It was at midnight, yes I remember starting to hear the unsettling sounds of bear traps being set around the mansion.
  2. I was clearly not invited to be here ,but I never expected to be hunted like an animal.
  3. If that wasn't enough, my pocket watch decided to break while winding. It was an easy fix, I just had to realign the gears inside it and MEND it together.

## hub.unity — `Mesage No Diamond final message`
- Path: `EndingRoom/Final Messages/Mesage No Diamond final message`
- nameID: `No Diamond Final`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: AltarCntrl.TriggerMessage.
- Lines (3):
  1. We have been waiting for you my son. We were the ones who gave you hints, we have been watching your progress, and you deserve your reward.
  2. Only those who are worthy can be in this room. Those who want to join the eyes of the One. '
  3. There was never an heirloom to be found, the true power lies here. Now, come my son and rest, with your family.'

## hub.unity — `BCMessage2`
- Path: `TheBlindCreep/BCMessage2`
- nameID: `BCMessage2`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=True
- Reachability: Orphaned: NPC fields on TheBlindCreep are fileID 0, and messageOrder starts at 0 (F04-12, F07-02).
- Lines (1):
  1. I have no use of my eyes anymore, I live inside my head dreaming of them all the time.

## hub.unity — `Message All Photo Found` (2)
- Path: `LivingRoom/Photo Frame/Message All Photo Found`
- nameID: `photoPuzzleIntro`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=True
- Reachability: Orphaned leftover: child of inactive Photo Frame. Old PuzzleOpenerScript still points here; GameObject.Find cannot see the inactive object.
- Lines (2):
  1. After checking the missing collection of photos with the photos I had from the mansion I noticed 4 roman numerals that were written in the photos.
  2. It did not seem important to me at the time, but I have come to use them later.

## hub.unity — `Mid low sanity`
- Path: `Player2/Sanity Based Messages/Mid low sanity`
- nameID: `MidLowSanity`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=True
- Reachability: Reachable: SanityManager once per run (T-104).
- Lines (1):
  1. I feel sick at every step I take, it is as if  there is something crawling inside my skull moving and going about, eating me from the inside.

## hub.unity — `WatcherMessages2`
- Path: `Watcher/WatcherMessages2`
- nameID: `WatcherMessage2`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=True
- Reachability: Reachable: WatcherAI.TriggerCreepyFont.
- Lines (1):
  1. I was blind to the truth, but now it does not matter. Because I have 3 eyes and a new face with a smile to contemplate every day.\r"

## hub.unity — `With  Diamond Final message`
- Path: `EndingRoom/Final Messages/With  Diamond Final message`
- nameID: `With  Diamond Final`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: AltarCntrl.TriggerCreepyFont.
- Lines (4):
  1. This horror is beyond my knowledge and I do not wish to understand it. But if there is one thing I know, the greed of my family would not change. '
  2. I know the reason why all of you are here.
  3. You are here for the diamond, so enjoy your new life as you fight for the thing you came to steal.
  4. I need it no longer.

## hub.unity — `5 pm`
- Path: `Player2/Time based Messages/5 pm`
- nameID: `5pm`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: clockCntrl, skipped while tutorial notes are off.
- Lines (1):
  1. I arrived at 5 PM in the mansion and I was in the main lobby, the dining room was to the right and the library was to the left.

## hub.unity — `Trying to leave Father Message`
- Path: `EndingRoom/Trying to leave Father Message`
- nameID: `RedBookHint`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: TryingToLeaveEndingRoom.TriggerCreepyFont.
- Lines (3):
  1. "Where do you think you''re going my son...
  2. ...you can not leave now.
  3. Come closer.

## hub.unity — `Test`
- Path: `F1HubRoom/Test`
- nameID: `test`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Orphaned leftover: inactive, no caller. test 1 / test 2.
- Lines (2):
  1. test 1
  2. test 2

## hub.unity — `BCMessage3`
- Path: `TheBlindCreep/BCMessage3`
- nameID: `BCMessage3`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=True
- Reachability: Orphaned: NPC fields on TheBlindCreep are fileID 0, and messageOrder starts at 0 (F04-12, F07-02).
- Lines (4):
  1. I see the moon and the moon sees me,
  2. The moon sees somebody I want to see.
  3. God bless the moon and God bless me,
  4. And God bless that somebody I want to see.

## hub.unity — `Diamond Ending message`
- Path: `LeftEndScreen/ScreenTwo/Diamond Ending message`
- nameID: `DiamondEnding`
- Flags: instaPlay=True, playOnlyOnce=True, destroyMessage=True
- Reachability: Orphaned: instaPlay, child of inactive ScreenTwo. DiamondCntrl activates LeftEndScreen; nothing activates ScreenTwo (F04-13).
- Lines (4):
  1. Greed, an excessive desire to acquire or possess more than one needs or deserves. There are things out there that can turn even the most upstanding individuals into abominations. I had found the heirloom and made it my own. '
  2. Though it was selfish of me, I had found it and now it is mine. There is little reason for it to collect dust in this accursed place when it could be lining my pockets with riches.
  3. Father, you had left me and mother to fend for ourselves. I value my life and the life of my mother. I know you would understand.. '
  4. Just being in that place saps away at my sanity. \r\nThere is something here, I don\u2019t know what it is, but walking around those halls It felt as though something was pulling at me, something else\u2026 something more malicious.\r\n"

## hub.unity — `2 am No pocketWatch`
- Path: `Player2/Time based Messages/2 am No pocketWatch`
- nameID: `3am`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: clockCntrl Message2amNoClock when the watch is not solved.
- Lines (1):
  1. I felt a deep pain inside my eye socket. I swear the pain is still present, I feel it stinging inside my head.

## hub.unity — `8 pm`
- Path: `Player2/Time based Messages/8 pm`
- nameID: `8pm`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: clockCntrl, skipped while tutorial notes are off.
- Lines (1):
  1. After wandering around the mansion it was about 8 PM when I noticed the place was not as quiet as I wish it was.

## hub.unity — `2 am`
- Path: `Player2/Time based Messages/2 am`
- nameID: `2am`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: clockCntrl Message2am when the pocket watch is solved.
- Lines (3):
  1. At 2 A.M I felt a deep pain inside my eye socket.
  2. There was only one hour left before...
  3. before I...

## hub.unity — `Message intro With Photo` (2)
- Path: `LivingRoom/New Photo Frame/Message intro With Photo`
- nameID: `photoPuzzleIntro`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: PhotoPuzzleOpenerGA second hint on New Photo Frame (one line).
- Lines (1):
  1. I found the other photos hidden on the first floor, somewhere inside old cabinets and drawers.

## hub.unity — `Mesage Ending door`
- Path: `EndingRoom/Mesage Ending door`
- nameID: `RedBookHint`
- Flags: instaPlay=False, playOnlyOnce=True, destroyMessage=False
- Reachability: Reachable: TryingToLeaveEndingRoom.PlayOnlyOnceTrigger.
- Lines (3):
  1. I could not bear that cursed room. It was a mistake to ever enter it.
  2. However, when I tried to leave I heard ...
  3. ...my Father

## Main_Menu_Alpha_(options).unity — `Credits`
- Path: `Canvas/Main Menu/Credits Button/Credits`
- nameID: `Credits`
- Flags: instaPlay=False, playOnlyOnce=False, destroyMessage=False
- Reachability: Reachable: Credits Button onClick TriggerMessage.
- Lines (12):
  1. Here are the names of those who build this Mansion and its foundations.
  2. Garrett Honeycutt\r (Artist)
  3. Drew Wenande (Artist Lead, and Animator)
  4. Kris Tubbs (Audio)
  5. Dean Minder (QA, Puzzle Designer)
  6. Daniel Tonga (Narrative, Puzzle Designer,and Lore)
  7. Ethan Houchin (Narrative Lead, Level Design, Puzzle Designer, and Lore)
  8. Ryan Marnette (Programmer)
  9. Benjamin T Henschen (Programmer, Level Designer, Gameplay Designer)
  10. Noah Osborn (Programmer Lead, Puzzle Designer, and Gameplay Designer)
  11. Gabriel Simao (Project Lead)
  12. From all involved in this project, Thank you for entering the Mansion.'

## Main_Menu_Alpha_(options).unity — `StartMessage`
- Path: `Canvas/StartMessage`
- nameID: `MenuIntro`
- Flags: instaPlay=False, playOnlyOnce=False, destroyMessage=False
- Reachability: Reachable: Start Button onClick TriggerMessage.
- Lines (5):
  1. Tonight, with a clear mind,  I dive once again into my memories in the hopes of  retelling the happenings of that wintry night. '
  2. I do not recall exactly what happened that night, and maybe that is for the best. However I seek to know more and uncover the secrets within my mind even if that costs me the rest of my sanity.
  3. The closer I get to 3 A.M the harder it is to concentrate, forgetfulness strikes my memories, and the horrors from the night arouse in their place.\r"
  4. Years ago, I welcomed myself to my great uncle's daemonic mansion in search of clues to the whereabouts of David Wright, my father, and the treasured diamond left behind in the mansion by my great uncle Russel Wright.
  5. Let me start again, from my time of arrival.

## StartScene.unity — `Need Key Message`
- Path: `House/FrontDoor/Need Key Message`
- nameID: `needkeymessage`
- Flags: instaPlay=False, playOnlyOnce=False, destroyMessage=True
- Reachability: StartScene only (disabled in build). EnterTheHouse and HuntCheckSolved hold the reference; HuntCheckSolved never calls it.
- Lines (2):
  1. The front of the house was as welcoming as a cemetery.
  2. I remember the front door was locked. The key, I found in one of the corpses in the front of the house.

## StartScene.unity — `Key Hint 2`
- Path: `House/FrontDoor/Key Hint 2`
- nameID: `needkeymessage`
- Flags: instaPlay=False, playOnlyOnce=False, destroyMessage=False
- Reachability: StartScene only (disabled in build). EnterTheHouse.hint2Message.
- Lines (1):
  1. the front door was locked. The key, I found in one of the corpses in the front of the house.

