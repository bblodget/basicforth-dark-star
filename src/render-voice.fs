require voice.fs
require wav.fs
needs-cmd piper     Need to install piper to generate new voices

0 value 01-voice
0 value 02-voice
0 value 03-voice
0 value 04-voice
0 value 05-voice
0 value 06-voice
0 value 07-voice
0 value 08-voice
0 value 09-voice
0 value 10-voice
0 value 11-voice
0 value 12-voice
0 value 13-voice
0 value 14-voice
0 value 18-voice

500 value pause-time

: on-start snd-open drop ;
: on-stop 
	01-voice wav-free    0 to 01-voice
	02-voice wav-free    0 to 02-voice
	03-voice wav-free    0 to 03-voice
	04-voice wav-free    0 to 04-voice
	05-voice wav-free    0 to 05-voice
	06-voice wav-free    0 to 06-voice
	07-voice wav-free    0 to 07-voice
	08-voice wav-free    0 to 08-voice
	09-voice wav-free    0 to 09-voice
	10-voice wav-free    0 to 10-voice
	11-voice wav-free    0 to 11-voice
	12-voice wav-free    0 to 12-voice
	13-voice wav-free    0 to 13-voice
	14-voice wav-free    0 to 14-voice
	18-voice wav-free    0 to 18-voice
	snd-close 
	;
: go
	s" deck cleared!" s" voice/01-deck-cleared.wav" voice-render .
	s" good work!" s" voice/02-good-work.wav" voice-render .
	s" well done!" s" voice/03-well-done.wav" voice-render .
	s" very good!" s" voice/04-very-good.wav" voice-render .

	s" what was that?" s" voice/05-what-was-that.wav" voice-render .
	s" try again" s" voice/06-try-again.wav" voice-render .
	s" out of time" s" voice/07-out-of-time.wav" voice-render .
	s" stop! think! try again!" s" voice/08-stop-think.wav" voice-render .

	s" command completed" s" voice/09-command-completed.wav" voice-render .
	s" okay, done" s" voice/10-okay-done.wav" voice-render .
	s" instructions completed, we must press on" s" voice/11-instructions-completed.wav" voice-render .

	s" hurry hurry hurry!" s" voice/12-hurry.wav" voice-render .
	s" Joystick is on" s" voice/13-joystick.wav" voice-render .
	s" Keyboard is on" s" voice/14-keyboard.wav" voice-render .
	s" new team on the way" s" voice/18-new-team.wav" voice-render .
	;


: load-voice
	s" voice/01-deck-cleared.wav" wav-load to 01-voice
 	s" voice/02-good-work.wav" wav-load to 02-voice
 	s" voice/03-well-done.wav" wav-load to 03-voice
 	s" voice/04-very-good.wav" wav-load to 04-voice

 	s" voice/05-what-was-that.wav" wav-load to 05-voice
 	s" voice/06-try-again.wav"     wav-load to 06-voice
 	s" voice/07-out-of-time.wav"   wav-load to 07-voice
 	s" voice/08-stop-think.wav"    wav-load to 08-voice

 	s" voice/09-command-completed.wav" wav-load to 09-voice
 	s" voice/10-okay-done.wav"         wav-load to 10-voice
 	s" voice/11-instructions-completed.wav" wav-load to 11-voice

 	s" voice/12-hurry.wav"    wav-load to 12-voice
 	s" voice/13-joystick.wav" wav-load to 13-voice
 	s" voice/14-keyboard.wav" wav-load to 14-voice
 	s" voice/18-new-team.wav" wav-load to 18-voice
	;

: play-voice ( sample-addr -- )
	1 wav-play-on snd-wait pause-time ms
	;

: play-all
	01-voice play-voice
	02-voice play-voice
	03-voice play-voice
	04-voice play-voice
	05-voice play-voice
	06-voice play-voice
	07-voice play-voice
	08-voice play-voice
	09-voice play-voice
	10-voice play-voice
	11-voice play-voice
	12-voice play-voice
	13-voice play-voice
	14-voice play-voice
	18-voice play-voice
	;
