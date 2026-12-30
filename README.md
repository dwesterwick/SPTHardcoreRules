Is SPT getting too easy? Too much nice gear collecting dust in your stash? Fix that problem with a hardcore playthrough similar to [DeadlySlob's hardcore rules for live Tarkov](https://www.twitlonger.com/show/n_1sr500b). I was inspired by [Fin's Hardcore Options](https://forge.sp-tarkov.com/mod/129/fins-hardcore-options) and made a new version that simply implements the hardcore rulesets by DeadlySlob and other streamers. 

To start a new hardcore playthrough, create a new profile in the SPT launcher using the "Hardcore Playthrough" edition this mod adds. By default, the hardcore rules apply to every profile on the server, whichever edition it uses. The "Hardcore Playthrough" edition also starts you without a knife. If you only want the rules for "Hardcore Playthrough" profiles, change **use_for_all_profiles** to *false* (see below).

This version is for SPT 5.0. Extract the archive into your SPT folder.

![Hardcore Playthrough profile type image](https://raw.githubusercontent.com/dwesterwick/SPTHardcoreRules/refs/heads/master/Assets/NewProfileHardcorePlaythrough.jpg)

**Using [Fika](https://forge.sp-tarkov.com/mod/2326/project-fika):**
* Everyone in the group plays with the hardcore rules. The server applies them to all traders and the flea market, so they can't be different for each player.
* Install the server part on the server, and the client part (*BepInEx/plugins/HardcoreRules*) on every player's PC. A player without the client part can still use insurance, trader repairs, post-raid healing, Scav raids and an unrestricted secure container.
* Leave **use_for_all_profiles** at *true*. Otherwise, a player or headless client with another profile edition turns the rules off for everyone when they connect.

This mod is highly customizable, so you can change the configuration to match the level of difficulty you want. Here are the settings you can change in the **config.json** file in this mod:
* **use_for_all_profiles**: If this is *true*, the hardcore rules apply to every profile. If this is *false*, they are turned on when a "Hardcore Playthrough" profile connects and turned off when any other profile connects. Keep this *true* if you're using Fika.
* **services.flea_market.enabled**: if this is *false*, you can't list new offers, and there won't be any player offers. You can only use the flea-market interface to browse trader offers.
* **services.flea_market.barter_offer_chance_for_players**: overrides SPT's chance for simulated player barter offers on the flea market (0% by default in SPT 5.0)
* **services.flea_market.only_barter_offers**: if you've enabled the flea market, you can set this to *false* to disable all offers using currency.
* **services.disable_trader_repairs**: Only repair kits can be used for repairs. 
* **services.disable_insurance**: All items will be blacklisted from insurance, and the insurance screen will not be displayed when loading into a raid. In case you want to turn this off and on during a playthrough, this will not remove insurance for any items that were previously insured. 
* **services.disable_post_raid_healing**: Disables Therapist's post-raid healing, but the screen will still be shown so you can review the damage you received during the raid.
* **services.disable_scav_raids**: Disables Scav raids.
* **traders.disable_fence**: Allows you to remove all of Fence's offers. You can still sell items to Fence. 
* **traders.disable_starting_gifts**: Prapor and Mechanic no longer give you starting gifts. 
* **traders.barters_only**: Removes all trader offers using currency unless they're explicitly whitelisted below.
* **traders.allow_GPCoins**: Allows trader offers for GP coins to be considered barter offers. As of SPT 3.9.0, GP coins are considered currency. 
* **traders.whitelist_only**: Removes all trader offers unless they're explicitly whitelisted in this mod.
* **traders.whitelist_items**: If only barters are allowed, use this to whitelist items (or parents of items) even if they're not barters. You can find ID's for items using https://db.sp-tarkov.com/search/ or find them in *[SPT install directory]\SPT_Runtime\SPT_Data\database\templates\items.json*.
* **traders.whitelist_traders**: An array of the ID's of traders that will not have their offers modified. Trader ID's can be viewed when the server starts if **debug.enabled=true**.
* **secureContainer.only_use_whitelists_in_this_mod**: If this is *true*, you can't put anything in secure containers unless you explicitly whitelist them. If this is *false*, the following whitelists are ignored and the default EFT ones are used instead. This restriction also applies to items contained within the one you're trying to put in your secure container. For example, you can put a docs case in your secure container, but you cannot put a docs case containing currency in your secure container. Similarly, you can put a docs case containing examined keys into your secure container while in your stash, but you cannot do this in-raid. If you remove a docs case containing examined keys from your secure container while in-raid, you'll need to remove all the examined keys before you'll be allowed to put the docs case back into your secure container. For this reason, be careful about unexamined keys! If you examine them and then remove them from your secure container, you'll be unable to put them back in while you're in-raid. 
* **secureContainer.whitelist.global**: The items (or parents of items) in this whitelist are applied all the time.
* **secureContainer.whitelist.inHideout**: The items in this whitelist are applied only while not in-raid.

The following items are whitelisted for trader offers by default:
* All currency (you can exchange RUB for USD, etc. as much as you want)
* All inventory containers (item cases, Scav junkboxes, etc.)
* All special items (markers, signal jammers, etc.)
* All maps
* Green and yellow flares

The following items are whitelisted for putting in your secure container by default:
* All keys and keycards (but they must not be examined when in raid)
* Key tool
* Gingy keychain
* Keycard holder
* S I C C case
* Documents case

Good luck!

## Building

You need the .NET 10 SDK. Game and SPT libraries are downloaded as NuGet packages. Release builds also need [7-Zip](https://www.7-zip.org/).

* Set the **SPT_INSTALL_PATH** environment variable to your SPT folder. The tests read game data from it.
* `dotnet build SPTHardcoreRules.sln -c Release` builds both parts, runs the tests and creates the archive in *Dist*.
* Add `-p:DeployToSpt=true` to copy the mod into the SPT folder. This keeps an existing *config.json*.
