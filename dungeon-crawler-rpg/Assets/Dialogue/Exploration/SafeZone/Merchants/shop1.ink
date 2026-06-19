INCLUDE ../../../globals.ink


 
 #speaker:bartender 
 Good luck out there. 
->main


=== main ===
What can i do for you?
+ [Buy/Sell] 
    Let's see what you've gathered.
    ->open_shop
   
+ [Talk]
    ->talk1

=== talk1 ===
Feeling troubled, boy?

#speaker:hero 
#sprite:hero_neutral 
#layout:right
Of course I'm troubled, we're trapped in this unknown world.

#speaker:bartender
Well, no point stressing yourself sick over it. 

#speaker:bartender
How about a drink?

+ [Yes]
    #speaker:bartender
    Here you go.
    ->chosen("Whiskey")
+ [No]
    #speaker:hero 
    #sprite:hero_neutral 
    #layout:right
    I don't drink.
    
    #speaker:bartender
    …Then what exactly am I doing here?
    
    #speaker:hero 
    #sprite:hero_troubled 
    #layout:right
    Well, I asked you about that earlier...
    ->END


=== open_shop ===
#shop:open
SKIP

->leave

=== leave ===    
#speaker:bartender
See you again.
->END

=== chosen(drinks) ===
~ drinks_name = drinks
You get {drinks}.

#speaker:hero 
#sprite:hero_happy 
#layout:right
Thanks.

#speaker:bartender
You're welcome.
->END