# Number tweaking extension for Visual Studio

## User Guide

* Select a number or put the caret inside one
* Hold Right Alt (a preview should show up while holding the key)
* Scroll the mouse wheel - up to increase, down to decrease
* Hold a number key to change which digit gets modified
  * 5 - thousands (+/- 1000)
  * 6 - hundreds (+/- 100)
  * 7 - tens (+/- 10)
  * nothing - ones (+/- 1)
  * 8 - tenths (+/- 0.1)
  * 9 - hundredths (+/- 0.01)
  * 0 - thousandths (+/- 0.001)
* Release Right Alt to apply the change

## Known issues and limitations

* Only one selection region is supported (no multi-selection support)
  * Not sure if this is useful in practice but could consider if use cases appear
* Simultaneous use of commands via keyboard shortcuts (e.g. up/down keys) will screw up the resulting text
  * This also means that up/down keys cannot be used as an alternate method of editing the numbers
    * Post an issue/PR if you know how to make it work

## License

* Copyright © 2026 Arvīds Kokins
* The concept and the source code are completely free and unrestricted (to the extent that the author can legally guarantee this) for any purpose but especially for implementing the same, similar and derived features in any software (including commercial), provided that:
  * You don't hold the author responsible for any bugs in the source code or failing to live up to any standard;
  * You make reasonable effort towards making sufficiently detailed (for the purpose of replication; not necessarily source code) descriptions of fixes and improvements public, free and unencumbered for everyone to use, and don't make any effort in the opposite direction (e.g. no patents);
  * You do not charge money for this feature specifically (on top of what the base software costs to acquire, e.g. as a paid extension) or otherwise prevent the adoption and propagation of the concept implemented here and all associated upgrades.
  * Use of this project for genAI "training" or probabilistic "analysis" is broadly disallowed (the only exception is for the purpose of producing funny memes and shitposts); apart from the exception, it is for human consumption and fully deterministic analysis/processing only.
