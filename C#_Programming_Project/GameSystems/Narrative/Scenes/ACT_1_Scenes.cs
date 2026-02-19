using C__Programming_Project.GameSystems.Narrative.Engine;

namespace C__Programming_Project.GameSystems.Narrative.Scenes;

// ╔════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╗
// ║                                                                                        ACT 1 SCENES                                                                                                        ║
// ╚════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════════╝

public static class ACT_1_Scenes
{
    public static void Register()
    {
        // ═══════════════════════════════════════════════════════════════════════════════════
        // ACT 1 - SCENE 001: Immersion in Darkness
        // ═══════════════════════════════════════════════════════════════════════════════════

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_001, "IMMERSION IN DARKNESS")
            .Narrator("Darkness here is not black. It is heavy. It lies on your skull like wet cloth," +
            " clings to your eyelids, clogs your throat, and plugs your ears with the dull thud of blood.")
            .Pause()
            .Narrator("Something is dripping in the distance. You don't know where you are. No ceiling. No walls." +
            " Your sense of yourself thins out, then slips away. Only that unceasing sound remains – irregular, infuriatingly calm.")
            .Pause()
            .Thought("The droplets are persistently counting. Time doesn’t even exist. Five days. She said five days. Since when? " +
            "Since what? As always no fucking answers.")
            .Pause()
            .ConditionalThought("Days. Matron doesn't count days. Births, bodies, things splitting open - that's her. Was her. Not days. Never days. " +
            "That's you. Yours. So when did she start using your words or did you start thinking in her flesh.").Insight.DC4
            .Continue(SceneIds.Act1_002)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_002, "FIRST STAY")
            .Narrator("You try to move your arm, but your shoulders feel foreign, as if they belonged " +
            "to someone else's body. Your mouth is dry, you try to swallow, but meet only a wet, nameless thickness at " +
            "the back of your throat. Fingers do not obey, your body lies on its side, bent into" +
            " a shape that feels chosen for you rather than by you.")
            .Pause()
            .Choices()
                .Add("Resist.", SceneIds.Act1_002_resist)
                .Add("Accept.", SceneIds.Act1_002_accept)
                .Done()
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_002_resist, "FIRST STAY")
            .Thought("Move. Just move. She can't hold you if you just—")
            .Pause()
            .Narrator("Your body doesn't move.")
            .Pause()
            .Thought("She's not even real. She's just meat. Just a womb that keeps growing things. " +
            "She doesn't WANT anything.")
            .Pause()
            .ConditionalThought("But you want her to want you to stay. You need the order. Without it you'd have to choose for yourself, " +
            "and choosing means— no.").Resolve.DC6
            .Continue(SceneIds.Act1_002_shared)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_002_accept, "FIRST STAY")
            .Thought("Staying is easier. Resisting her only makes it worse.")
            .Pause()
            .Narrator("Her, her, her. As if the mass of flesh in front of you has will.")
            .Pause()
            .Thought("She does. She wants me here. I know she does.")
            .Continue(SceneIds.Act1_002_shared)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_002_shared, "FIRST STAY")
            .Speaker("Matron").Say("You will stay.")
            .Pause()
            .Narrator("The sound does not travel through air. It rises from under your breastbone, " +
            "spreads along your ribs. That was an order, not a plea.")
            .Pause()
            .Thought("The Matron does not plead." +
            "The Matron stands. Has it been five days already? Or not yet?" +
            " Passed, not begun - it's the same, isn't it?")
            .Continue(SceneIds.Act1_003)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_003, "VERGIUM IN THE POCKET")
            .Narrator("Something touches your left leg. Not skin. A flat, foreign cold bores through the " +
            "flesh straight into the muscle. Your awareness sinks into that point.")
            .Pause()
            .Narrator("Vergium. The core in your pocket. There, where it always is. Before anyone thought to say " +
            "the word [bold]Virtia[/], before someone decided freedom meant doing what you want as long as no Ryvian " +
            "sees - that cold was already there.")
            .Pause()
            .Speaker("Matron").Say("Stay.")
            .Pause()
            .Narrator("This time the word is closer. Not in the breastbone, not in the bones – in the mouth you do not open. Your tongue " +
            "twitches, as if it wanted to pronounce it with her voice.")
            .Pause()
            .Thought("Not her. It, is it? The core. Or me. Or both of us. What else do you want? I already stayed. My whole life. In " +
            "Sivren, with you, with him. I never went anywhere. I gave you my everything. Never crossed any line. Is that not enough?")
            .Continue(SceneIds.Act1_004)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_004, "SPACE TAKING SHAPE")
            .Narrator("Something moves in front of you. More absence than presence. A shape – too tall to be human, too still to be " +
            "a monster. Where its face should be, the air is thicker, darker.")
            .Pause()
            .Narrator("Something hangs from its sides. Arms? Legs? Roots? You choose a word, but it slips away again.")
            .Pause()
            .ConditionalThought("You don't let it. Not this time. Arms. Your fingers — no, her fingers. Find the place where " +
            "flesh meets flesh and you dig in. Warm. Delicious. You want to spread it open. Want to peel back the skin layer by layer and see what's underneath, what's been " +
            "growing there so delightfully. Don't. Stop. Keep going. The socket gives with a wet sound that feels good, feels wrong, feels like something you've " +
            "been waiting for your whole life. Blood, ichor or birth water, doesn't matter, it's running down and your skin is seeping it. More. Deeper. " +
            "Find the center. The thing that pulses. Take it out. Hold it. Throw it away. Put yourself in its place. You can't tell anymore if you're tearing apart or " +
            "being born. And then nothing. You haven't moved. The shape is still there. Whole. Watching.").Vigor.DC8
            .Continue(SceneIds.Act1_005)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_005, "FIVE DAYS")
            .Speaker("Matron").Say("Five days. Five days, and then...")
            .Pause()
            .Narrator("It does not finish. It does not need to. Your stomach answers with a slow, sour clench, the same as the first " +
            "time you saw a body behind Sivren.")
            .Pause()
            .Thought("Five days until what. Until I escape. Until you explode. Since she died. Since I took this core. Five days until " +
            "what? No. Nothing ends here. It only keeps going, thinner and thinner.")
            .Continue(SceneIds.Act1_006)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_006, "ELDRIC")
            .Narrator("From somewhere that does not know darkness, a voice reaches you. A real voice this time. Human, with that slight " +
            "rasp that has been worrying him for a few cycles and that he pretends not to hear.")
            .Pause()
            .Speaker("Eldric").Say("Wake up. Do you hear? It’s time.")
            .Pause()
            .Narrator("Light slams into you. Between one heartbeat and the next, the Matron is gone – though you never truly saw " +
            "her – and all that remains of her is the familiar, blunt cold in your left pocket.")
            .Pause()
            .Thought("Five days. She said it. Or I said it with her mouth. Same thing. I’ll pretend I don’t remember. He will ask. He always " +
            "asks. I always answer too late. Too little. Too quiet.")
            .Pause()
            .Speaker("Eldric").Say("Are you ready? Do you... \n[italic]He stops, peers at you more closely.[/] \nCan you hear me? Do you remember " +
            "where we’re going today?")
            .Pause()
            .Narrator("You stay silent. Not because you have no answer. Because any answer would be a lie – and silence, in Virtia, is the only " +
            "honest way to begin a day.")
            .Pause()
            .Thought("Not ready. Never was. Never will be. So let's go.")
            .Pause()
            .Narrator("Eldric does not wait for words. His hand finds your shoulder – too warm, too heavy after that kind of darkness – and presses, gently.")
            .Pause()
            .Speaker("Eldric").Say("On your feet. The Matron won’t wait for our hesitation.")
            .Pause()
            .Narrator("Light bores deeper into your eyes, sharp as rust in raw flesh. The darkness retreats into the back of your skull, leaving behind a thin, " +
            "unpleasant aftertaste: five days, Vergium in your pocket, and the solid weight of a choice already made somewhere outside of you.")
            .Continue(SceneIds.Act1_007)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_007, "LEAVING THROUGH THE NORTH")
            .Narrator("The door closes behind your back. The velm fibers contract with a wet, organic sound. It decided it will no longer protect you.")
            .Pause()
            .Thought("Inside there is warmth, stale air, the last echoes of her voice.")
            .Pause()
            .Thought("Outside, Sivren. Eyes. So many eyes.")
            .Pause()
            .Narrator("The Vergium core sits in your pocket like a small, dense verdict. Now not even cold — just present. A second heart that refuses to " +
            "beat in rhythm with your own.")
            .Pause()
            .Thought("This is exposure. This is the part they decide what you are.")
            .Pause()
            .Narrator("Eldric stands beside you, not quite in front, not quite behind. The trigonometry of responsibility. He clears his throat as" +
            " if addressing an audience.")
            .Pause()
            .Speaker("Eldric").Say("North. We go through the northern part of the village.")
            .Pause()
            .Narrator("That is all he says. But of course, here in Virtia, words are only the surface.")
            .Pause()
            .Thought("North. The part where the walls are higher, the shadows deeper. Where even more eyes turn to look at you. " +
            "But when you look back? Nothing. Just blank stares. Empty vessels. They've been waiting for this walk for days now.")
            .Pause()
            .Narrator("In the first doorway, a woman leans limp against the velm. She doesn’t meet your eyes. Her gaze is anchored " +
            "to the void just beside your frame. There is a terrifying precision to it — a refusal to acknowledge your presence.")
            .Pause()
            .Narrator("Children pause in their play, their movements turning brittle. A boy holds a thin velm root over a puddle and simply... " +
            "stops. A girl adjusts the strap of a bucket with a slow, grinding deliberation. They are waiting for the air to settle around you.")
            .Pause()
            .Narrator("Time had snapped shut, freezing them all in place. Now, it returns — but something has changed. Everything moves again, " +
            "but it’s a twitching, stuttering kind of life. A puppet-show has begun.")
            .Pause()
            .Thought("Five days. She said five days.")
            .Pause()
            .Narrator("Eldric’s hand rests on your shoulder, heavy and prevailing.")
            .Pause()
            .Speaker("Eldric").Say("Don't think too much about it. Remember. This is still your home, your heritage.")
            .Pause()
            .Thought("Is it? Not yet. Never truly was. Let me decide based on what happens now.")
            .Pause()
            .Narrator("The street ahead awaits. The next step is not about distance. It’s about how you choose to take it.")
            .Pause()
            .Choices()
                .Add("Lower your head. Bow down", SceneIds.Act1_007a)
                .Add("Face them like a real northerner. Make them bow.", SceneIds.Act1_007b)
                .Add("Act the fool, make this your performance.", SceneIds.Act1_007c)
                .Done()
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_007a, "BOW DOWN")
            .Narrator("You lower your head slightly, enough to signal submission without breaking your neck.")
            .Pause()
            .Narrator("Your shoulders tilt inward. Your eyes settle on the " +
            "soil as if you have always been fascinated by its appearance.")
            .Pause()
            .Narrator("You push forward.")
            .Pause()
            .Narrator("The woman in the doorway remains a blurred shape at the edge of your sight. You do not give her the intimacy of " +
            "eye contact. You do not ask for a verdict.")
            .Pause()
            .Thought("Let them stare. I don't care. You care so much it's killing you. Submission is also a language. They speak it here.")
            .Pause()
            .Narrator("Eldric’s fingers dig into your obsequious flesh. This posture, this lowered gaze, averted eyes " +
            "this almost-hunched stride: he recognizes it. It appears you aren't the only one who has spent a lifetime studying the dirt.")
            .Pause()
            .Speaker("Eldric").Say("Do not feel ashamed. People see less when you give them less to see, and this village has " +
            "seen quite enough of our suffering.")
            .Pause()
            .Speaker("Parodos").Say("He offers us the curve of a broken spine. Show us the depth of your Virtian soul, pour it into the dirt " +
            "so we may tread upon it. Let us receieve this precious gift.")
            .Pause()
            .Narrator("As the village thins out, the road stretches out like a promise, but your neck remains locked. It aches from " +
            "the sheer weight of your own submission, a heavy penance paid to the dirt.")
            .Pause()
            .Speaker("Eldric").Say("We got through.")
            .Continue(SceneIds.Act1_008)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_007b, "MAKE THEM BOW")
            .Narrator("You choose to meet their gaze with unwavering defiance, forcing them to acknowledge your presence.")
            .Pause()
            .Narrator("You force your spine straight, the vertebrae popping like a dry kindling. The instinct to hide — to seek " +
            "the safety — flares one last time. You betray it. You look up.")
            .Narrator("A woman stands in the shadow of the first doorway, her eyes now locked on yours. She offers no polite mask.")
            .Pause()
            .Thought("Two objects acknowledging each other’s density.")
            .Pause()
            .Thought("It's sinister. Pride might take its toll")
            .Pause()
            .Speaker("You").Say("Am I astray?")
            .Pause()
            .Speaker("Eldric").Say("That depends. You want to live here? Or only pass through?")
            .Thought("You are giving voice to the silence that will eventually condemn you.")
            .Speaker("Parodos").Say("The spine that refuses to bend must eventually break. You are not walking, " +
            "you are merely parading your own scaffold for all to see")
            .Pause()
            .Narrator("A heavy silence falls on your shoulders as you leave the village, broken only by the rhythm of your boots treading the soil. " +
            "The weight of your upturned gaze remains — a cold, invisible crown that offers no protection")
            .Continue(SceneIds.Act1_008)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_007c, "ACT THE FOOL")
            .Narrator("The decision isn't made in your head. It's made in your adrenal glands. You don't just bow; " +
            "you perform a total collapse of the self. Your vertebrae loosen, seeking the path of least resistance.")
            .Pause()
            .Narrator("You adopt the posture of a Humillis. You crawl like a beast. Terrified to look up.")
            .Pause()
            .Thought("It's sinister. Pride might take its toll, but this lie keeps the blood inside my veins flowing. " +
            "My nature is truly that of Humillis.")
            .Pause()
            .Narrator("Eldric looks away, as if witnessing a private bodily function.")
            .Pause()
            .Speaker("Parodos").Say("His vertebrae lock into an unnatural, sub-human ridge. He offers us the skin of a beast, " +
            "yet denies us the meat beneath. The empty vessel must eventually collapse")
            .Continue(SceneIds.Act1_008)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_008, "THE BODY ON THE ROAD")
            .Narrator("The road to Torveth offers its first memorial. A corpse lies face-down. Slumped to the ditch, like someone tried to sweep " +
            "him off the path and got tired halfway through.")
            .Pause()
            .Narrator("From a distance he was just a swelling in the mud. Now the details start insisting.")
            .Pause()
            .Thought("Don't look. You already know what's there.")
            .Pause()
            .Narrator("The neck is violently jerked aside as a thick, crushing weight burrows into the raw meat of the throat, shredding the flesh into a ragged mess, revealing the " +
            "glistening white of severed tendons. A dark sludge pulses from the mangled gullet, soaking through the torn fiber and staining the collar.")
            .Pause()
            .Narrator("But the face that presses into the dirt is almost serene. Skin still tight, smooth. As if whatever killed him was interested only" +
            " in the neck and had no interest in the rest.")
            .Pause()
            .Thought("Don't gag. Don't you fucking vomit.")
            .Pause()
            .Narrator("Your hand moves mechanically before your brain catches up. Fingers clenching on the core inside your pocket.")
            .Pause()
            .Speaker("Eldric").Say("Watch where you step. He's already paid for this stretch of the road. \n \n ...He died on the road. Let the road decide what it wants to do with him.")
            .Pause()
            .Speaker("You").Say("Well, he surely won't move on his own.")
            .Pause()
            .Speaker("Eldric").Say("There is no need to be so cynical. He's not from here. Nobody from Sivren will put him in our ground. " +
            "He'll need to wait for Ryvians to come back and burn him.")
            .Pause()
            .Thought("Come back. He said come back. Not if. When. As if it's inevitable.")
            .Pause()
            .Speaker("You").Say("So you're hoping he stays here forever.")
            .Pause()
            .Narrator("A shift in the air. Not visible to the people observing from the village windows. But Eldric's breath shifts - shallower, faster.")
            .Pause()
            .Speaker("Eldric").Say("I'm not hoping for anything. I am just accepting whatever the road decides.")
            .Pause()
            .Thought("The road decides. The road decides. The road decides. Over and over again. As if saying it enough times will make it true. Like this " +
            "Ryvian is something the ground will reject. Like maybe, if we wait long enough, the road will decide for us.")
            .Pause()
            .Narrator("His fingers still dig deep into your flesh but now it's less about guidance, more of a restraint. As if he's terrified you might walk back " +
            "toward the corpse.")
            .Pause()
            .Thought("He knows. He knows what I'm truly thinking. That if they come back, they'll know someone Ryvian died here. " +
            "They'll ask questions. They'll look closer at the village. At us.")
            .Pause()
            .Speaker("You").Say("What if they ask why we didn't burn him ourselves?")
            .Pause()
            .Speaker("Eldric").Say("Then we tell them the truth. That we couldn't.")
            .Pause()
            .Narrator("He's not looking at the corpse anymore. He's looking at you — at your face, at your hand still in your pocket. Still gripping the core.")
            .Pause()
            .Speaker("Eldric").Say("Unless you're suggesting we should do something with him. Is that what you're suggesting?")
            .Pause()
            .Choices()
                .Add("We need to understand what killed him.", SceneIds.Act1_008a)
                .Add("We burn him tonight.", SceneIds.Act1_008b)
                .Add("We keep walking.", SceneIds.Act1_008c)
                .Add("His core. If he carries one, we should take it.", SceneIds.Act1_008d)
                .Add("[[Kick the body into the ditch]]", SceneIds.Act1_008e)
                .Done()
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_008a, "CRIME SCENE")
            .Narrator("Your eyes spark with morbid curiosity. The shape of violence you've been so secretly craving, but never seen this close.")
            .Pause()
            .Speaker("Eldric").Say("You want to examine him.")
            .Pause()
            .Thought("Where did the weight go?")
            .Pause()
            .Speaker("You").Say("Someone should.")
            .Pause()
            .Speaker("Eldric").Say("Someone did. Six cycles ago. Eyes looked. Mouths stayed shut. " +
            "That was the examination. That was the verdict.")
            .Pause()
            .Narrator("He steps back. Not far — three steps. That precise distance. Length of disavowal.")
            .Pause()
            .Speaker("You").Say("And that must be really fucking convenient for you.")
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

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_008a2, "HIS BELONGINGS")
            .Continue(SceneIds.DemoEnd)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_008a3, "STEP BACK")
            .Continue(SceneIds.DemoEnd)
            .Build());

        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_008b, "BURN HIM TONIGHT")
            .Continue(SceneIds.DemoEnd)
            .Build());
        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_008c, "KEEP WALKING")
            .Continue(SceneIds.DemoEnd)
            .Build());
        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_008d, "TAKE HIS CORE")
            .Continue(SceneIds.DemoEnd)
            .Build());
        SceneRegistry.Register(new ScriptedScene(SceneIds.Act1_008e, "KICK THE BODY INTO THE DITCH")
            .Continue(SceneIds.DemoEnd)
            .Build());

        // ════════════════════════════════════════════════════════════════════════════════════════════════════
        // DUAL STREAM TEST SCENE
        // ════════════════════════════════════════════════════════════════════════════════════════════════════

        SceneRegistry.Register(new ScriptedScene(SceneIds.DualStreamTest, "DUAL STREAM TEST")
            .Narrator("This is a test of the dual stream system. Hold LEFT or RIGHT arrow to focus on a stream.")
            .Pause()
            .DualStream(
                // PRIMARY STREAM (hold ←)
                "The external world speaks in measured tones. " +
                "Eldric walks ahead, his boots crunching on frost-hardened earth. " +
                "The village lies beyond the next ridge. Smoke rises in thin columns. " +
                "Someone is burning something. The smell reaches you — wet wood, old cloth. " +
                "Behind you, the forest closes like a wound healing. " +
                "The road narrows. The sky dims. The cold bites deeper.",

                // SECONDARY STREAM (hold →)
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
